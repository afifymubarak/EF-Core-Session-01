namespace EF_Core_Session__01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                // 1️⃣ إضافة Topic جديد
                var topic = new Topic { Name = "Programming" };
                context.Topics.Add(topic);
                context.SaveChanges();

                // 2️⃣ إضافة Course جديد مربوط بالـ Topic
                var course = new Course
                {
                    Name = "C# Basics",
                    Duration = 40,
                    Description = "Intro to C#",
                    Top_Id = topic.Id
                };
                context.Courses.Add(course);
                context.SaveChanges();

                // 3️⃣ إضافة Department
                var dep = new Department
                {
                    Name = "Computer Science",
                    HiringDate = DateTime.Now
                };
                context.Departments.Add(dep);
                context.SaveChanges();

                // 4️⃣ إضافة Student مربوط بالـ Department
                var student = new Student
                {
                    FName = "Ali",
                    LName = "Hassan",
                    Address = "Cairo",
                    Age = 22,
                    Dep_Id = dep.Id
                };
                context.Students.Add(student);
                context.SaveChanges();

                // 5️⃣ ربط Student بالـ Course (جدول Many-to-Many)
                var sc = new Stud_Course
                {
                    stud_ID = student.Id,
                    Course_ID = course.Id,
                    Grade = 95
                };
                context.Stud_Courses.Add(sc);
                context.SaveChanges();

                // 6️⃣ استعلام: عرض كل الطلاب مع الكورسات بتاعتهم
                var students = context.Students
                    .Include(s => s.Stud_Courses)
                    .ThenInclude(sc => sc.Course)
                    .ToList();

                foreach (var s in students)
                {
                    Console.WriteLine($"{s.FName} {s.LName}:");
                    foreach (var c in s.Stud_Courses)
                    {
                        Console.WriteLine($"   - {c.Course.Name} (Grade: {c.Grade})");
                    }
                }
            }
        }
    }
}
