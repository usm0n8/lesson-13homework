create table categories
(
	category_id serial primary key,
	category_name varchar(100) unique not null,
	description varchar(100)
);

create table products
(
	product_id serial primary key,
	product_name varchar(50) not null,
	category_id int references categories(category_id),
	price decimal,
	stock int
);

create table customers
(
	customer_id serial primary key,
	first_name varchar(50) not null,
	last_name varchar(50) not null,
	phone varchar(12) unique,
	email varchar(100) unique
);

create table sales
(
	sale_id serial primary key,
	product_id int references products(product_id),
	customer_id int references customers(customer_id),
	quantity int,
	sale_date date not null,
	total_price decimal
);

INSERT INTO categories (category_name, description) VALUES ('Fruits', 'Fresh and delicious fruits');
INSERT INTO categories (category_name, description) VALUES ('Vegetables', 'Green and healthy vegetables');
INSERT INTO categories (category_name, description) VALUES ('Dairy', 'Milk, cheese, and more');
INSERT INTO categories (category_name, description) VALUES ('Bakery', 'Freshly baked goods');
INSERT INTO categories (category_name, description) VALUES ('Beverages', 'Hot and cold drinks');
INSERT INTO categories (category_name, description) VALUES ('Snacks', 'Sweet and salty snacks');
INSERT INTO categories (category_name, description) VALUES ('Meat', 'Fresh meat products');
INSERT INTO categories (category_name, description) VALUES ('Seafood', 'Fresh seafood items');
INSERT INTO categories (category_name, description) VALUES ('Frozen', 'Frozen foods');
INSERT INTO categories (category_name, description) VALUES ('Canned', 'Canned goods and products');
INSERT INTO categories (category_name, description) VALUES ('Spices', 'Variety of spices and herbs');
INSERT INTO categories (category_name, description) VALUES ('Pasta', 'Pasta, noodles, and more');
INSERT INTO categories (category_name, description) VALUES ('Sauces', 'Different types of sauces');
INSERT INTO categories (category_name, description) VALUES ('Breakfast', 'Breakfast cereals and products');
INSERT INTO categories (category_name, description) VALUES ('Organic', 'Organic and eco-friendly products');
INSERT INTO categories (category_name, description) VALUES ('Baby Products', 'Products for babies');
INSERT INTO categories (category_name, description) VALUES ('Pet Food', 'Food for your pets');
INSERT INTO categories (category_name, description) VALUES ('Cleaning Supplies', 'Household cleaning items');
INSERT INTO categories (category_name, description) VALUES ('Personal Care', 'Personal hygiene products');
INSERT INTO categories (category_name, description) VALUES ('Health & Wellness', 'Supplements and health items');

INSERT INTO products (product_name, category_id, price, stock) VALUES ('Apple', 1, 0.50, 100);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Banana', 1, 0.30, 150);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Carrot', 2, 0.20, 200);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Tomato', 2, 0.40, 180);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Milk', 3, 1.20, 50);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Cheese', 3, 3.50, 30);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Bread', 4, 1.00, 100);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Croissant', 4, 1.50, 40);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Orange Juice', 5, 2.00, 60);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Tea', 5, 1.50, 70);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Potato Chips', 6, 1.20, 90);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Chocolate', 6, 2.50, 80);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Chicken', 7, 5.00, 20);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Beef', 7, 8.00, 15);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Shrimp', 8, 10.00, 10);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Salmon', 8, 12.00, 8);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Frozen Pizza', 9, 7.00, 25);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Frozen Vegetables', 9, 4.00, 50);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Canned Beans', 10, 1.50, 70);
INSERT INTO products (product_name, category_id, price, stock) VALUES ('Canned Tuna', 10, 2.50, 60);

