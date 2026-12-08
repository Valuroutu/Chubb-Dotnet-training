create database ShoppingDB;
go 

use ShoppingDB;
go


create table Customers(
customerId int primary key identity(1,1),
customerName varchar(100) not null,
email varchar(100) unique,
city varchar(100)
);



create table Orders(
orderID int primary key identity(101,1),
orderDate date ,
Amount decimal(10,2),
customerId int ,
foreign key (customerId)
references Customers(customerId)
);

insert into Customers(customerName,email,city)
values
('kiran','kiran@example.com','Hyderbad'),
('Meera','Meera@example.com','Mumbai'),
('David','David@example.com','Bangalore'),
('Farhan','Farhan@example.com','Delhi'),
('kavya','kavya@example.com','Chennai');

insert into Orders(orderDate,Amount,customerId)
values
('2026-12-01',15000,1),
('2026-12-02',8500,2),
('2026-12-03',22000,1),
('2026-12-04',4500,3),
('2026-12-05',12000,4);

insert into Orders(orderDate,Amount,customerId)
values
('2026-12-06',7500,2);

select * from Customers;
select * from Orders;

update Customers
set city='Hyderbad'
where customerId=2;