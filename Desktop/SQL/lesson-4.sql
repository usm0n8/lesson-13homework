create table users
(
	id serial primary key,
	user_name varchar(100) unique not null,
	email varchar(100) unique not null,
	password_hash text not null,
	created_at date default now()
);

create table categories
(
	id serial primary key,
	name varchar(100) unique not null,
	description text
);

create table videos
(
	id serial primary key,
	user_id int references users(id),
	category_id int references categories(id),
	tittle varchar(200) not null,
	description text,
	file_path text not null,
	thumbnail_path text,
	views1 int default 0,
	uploaded_at date default now(),
	status varchar(50),
	duration int
);

create table comments1
(
	id serial primary key,
	video_id int references videos(id),
	user_id int references users(id),
	content1 text not null,
	posted_at date default now()
);

create table ratings
(
	id serial primary key,
	video_id int references videos(id),
	user_id int references users(id),
	rating int check(rating between 1 and 5),
	rated_at date default now()
);

create table favorites
(
	user_id int references users(id),
	video_id int references videos(id)
);

INSERT INTO users (user_name, email, password_hash) VALUES
('ali', 'ali@mail.com', 'hash1'),
('john', 'john@mail.com', 'hash2'),
('sara', 'sara@mail.com', 'hash3'),
('mike', 'mike@mail.com', 'hash4'),
('anna', 'anna@mail.com', 'hash5'),
('david', 'david@mail.com', 'hash6'),
('lisa', 'lisa@mail.com', 'hash7'),
('tom', 'tom@mail.com', 'hash8'),
('emma', 'emma@mail.com', 'hash9'),
('alex', 'alex@mail.com', 'hash10');

INSERT INTO categories (name, description) VALUES
('Music', 'All music videos'),
('Education', 'Learning content'),
('Gaming', 'Game videos'),
('Sports', 'Sport highlights'),
('News', 'Latest news'),
('Movies', 'Film trailers'),
('Tech', 'Technology content'),
('Comedy', 'Funny videos'),
('Travel', 'Travel vlogs'),
('Food', 'Cooking videos');

INSERT INTO videos (user_id, category_id, tittle, description, file_path, thumbnail_path, status, duration) VALUES
(1,1,'Video1','Desc1','/vid1.mp4','/img1.jpg','public',120),
(2,2,'Video2','Desc2','/vid2.mp4','/img2.jpg','public',300),
(3,3,'Video3','Desc3','/vid3.mp4','/img3.jpg','private',200),
(4,4,'Video4','Desc4','/vid4.mp4','/img4.jpg','public',400),
(5,5,'Video5','Desc5','/vid5.mp4','/img5.jpg','public',150),
(6,6,'Video6','Desc6','/vid6.mp4','/img6.jpg','public',220),
(7,7,'Video7','Desc7','/vid7.mp4','/img7.jpg','private',180),
(8,8,'Video8','Desc8','/vid8.mp4','/img8.jpg','public',260),
(9,9,'Video9','Desc9','/vid9.mp4','/img9.jpg','public',310),
(10,10,'Video10','Desc10','/vid10.mp4','/img10.jpg','public',500);

INSERT INTO comments1 (video_id, user_id, content1) VALUES
(1,2,'Nice video'),
(1,3,'Cool'),
(2,1,'Very helpful'),
(3,4,'I like it'),
(4,5,'Amazing'),
(5,6,'Great work'),
(6,7,'Interesting'),
(7,8,'Good job'),
(8,9,'Funny'),
(9,10,'Awesome');

INSERT INTO ratings (video_id, user_id, rating) VALUES
(1,2,5),
(2,3,4),
(3,4,3),
(4,5,5),
(5,6,2),
(6,7,4),
(7,8,5),
(8,9,3),
(9,10,4),
(10,1,5);

INSERT INTO favorites (user_id, video_id) VALUES
(1,2),
(2,3),
(3,4),
(4,5),
(5,6),
(6,7),
(7,8),
(8,9),
(9,10),
(10,1);

select distinct name
from categories

select * from categories
order by name

select * from categories
offset 5 limit 6

select * from categories
where description in (null)

select * from categories
where name in ('music', 'Musics', 'sport', 'sports', 'Sports', 'News', 'news')

select * from videos
where views1 between 100 and 1000

select * from videos
where status in ('опубликовано', 'черновик')

select * from users
order by created_at desc
limit 1

select * from comments1
order by posted_at desc
limit 5

select count(*)
from videos

select count(*)
from users

select sum(views)
from videos

select avg(rating)
from ratings

select min(views), max(views)
from videos

select *
from videos
where status = 'опубликовано'
order by views desc
limit 5;

select * from videos
where views > 1000
order by views
offset 5
limit 5

select * from videos
order by tittle
limit 10

select * from videos
order by views desc
limit 10

select count(*) from videos
where status in ('черновик')

select avg(duration) from videos

select sum(duration) from duration

select * from comments
order by length(content) desc
limit 3

select * from comments
order by length(content) asc
limit 5

select count(*) from users
where email in ('@gmail.com')

select count(*) from ratings
where rating = 5