# Amusement Park Management System 🎡🎢

A comprehensive desktop application built with **C# (Windows Forms)** and **MySQL** for managing all operations inside an amusement park. The system handles visitor ticketing, smart card balances, ride management, maintenance tracking, and administrative reporting.

## 🌟 Key Features

- **🎫 Ticket & Smart Card Management:** Issue and manage smart cards/wristbands for visitors, including balance recharging and secure encrypted data tracking.
- **🎢 Ride Management:** Add, update, delete, and control amusement park rides, capacities, and admission costs.
- **👨‍👩‍👧‍👦 Visitor & Guardian Tracking:** Keep track of children visiting the park, associating them with their guardians, contact info, and active card balances.
- **💸 POS & Balance Charging:** Built-in module for directly charging visitor balances and processing points of sale.
- **📱 QR Code Integration:** Generate and read QR codes for fast access and efficient tracking.
- **🛠️ Maintenance Module:** Track and log the maintenance schedules and statuses for different rides to ensure safety.
- **📅 Reservation System:** Allow booking rides securely for specific visitors.
- **🔐 Admin Dashboard:** Role-based access control for administrators and staff to perform secure system configurations.

## 🛠️ Technology Stack

- **Frontend/GUI:** C# .NET Windows Forms (WinForms).
- **Language/Logic:** C#
- **Database:** MySQL / MariaDB

## 🚀 Setup & Installation Instructions

Follow these steps to set up the project on your local machine:

### 1. Prerequisites
- **Visual Studio** (2019 or 2022 recommended) with the `.NET desktop development` workload installed.
- **XAMPP / WAMP** or any local MySQL server (MySQL workbench / phpMyAdmin).

### 2. Database Setup
1. Open **phpMyAdmin** (or any MySQL client).
2. Create a new database named `amusementpark`.
3. Import the provided SQL dump file:
   - Locate `amusementpark (1).sql` or `amusementpark (2).sql` from the root directory.
   - Click "Import" in phpMyAdmin, choose the file, and execute.
   
### 3. Project Configuration
1. Open the solution file `ParkSystem.sln` using Visual Studio.
2. In the `Solution Explorer`, locate the `Database.cs` file (or the file responsible for your MySQL Connection String).
3. Ensure the connection string corresponds to your local MySQL configuration:
   ```csharp
   "server=localhost;database=amusementpark;uid=root;pwd=;"
   ```
   *(Update `uid` and `pwd` if you have a specific username or password for your local database).*

### 4. Build and Run
1. Rebuild the solution by clicking `Build > Rebuild Solution` (Ctrl+Shift+B).
2. Start the application by clicking `Start` (F5) in Visual Studio.
3. Log in using the default admin credentials found in the `adminusers` table in your database.

## 📂 Project Structure

- `amusementpark.sql`: The database schema and initial data.
- `ParkSystem/`: Contains all the WinForms files, logic, assets, and properties.
  - `Form1.cs / Form2.cs`: Main interface menus.
  - `ChargeBalance.cs`: Interface for balance top-ups.
  - `addgame.cs, altergame.cs, delgame.cs`: Forms to manage the park rides.
  - `QRcode.cs`: QR Code generation and scanning logic.
  - `Database.cs`: Database connection and execution methods.

## 🤝 Contribution

This project is created for educational and management purposes. Feel free to fork, enhance, and submit pull requests.
