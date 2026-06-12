use master

create database MVCAbroadStudent
use MVCAbroadStudent


create table Department
(
Id INT PRIMARY KEY IDENTITY(1,1) ,
DptName VARCHAR(50) NOT NULL
);
CREATE TABLE  Student
(
Id INT PRIMARY KEY IDENTITY(1,1) ,
[Name] VARCHAR(60) NOT NULL,
ApplyDate DATETIME NOT NULL,
RegistrationFee MONEY NOT NULL,
IsActive BIT NOT NULL,
[Image] NVARCHAR(MAX) NOT NULL,
DepartmentId INT REFERENCES Department(Id) ON DELETE CASCADE
);

CREATE TABLE University
(
UniversityId INT PRIMARY KEY IDENTITY(1,1),
UniName VARCHAR(200) NOT NULL,
SubjectName VARCHAR(60) NOT NULL,
SubjectCredit INT NOT NULL,
Duration INT NOT NULL,
StudentId INT REFERENCES Student(Id) ON DELETE CASCADE
);




