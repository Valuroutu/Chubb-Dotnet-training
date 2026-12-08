create database JoinDB;
go 

use JoinDB;
go


CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);


INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');


select e.EmployeeName,d.DepartmentName
from Employees e inner join Departments d on
e.DepartmentID=d.DepartmentID;


select e.EmployeeName,d.DepartmentName
from Employees e left join Departments d on
e.DepartmentID=d.DepartmentID;


select e.EmployeeName,d.DepartmentName
from Employees e right join Departments d on
e.DepartmentID=d.DepartmentID;

select e.EmployeeName,d.DepartmentName
from Employees e full outer join Departments d on
e.DepartmentID=d.DepartmentID;


