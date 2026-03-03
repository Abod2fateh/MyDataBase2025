
create database University

-- create Users Table
create table Users
(
Userid int primary key,
UserName varchar(64) not null,
FirstName varchar(64)not null,
LastName varchar(64) not null ,
EmailAddress varchar(128) not null UNIQUE,
PhoneNumber varchar(16) not null,
Role  varchar(32) not null

)------

create table Courses
(
Courseid int primary key,
CourseName varchar(100) not null,
Teacherid int  References Users(Userid) null,
StartDate Datetime not null,
EndDate Datetime not null,
Syllabusid int null

)
-------------

create table Assignments
(
Assignmentid int primary key ,
Courseid int not null,
AssignmentTitle varchar(128)not null,
Description Text null,
Weight float not null,
MaxGrade int not null,
DueDate date not null
)
------------
create Table Comments
(
Commentid int primary key,
Assignmentid int References Assignments(Assignmentid)not null,
CreatedByUserid int References Users(Userid) not null,
CreatedDate Datetime not null,
CommentContent text null
)
----------
create table Grades
(
Gradeid int primary key,
Assignmentid int references Assignments(Assignmentid) not null,
Studentid int references Users(Userid) not null,
Grade int null
)
------------
create table Syllabus
(
Syllabusid int primary key,
Description text null
)
-------insert Data to tabels-----------1----------
insert into  Users
      values(1,'User1','Abdulsalam','Fateh','Fateh@gmail.com','0993937308','Student'),
      (2,'User2','Ismaeel','Moussa','Ismaeel@gmail.com','0958361088','Student'),
      (3,'User3','Muhammed','Elrimi','Muhammed@gmail.com','0933606702','Student'),
      (4,'User4','Ihab','Abuwarda','Ihab@gmail.com','09999995125','Student'),
      (5,'User5','Ahmad','Ater','Ater@Gmail.com','0955555555625','Student'),
      (6,'User6','Wasem','Alhariri','Wasem@Gmail.com','092222222298','Student'),
      (7,'User7','Nouhad','Fateh','Nuhad@gmail.com','0900000001','Teacher'),
      (8,'User8','Salim','Hijazi','Salim@Gmail.com','0944455566','Teacher'),
      (9,'User9','Sami','Hijazi','Sami@Gmail.com','0933225544','Teacher'),
      (10,'User10','AbdulMalek','Rajab','Malek@gmail.com','09887771144','Teacher'),
      (11,'User11','Freyal','Freyal','Freyal@gmail.com','09666633344','Teacher'),
      (12,'User12','Hamza','Hijazi','Hamza@gmail.com','08885557744','Teacher'),
      (13,'User13','Sham','Jamous','Sham@gmail.com','0222554477','Teacher'),
      (14,'User14','Zomorodah','Bakhit','Zomorodah@gmail.com','022211445557','Teacher')
      
-------------------------------------2-------------------------------

insert into Courses
values(1,'SQL',14,'2026-1-1','2026-2-2',3),
(2,'C#',13,'2026-2-2','2026-3-15',1),
(3,'Entity Framework',12,'2026-3-2','2026-3-15',2),
(4,'Web API',10,'2026-3-15','2026-3-30',4),
(5,'React',11,'2026-4-1','2026-5-5',5)
-----------------------------------------3-----------------------------


insert into Assignments
values(1,1,'write an sql to retrive data from Users Table',null,25,100,'2025-5-10'),
(2,3,'create an Entity freamwork program that connects to database',null,15,100,'2026-5-14'),
(3,4,'create a web Api to return a list of Users',null,10,10,'2026-2-1'),
(4,5,'Create a simple react application that display alist of syllabus',null,25,100,'2026-3-15'),
(5,2,'create Student class in c# with propeites like name,age,marks',null,25,100,'2026-2-15')
-------------------------------------4-----------------------------------

