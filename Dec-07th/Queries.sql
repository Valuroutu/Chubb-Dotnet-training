Create database employeeDb;
go


use employeeDb;
go

CREATE TABLE Employee(
	EmployeeID int primary key identity(1,1),
	EmployeeName varchar(100) not null,
	Department varchar(50),
	salary decimal(10,2),
	city varchar(50),
	joiningDate DATE
);



insert into Employee(EmployeeName,Department,salary,city,joiningDate)
values('Santosh kumar','IT',80000,'Hyderbad','2024-01-05');


INSERT INTO Employee
(EmployeeName, Department, Salary, City, JoiningDate)
VALUES
('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');

select top 5 * from employee;





select * from employee where Department='IT';
select * from employee where salary>60000;
select * from employee;
select * from employee where department='IT' AND city='Hyderabad';

update employee
set city='Hyderabad' where EmployeeID=1;

update employee
set salary=70000
where EmployeeID=10;

select * from employee;

update employee
set salary=50000,
	city='Hyderabad'
where EmployeeID=2;

select * from employee;


update employee
set salary=salary*1.10
where department='IT';

select * from employee;


delete from employee
where employeeId=5;

select * from employee;


delete from employee
where city='Delhi';

select * from employee;


select * from employee where department='Finance';

select * from employee where salary>50000;

select * from employee where department='IT' and city='Bangalore';