CREATE DATABASE VisitorDB;
GO

USE VisitorDB;
GO

--Stores details of people who come into the company.
CREATE TABLE Visitors (
    VisitorId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Mobile VARCHAR(15) NOT NULL,
    Email VARCHAR(100),
    Address VARCHAR(200),
    Purpose VARCHAR(200) NOT NULL,
    IdProof VARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE()
);


--Whom the visitor is meeting.
CREATE TABLE Employees (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeName VARCHAR(100) NOT NULL,
    Department VARCHAR(50),
    Mobile VARCHAR(15)
);


--Actual visit details — connects Visitor + Employee.
CREATE TABLE Visits (
    VisitId INT IDENTITY(1,1) PRIMARY KEY,
    VisitorId INT NOT NULL,
    EmployeeId INT NOT NULL,
    InTime DATETIME DEFAULT GETDATE(),
    OutTime DATETIME NULL,
    Remarks VARCHAR(200),

    FOREIGN KEY (VisitorId) REFERENCES Visitors(VisitorId),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

ALTER TABLE Visits
ADD CheckIn DATETIME NULL,
    CheckOut DATETIME NULL,
    Status VARCHAR(20) NULL;

ALTER TABLE Visits ADD PhotoPath NVARCHAR(200) NULL;

ALTER TABLE Visits
ADD Photo NVARCHAR(200) NULL;




INSERT INTO Employees (EmployeeName, Department, Mobile) VALUES
('Rahul Mehta', 'HR', '9876543210'),
('Priya Sharma', 'IT', '9123456789'),
('Anil Kapoor', 'Admin', '9001122334');


INSERT INTO Visitors (FullName, Mobile, Email, Purpose) VALUES
('John Doe', '9999912345', 'john@gmail.com', 'Interview'),
('Rita Joshi', '8888845678', 'rita@gmail.com', 'Meeting');




CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Admin', 'Receptionist'))
);

INSERT INTO Users (FullName, Email, Password, Role)
VALUES ('Admin User', 'admin@test.com', 'admin123', 'Admin');

INSERT INTO Users (FullName, Email, Password, Role)
VALUES ('Reception User', 'reception@test.com', 'reception123', 'Receptionist');

select * from Users
