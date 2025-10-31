using UniMgmt.Domain.Models;
using UniMgmt.Domain.Enums;

namespace UniMgmt.Infrastructure.Data.Seed
{
    public static class DatabaseSeeder
    {
        public static void Seed(UniMgmtDbContext context)
        {
            if (context.Teachers.Any()) return; // Prevent reseeding

            // TEACHERS
            var teachers = new List<Teacher>
            {
                new() { FullName = "Dr. Laura Martínez", Specialty = "Computer Science" },
                new() { FullName = "Prof. John Smith", Specialty = "Mathematics" },
                new() { FullName = "Dr. Ana Torres", Specialty = "Software Engineering" },
                new() { FullName = "Prof. Michael Brown", Specialty = "Data Science" }
            };
            context.Teachers.AddRange(teachers);
            context.SaveChanges();

            // COURSES
            var courses = new List<Course>
            {
                new() { Name = "Introduction to Programming", Description = "Basic programming principles with C#.", Credits = 3, TeacherId = teachers[0].Id },
                new() { Name = "Algorithms and Data Structures", Description = "Core concepts for problem-solving.", Credits = 4, TeacherId = teachers[0].Id },
                new() { Name = "Calculus I", Description = "Differential and integral calculus.", Credits = 3, TeacherId = teachers[1].Id },
                new() { Name = "Database Systems", Description = "Relational modeling and SQL.", Credits = 4, TeacherId = teachers[2].Id },
                new() { Name = "Machine Learning Basics", Description = "Fundamentals of ML models.", Credits = 3, TeacherId = teachers[3].Id },
                new() { Name = "Software Architecture", Description = "Principles of clean architecture.", Credits = 4, TeacherId = teachers[2].Id }
            };
            context.Courses.AddRange(courses);
            context.SaveChanges();

            // SECTIONS
            var sections = new List<Section>
            {
                new() { Code = "PRG101-A", Day = "Monday", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Classroom = "A101", MaxCapacity = 30, CourseId = courses[0].Id },
                new() { Code = "ALG201-B", Day = "Tuesday", StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Classroom = "B201", MaxCapacity = 25, CourseId = courses[1].Id },
                new() { Code = "CAL101-A", Day = "Wednesday", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Classroom = "C301", MaxCapacity = 30, CourseId = courses[2].Id },
                new() { Code = "DBS301-A", Day = "Thursday", StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Classroom = "A102", MaxCapacity = 20, CourseId = courses[3].Id },
                new() { Code = "MLB401-A", Day = "Friday", StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(13, 0, 0), Classroom = "B102", MaxCapacity = 25, CourseId = courses[4].Id }
            };
            context.Sections.AddRange(sections);
            context.SaveChanges();

            // STUDENTS
            var students = new List<Student>
            {
                new() { FirstName = "Daniel", LastName = "Ariza", Email = "daniel.ariza@example.com" },
                new() { FirstName = "Sofía", LastName = "Gómez", Email = "sofia.gomez@example.com" },
                new() { FirstName = "Carlos", LastName = "Ruiz", Email = "carlos.ruiz@example.com" },
                new() { FirstName = "Lucía", LastName = "Mendoza", Email = "lucia.mendoza@example.com" },
                new() { FirstName = "Andrés", LastName = "Lopez", Email = "andres.lopez@example.com" },
                new() { FirstName = "Camila", LastName = "Ríos", Email = "camila.rios@example.com" },
                new() { FirstName = "Juan", LastName = "Pérez", Email = "juan.perez@example.com" },
                new() { FirstName = "Valentina", LastName = "Ortiz", Email = "valentina.ortiz@example.com" }
            };
            context.Students.AddRange(students);
            context.SaveChanges();

            // ENROLLMENTS
            var enrollments = new List<Enrollment>
            {
                new() { StudentId = students[0].Id, SectionId = sections[0].Id },
                new() { StudentId = students[1].Id, SectionId = sections[0].Id },
                new() { StudentId = students[2].Id, SectionId = sections[1].Id },
                new() { StudentId = students[3].Id, SectionId = sections[2].Id },
                new() { StudentId = students[4].Id, SectionId = sections[2].Id },
                new() { StudentId = students[5].Id, SectionId = sections[3].Id },
                new() { StudentId = students[6].Id, SectionId = sections[4].Id },
                new() { StudentId = students[7].Id, SectionId = sections[4].Id },
                new() { StudentId = students[0].Id, SectionId = sections[3].Id },
                new() { StudentId = students[3].Id, SectionId = sections[1].Id }
            };
            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();

            // GRADES
            var random = new Random();
            var gradeStatuses = Enum.GetValues(typeof(GradeStatus));

            var grades = enrollments.Select(e => new Grade
            {
                EnrollmentId = e.Id,
                Score = Math.Round((decimal)(random.NextDouble() * 5), 2),
                Status = (GradeStatus)gradeStatuses.GetValue(random.Next(gradeStatuses.Length))!
            }).ToList();


            context.Grades.AddRange(grades);
            context.SaveChanges();
        }
    }
}