INSERT INTO customers (first_name, last_name, phone, email) VALUES ('John', 'Doe', '1234567890', 'john.doe@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Jane', 'Smith', '2345678901', 'jane.smith@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Alice', 'Brown', '3456789012', 'alice.brown@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Bob', 'Taylor', '4567890123', 'bob.taylor@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Charlie', 'White', '5678901234', 'charlie.white@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Diana', 'Green', '6789012345', 'diana.green@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Eve', 'Black', '7890123456', 'eve.black@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Frank', 'Blue', '8901234567', 'frank.blue@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Grace', 'Red', '9012345678', 'grace.red@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Hank', 'Gray', '0123456789', 'hank.gray@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Ivy', 'Gold', '1023456789', 'ivy.gold@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Jack', 'Silver', '2034567891', 'jack.silver@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Kim', 'Copper', '3045678912', 'kim.copper@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Liam', 'Bronze', '4056789123', 'liam.bronze@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Mia', 'Amber', '5067891234', 'mia.amber@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Noah', 'Quartz', '6078912345', 'noah.quartz@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Olivia', 'Pearl', '7089123456', 'olivia.pearl@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Paul', 'Stone', '8091234567', 'paul.stone@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Quinn', 'Jade', '9102345678', 'quinn.jade@example.com');
INSERT INTO customers (first_name, last_name, phone, email) VALUES ('Ruby', 'Diamond', '0123456798', 'ruby.diamond@example.com');

INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (1, 1, 5, '2024-11-01');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (2, 2, 10, '2024-11-02');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (3, 3, 7, '2024-11-03');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (4, 4, 8, '2024-11-04');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (5, 5, 12, '2024-11-05');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (6, 6, 9, '2024-11-06');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (7, 7, 4, '2024-11-07');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (8, 8, 3, '2024-11-08');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (9, 9, 2, '2024-11-09');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (10, 10, 6, '2024-11-10');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (11, 1, 1, '2024-11-11');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (12, 2, 4, '2024-11-12');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (13, 3, 2, '2024-11-13');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (14, 4, 3, '2024-11-14');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (15, 5, 5, '2024-11-15');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (16, 6, 7, '2024-11-16');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (17, 7, 6, '2024-11-17');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (18, 8, 3, '2024-11-18');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (19, 9, 1, '2024-11-19');
INSERT INTO sales (product_id, customer_id, quantity, sale_date) VALUES (20, 10, 2, '2024-11-20');

--1
select * from products
where stock < 10;
--2
select p.product_name, c.category_name
from products p
join categories c on p.category_id = c.category_id;
--3
select p.product_name, c.first_name, c.last_name, s.quantity, s.sale_date
from sales s
join products p on s.product_id = p.product_id
join customers c on s.customer_id = c.customer_id;
--4
select c.category_name, min(p.price) as min_price
from products p
join categories c on p.category_id = c.category_id
group by c.category_name;
--5
select p.product_name, sum(s.quantity) as total_sold
from sales s
join products p on s.product_id = p.product_id
group by p.product_name
having sum(s.quantity) > 5;
--6
select c.category_name, avg(p.price) as avg_price
from products p
join categories c on p.category_id = c.category_id
group by c.category_name
having avg(p.price) > 2;
--7
select distinct c.first_name, c.last_name
from sales s
join customers c on s.customer_id = c.customer_id
join products p on s.product_id = p.product_id
where p.price > 5;
--8
select c.first_name, c.last_name, count(s.sale_id) as total_sales
from sales s
join customers c on s.customer_id = c.customer_id
group by c.first_name, c.last_name
having count(s.sale_id) > 3;
--9
select c.category_name, sum(s.quantity * p.price) as total_sales
from sales s
join products p on s.product_id = p.product_id
join categories c on p.category_id = c.category_id
group by c.category_name;
--10
select p.product_name, c.category_name,
       SUM(s.quantity) as total_quantity,
       SUM(s.quantity * p.price) as total_sum
from sales s
join products p on s.product_id = p.product_id
join categories c on p.category_id = c.category_id
group by p.product_name, c.category_name
having sum(s.quantity) > 3;
--11
select c.category_name, p.product_name, p.price
from products p
join categories c on p.category_id = c.category_id
where p.price = (
    select min(p2.price)
    from products p2
    where p2.category_id = p.category_id
);
--12
select c.category_name, count(p.product_id) as product_count
from categories c
left join products p on c.category_id = p.category_id
group by c.category_name;
--13
select c.first_name, c.last_name,
       sum(s.quantity * p.price) as total_spent
from sales s
join customers c on s.customer_id = c.customer_id
join products p on s.product_id = p.product_id
group by c.first_name, c.last_name
order by total_spent desc
limit 1;
--14
select sum(s.quantity * p.price) as total_sales
from sales s
join products p on s.product_id = p.product_id
where s.sale_date >= now() - interval '1 year';
--15
select p.product_name,
       sum(s.quantity * p.price) as total_sales
from sales s
join products p on s.product_id = p.product_id
where DATE_TRUNC('month', s.sale_date) = DATE_TRUNC('month', now())
group by p.product_name;
