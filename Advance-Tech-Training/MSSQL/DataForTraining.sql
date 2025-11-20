create database bucket3sql;
use bucket3sql;
-- create Arries table with columns(ArriesID, ConsumerID,
CREATE TABLE [User](  
  UserId         BIGINT IDENTITY PRIMARY KEY,  
  Username       NVARCHAR(100) NOT NULL UNIQUE,  
  PasswordHash   VARBINARY(256) NOT NULL,  
  DisplayName    NVARCHAR(150) NOT NULL,  
  Email          NVARCHAR(200) NULL,  
  Phone          NVARCHAR(30) NULL,  
  LastLoginUtc   DATETIME2(3) NULL,  
  IsActive       BIT NOT NULL DEFAULT 1);



 
CREATE TABLE OrgUnit (/////////////
  OrgUnitId INT IDENTITY PRIMARY KEY,
  Type VARCHAR(20) NOT NULL CHECK (Type IN ('Zone','Substation','Feeder','DTR')),
  Name NVARCHAR(100) NOT NULL,
  ParentId INT NULL REFERENCES OrgUnit(OrgUnitId)-----
);
INSERT INTO OrgUnit (Type, Name, ParentId) VALUES  -- Zone/substation/Feeder/DTR
('Zone', 'North Zone', NULL),
('Substation', 'Main Substation', 1),
('Substation', 'East Substation', 1),  
('Feeder', 'F-101', 2), 
('DTR', 'DTR-001', 4);   

select * from OrgUnit
 
CREATE TABLE Tariff (
  TariffId INT IDENTITY PRIMARY KEY,
  Name NVARCHAR(100) NOT NULL,
  EffectiveFrom DATE NOT NULL,
  EffectiveTo DATE NULL,
  BaseRate DECIMAL(18,4) NOT NULL,
  TaxRate DECIMAL(18,4) NOT NULL DEFAULT 0
);
INSERT INTO Tariff (Name, EffectiveFrom, EffectiveTo, BaseRate, TaxRate) VALUES
('Residential Basic', '2025-01-01', '2025-12-31', 0.1000, 0.0500),
('Commercial Flat', '2025-01-01', NULL, 0.1500, 0.0600),
('Industrial High-Load', '2025-01-01', NULL, 0.2000, 0.0700),
('Time-of-Day Standard', '2025-03-01', '2026-02-28', 0.0800, 0.0500),
('Residential Premium', '2025-05-01', NULL, 0.1200, 0.0500);
select * from Tariff;
 
CREATE TABLE TodRule (
  TodRuleId      INT IDENTITY PRIMARY KEY,
  TariffId       INT NOT NULL REFERENCES Tariff(TariffId),-----
  Name           NVARCHAR(50) NOT NULL,
  StartTime      TIME(0) NOT NULL,
  EndTime        TIME(0) NOT NULL,
  RatePerKwh     DECIMAL(18,6) NOT NULL 
);
insert into TodRule (TariffId, Name, StartTime, EndTime, RatePerKwh) values
(4, 'Off-Peak', '22:00:00', '06:00:00', 0.050000),
(4, 'Mid-Peak', '06:00:00', '16:00:00', 0.100000),
(4, 'On-Peak', '16:00:00', '22:00:00', 0.150000),
(2, 'Business Hours', '09:00:00', '17:00:00', 0.160000),
(2, 'After Hours', '17:00:00', '09:00:00', 0.140000);
select * from TodRule;
 
 
CREATE TABLE TariffSlab (
  TariffSlabId   INT IDENTITY PRIMARY KEY,
  TariffId       INT NOT NULL REFERENCES Tariff(TariffId),
  FromKwh        DECIMAL(18,6) NOT NULL,
  ToKwh          DECIMAL(18,6) NOT NULL,
  RatePerKwh     DECIMAL(18,6) NOT NULL,
  CONSTRAINT CK_TariffSlab_Range CHECK (FromKwh >= 0 AND ToKwh > FromKwh)
);
INSERT INTO TariffSlab (TariffId, FromKwh, ToKwh, RatePerKwh) VALUES
(1, 0.0, 500.0, 0.090000),
(1, 500.0, 1000.0, 0.110000),
(5, 0.0, 750.0, 0.115000),
(5, 750.0, 1500.0, 0.130000),
(2, 0.0, 999999.0, 0.150000);

select * from TariffSlab;
 
CREATE TABLE Consumer (
  ConsumerId BIGINT IDENTITY(1,1) PRIMARY KEY,
  Name NVARCHAR(200) NOT NULL,
  Address NVARCHAR(500) NULL,
  Phone NVARCHAR(30) NULL,
  Email NVARCHAR(200) NULL,
  OrgUnitId INT NOT NULL REFERENCES OrgUnit(OrgUnitId),
  TariffId INT NOT NULL REFERENCES Tariff(TariffId),
  Status VARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Inactive')),
  CreatedAt DATETIME2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
  CreatedBy NVARCHAR(100) NOT NULL DEFAULT 'system',
  UpdatedAt DATETIME2(3) NULL,
  UpdatedBy NVARCHAR(100) NULL
);
INSERT INTO Consumer (Name, Address, Phone, Email, OrgUnitId, TariffId) VALUES
('John Doe', '123 Main St, Anytown', '555-1234', 'john.doe@email.com', 5, 1),
('Jane Smith', '456 Oak Ave, Anytown', '555-5678', 'jane.smith@email.com', 5, 1),
('ABC Corp', '789 Business Park', '555-9876', 'info@abccorp.com', 2, 2),
('XYZ Factory', '101 Industrial Way', '555-4321', 'factory@xyz.com', 3, 3),
('Peter Jones', '321 Maple Lane', '555-1111', 'p.jones@email.com', 4, 1);

select * from Consumer;
select * from meter
 
CREATE TABLE Meter (
  MeterSerialNo NVARCHAR(50) NOT NULL PRIMARY KEY,
  IpAddress NVARCHAR(45) NOT NULL,
  ICCID NVARCHAR(30) NOT NULL,
  IMSI NVARCHAR(30) NOT NULL,
  Manufacturer NVARCHAR(100) NOT NULL,
  Firmware NVARCHAR(50) NULL,
  Category NVARCHAR(50) NOT NULL,
  InstallTsUtc DATETIME2(3) NOT NULL,
  Status VARCHAR(20) NOT NULL DEFAULT 'Active'
           CHECK (Status IN ('Active','Inactive','Decommissioned')),
  ConsumerId BIGINT NULL REFERENCES Consumer(ConsumerId)
);

-- 1) List all active users

