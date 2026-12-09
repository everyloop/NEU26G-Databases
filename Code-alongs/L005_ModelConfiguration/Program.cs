
using L005_ModelConfiguration.Model;

using var db = new ConfigDemoContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

var studentA = new Student()
{
    FirstName = "John",
    LastName = "Doe",
    BirthDate = new DateOnly(1990, 1, 1),
    Email = "john.doe@example.com",
    PhoneNumber = "123-456-7890"
};

var studentB = new Student()
{
    FirstName = "Jane",
    LastName = "Doe",
    BirthDate = new DateOnly(1990, 1, 1),
    Email = "jane.doe@example.com",
    PhoneNumber = "123-456-7891",

};

var courseCsharp = new Course()
{
    Name = "C#-programmering",
    Students = new List<Student>() { studentA, studentB }
};

var courseDb = new Course()
{
    Name = "Databaser",
    Students = new List<Student>() { studentA, studentB }
};

db.Courses.Add(courseCsharp);
db.Courses.Add(courseDb);

db.SaveChanges();

Console.WriteLine();




