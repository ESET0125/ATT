
create database LogiTrack;
use LogiTrack;

create table users(
    user_id int not null primary key identity(1,1),
    firstname varchar(20) not null,
    lastname varchar(20),
    username varchar(20) not null unique,
    password varchar(20) not null,
    email varchar(20) not null,
    phone_number varchar(10) not null,
    age int not null,
    city varchar(20) not null
);


select * from users;
drop table users;



alter table  users add constraint check_users_user_id PRIMARY KEY (user_id);

create table addresses (
    address_id int primary key identity(1,1),
    street_address varchar(100) not null
);
drop table addresses;


-- `customer` table
create table customer (
    customer_id int primary key identity(1,1),
    customer_name varchar(50) not null,
    customer_phone_number varchar(20),
    customer_email varchar(50) unique,
    address_id int,
    foreign key (address_id) references addresses(address_id)
);
alter  table customer add constraint check_valid_email check (lower(customer_email) LIKE '@');

ALTER TABLE customer
ADD CONSTRAINT valid_email
-- CHECK (customer_email REGEXP '^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$');

alter  table customer add constraint check_valid_number check (len(customer_phone_number) = 10);


-- `vehicle` table
create table vehicle (
    vehicle_id int primary key identity(101,1),
    vehicle_num varchar(30) unique not null,
    vehicle_model varchar(50),
    availability_status varchar(20) not null
);

-- `drivers` table
create table drivers (
    driver_id int primary key identity(1,1),
    driver_name varchar(40) not null,
    driver_phone_number varchar(20) unique
);

-- `products` table
create table products (
    product_id int primary key identity(101,1),
    product_name varchar(50) not null,
    descriptions varchar(255)
);

-- `orders` table
create table orders (
    order_id int primary key identity(501,1),
    customer_id int,
    order_date date not null,
    pickup_date date,
    delivery_date date,
    order_status varchar(50) not null,
    foreign key (customer_id) references customer(customer_id)
);

-- `shipment` table
create table shipment (
    shipment_id int primary key identity(201,1),
    order_id int,
    vehicle_id int,
    pickup_address_id int,
    delivery_address_id int,
    actual_pickup_date datetime,
    actual_delivery_date datetime,
    shipment_status varchar(50),
    foreign key (order_id) references orders(order_id),
    foreign key (vehicle_id) references vehicle(vehicle_id),
    foreign key (pickup_address_id) references addresses(address_id),
    foreign key (delivery_address_id) references addresses(address_id)
);

-- `shipment_item` table
create table shipment_item (
    shipment_item_id int primary key identity(101,1),
    shipment_id int,
    product_id int,
    quantity int,
    weights varchar(10),
    dimension varchar(50),
    foreign key (shipment_id) references shipment(shipment_id),
    foreign key (product_id) references products(product_id)
);
select * from shipment_item;
-- `driver_assignment` table
create table driver_assignment (
    assignment_id int primary key identity(1,1),
    driver_id int,
    shipment_id int,
    assignment_date date not null,
    foreign key (driver_id) references drivers(driver_id),
    foreign key (shipment_id) references shipment(shipment_id)
);

insert into users (firstname, lastname, username, password, email, phone_number, age, city) VALUES
('Aarav', 'Sharma', 'a_sharma', 'passAA', 'aarav@city.in', '9876543210', 29, 'Bengaluru'),
('Vihaan', 'Singh', 'vihaanS', 'secureVV', 'vihaan@web.in', '8765432109', 35, 'Hyderabad'),
('Advik', 'Reddy', 'advikR', 'advikpwd', 'advik@mail.in', '7654321098', 42, 'Chennai'),
('Reyansh', 'Patel', 'rpatel', 'reyansh1', 'reyansh@net.in', '6543210987', 22, 'Ahmedabad'),
('Kabir', 'Khan', 'kkhan', 'kabirXX', 'kabir@world.in', '5432109876', 50, 'Mumbai'),
('Shaurya', 'Verma', 'sverma', 'shauryaP', 'shauryav@in.net', '4321098765', 31, 'Delhi'),
('Arjun', 'Iyer', 'arjuni', 'arjunIY', 'arjun@email.in', '3210987654', 25, 'Pune'),
('Ishaan', 'Das', 'id_tech', 'ishaan01', 'ishaan@biz.in', '2109876543', 38, 'Kolkata'),
('Aditya', 'Gowda', 'agowda', 'adityaGP', 'aditya@info.in', '1098765432', 48, 'Jaipur'),
('Rudra', 'Nair', 'rudraN', 'nairpass', 'rudra@corp.in', '9087654321', 33, 'Chandigarh');

