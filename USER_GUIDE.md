# PerfectRide User Guide

PerfectRide helps you keep track of your vehicles in one place: maintenance services, maintenance schedules, fuel fill-ups, mileage, and costs. This guide shows how to start and how to use each part of the app.

**App:** https://perfectride.onrender.com

---

## 1. Getting started

### Open the app

Go to https://perfectride.onrender.com.

> The app runs on a free server. If nobody has used it for a while, the first page can take up to a minute to load.

### Create an account

1. On the Home page, click **Register Now!** (or **Register** in the side menu).
2. Enter your email and a password (at least 6 characters--1 uppercase, 1 lowercase, 1 numeric, and 1 non-alphanumeric), and confirm the password.
3. Click **Register**.

New accounts start with **sample data** (four vehicles with some services, schedules, and fuel records), so you can explore the app right away. You can edit or delete this data at any time.

### Log in and log out

- To log in, click **Login** on the Home page, enter your email and password, and click **Log in**. You will go to your Dashboard.
- To log out, click **Logout** at the bottom of the side menu.

You can only see and change your own vehicles and records. Other users cannot see your data.

---

## 2. Navigation

The side menu has these links:

| Link                      | What it opens                                             |
| ------------------------- | --------------------------------------------------------- |
| **Dashboard**             | A summary of all your vehicles and their maintenance      |
| **My Vehicles**           | Your list of vehicles                                     |
| **Add Vehicle**           | The form to add a vehicle                                 |
| **Vehicle Maintenance**   | Maintenance records (service history) for each vehicle    |
| **Maintenance Schedules** | How often each service should be done, and when it is due |
| **Add Schedule**          | The form to create a maintenance schedule                 |
| _Your email_              | Your account settings (for example, change your password) |
| **Logout**                | Ends your session                                         |

Fuel records, mileage tracking, and expenses are opened from the vehicle details page and from the Dashboard.

---

## 3. Dashboard

The Dashboard is the first page you see after logging in.

**My Vehicles** shows a card for each vehicle with:

- **Current Mileage** (the highest odometer reading recorded) and a link to its mileage records.
- **Fuel fill-ups** and **Average fuel economy** (MPG).
- **Maintenance Schedules** (how many are active).
- **Last Maintenance** (the most recent service).
- A **View vehicle expenses** link.

Click a vehicle name to open its details.

**Maintenance** shows:

- **Overdue Services** and **Upcoming Services** (due within 30 days or 500 miles), with the list of services that need attention.
- **Maintenance Summary**: number of services, vehicles serviced, total maintenance cost, and average cost per service.

A banner at the top can show an important alert, for example an overdue service.

---

## 4. Vehicles

### Add a vehicle

1. Click **Add Vehicle** in the side menu.
2. Fill in **Year**, **Make**, **Model**, and **Current Mileage** (required). **VIN** and **License Plate** are optional.
3. Click **Save Vehicle**.

### View, edit, or delete a vehicle

1. Click **My Vehicles**.
2. On a vehicle card:
   - **Click to view details** opens the vehicle details page.
   - **Edit** lets you change the vehicle information.
   - **Delete** asks for confirmation.

> Deleting a vehicle also deletes all its maintenance records, schedules, fuel records, and mileage readings. This cannot be undone.

### Vehicle details page

This page shows the vehicle information and its current mileage, with sections to:

- Open the **maintenance history** or **add a service**.
- See, add, edit, delete, and filter **fuel records**.
- Open the **expense summary**.

---

## 5. Maintenance records

A maintenance record is a service that was done on a vehicle, such as an oil change.

### See the service history

1. Click **Vehicle Maintenance** in the side menu. Each vehicle shows how many services it has and the date of the last one.
2. Click **View history** on a vehicle. Services are listed newest first.

### Add a service

