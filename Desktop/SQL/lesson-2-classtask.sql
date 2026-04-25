create table Students
(
	id serial primary key,
	firstName varchar(20) not null,
	lastName varchar(20) not null,
	age int not null,
	email varchar(30) unique,
	phoneNumber varchar(9) not null,
	address varchar(50),
	enrollmentYear int,
	scholarship decimal
);

insert into students (firstname, lastname, age, email, phonenumber, address, enrollmentyear, scholarship) values
-- ('Usmon', 'Gaziev', 18, 'usmongaziev13@gmail.com', '100998877', 'Shodmoni 89', 2015, 11000)
-- ('Mansur', 'Gaziev', 16, 'mansurgaziev13@gmail.com', '919922000', 'Shodmoni 89', 2018, 1200)
-- ('Furqon', 'Khayriddinzoda', 17, 'khayriddinzoda@gmail.com', '919919919', '33 mkr', 2015, 1100)
-- ('Aedasher', 'Akmalzoda', 18, 'akmallzoda@gmail.com', '918918918', '102 mkr', 2014, 500)
-- ('muhammad', 'Abduhalimzoda', 20, 'muhammad11@gmail.com', '915915915', '37 mkr', 2013, 900)
-- ('Ahmad', 'DodiKhudoev', 19, 'ahmadjane@gmail.com', '550550550', 'Sultoni kabir', 2014, 580)
-- ('Hadyatulloh', 'Oskandarzoda', 17, 'hadya17@gmail.com', '987654321', 'namedonm', 2015, 320)
-- ('Yahyo', 'Murodov', 18, 'yahyo10@gmail.com', '912912912', '33 mkr', 2015, 480)
-- ('Shahrom', 'Jumaev', 19, 'Shaxa33@gmail.com', '123456789', 'namedonm', 2014, 230)
-- ('Nekruz', 'Rashidov', 17, 'rashidovv22@gmail.com', '192837547', 'Maladyozhni', 2016, 190)
-- ('Ardasher', 'Abdusamadov', 17, 'arda13@gmail.com', '100998877', 'Tursunzoda', 2015, 1500)
-- ('Akbar', 'Qayumov', 18, 'qaymoq13@gmail.com', '173649237', 'Sariosiyo 65', 2015, 100)
-- ('test', 'testov', 18, 'testtest@gmail.com', '100998877', 'test', 2015, 100)
-- ('test1', 'testov1', 17, 'testov113@gmail.com', '900900900', 'test', 2015, 1)
-- ('Ali', 'Ganiev', 18, 'Ali@gmail.com', '919919919', 'Shodmoni 89', 2015, 34)

select * from students

create table Courses
(
	id serial primary key,
	course_name varchar(30),
	description text,
	credits int,
	instructor varchar(50) not null,
	semester text,
	max_students int
);

insert into courses (course_name, description, credits, instructor, semester, max_students) values
('C++', 'course about c++ and logic', 6, 'Kabir Gafurov', '1', 12),
('HTML', 'course about web sites', 10, 'Mehriddin', '1', 13),
('Git-hub', 'course about working in team', 15, 'Mehriddin', '3', 10),
('C#', 'starting backend', 11, 'Alijoni Zabiri', '2', 18),
('SQL', 'Database', 10, 'Alijoni Zabiri', '1', 10),
('Python', 'course about python', 6, 'Kabir Gafurov', '2', 17),
('HTML', 'course about web sites', 10, 'Aliev Vali', '1', 19),
('Git-hub', 'course about working in team', 15, 'Mehriddin', '1', 14),
('C#', 'starting backend', 11, 'Alijoni Zabiri', '2', 18),
('SQL', 'Database', 10, 'Alijoni Zabiri', '1', 10)

select * from students
where enrollmentYear = 2023

select * from students
where age > 20

select * from students
where scholarship > 10000

update students
set age = 32
where id = 1

select * from courses
where credits > 20

delete from courses
where id = 2