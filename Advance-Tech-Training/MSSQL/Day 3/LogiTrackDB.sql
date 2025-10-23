
create database TMsystem;
use TMsystem;

create table addresses (
    address_id int primary key,
    street_address varchar(100) not null
);

-- `customer` table
create table customer (
    customer_id int primary key,
    customer_name varchar(50) not null,
    customer_phone_number varchar(20),
    customer_email varchar(50) unique,
    address_id int,
    foreign key (address_id) references addresses(address_id)
);
alter  table customer add constraint check_valid_email check (customer_email LIKE '@');
alter  table customer add constraint check_valid_number check (len(customer_phone_number) = 10);


-- `vehicle` table
create table vehicle (
    vehicle_id int primary key,
    vehicle_num varchar(30) unique not null,
    vehicle_model varchar(50),
    availability_status varchar(20) not null
);

-- `drivers` table
create table drivers (
    driver_id int primary key,
    driver_name varchar(40) not null,
    driver_phone_number varchar(20) unique
);

-- `products` table
create table products (
    product_id int primary key,
    product_name varchar(50) not null,
    descriptions varchar(255)
);

-- `orders` table
create table orders (
    order_id int primary key,
    customer_id int,
    order_date date not null,
    pickup_date date,
    delivery_date date,
    order_status varchar(50) not null,
    foreign key (customer_id) references customer(customer_id)
);

-- `shipment` table
create table shipment (
    shipment_id int primary key,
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
    shipment_item_id int primary key,
    shipment_id int,
    product_id int,
    quantity int,
    weights varchar(10),
    dimension varchar(50),
    foreign key (shipment_id) references shipment(shipment_id),
    foreign key (product_id) references products(product_id)
);

-- `driver_assignment` table
create table driver_assignment (
    assignment_id int primary key,
    driver_id int,
    shipment_id int,
    assignment_date date not null,
    foreign key (driver_id) references drivers(driver_id),
    foreign key (shipment_id) references shipment(shipment_id)
);
