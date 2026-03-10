

using AssignmentNumber2;
using AssignmentNumber2.Entities;

using Microsoft.EntityFrameworkCore.Storage;
using System.Linq;
using System.Xml.Linq;


    using var context = new UniversityDbContext();

//context.Syllabus.AddRange(new List<Syllabus>
//{
//    new () {   Description = "SQL Basics, Queries, Joins, Stored Procedures" },
//    new () {   Description = "C# Fundamentals, OOP, Delegates, Events" },
//    new () {   Description = "Entity Framework Core, Migrations, LINQ" },
//    new () {   Description = "Building REST APIs, Routing, Authentication" },
//    new () {   Description = "React Components, Hooks, State Management" }
//});

//context.SaveChanges();




//context.Users.AddRange(new List<User>
//    {
//          new () { UserName="User1",FirstName="Abdulsalam", LastName="Fateh", PhoneNumber="0993937308",EmailAddress="Fateh@gmail.com", Role="Student" },
//          new () { UserName="User2",FirstName="Ismaeel", LastName="Moussa", PhoneNumber="0991111111",EmailAddress="Ismaeel@gmail.com", Role="Student" },
//          new () { UserName="User3",FirstName="Wasem", LastName="Alhariri", PhoneNumber="0992222222",EmailAddress="Wasem@gmail.com", Role="Student" },
//          new () { UserName="User4",FirstName="Ahmad", LastName="Ater", PhoneNumber="0993333333",EmailAddress="Ahmad@gmail.com", Role="Student" },
//          new () { UserName="User5",FirstName="Muhammed", LastName="Elrimi", PhoneNumber="0994444444",EmailAddress="Muhammed@gmail.com", Role="Student" },
//          new () { UserName="User6",FirstName="Ihab", LastName="Abuwarda", PhoneNumber="0995555555",EmailAddress="Ihab@gmail.com", Role="Student" },
//          new () { UserName="User7",FirstName="Sami", LastName="Hijazi", PhoneNumber="09900000001",EmailAddress="Sami@gmail.com", Role="Teacher" },
//          new () { UserName="User8",FirstName="Feryal", LastName="Hijazi", PhoneNumber="09900000002",EmailAddress="fryal@gmail.com", Role="Teacher" },



//    });
//context.SaveChanges();
//context.Courses.AddRange(new List<Course>
//{

//    new () {  CourseName = "SQL", Teacherid = 7, StartDate = new DateTime(2026, 3, 10), EndDate = new DateTime(2026, 6, 10), Syllabusid = 1 },
//    new () {  CourseName = "C#", Teacherid = 7, StartDate = new DateTime(2026, 3, 12), EndDate = new DateTime(2026, 6, 12), Syllabusid = 2 },
//    new () {  CourseName = "Entity Framework", Teacherid = 7, StartDate = new DateTime(2026, 3, 15), EndDate = new DateTime(2026, 6, 15), Syllabusid = 3 },
//    new () {  CourseName = "Web API", Teacherid = 8, StartDate = new DateTime(2026, 3, 18), EndDate = new DateTime(2026, 6, 18), Syllabusid = 4 },
//    new () {  CourseName = "React", Teacherid = 8, StartDate = new DateTime(2026, 3, 20), EndDate = new DateTime(2026, 6, 20), Syllabusid = 5 },

//});

//context.SaveChanges();

//context.Assignments.AddRange(new List<Assignment>
//{
//    // SQL Assignments
//    new Assignment { CourseId=1, AssignmentTitle="SQL Assignment 1", Description="Queries practice", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,3,5) },
//    new Assignment { CourseId=1, AssignmentTitle="SQL Assignment 2", Description="Joins practice", Weight=15, MaxGrade=100, DueDate=new DateTime(2026,3,15) },
//    new Assignment { CourseId=1, AssignmentTitle="SQL Assignment 3", Description="Stored Procedures", Weight=25, MaxGrade=100, DueDate=new DateTime(2026,4,1) },
//    new Assignment { CourseId=1, AssignmentTitle="SQL Assignment 4", Description="Indexes and optimization", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,15) },
//    new Assignment { CourseId=1, AssignmentTitle="SQL Assignment 5", Description="Final SQL project", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,5,1) },

//    // C# Assignments
//    new Assignment { CourseId=2, AssignmentTitle="C# Assignment 1", Description="Basic syntax", Weight=15, MaxGrade=100, DueDate=new DateTime(2026,3,10) },
//    new Assignment { CourseId=2, AssignmentTitle="C# Assignment 2", Description="OOP concepts", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,3,25) },
//    new Assignment { CourseId=2, AssignmentTitle="C# Assignment 3", Description="Delegates & Events", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,5) },
//    new Assignment { CourseId=2, AssignmentTitle="C# Assignment 4", Description="LINQ practice", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,20) },
//    new Assignment { CourseId=2, AssignmentTitle="C# Assignment 5", Description="Mini project", Weight=25, MaxGrade=100, DueDate=new DateTime(2026,5,5) },

