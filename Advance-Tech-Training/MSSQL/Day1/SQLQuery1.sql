create database students;

use students;

create table studentI(id int, names varchar(20), marks1 int, marks2 int, marks3 int);

select * from studentI;

alter table studentI add constraint pk_id primary key(id);
alter table studentI add  dob date;

alter table studentI add avgOfMarks float;
update studentI set avgOfMarks = cast((marks1 + marks2 + marks3) as float)/3;
update studentI set avgOfMarks = convert(float,(marks1 + marks2 + marks3))/3;


insert into studentI
values (1, 'Rahul', 78, 70, 85),
	   (2, 'Bob', 78, 88, 80),
       (3, 'Charlie', 95, 91, 98),
       (4, 'Divya', 82, 86, 89),
       (5, 'Joy', 88, 79, 94);

update studentI set dob = '2001-2-10' where id = 5;

delete from studentI where id = 1;

select * from studentI where marks1 <85 or marks2 < 85 or marks3 < 85;

select * from studentI where month(dob) between 3 and 10;

select dateadd(day, 30, dob) as new_dob from studentI;
select datediff (month,'2000-04-09', dob) from studentI;
select datepart (month, dob) as months from studentI;

/* string fuction */
select upper(names) from studentI;
select len(names) from studentI;
select concat(id, names) from studentI;
select replace(names, 'Divya', 'Vidya') from studentI;
select substring(names, 1, 3) from studentI;
select left(names, 2) from studentI;
select right(names, 2) from studentI;
select trim(names) from studentI; /* remove spaces from left anf right */
select reverse(names) from studentI;
select ascii(names) from studentI;
select concat_ws('_', id, names) from studentI;

select concat(names, ' has scored ' , marks1 + marks2 + marks3) from studentI;

select charIndex('a', names) from studentI;
select format(marks1 , 'n2' ) + '%' from studentI; /* add string into an integer */
select replicate(names,2) from studentI;

/*numeric function */
select ceiling(avgOfMarks) from studentI;
select floor(avgOfMarks) from studentI;
select round(avgOfMarks, 2) from studentI;
select power(avgOfMarks, 2) from studentI;


create table studentII(id int primary key, names varchar(20), marks1 int, marks2 int, marks3 int);
insert studentII (id, names, marks1, marks2, marks3)
select id, names, marks1, marks2, marks3 from studentI;
select * from studentII;


select id, names, marks1, marks2, marks3 into studentIII from studentI;
select * from studentIV;

alter table studentI add passORfail varchar(10);
update studentI
set passORfail = case
when(marks1 < 35 or marks2 <35 or marks3 < 35) then 'F'
else 'P'
end;

alter table studentI add grade varchar(10);
update studentI
set grade = case
when(avgOfMarks between 71 and 80) then 'C'
when(avgOfMarks between 81 and 90) then 'B'
when(avgOfMarks between 91 and 100) then 'C'
else 'NA'
end;

/* 
distinct
group by
order by
top
having
*/

select names,id,
sum(marks1 + marks2 + marks3) as total_marks
from studentI group by names,id order by total_marks desc;

/* contraints */
create table studentIV
(id int not null unique, -- column level contraints
names varchar(10) not null,
age int,
constraint uk_names_age unique (names, age)); -- table level constraints
insert into studentIV(id, names, age) values(3, 'raj', 22),
(4,'rahul',23)

alter table studentIV add city varchar(10) default 'Banglore';

select * from sys.check_constraints;

create table orders (
    OrderID int not null,
    OrderNumber int not null,
    id int,
    primary key (OrderID),
    foreign key (id) references StudentIV(id)
);

--dropping the defined contraints from a table
alter table studentIV drop constraint uk_names_age;
alter table studentIV add constraint uk_names_age unique(names, age);