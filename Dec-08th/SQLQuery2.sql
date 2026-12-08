with highsalaryEmployees as (
select EmployeeID,EmployeeName,Salary 
from Employees where salary>60000)

select * from highsalaryEmployees;

with EmployeeDetails as (
select e.EmployeeName,e.salary,d.departmentName from 
Employees e inner join departments d on e.DepartmentID=d.DepartmentID)

select * from EmployeeDetails where DepartmentName='IT';

go
create procedure GetAllEmployees
As
begin
	select * from Employees;
end;
go

exec GetAllEmployees
go
create procedure GetAllEmployeesByDepartment
@DepartmentID int
As
begin
	select * from Employees where DepartmentID=@DepartmentID;
end;
go

exec GetAllEmployeesByDepartment 101;
exec GetAllEmployeesByDepartment 102;
exec GetAllEmployeesByDepartment 103;
go

create procedure GetEmployeeBySalary
@MinSalary Decimal(10,2),
@MaxSalary Decimal(10,2)
As
Begin
select EmployeeName,salary from Employees where salary between @Minsalary and @MaxSalary;
End;
go

exec GetEmployeeBySalary 45000,75000;
go

create procedure getHighSalaryEmploye
@minsalary decimal(10,2)=50000
AS
Begin
select * from Employees where salary>@minsalary;
end;
go

exec getHighSalaryEmploye 70000
go


create procedure FindEmployees
@employeeID int 
as
begin 
	if exists(
	select 1 from Employees where EmployeeID=@employeeID
	)
	begin
	select * from Employees where EmployeeID=@employeeID
	end
	else
	begin
	print 'Employee not found'
	end
end;
go

exec FindEmployees 1;
exec FindEmployees 999;
go

create database BankingDB;
go

use BankingDB;
go

create table Accounts(
AccountID int primary key,
AccountHolder varchar(100),
balance decimal(12,2)
);

INSERT INTO Accounts VALUES
(101, 'Rahul', 50000),
(102, 'Priya', 30000),
(103, 'Arjun', 75000);

SELECT * FROM Accounts;


begin transaction;

update accounts
set balance=balance-10000
where AccountID=101

update accounts
set balance=balance+10000
where AccountID=102

commit transaction;


select * from Accounts;
