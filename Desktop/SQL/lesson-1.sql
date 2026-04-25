-- 1
-- create table Phones
-- (
-- 	id serial primary key,
-- 	brand varchar(10) not null,
-- 	model varchar(10) not null,
-- 	color varchar(10) not null,
-- 	memory int not null,
-- 	ram int not null
-- );

-- insert into phones (brand, model, color, memory, ram) values
-- ('Samsung', 'A17', 'gray', 256, 8),
-- ('Samsung', 'A57', 'black', 128, 4),
-- ('Samsung', 'S26 Ultra', 'titanium', 512, 12),
-- ('iPhone', '17 pro max', 'orange', 256, 8),
-- ('honor', 'X8d', 'gray', 256, 8)

-- update phones
-- set brand = 'A27', color = 'white'
-- where id = 1

-- update phones
-- set brand = '13 pro max', color = 'blue'
-- where id = 4

-- delete from phones where id = 2

-- select * from phones

-- 2
-- create table Employees
-- (
--     id serial primary key,
--     firstName varchar(20),
--     secondName varchar(20),
--     position varchar(20)
-- );

-- insert into employees (firstname, secondname, position) values
-- ('Usmon', 'Gaziev', 'headcoach'),
-- ('Mansur', 'Saidov', 'wrestling coach'),
-- ('test', 'testov', 'dhwiudhwiu'),
-- ('tsets', 'test', 'sdfeuhueidhe')

-- update employees
-- set firstname = 'Furqon', 'Khayriddinzoda', 'wrestling coach'
-- where id = 3

-- update employees
-- set firstname = 'Mansur', 'Gaziev', 'Football coach'
-- where id = 2

-- delete from employees where id = 4

-- select * from employees