1. On the history page, click **Add service**.
2. Choose the **Service** type, the **Date**, and the **Mileage** (the form suggests today's date and the latest mileage).
3. Optionally, enter the **Cost**, the **Service provider**, and **Notes**.
4. Click **Save service**.

**Rules the app checks:**

- The date cannot be in the future.
- The mileage must fit the vehicle's odometer history: it cannot be lower than a reading from an earlier date, or higher than a reading from a later date. The error message shows the allowed range.
- The same service type cannot be logged twice for the same vehicle on the same date. Edit the existing record instead.
- If the service is **Other**, the **Notes** field is required to describe it.

When you add a service, it is linked automatically to the vehicle's schedule for that service type (if there is one), so its next due date updates. For **Other** services, a **Schedule** list appears so you can choose which "Other" schedule it belongs to.

### Edit or delete a service

On the history page, click **Edit** to change a service, or **Delete** and then **Yes, delete** to remove it.

---

## 6. Maintenance schedules

A schedule tells PerfectRide how often a service should be done.

### Create a schedule

1. Click **Add Schedule** in the side menu and choose a vehicle (or click **Add schedule** on a vehicle's schedules page).
2. Choose the **Service**.
3. Enter **Every how many miles** (100 to 100,000), **Every how many months** (1 to 24), or both. The service is due at whichever comes first.
4. If the service is **Other**, describe it in **Notes** (for example, "Wipers").
5. Click **Save schedule**.

Each vehicle can have one schedule per service type. "Other" can have several, each with its own description. Earlier services of the same type are linked to the new schedule automatically.

### Read the schedules page

Click **Maintenance Schedules**, then **View schedules** on a vehicle. For each schedule you see:

| Column           | Meaning                                                                                |
| ---------------- | -------------------------------------------------------------------------------------- |
| **Interval**     | How often the service should be done                                                   |
| **Last service** | Date and mileage of the most recent linked service                                     |
| **Next due**     | The date and/or mileage when the service is due again                                  |
| **Status**       | **OK**, **Due soon** (within 30 days or 500 miles), **Overdue**, or **No service yet** |

If no service has been recorded yet, the page shows **"No service yet – Tracking since…"** and the next due date is **estimated** from the vehicle's first mileage reading.

### Edit or delete a schedule

Click **Edit** to change the interval or the notes, or **Delete** and then **Yes, delete**. Deleting a schedule does **not** delete any maintenance records.

---

## 7. Fuel records

### Add a fill-up

1. Open the vehicle details page (**My Vehicles → Click to view details**).
2. In **Fuel Records**, click **Add Fuel Record**.
3. Enter the **Date Filled**, **Mileage**, **Gallons**, and **Price Per Gallon**. The total cost is calculated for you.
4. Check **Full Tank** if you filled the tank completely.
5. Click **Save Fuel Record**.

The date cannot be in the future, and the mileage must fit the vehicle's odometer history.

### Fuel economy (MPG)

PerfectRide calculates the average MPG using the miles driven between **full-tank** fill-ups. If there are not enough full-tank records yet, the Dashboard shows "Not enough information to calculate fuel mileage". For the best results, check **Full Tank** every time you fill up completely.

### Filter, edit, or delete

- Use **Filter by** (All, Full Tank Only, Partial Tank Only) and the **From/To** dates, then click **Apply**. Click **Clear** to show all records again.
- Click **Edit** or **Delete** on a record.

---

## 8. Mileage tracking

Mileage readings come from maintenance services, fuel fill-ups, and manual entries.

1. On the Dashboard, click **See Vehicle Mileage Records** on a vehicle card.
2. On the **Mileage Tracking** page, for each vehicle you can:
   - **Log Odometer Reading**: enter a date and the odometer reading, and click **Save Reading**.
   - Open the **Mileage History**, which lists every reading with its date and source.

Readings cannot be in the future, and the odometer can never go backward.

---

## 9. Expense summary

1. Click **View vehicle expenses** on the Dashboard (or **View Expenses** on the vehicle details page).
2. The page lists every maintenance and fuel cost for the vehicle, newest first, and shows the **Period total**.
3. Use **Time period** to see All time, the last 30 or 90 days, the last 6 months, or the last 12 months.
4. Click a row to open the maintenance or fuel record it comes from.

---

## 10. Your account

Click your email in the side menu to open your account settings, where you can change your password and manage your profile.

---

## 11. Tips and limitations

- Dates, numbers, and money are shown in US format (for example, Nov 28, 2026 and 135,500 mi).
- Mileage is in miles and fuel in gallons.
- The demo server can reset its database when it restarts. If your account no longer works, register again; a new account comes with fresh sample data.
