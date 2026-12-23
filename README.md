# DMM Master

DMM Master is a Windows desktop application for managing customers, suppliers, users, debts, payments, and business reports. The interface is built with Windows Forms and DevExpress controls, and the data layer uses Entity Framework 6 with SQL Server.

## Technology

- C# and Windows Forms
- .NET Framework 4.8
- DevExpress 26.1 (the project references assemblies from version 26.1.3)
- Entity Framework 6.2.0
- SQL Server / LocalDB
- Entity Data Model (`MDMM.edmx`)

## Requirements

- Windows with the .NET Framework 4.8 runtime
- Visual Studio with the **.NET desktop development** workload and the .NET Framework 4.8 targeting pack
- A licensed installation of DevExpress 26.1 with the WinForms, Data, Charts, and Reporting components referenced by `DMM.csproj`
- SQL Server LocalDB (or another SQL Server instance) and a `DBDMM` database containing the tables described in `MDMM.edmx`

DevExpress assemblies are proprietary and are not included in this repository. A matching DevExpress installation is required to build and run the application. The project does not include a database creation script or a sample database, so the schema/data must be supplied separately.

## Build and run

1. Open `DMM.sln` in Visual Studio.
2. Restore NuGet packages when prompted. The project uses Entity Framework 6.2.0 and `System.Resources.Extensions` 8.0.0.
3. Confirm that the DevExpress 26.1 assemblies resolve on your machine.
4. In `App.config`, set the `DBDMMEntities1` connection string to the SQL Server instance that hosts your `DBDMM` database. The checked-in default is `(localdb)\MSSQLLocalDB` with Windows authentication.
5. Build the solution in Debug or Release and run the generated `DMM.exe` from the corresponding `bin` folder.

The executable is a build output and is not stored in source control. It can only be produced on a machine with the required .NET Framework targeting pack and DevExpress assemblies installed.

## Project layout

- `AddPages/` — forms for login and customer, supplier, user, debt, and payment operations
- `Pages/` — main application views
- `Report/` — customer and supplier reports
- `Properties/` — application resources and settings
- `MDMM.edmx` and generated model files — Entity Framework database model
- `DMM.sln` / `DMM.csproj` — Visual Studio solution and project

## Configuration notes

The application currently stores its SQL Server connection strings in `App.config`. Keep machine-specific connection details local when sharing builds. Do not commit credentials or production connection strings.

The user-facing company name, description, and logo path are stored in the application user settings and can be changed from the application's settings screen.
