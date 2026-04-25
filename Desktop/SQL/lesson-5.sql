create table employees1
(
	employee_id serial primary key,
	full_name varchar(100) not null,
	position varchar(50),
	salary numeric(10,2),
	hire_date date,
	department_id int references departments1(department_id)
);

create table departments1
(
	department_id serial primary key,
	department_name varchar(100) not null
);

create table projects
(
	project_id serial primary key,
	project_name varchar(100) not null,
	start_date date,
	end_date date
);

create table assignments
(
	assignment_id serial primary key,
	employee_id int references employees1(employee_id),
	project_id int references projects(project_id)
);

INSERT INTO departments1 (department_name) VALUES ('IT');
INSERT INTO departments1 (department_name) VALUES ('Design');
INSERT INTO departments1 (department_name) VALUES ('Quality Assurance');

INSERT INTO employees1 (full_name, position, salary, hire_date, department_id) VALUES ('Ahmad Karimov', 'Developer', 3200, '2023-06-15', 1);
INSERT INTO employees1 (full_name, position, salary, hire_date, department_id) VALUES ('Dilshod Rahmon', 'Designer', 2800, '2022-04-20', 2);
INSERT INTO employees1 (full_name, position, salary, hire_date, department_id) VALUES ('Mavluda Saidova', 'Manager', 4000, '2021-09-10', 1);
INSERT INTO employees1 (full_name, position, salary, hire_date, department_id) VALUES ('Shahnoza Aliyeva', 'QA Engineer', 3100, '2024-01-12', 3);
INSERT INTO employees1 (full_name, position, salary, hire_date, department_id) VALUES ('Jamshed Yusufov', 'Support', 2600, '2023-03-05', 2);

INSERT INTO projects (project_name, start_date, end_date) VALUES ('CRM System', '2024-04-01', '2024-10-01');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Website Redesign', '2024-05-10', '2024-12-20');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Mobile App', '2024-02-15', '2024-08-15');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Internal Tools', '2024-01-01', '2024-06-01');
INSERT INTO projects (project_name, start_date, end_date) VALUES ('Automation Project', '2024-03-01', '2024-11-30');

INSERT INTO assignments (employee_id, project_id) VALUES (1, 1);
INSERT INTO assignments (employee_id, project_id) VALUES (2, 2);
INSERT INTO assignments (employee_id, project_id) VALUES (3, 3);
INSERT INTO assignments (employee_id, project_id) VALUES (4, 4);
INSERT INTO assignments (employee_id, project_id) VALUES (5, 5);

-- 1
select department_id, count(*) 
from employees1
group by department_id

-- 2
select employee_id, count(*)
from assignments
group by employee_id

-- 3
select distinct position
from employees1

-- 4
select * from employees1
order by hire_date
limit 5

-- 5
select * from projects
where end_date between '2024-05-01' and '2024-12-31'

-- 6
select * from employees1
where employee_id in (2, 4, 7)

-- 7
select * from employees1
where salary > (
	select avg(salary) from employees1
)

-- 8
select department_id
from employees1
group by department_id
having avg(salary) > 3000

-- 9
select * from projects
where project_id not in (
	select project_id from assignments
)

-- 10
select 
count(*) as total_employees,
avg(salary) as avg_salary,
min(salary) as min_salary,
max(salary) as max_salary
from employees1;
