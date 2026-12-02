using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using PerfectRide.Data;

namespace PerfectRide.Services;

public class DocumentService
{
    private readonly ApplicationDbContext _context;
    private readonly BlobContainerClient _containerClient;

    // Limite stricte côté serveur : 10 Mo
    public const long MaxFileSize = 10 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

    public DocumentService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        var connectionString = configuration["BlobStorage:ConnectionString"]
            ?? throw new InvalidOperationException("BlobStorage:ConnectionString manquant.");
        var containerName = configuration["BlobStorage:ContainerName"] ?? "vehicle-documents";

        var blobServiceClient = new BlobServiceClient(connectionString);
        _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
    }

    // Récupère uniquement les documents des véhicules appartenant à l'utilisateur connecté
    public async Task<List<Document>> GetUserDocumentsAsync(string userId)
    {
        return await _context.Documents
            .Include(d => d.Vehicle)
            .Where(d => d.Vehicle != null && d.Vehicle.UserId == userId)
            .OrderByDescending(d => d.DateUploaded)
            .ToListAsync();
    }

    // Upload sécurisé utilisant le modèle Data/Document.cs du projet
    public async Task<Document> UploadDocumentAsync(
        IBrowserFile file,
        int vehicleId,
        string userId,
        string name,
        DocumentType documentType,
        string? description)
    {
        // 1. Vérifier que le véhicule appartient bien à l'utilisateur
        var vehicleExists = await _context.Vehicles
            .AnyAsync(v => v.Id == vehicleId && v.UserId == userId);
        if (!vehicleExists)
            throw new UnauthorizedAccessException("Véhicule introuvable ou accès refusé.");

        // 2. Validation de la taille côté serveur
        if (file.Size == 0 || file.Size > MaxFileSize)
            throw new InvalidOperationException("La taille du fichier doit être comprise entre 1 octet et 10 Mo.");

        // 3. Validation de l'extension et mappage vers l'enum FileType du projet
        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Extension non autorisée. Formats acceptés : PDF, JPG, PNG.");

        var fileTypeEnum = extension switch
        {
            ".pdf" => FileType.Pdf,
            ".png" => FileType.Png,
            ".jpg" or ".jpeg" => FileType.Jpg,
            _ => throw new InvalidOperationException("Type de fichier non supporté.")
        };

        // 4. Validation du contenu réel (Magic Bytes)
        await using var validationStream = file.OpenReadStream(MaxFileSize);
        if (!await IsValidFileSignatureAsync(validationStream, extension))
            throw new InvalidOperationException("Le contenu du fichier ne correspond pas à son extension.");

        // 5. Génération d'un nom unique côté serveur pour empêcher tout écrasement
        var storedBlobPath = $"{userId}/{Guid.NewGuid()}{extension}";
        var safeOriginalName = Path.GetFileName(file.Name);
        if (safeOriginalName.Length > 250) safeOriginalName = safeOriginalName[^250..];

        // Création du conteneur en mode strictement PRIVÉ (PublicAccessType.None)
        await _containerClient.CreateIfNotExistsAsync(PublicAccessType.None);
        var blobClient = _containerClient.GetBlobClient(storedBlobPath);

        try
        {
            // Envoi vers Azure Blob Storage
            await using var uploadStream = file.OpenReadStream(MaxFileSize);
            var contentType = GetMimeType(fileTypeEnum);
            var blobHttpHeaders = new BlobHttpHeaders { ContentType = contentType };
            await blobClient.UploadAsync(uploadStream, new BlobUploadOptions { HttpHeaders = blobHttpHeaders });

            // Sauvegarde des métadonnées avec les propriétés exactes de Data/Document.cs
            var document = new Document
            {
                VehicleId = vehicleId,
                DocumentType = documentType,
                Name = string.IsNullOrWhiteSpace(name) ? safeOriginalName : name.Trim(),
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                FileName = safeOriginalName,
                FileType = fileTypeEnum,
                FilePath = storedBlobPath,
                DateUploaded = DateTime.UtcNow
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return document;
        }
        catch
        {
            // Nettoyage du Blob si l'enregistrement en base échoue
            await blobClient.DeleteIfExistsAsync();
            throw;
        }
    }

    // Lecture sécurisée du flux depuis le stockage privé (vérifie la propriété via Vehicle.UserId)
    public async Task<(Stream Content, string ContentType, string FileName)?> GetDocumentStreamAsync(int documentId, string userId)
    {
        var doc = await _context.Documents
            .Include(d => d.Vehicle)
            .FirstOrDefaultAsync(d => d.Id == documentId && d.Vehicle != null && d.Vehicle.UserId == userId);

        if (doc is null) return null;

        var blobClient = _containerClient.GetBlobClient(doc.FilePath);
        if (!await blobClient.ExistsAsync()) return null;

        var response = await blobClient.DownloadStreamingAsync();
        return (response.Value.Content, GetMimeType(doc.FileType), doc.FileName);
    }

    // Suppression sécurisée (uniquement par le propriétaire du véhicule)
    public async Task<bool> DeleteDocumentAsync(int documentId, string userId)
    {
        var doc = await _context.Documents
            .Include(d => d.Vehicle)
            .FirstOrDefaultAsync(d => d.Id == documentId && d.Vehicle != null && d.Vehicle.UserId == userId);

        if (doc is null) return false;

        var blobClient = _containerClient.GetBlobClient(doc.FilePath);
        await blobClient.DeleteIfExistsAsync();

        _context.Documents.Remove(doc);
        await _context.SaveChangesAsync();
        return true;
    }

    private static string GetMimeType(FileType fileType) => fileType switch
    {
        FileType.Pdf => "application/pdf",
        FileType.Png => "image/png",
        FileType.Jpg => "image/jpeg",
        _ => "application/octet-stream"
    };

    // Vérification des premiers octets (Magic Bytes)
    private static async Task<bool> IsValidFileSignatureAsync(Stream stream, string extension)
    {
        byte[] header = new byte[4];
        int bytesRead = await stream.ReadAsync(header, 0, 4);
        if (bytesRead < 3) return false;

        return extension switch
        {
            ".pdf" => header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46, // %PDF
            ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47, // PNG
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,          // JPEG
            _ => false
        };
    }
}