//    // Entity Framework Assignments
//    new Assignment { CourseId=3, AssignmentTitle="EF Assignment 1", Description="DbContext setup", Weight=15, MaxGrade=100, DueDate=new DateTime(2026,3,15) },
//    new Assignment { CourseId=3, AssignmentTitle="EF Assignment 2", Description="Migrations", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,3,30) },
//    new Assignment { CourseId=3, AssignmentTitle="EF Assignment 3", Description="LINQ queries", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,10) },
//    new Assignment { CourseId=3, AssignmentTitle="EF Assignment 4", Description="Relationships", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,25) },
//    new Assignment { CourseId=3, AssignmentTitle="EF Assignment 5", Description="Final EF project", Weight=25, MaxGrade=100, DueDate=new DateTime(2026,5,10) },

//    // Web API Assignments
//    new Assignment { CourseId=4, AssignmentTitle="Web API Assignment 1", Description="Routing practice", Weight=15, MaxGrade=100, DueDate=new DateTime(2026,3,18) },
//    new Assignment { CourseId=4, AssignmentTitle="Web API Assignment 2", Description="Controllers & Actions", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,1) },
//    new Assignment { CourseId=4, AssignmentTitle="Web API Assignment 3", Description="Authentication", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,15) },
//    new Assignment { CourseId=4, AssignmentTitle="Web API Assignment 4", Description="DTOs & Validation", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,5,1) },
//    new Assignment { CourseId=4, AssignmentTitle="Web API Assignment 5", Description="Final API project", Weight=25, MaxGrade=100, DueDate=new DateTime(2026,5,15) },

//    // React Assignments
//    new Assignment { CourseId=5, AssignmentTitle="React Assignment 1", Description="Components practice", Weight=15, MaxGrade=100, DueDate=new DateTime(2026,3,20) },
//    new Assignment { CourseId=5, AssignmentTitle="React Assignment 2", Description="Hooks & State", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,5) },
//    new Assignment { CourseId=5, AssignmentTitle="React Assignment 3", Description="Props & Events", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,4,20) },
//    new Assignment { CourseId=5, AssignmentTitle="React Assignment 4", Description="Routing & Context", Weight=20, MaxGrade=100, DueDate=new DateTime(2026,5,5) },
//    new Assignment { CourseId=5, AssignmentTitle="React Assignment 5", Description="Final React project", Weight=25, MaxGrade=100, DueDate=new DateTime(2026,5,20) }
//});
//context.SaveChanges();


//context.Comments.AddRange(new List<Comments>
//{
//    new () { AssignmentId = 1, CreatedByUserId = 1, CreatedDate = new DateTime(2026, 3, 12), CommentContent = "Great assignment, really helped me understand SQL basics." },
//    new () { AssignmentId = 2, CreatedByUserId = 2, CreatedDate = new DateTime(2026, 3, 14), CommentContent = "I struggled a bit with the joins, but learned a lot." },
//    new () { AssignmentId = 3, CreatedByUserId = 3, CreatedDate = new DateTime(2026, 3, 16), CommentContent = "The stored procedures part was challenging but interesting." },
//    new () { AssignmentId = 4, CreatedByUserId = 4, CreatedDate = new DateTime(2026, 3, 18), CommentContent = "Loved working on optimization and indexes." },
//    new () { AssignmentId = 5, CreatedByUserId = 5, CreatedDate = new DateTime(2026, 3, 20), CommentContent = "Final SQL project was fun to complete!" },
//    new () { AssignmentId = 6, CreatedByUserId = 1, CreatedDate = new DateTime(2026, 3, 22), CommentContent = "C# OOP concepts are getting clearer now." },
//    new () { AssignmentId = 7, CreatedByUserId = 2, CreatedDate = new DateTime(2026, 3, 24), CommentContent = "Delegates and events were tricky, but I got it!" },
//    new () { AssignmentId = 8, CreatedByUserId = 3, CreatedDate = new DateTime(2026, 3, 26), CommentContent = "LINQ queries assignment helped me practice filtering." },
//    new () { AssignmentId = 9, CreatedByUserId = 4, CreatedDate = new DateTime(2026, 3, 28), CommentContent = "Mini C# project was enjoyable." },
//    new () { AssignmentId = 10, CreatedByUserId = 5, CreatedDate = new DateTime(2026, 3, 30), CommentContent = "I appreciate the feedback on my C# assignments." }
//});

//context.SaveChanges();
//var studentIds = new List<int> { 1, 2, 3, 4, 5, 6 };


//var assignmentIds = Enumerable.Range(1, 25).ToList();

//var random = new Random();

//foreach (var studentId in studentIds)
//{
//    foreach (var assignmentId in assignmentIds)
//    {
//        int grade = random.Next(60, 100);
//        context.Grades.Add(new Grades
//        {
//            StudentId = studentId,
//            AssignmentId = assignmentId,
//            Grade = grade
//        });
//    }
//}

//context.SaveChanges();

//context.Grades.AddRange(new List<Grades> {
//context.SaveChanges();
////list all Courses
//var courses = context.Courses.Distinct().ToList();

