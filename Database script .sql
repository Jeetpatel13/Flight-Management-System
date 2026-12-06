
-- 1. Create the database
CREATE DATABASE FlightManagementDB;
GO

-- 2. Select the database
USE FlightManagementDB;
GO

-- 3. Create Users table
CREATE TABLE Users
(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100),
    Email VARCHAR(100) UNIQUE,
    Password VARCHAR(100),
    Role VARCHAR(20)
);
GO

-- 4. Create Flights table
CREATE TABLE Flights
(
    FlightID INT PRIMARY KEY IDENTITY(1,1),
    Origin VARCHAR(100),
    Destination VARCHAR(100),
    FlightDate DATE,
    FlightTime TIME,
    Price DECIMAL(10,2),
    Status VARCHAR(20)
);
GO

-- 5. Create Seats table
CREATE TABLE Seats
(
    SeatID INT PRIMARY KEY IDENTITY(1,1),
    FlightID INT FOREIGN KEY REFERENCES Flights(FlightID),
    SeatNumber VARCHAR(10),
    IsBooked BIT DEFAULT 0
);
GO

-- 6. Create Bookings table
CREATE TABLE Bookings
(
    BookingID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    FlightID INT FOREIGN KEY REFERENCES Flights(FlightID),
    SeatID INT FOREIGN KEY REFERENCES Seats(SeatID),
    ConfirmationNumber VARCHAR(50),
    Status VARCHAR(20)
);
GO
