CREATE TABLE tables (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    capacity INT NOT NULL
);

CREATE TABLE customers (
    id SERIAL PRIMARY KEY,
    fullname VARCHAR(100) NOT NULL,
    phone VARCHAR(20) NOT NULL
);

CREATE TABLE reservations (
    id SERIAL PRIMARY KEY,
    table_id INT REFERENCES tables(id),
    customer_id INT REFERENCES customers(id),
    reservation_time TIMESTAMP NOT NULL,
    created_at TIMESTAMP DEFAULT NOW()
);

INSERT INTO tables (name, capacity) VALUES
('A1', 4),
('A2', 2),
('B1', 6),
('B2', 4),
('VIP1', 8);

INSERT INTO customers (fullname, phone) VALUES
('Алишер Абдуллоев', '+992900000001'),
('Мунира Саидова', '+992900000002'),
('Фаррух Каримов', '+992900000003'),
('Сафия Назирова', '+992900000004');

INSERT INTO reservations (table_id, customer_id, reservation_time) VALUES
(1, 1, '2025-05-01 19:00:00'),
(2, 2, '2025-05-01 20:00:00'),
(3, 3, '2025-05-02 18:30:00'),
(1, 4, '2025-05-03 21:00:00');

-- 1
select * from tables
where capacity > 4

-- 2
select * from customers
where phone like '+99290%'

-- 3
select r.*, t.name, c.fullname
from reservations r
join tables t on r.table_id = t.id
join customers c on c.id = r.customer_id

-- 4
select c.fullname, count(r.*)
from customers c
join reservations r on r.customer_id = c.id
group by c.fullname

-- 5
select * from reservations
order by reservation_time
limit 3

-- 6
select * from tables
where id in (
	select table_id from reservations
	group by table_id
	having count(*) > 1
)

-- 7
select * from customers
where id in (
	select customer_id from reservations
	group by customer_id
	having count(*) > 1
)

-- 8
select table_id, count(table_id) from reservations
group by table_id
order by count(table_id) desc
limit 1

-- 9
select * from customers
where id in (
	select id from tables
	where name in ('VIP1')
)

-- 10
select date(reservation_time) as total_date, count(*) as total_count from reservations
group by total_date
having count(*) > 1