//foreach (var course in courses)
//{
//    Console.WriteLine(course.CourseName);
//}

////list all assignment for sepecific course
//int courseid = 2;
//var Assignments = context.Assignments.ToList().Where(a => a.CourseId == courseid).ToList();

//foreach (var Assignment in Assignments)
//{
//    Console.WriteLine($"Title: {Assignment.AssignmentTitle}");
//    Console.WriteLine($"Description: {Assignment.Description}");
//    Console.WriteLine($"Due Date: {Assignment.DueDate}");
//    Console.WriteLine($"Max Grade: {Assignment.MaxGrade}");
//    Console.WriteLine("---------------------------");
//}
//var Users = context.Users.ToList();
//foreach (var user in Users)
//{
//    Console.WriteLine($"UserId= {user.UserId}");
//    Console.WriteLine($"UserName= {user.UserName}");
//    Console.WriteLine($"UserFirstName= {user.FirstName}");
//    Console.WriteLine($"UserLastName= {user.LastName}");
//    Console.WriteLine($"PhoneNumber= {user.PhoneNumber}");
//    Console.WriteLine($"Email= {user.EmailAddress}");
//    Console.WriteLine($"Role= {user.Role}");
//    Console.WriteLine("--------------------------------------");
//}
////List All Comments for given Assignment
//int AssignmentID = 2;
//var comments = context.Comments.Where(s => s.AssignmentId == AssignmentID).ToList();
//foreach (var comment1 in comments)
//{
//    Console.WriteLine($"CommentId = {comment1.CommentId}");
//    Console.WriteLine($"AssignmentId = {comment1.AssignmentId}");
//    Console.WriteLine($"CreatedByUserId = {comment1.CreatedByUserId}");
//    Console.WriteLine($"CrateDate = {comment1.CreatedDate}");
//    Console.WriteLine($"CommentContent = {comment1.CommentContent}");
//    Console.WriteLine("--------------------------------------");
//}
////Show all grades for a student
//int studentid = 1;
//var students = context.Grades.Where(s => s.StudentId == studentid).ToList();
//foreach (var studen in students)
//{
//    Console.WriteLine($"StudentID= {studen.StudentId}");
//    Console.WriteLine($"Grade= {studen.Grade}");
//    Console.WriteLine($"AssignmentID= {studen.AssignmentId}");
//    Console.WriteLine($"GradeID= {studen.GradeId}");
//    Console.WriteLine("\n------------------------------");

//}

//var result = context.Assignments
//    .Join(context.Courses,
//          a => a.CourseId,
//          c => c.CourseId,
//          (a, c) => new { a, c })
//    .Join(context.Users,
//          ac => ac.c.Teacherid,
//          u => u.UserId,
//          (ac, u) => new
//          {
//              AssignmentTitle = ac.a.AssignmentTitle,
//              CourseName = ac.c.CourseName,
//              TeacherFullName = u.FirstName + " " + u.LastName,
//              userid = u.UserId

//          })
//    .ToList();

//foreach (var item in result)
//{
//    Console.WriteLine($"Assignment = {item.AssignmentTitle}");
//    Console.WriteLine($"Course = {item.CourseName}");
//    Console.WriteLine($"Teacher = {item.TeacherFullName}");
//    Console.WriteLine($"UserID = {item.userid}");
//    Console.WriteLine("-------------------------------");
//}
//Console.ReadKey();

//Query to show average grade per course

//var avgGradesPerCourse = context.Assignments
//    .GroupBy(a => a.CourseId)
//    .Select(g => new
//    {
//        CourseId = g.Key,
//        AverageGrade = g.SelectMany(a => a.Grade).Average(x => x.Grade)
//    })
//    .ToList();

//foreach (var course in avgGradesPerCourse)
//{
//    Console.WriteLine($"Course {course.CourseId} Average: {course.AverageGrade}");
//}


//Create a method to return letter grades (A, B, C, etc.) based on the student’s performance
//public static class GradeHelper
//{
//    public static string GetLetterGrade(double grade)
//    {
//        if (grade >= 90)
//            return "A";
//        else if (grade >= 80)
//            return "B";
//        else if (grade >= 70)
//            return "C";
//        else if (grade >= 60)
//            return "D";
//        else
//            return "F";
//    }
//}
// Output: Student Grade: 87.5 => Letter Grade: B




//int studentId = 1;


//var student = context.Users.FirstOrDefault(u => u.UserId == studentId);

//if (student != null)
//{

//    student.Role = "Teacher";


//    context.SaveChanges();

//    Console.WriteLine($"Student {student.FirstName} {student.LastName} role updated to Teacher.");
//}
//else
//{
//    Console.WriteLine("Student not found.");
//}

//int commentId = 1;

//var comment = context.Comments.FirstOrDefault(c => c.CommentId == commentId);

//if (comment != null)
//{
//    context.Comments.Remove(comment);  
//    context.SaveChanges();             
//    Console.WriteLine($"Comment with ID {commentId} has been deleted.");
//}
//else
//{
//    Console.WriteLine("Comment not found.");
//}


