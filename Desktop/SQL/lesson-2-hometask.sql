
create table Categories
(
id serial primary key,
name varchar(50) unique,
description varchar(255),
created_at date,
updated_at date
);

insert into categories(name,description,created_at,updated_at) values
('Kurtka','Bo sifat',now(),now()),
('Daftar','varaki safed kati',now(),now()),
('butsi','adidas x',now(),now()),
('fiwka','Original',now(),now()),
('tubho','mini va futboli kalon',now(),now())

select * from categories;




create table Products
(
id serial primary key,
name varchar(100),
description varchar(255),
price decimal(10) check(price > 0),
stock int,
sku varchar(50)unique,
supplier varchar(100),
category varchar(50),
created_at date,
updated_at date
)

insert into products(name, description, price, stock, sku, supplier, category, created_at, updated_at) values
('Osh','Bomazza',150,5,'sku001','yak ba yak','xuroka',now(),now()),
('Poyafzol','Boquvvat',350,3,'sku002','Lacoste','Libosa',now(),now()),
('Telefon','Ariginal',2500,6,'sku003','Infinix','Electrony',now(),now()),
('Laptope','Ariginal va Kachestvay oli',3400,0,'sku004','HP','Electrony',now(),now()),
('Moshin','Kalon va qullay',100000,12,'sku005','Camry','Mexanika',now(),now()),
('Sumka','Baroi borho qullay',120,15,'sku006','Nuoxiya','Libosa',now(),now()),
('Shkaf','Baroi ovezon kardani libosho',6500,21,'sku007','Despe','Sanoati Sabuk',now(),now()),
('Zontik','Baroi dar boron tar nashudan',60,11,'sku008','Davek Solo','Lavozimot',now(),now()),
('Kitob','Baroi ravshan kardani aql',1400,19,'sku009','Nasihatnoma','Lavozimoti Xonish',now(),now()),
('Kanditsaner','Baroi garm yo xunuk kardani xona',4550,18,'sku010','Gree','Sanoati Texniki',now(),now())

select * from products;




create table Sales
(
id serial primary key,
product varchar(100),
quantity int check(quantity > 0),          
sale_date date,                             
customer_name varchar(100),                  
customer_email varchar(100),                 
total_price decimal(12) check(total_price > 0), 
created_at date 
)

insert into sales(product, quantity, sale_date, customer_name, customer_email, total_price, created_at)values
('Osh', 2, '2026-04-01', 'Hamza', 'hamza@mail.com', 400, now()),
('Poyafzol', 1, '2026-04-03', 'Furqon', 'furqon@mail.com', 450, now()),
('Telefon', 1, '2026-04-04', 'Farux', 'farux@mail.com', 5100, now()),
('Laptope', 2, '2026-04-05', 'Komil', 'komil@mail.com', 6500, now()),
('Moshin', 1, '2026-04-06', 'Ziyovdin', 'ziyovdin@mail.com', 100000, now()),
('Sumka', 3, '2026-04-06', 'Ibrohim', 'ibrohim@mail.com', 260, now()),
('Shkaf', 1, '2026-04-07', 'Usmon', 'usmon@mail.com', 6800, now()),
('Zontik', 2, '2026-04-08', 'Yoqub', 'yoqub@mail.com', 190, now()),
('Kitob', 1, '2026-04-07', 'Idris', 'idris@mail.com', 1600, now()),
('Kanditsaner', 1, '2026-04-08', 'Aliakbar', 'aliakbar@mail.com', 5900, now());
 
select * from sales;



select * from products
where price > 500 and stock < 10;


update products
set price = price * 1.15;


delete from products
where stock = 0;


update products
set description = 'Bolazzat',
updated_at = now()
where name = 'Osh';


select * from products
where created_at >= now() - interval '7 days';


delete from sales
where sale_date < now() - interval '2 years';