create table employees
(
	employee_id serial primary key,
	full_name varchar(100) not null,
	position varchar(50),
	salary numeric(10,2),
	hire_date date,
	department_id int references departments(department_id)
);

create table departments
(
	department_id serial primary key,
	depertment_name varchar(100) not null
);

create table projects
(
	project_id serial primary key,
	project_name varchar(100) not null,
	start_date date default now(),
	end_date date
);

INSERT INTO departments (depertment_name) VALUES ('IT');
INSERT INTO departments (depertment_name) VALUES ('Design');
INSERT INTO departments (depertment_name) VALUES ('Quality Assurance');

INSERT INTO employees (full_name, position, salary, hire_date, department_id) VALUES ('Ahmad Karimov', 'Developer', 3200, '2023-06-15', 1);
INSERT INTO employees (full_name, position, salary, hire_date, department_id) VALUES ('Dilshod Rahmon', 'Designer', 2800, '2022-04-20', 2);
INSERT INTO employees (full_name, position, salary, hire_date, department_id) VALUES ('Mavluda Saidova', 'Manager', 4000, '2021-09-10', 1);
INSERT INTO employees (full_name, position, salary, hire_date, department_id) VALUES ('Shahnoza Aliyeva', 'QA Engineer', 3100, '2024-01-12', 3);
INSERT INTO employees (full_name, position, salary, hire_date, department_id) VALUES ('Jamshed Yusufov', 'Support', 2600, '2023-03-05', 2);


INSERT INTO projects (project_name, start_date, end_date) VALUES ('CRM System', '2024-04-01', '2024-10-01');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Website Redesign', '2024-05-10', '2024-12-20');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Mobile App', '2024-02-15', '2024-08-15');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Internal Tools', '2024-01-01', '2024-06-01');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Automation Project', '2024-03-01', '2024-11-30');

-- 1
select full_name, position from employees

-- 2
select full_name, salary from employees
where salary > 3000

-- 3
select * from employees
where hire_date between '2023-01-01' and '2023-12-31'

-- 4
select count(*), sum(salary) from employees

-- 5
select department_id, count(*) from employees
group by department_id

-- 6
select department_id, avg(salary) from employees
group by department_id

-- 7
select * from projects
where end_date = (
	select min(hire_date) from employees
)

-- 8
select * from employees
where salary = (
	select max(salary) from employees
)

-- 9
select * from departments
where department_id in (	
	select department_id from employees
	where salary > 3500
)

-- 10
select * from employees
where department_id = (
	select department_id from employees
	group by department_id
	order by count(*) desc
	limit 1
)