-- 2) Show all consumers with their tariff names

-- 3) Count total meters by status

-- 4) Show all ToD rules for a given Tariff name

-- 5) Get top 5 most recently installed meters

-- 6) List consumers without an assigned meter

-- 7) Find tariffs that have expired

select * from Meter;
-- indexing --

--- Clustered Index:
/* A Clustered Index defines the physical order of rows in a table.
When you create a clustered index on a column, SQL Server rearranges the actual data rows to match the index order.
This is why a table can have only one clustered index. */

--- single column indexing
create index  index_name on Consumer (Name);
drop index index_name on Consumer
alter index index_name on Consumer rebuild;

--- multi column Indexing
create index index_name_address_phone on Consumer(Name, Address, Phone);

--- unique indexing
create unique index index_name_unique ON Consumer(Name);

--- renaming an index
exec sp_rename N'consumer.index_name', N'idex_for_names', N'INDEX';

-- Non Correalted Sub queries:
---1) Scaler Sub queries
---2) Single Row Subqueries
---3) Multiple - Column Subqueries
---4) Table Subqueries (multiple rows & column)

--- Correlated sunqueries:
---- Depends on the outer query and is evaluated for each row processed by the outer query.

-- Create Departments table
CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(50),
    Location VARCHAR(50)
);

-- Create Employees table
CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    DepartmentID INT,
    JobTitle VARCHAR(50),
    Salary DECIMAL(10, 2),
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

-- Create Jobs table
CREATE TABLE Jobs (
    JobID INT PRIMARY KEY,
    DepartmentID INT,
    JobTitle VARCHAR(50)
);

-- Create Projects table
CREATE TABLE Projects (
    ProjectID INT PRIMARY KEY,
    EmployeeID INT,
    ProjectName VARCHAR(50),
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
);

-- Insert data into Departments
INSERT INTO Departments VALUES
(1, 'HR', 'New York'),
(2, 'IT', 'San Francisco'),
(3, 'Finance', 'New York');

