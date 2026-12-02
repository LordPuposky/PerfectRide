using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using PerfectRide.Data;
using PerfectRide.Services;

namespace PerfectRide.Components.Pages.Authenticated.Documents;

public partial class Documents : ComponentBase
{
    [Inject] private DocumentService DocService { get; set; } = default!;
    [Inject] private VehicleService VehService { get; set; } = default!;
    [Inject] private AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    private string currentUserId = string.Empty;
    private List<Vehicle> userVehicles = new();
    private List<Document> documents = new();

    private int selectedVehicleId;
    private DocumentType selectedDocumentType = DocumentType.Insurance;
    private string documentName = string.Empty;
    private string? documentDescription;
    private IBrowserFile? selectedFile;

    private bool isUploading;
    private string? errorMessage;
    private string? successMessage;
    private Document? previewDocument;
    private string previewUrl = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        currentUserId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        if (!string.IsNullOrEmpty(currentUserId))
        {
            await LoadDataAsync();
        }
    }

    private async Task LoadDataAsync()
    {
        userVehicles = await VehService.GetVehiclesAsync(currentUserId);
        documents = await DocService.GetUserDocumentsAsync(currentUserId);
    }

    private void HandleFileSelected(InputFileChangeEventArgs e)
    {
        errorMessage = null;
        successMessage = null;
        selectedFile = e.File;

        if (string.IsNullOrWhiteSpace(documentName) && selectedFile != null)
        {
            var baseName = Path.GetFileNameWithoutExtension(selectedFile.Name);
            documentName = baseName.Length > 60 ? baseName.Substring(0, 60) : baseName;
        }
    }

    private async Task UploadFileAsync()
    {
        errorMessage = null;
        successMessage = null;

        if (selectedVehicleId == 0)
        {
            errorMessage = "Veuillez sélectionner un véhicule.";
            return;
        }
        if (string.IsNullOrWhiteSpace(documentName))
        {
            errorMessage = "Veuillez saisir un nom pour le document.";
            return;
        }
        if (selectedFile == null)
        {
            errorMessage = "Veuillez sélectionner un fichier.";
            return;
        }

        isUploading = true;
        try
        {
            await DocService.UploadDocumentAsync(
                selectedFile,
                selectedVehicleId,
                currentUserId,
                documentName,
                selectedDocumentType,
                documentDescription);

            successMessage = "Document téléversé avec succès.";
            selectedFile = null;
            documentName = string.Empty;
            documentDescription = null;
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            errorMessage = $"Erreur lors de l'envoi : {ex.Message}";
        }
        finally
        {
            isUploading = false;
        }
    }

    private void PreviewDocument(Document doc)
    {
        previewDocument = doc;
        previewUrl = $"/api/documents/{doc.Id}";
    }

    private void ClosePreview()
    {
        previewDocument = null;
        previewUrl = string.Empty;
    }

    private async Task DeleteDocumentAsync(int docId)
    {
        errorMessage = null;
        if (await DocService.DeleteDocumentAsync(docId, currentUserId))
        {
            if (previewDocument?.Id == docId)
            {
                ClosePreview();
            }
            successMessage = "Document supprimé.";
            await LoadDataAsync();
        }
        else
        {
            errorMessage = "Impossible de supprimer ce document.";
        }
    }
}