insert into Comments
values
(1,2,10,'2026-2-5','Excellent use of oop principels'),
(2,2,1,'2026-2-5','it was very helpful to understand oop principle'),
(3,1,2,'2026-2-15','it was defecult to understand forgein key'),
(4,1,11,'2026-2-16','Good use of constraint'),
(5,3,3,'2026-2-3','it was very helpful to understand Entity Freamork'),
(6,3,9,'2026-2-3','Good good'),
(7,4,6,'2026-2-8','ilove Restfull Api'),
(8,4,14,'2026-2-8','very good'),
(9,1,5,'2026-2-22','Sql it is very beutiful'),
(10,1,8,'2026-2-23','wow')
------------------------------------5---------------------------
select*from Grades
insert into Grades
values
(1,1,2,75),
(2,1,1,100),
(3,1,3,60),
(4,1,4,90),
(5,1,5,50),
(6,1,6,100),
(7,2,1,60),
(8,2,2,100),
(9,2,3,50),
(10,2,4,70),
(11,2,5,50),
(12,2,6,90),
(13,3,1,50),
(14,3,2,90),
(15,3,3,80),
(16,3,4,75),
(17,3,5,100),
(18,3,6,100),
(19,4,1,80),
(20,4,2,90),
(21,4,3,100),
(22,4,4,50),
(23,4,5,75),
(24,4,6,50),
(25,5,1,100),
(26,5,2,100),
(27,5,3,100),
(28,5,4,60),
(29,5,5,50),
(30,5,6,100)
----------------------------6---------------------------------


insert into Syllabus
values
(1,'learn c#'),
(2,'learn Entity framework'),
(3,'learn Sql'),
(4,'learn Restfull Api'),
(5,'learn React')

------------------Queres-------------------------fetch allcourses
select * from Courses
-------------
select *from Assignments
where Courseid=1
---------------
select *from Users
where Role='Student'
---------------Update Statment
update  Users 
set Role='Teacher'
where Userid=1
--------------Delete statment
delete from Comments
where Commentid=1
-------------------------Sql cours grades  allstudents grades

SELECT        Users.*, Assignments.Courseid, Grades.Grade
FROM            Users INNER JOIN
                         Grades ON Users.Userid = Grades.Studentid INNER JOIN
                         Assignments ON Grades.Assignmentid = Assignments.Assignmentid
                         where(Courseid=1)
-----------------------------Average------
select Assignmentid,TotalAvg=Avg(Grade)
from Grades
Group by Assignmentid
-------------------------write query to list all Courses with Syllabus Description
select Courses.CourseName,Syllabus.Description
from 
Courses join Syllabus on Courses.Syllabusid=Syllabus.Syllabusid
--------------------- select to find all comments for specific course

SELECT        Courses.CourseName, Comments.CommentContent
FROM            Courses CROSS JOIN
                         Comments
                         Where Courseid=1

------------------------ stored procedure to add new student

create procedure ADD_Student
@Userid int,@UserName varchar(50),@FirstName varchar(50),@LastName varchar(50),@Email varchar(128),@PhoneNumber varchar(15),@Role varchar(10)
as
insert into Users
values(@Userid,@UserName,@FirstName,@LastName,@Email,@PhoneNumber,@Role)

----------------------------------create stored prouceder to add new Assignment

Create procedure Add_Assignment1 
@Assignmentid int,
@Courseid int ,
@AssignmentTitle varchar(200),
@Dscription text,
@Weight Float,
@MaxGrade int,
@DueDate Date
as
Begin
Declare @totalWeight float=0
select @totalWeight=sum(Weight)
from Assignments
where Courseid=@Courseid
if @totalWeight is null
set @totalWeight=0
if(@totalWeight+@Weight)<=100

insert into Assignments 
values(@Assignmentid,@Courseid,@AssignmentTitle,@Dscription,@Weight,@MaxGrade,@DueDate)
End

------------------------------