insert into addresses (street_address) VALUES
('456 Tech Park, Bangalore'),
('789 Logistics Blvd, Mangaluru'),
('101 Industrial Area, Peeny, Devgarh'),
('222 Harbor View, Udaipur'),
('888 Main Street, Panaji, Goa');
select *  from addresses;

insert into customer (customer_name, customer_phone_number, customer_email, address_id) VALUES
('Yashika Granite Pvt Ltd', '987654324', 'yashika@granite.com', 1),
('GNTT Ltd', '9988776655', 'gntt@traders.com', 2);
select * from customer;
alter table customer drop constraint check_valid_number;

insert into vehicle (vehicle_num, vehicle_model, availability_status) values
('RJ01AB1234', 'Tata Ace', 'Available'),
('RJ22CD5678', 'Ashok Leyland Dost', 'On-Route');
select * from vehicle;

insert into drivers (driver_name, driver_phone_number) values
('Rajesh Kumar', '9123456789'),
('Suresh Sharma', '9876543210');
select * from drivers;

insert into products (product_name, descriptions) values
('Electronics', 'Assorted electronics components and finished goods.'),
('Packaged Foods', 'Bulk order of various non-perishable packaged food items.');

insert into orders (customer_id, order_date, pickup_date, delivery_date, order_status) values
(1, '2025-10-01', '2025-10-02', '2025-10-04', 'Received'),
(2, '2025-10-05', '2025-10-06', '2025-10-08', 'Received');
select * from orders;

insert into shipment (order_id, vehicle_id, pickup_address_id, delivery_address_id, actual_pickup_date, actual_delivery_date, shipment_status) VALUES
(501, 101, 1, 2, '2025-10-02 10:00:00', NULL, 'In Transit'),
(502, 102, 2,  5, '2025-10-06 14:30:00', NULL, 'In Transit');
select * from shipment;

insert into shipment_item (shipment_id, product_id, quantity,weights, dimension) values
(201, 101, 20, 'Ton', '40x30x25 cm'),
(202, 102, 50, 'Ton', '30x30x30 cm');
select * from shipment_item;


insert into driver_assignment (driver_id, shipment_id, assignment_date) values
(1, 201, '2025-10-02'),
(2, 202, '2025-10-06');
select * from driver_assignment;


CREATE PROCEDURE UpdateUser
    @user_id INT,
    @firstname VARCHAR(20) = NULL,
    @lastname VARCHAR(20) = NULL,
    @username VARCHAR(20) = NULL,
    @password VARCHAR(20) = NULL,
    @email VARCHAR(20) = NULL,
    @phone_number VARCHAR(10) = NULL,
    @age INT = NULL,
    @city VARCHAR(20) = NULL
AS
BEGIN
    UPDATE users
    SET
        firstname = COALESCE(@firstname, firstname),
        lastname = COALESCE(@lastname, lastname),
        username = COALESCE(@username, username),
        password = COALESCE(@password, password),
        email = COALESCE(@email, email),
        phone_number = COALESCE(@phone_number, phone_number),
        age = COALESCE(@age, age),
        city = COALESCE(@city, city)
    WHERE user_id = @user_id;
END;

CREATE FUNCTION GetUserFullName (@user_id INT)
RETURNS VARCHAR(50)
AS
BEGIN
    DECLARE @FullName VARCHAR(50);

    SELECT @FullName = firstname + ' ' + lastname
    FROM users
    WHERE user_id = @user_id;

    RETURN @FullName;
END;
