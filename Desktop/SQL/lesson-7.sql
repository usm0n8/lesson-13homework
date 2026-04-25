create table users 
(
	user_id serial primary key,
	username varchar(30) unique,
	email varchar(100) unique,
	password_hash varchar(256),
	full_name varchar(50),
	bio text,
	created_at date default now(),
	is_private bool,
	is_veridied bool,
	profile_photo_url text
);

create table posts
(
	post_id serial primary key,
	user_id int references users(user_id),
	caption text,
	location varchar(100),
	created_at date default now(),
	is_archived bool,
	post_type text,
	foreign key (user_id) references users(user_id) on delete cascade
);

create table post_media
(
	media_id serial primary key,
	post_id int references posts(post_id),
	media_url text,
	media_type text,
	order_position int,
	foreign key(post_id) references posts(post_id) on delete cascade
);

create table stories
(
	story_id serial primary key,
	user_id int references users(user_id),
	media_url text,
	created_at date default now(),
	expires_at date,
	foreign key (user_id) references users(user_id) on delete cascade
);

create table followers
(
	follower_id int references users(user_id),
	following_id int references users(user_id),
	followed_at date default now(),
	foreign key (follower_id) references users(user_id) on delete cascade,
	foreign key (following_id) references users(user_id) on delete cascade
);

create table likes
(
	user_id int references users(user_id),
	post_id int references posts(post_id),
	created_at date,
	foreign key(user_id) references users(user_id) on delete cascade,
	foreign key(post_id) references posts(post_id) on delete cascade
);

create table comments
(
	comment_id serial primary key,
	post_id int references posts(post_id),
	user_id int references users(user_id),
	content text,
	created_at date
);

create table hashtag
(
	hashtag_id serial primary key,
	name varchar(50) unique,
	created_at date default now()
);

INSERT INTO users (username, email, password_hash, full_name, bio, is_private, is_veridied, profile_photo_url)
VALUES
('user1','u1@mail.com','pass1','Ali Vali','bio1',false,true,'url1'),
('user2','u2@mail.com','pass2','Bob Smith','bio2',false,false,'url2'),
('user3','u3@mail.com','pass3','John Doe','bio3',true,false,'url3'),
('user4','u4@mail.com','pass4','Sara Lee','bio4',false,true,'url4'),
('user5','u5@mail.com','pass5','Mike Ross','bio5',true,false,'url5'),
('user6','u6@mail.com','pass6','Anna Kim','bio6',false,false,'url6'),
('user7','u7@mail.com','pass7','Tom Hardy','bio7',false,true,'url7'),
('user8','u8@mail.com','pass8','Emma Stone','bio8',true,false,'url8'),
('user9','u9@mail.com','pass9','Chris Evans','bio9',false,true,'url9'),
('user10','u10@mail.com','pass10','Tony Stark','bio10',false,true,'url10');

INSERT INTO posts (user_id, caption, location, is_archived, post_type)
VALUES
(1,'post1','NY',false,'image'),
(2,'post2','LA',false,'video'),
(3,'post3','Paris',false,'image'),
(4,'post4','London',true,'image'),
(5,'post5','Tokyo',false,'video'),
(6,'post6','Berlin',false,'image'),
(7,'post7','Rome',false,'video'),
(8,'post8','Madrid',false,'image'),
(9,'post9','Dubai',true,'video'),
(10,'post10','Moscow',false,'image');

INSERT INTO post_media (post_id, media_url, media_type, order_position)
VALUES
(1,'url1','image',1),
(2,'url2','video',1),
(3,'url3','image',1),
(4,'url4','image',1),
(5,'url5','video',1),
(6,'url6','image',1),
(7,'url7','video',1),
(8,'url8','image',1),
(9,'url9','video',1),
(10,'url10','image',1);

INSERT INTO stories (user_id, media_url, expires_at)
VALUES
(1,'story1','2026-05-01'),
(2,'story2','2026-05-01'),
(3,'story3','2026-05-01'),
(4,'story4','2026-05-01'),
(5,'story5','2026-05-01'),
(6,'story6','2026-05-01'),
(7,'story7','2026-05-01'),
(8,'story8','2026-05-01'),
(9,'story9','2026-05-01'),
(10,'story10','2026-05-01');

INSERT INTO followers (follower_id, following_id)
VALUES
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

INSERT INTO likes (user_id, post_id, created_at)
VALUES
(1,1,'2026-04-01'),
(2,2,'2026-04-01'),
(3,3,'2026-04-01'),
(4,4,'2026-04-01'),
(5,5,'2026-04-01'),
(6,6,'2026-04-01'),
(7,7,'2026-04-01'),
(8,8,'2026-04-01'),
(9,9,'2026-04-01'),
(10,10,'2026-04-01');

INSERT INTO comments (post_id, user_id, content, created_at)
VALUES
(1,2,'nice','2026-04-01'),
(2,3,'cool','2026-04-01'),
(3,4,'wow','2026-04-01'),
(4,5,'great','2026-04-01'),
(5,6,'super','2026-04-01'),
(6,7,'amazing','2026-04-01'),
(7,8,'love it','2026-04-01'),
(8,9,'fire','2026-04-01'),
(9,10,'top','2026-04-01'),
(10,1,'best','2026-04-01');

INSERT INTO hashtag (name)
VALUES
('fun'),
('travel'),
('food'),
('life'),
('photo'),
('video'),
('nature'),
('city'),
('friends'),
('love');

-- 1
select user_id, username from users
where profile_photo_url = ''

-- 2
select * from users
where is_private = true

-- 3
select * from users
where created_at >= current_date - interval '7 days'

-- 4
select * from posts
where post_type in ('video')

-- 5
select * from posts
where caption in (null)

-- 6
delete from stories
where expires_at = current_date

-- 7
update users
set is_veridied = true

-- 8
update posts
set post_type = 'photo'
where user_id = 5

-- 9
select * from users
where extract(year from created_at) = extract(year from current_date)

-- 10
delete from posts
where is_archived = true

-- 11
select * from stories
where created_at between '2024-01-01' and '2024-12-31'

-- 12
select * from posts
where length(caption) > 100

-- 13
select * from post_media
where media_type in ('video')

-- 14
update users
set is_private = true
where created_at < '2020-01-01'

-- 15
update users
set bio = 'new user'
where bio in (null)

-- 16
update posts
set post_type = 'carousel'
where post_id between 50 and 100

-- 17
delete from comments
where created_at < '2022-01-01'

-- 18
delete from post_media
where order_position > 5

-- 19
delete from posts
where is_archived = true and created_at < '2023-01-01'

-- 20
delete from likes
where created_at in (null)

-- 21
select * from comments
where user_id = parent_comment_id

-- 22
select * from stories
where expires_at = created_at + interval '24 hours'

-- 23
select * from posts
where created_at = '2024-02-28'

-- 24