-- Insert data into Employees
INSERT INTO Employees VALUES
(101, 'Alice', 'Smith', 1, 'HR Manager', 60000),
(102, 'Bob', 'Johnson', 2, 'Developer', 75000),
(103, 'Charlie', 'Lee', 2, 'Developer', 70000),
(104, 'Diana', 'Wong', 3, 'Accountant', 65000),
(105, 'Eve', 'Davis', 1, 'Recruiter', 50000);

-- Insert data into Jobs
INSERT INTO Jobs VALUES
(201, 1, 'HR Manager'),
(202, 2, 'Developer'),
(203, 3, 'Accountant');

-- Insert data into Projects
INSERT INTO Projects VALUES
(301, 101, 'Recruitment Drive'),
(302, 102, 'Web App Dev'),
(303, 103, 'API Integration'),
(304, 104, 'Audit 2024'),
(305, 102, 'Security Upgrade');

-- eg) finding employees who earn more than their department's average salary
-- sub query
select FirstName, LastName, Salary, DepartmentID
from Employees as e_outer
where salary > (
				select avg(Salary)
				from Employees as e_inner
				where e_outer.DepartmentID = e_inner.DepartmentID
				);

--- Procedure
--- Get employeeID and thier name by JobTitle
create or alter procedure GetEmployeeByJobTitle
	@JobTitle varchar(20)
as 
begin
	select EmployeeID, FirstName, LastName
	from Employees 
	where JobTitle = @JobTitle;
end;
exec GetEmployeeByJobTitle @JobTitle = 'Developer';

select * from Employees
drop procedure GetEmployeeByJobTitle;

---get employee by department
create or alter procedure GetEmployeeByDepartment
	@DepartmentID int, @Salary int
as 
begin
	select EmployeeID, FirstName, LastName
	from Employees
	where DepartmentID = @DepartmentID and Salary > @Salary
end;
exec GetEmployeeByDepartment @DepartmentID = 2, @Salary = 6000;


--Stored Functions

create function dbo.SquareNumbers (@num int)
returns int
as
begin
    return @num * @num;
end;

select dbo.SquareNumber(5);  -- Returns 25

--jason

create table learnjJason(abc nvarchar(max))
insert into learnjJason values
('{"info": {"address": [{"town": "Reo"}, {"town": "Madrid"}, {"town": "Paris"}]}}')
select * from learnjJason

declare @alpha nvarchar(max);
set @alpha = '{"info": {"address": [{"town": "Reo"}, {"town": "Madrid"}, {"town": "Paris"}]}}';
set @alpha = json_modify(@alpha, '$.info.address[1].town', 'London');
select @alpha;

set @alpha = N'[
	{"id" : 2, "info": {"name" : "Jhon", "surname": "Smith"}, "age" :25},
	{"id" : 5, "info": {"name" : "Jane", "surname": "Smith"}, "skills" : ["SQL", "C#", "Azure"]},
	"dob": "2005-11-04T12.00.00"}]';
select id
	firstName,
	lastName,
	age,
	dateOfBirth,
	skill
from openjson(@alpha) with (
	id int 'strict $.id',
	firstName nvarchar(50) '$.info.name',
	lastName nvarchar(50) '$.info.surname',
	age int, dateOfbirth datetime2 '$.dob',
	skills nvarchar(max) '$.info.skills' as json
	)
outer apply openjson(skills) with (skill nvarchar(8) '$');


declare @json nvarchar(MAX);

set @json = N'[
  {"id": 2, "info": {"name": "John", "surname": "Smith"}, "age": 25},
  {"id": 5, "info": {"name": "Jane", "surname": "Smith", "skills": ["SQL", "C#", "Azure"]}, "dob": "2005-11-04T12:00:00"}
]';

select id,
    firstName,
    lastName,
    age,
    dateOfBirth,
    skill
from openjson(@json) with (
    id int,
    firstName nvarchar(50) '$.info.name',
    lastName nvarchar(50) '$.info.surname',
    age int,
    dateOfBirth datetime2 '$.dob',
    skills nvarchar(MAX) '$.info.skills'
	as json
)
OUTER APPLY openjson(skills) WITH (skill nvarchar(8) '$');