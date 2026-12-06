
# Flight Management System

## Project Description

A console-based Flight Management System developed using C# and SQL Server.

The system allows administrators to manage flights and customers to search for flights, book seats, view their bookings, and cancel bookings.

## Technologies Used

- C#
- .NET
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- ADO.NET
- Microsoft.Data.SqlClient

## Features

### Administrator
- Admin login
- Add flights
- View all flights
- Update flight details

### Customer
- Customer registration
- Customer login
- Search flights by origin, destination, and date
- View available seats
- Book seats
- View personal bookings
- Cancel bookings

## Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open `database.sql`.
4. Execute the script to create the database and tables.
5. Open the C# project.
6. Update the connection string in `Program.cs` and `Database.cs` to match your SQL Server instance.

## Running the Project

1. Open `FlightManagement.sln` in Visual Studio.
2. Restore NuGet packages if required.
3. Build the project.
4. Run the application.

The application automatically inserts the sample administrator account and sample flights if they do not already exist.

## Sample Administrator Login

Use the demo administrator credentials configured in `Database.cs`.

## Administrator Setup

Before running the application, configure the
administrator email and password in Database.cs.

Also update the SQL Server connection string in
Program.cs and Database.cs to match your local setup.

## Developer
Jeet Patel
