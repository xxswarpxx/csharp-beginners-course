using System;
using System.Collections.Generic;
using System.Linq;

namespace Module05.Examples
{
    class LINQBasicsExample
    {
        static void Main()
        {
            Console.WriteLine("=== LINQ BASICS (Language Integrated Query) ===\n");
            Console.WriteLine("LINQ provides query capabilities directly in C#.\n");

            // Sample data
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            List<string> names = new List<string> { "Alice", "Bob", "Charlie", "David", "Eve", "Frank" };
            List<Student> students = GetSampleStudents();

            // ===== 1. FILTERING (WHERE) =====
            Console.WriteLine("1. FILTERING - Where()");
            Console.WriteLine(new string('-', 60));

            // Query syntax
            var evenNumbers = from n in numbers
                              where n % 2 == 0
                              select n;
            Console.WriteLine($"Even numbers (query syntax): [{string.Join(", ", evenNumbers)}]");

            // Method syntax
            var oddNumbers = numbers.Where(n => n % 2 != 0);
            Console.WriteLine($"Odd numbers (method syntax): [{string.Join(", ", oddNumbers)}]");

            // Multiple conditions
            var specificRange = numbers.Where(n => n > 3 && n < 8);
            Console.WriteLine($"Numbers between 3 and 8: [{string.Join(", ", specificRange)}]");

            // Filtering objects
            var adults = students.Where(s => s.Age >= 18);
            Console.WriteLine($"\nAdult students:");
            foreach (var s in adults)
                Console.WriteLine($"  {s.Name}, {s.Age}");

            // ===== 2. PROJECTION (SELECT) =====
            Console.WriteLine("\n2. PROJECTION - Select()");
            Console.WriteLine(new string('-', 60));

            // Select single property
            var studentNames = students.Select(s => s.Name);
            Console.WriteLine($"Student names: [{string.Join(", ", studentNames)}]");

            // Transform data
            var squares = numbers.Select(n => n * n);
            Console.WriteLine($"Squares: [{string.Join(", ", squares)}]");

            // Select with index
            var indexed = numbers.Select((n, i) => $"Index {i}: {n}");
            Console.WriteLine("\nWith index:");
            foreach (var item in indexed.Take(5))
                Console.WriteLine($"  {item}");

            // Anonymous types
            var studentInfo = students.Select(s => new { 
                s.Name, 
                s.Age,
                IsAdult = s.Age >= 18
            });
            Console.WriteLine("\nAnonymous types:");
            foreach (var info in studentInfo)
                Console.WriteLine($"  {info.Name}: {info.Age} (Adult: {info.IsAdult})");

            // ===== 3. SORTING (ORDERBY) =====
            Console.WriteLine("\n3. SORTING - OrderBy(), ThenBy()");
            Console.WriteLine(new string('-', 60));

            // Simple sort
            var sortedAsc = numbers.OrderBy(n => n);
            Console.WriteLine($"Ascending: [{string.Join(", ", sortedAsc)}]");

            var sortedDesc = numbers.OrderByDescending(n => n);
            Console.WriteLine($"Descending: [{string.Join(", ", sortedDesc)}]");

            // Sort strings
            var sortedNames = names.OrderBy(n => n);
            Console.WriteLine($"\nNames sorted: [{string.Join(", ", sortedNames)}]");

            // Sort by multiple criteria
            var sortedStudents = students
                .OrderBy(s => s.Age)
                .ThenBy(s => s.Name);
            
            Console.WriteLine("\nStudents sorted by age, then name:");
            foreach (var s in sortedStudents)
                Console.WriteLine($"  {s.Name}, {s.Age} ({s.Major})");

            // ===== 4. AGGREGATION =====
            Console.WriteLine("\n4. AGGREGATION - Count(), Sum(), Average(), etc.");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine($"Count: {numbers.Count()}");
            Console.WriteLine($"Sum: {numbers.Sum()}");
            Console.WriteLine($"Average: {numbers.Average():F2}");
            Console.WriteLine($"Min: {numbers.Min()}");
            Console.WriteLine($"Max: {numbers.Max()}");

            // Conditional count
            int evenCount = numbers.Count(n => n % 2 == 0);
            Console.WriteLine($"\nEven numbers count: {evenCount}");

            // Sum with condition
            int sumOfEvens = numbers.Where(n => n % 2 == 0).Sum();
            Console.WriteLine($"Sum of evens: {sumOfEvens}");

            // Aggregate (custom aggregation)
            string concatenated = names.Aggregate((a, b) => a + ", " + b);
            Console.WriteLine($"\nAggregate (concat): {concatenated}");

            // ===== 5. ELEMENT OPERATORS =====
            Console.WriteLine("\n5. ELEMENT OPERATORS - First(), Last(), Single()");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine($"First: {numbers.First()}");
            Console.WriteLine($"Last: {numbers.Last()}");
            Console.WriteLine($"First with condition: {numbers.First(n => n > 5)}");
            Console.WriteLine($"Last with condition: {numbers.Last(n => n < 5)}");

            // Safe versions with default
            Console.WriteLine($"FirstOrDefault (empty): {new List<int>().FirstOrDefault()}");
            Console.WriteLine($"FirstOrDefault with condition: {numbers.FirstOrDefault(n => n > 100, -1)}");

            // Element at
            Console.WriteLine($"Element at index 3: {numbers.ElementAt(3)}");
            Console.WriteLine($"Element at index 20 (default): {numbers.ElementAtOrDefault(20)}");

            // ===== 6. SET OPERATIONS =====
            Console.WriteLine("\n6. SET OPERATIONS - Distinct(), Union(), Intersect(), Except()");
            Console.WriteLine(new string('-', 60));

            int[] withDuplicates = { 1, 2, 2, 3, 3, 3, 4, 4, 4, 4, 5 };
            Console.WriteLine($"With duplicates: [{string.Join(", ", withDuplicates)}]");
            
            var distinct = withDuplicates.Distinct();
            Console.WriteLine($"Distinct: [{string.Join(", ", distinct)}]");

            int[] setA = { 1, 2, 3, 4, 5 };
            int[] setB = { 4, 5, 6, 7, 8 };

            Console.WriteLine($"\nSet A: [{string.Join(", ", setA)}]");
            Console.WriteLine($"Set B: [{string.Join(", ", setB)}]");

            var union = setA.Union(setB);
            Console.WriteLine($"Union (all unique): [{string.Join(", ", union)}]");

            var intersect = setA.Intersect(setB);
            Console.WriteLine($"Intersect (in both): [{string.Join(", ", intersect)}]");

            var except = setA.Except(setB);
            Console.WriteLine($"Except (in A but not B): [{string.Join(", ", except)}]");

            // ===== 7. QUANTIFIERS =====
            Console.WriteLine("\n7. QUANTIFIERS - Any(), All(), Contains()");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine($"Any > 5: {numbers.Any(n => n > 5)}");
            Console.WriteLine($"Any > 100: {numbers.Any(n => n > 100)}");
            Console.WriteLine($"All > 0: {numbers.All(n => n > 0)}");
            Console.WriteLine($"All < 100: {numbers.All(n => n < 100)}");
            Console.WriteLine($"Contains 5: {numbers.Contains(5)}");
            Console.WriteLine($"Contains 99: {numbers.Contains(99)}");

            // ===== 8. PARTITIONING =====
            Console.WriteLine("\n8. PARTITIONING - Take(), Skip(), TakeWhile(), SkipWhile()");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine($"First 3: [{string.Join(", ", numbers.Take(3))}]");
            Console.WriteLine($"Skip first 3: [{string.Join(", ", numbers.Skip(3))}]");
            Console.WriteLine($"Take last 3: [{string.Join(", ", numbers.TakeLast(3))}]");
            Console.WriteLine($"Skip last 3: [{string.Join(", ", numbers.SkipLast(3))}]");

            // TakeWhile
            var takeWhile = numbers.TakeWhile(n => n < 5);
            Console.WriteLine($"TakeWhile < 5: [{string.Join(", ", takeWhile)}]");

            var skipWhile = numbers.SkipWhile(n => n < 5);
            Console.WriteLine($"SkipWhile < 5: [{string.Join(", ", skipWhile)}]");

            // ===== 9. GROUPING =====
            Console.WriteLine("\n9. GROUPING - GroupBy()");
            Console.WriteLine(new string('-', 60));

            // Group by age
            var ageGroups = students.GroupBy(s => s.Age);

            Console.WriteLine("Students grouped by age:");
            foreach (var group in ageGroups.OrderBy(g => g.Key))
            {
                Console.WriteLine($"  Age {group.Key}: {group.Count()} student(s)");
                foreach (var student in group)
                    Console.WriteLine($"    {student.Name}");
            }

            // Group by major
            var majorGroups = students.GroupBy(s => s.Major);
            
            Console.WriteLine("\nStudents grouped by major:");
            foreach (var group in majorGroups)
            {
                Console.WriteLine($"  {group.Key}: {group.Count()} students");
                Console.WriteLine($"    Average age: {group.Average(s => s.Age):F1}");
            }

            // ===== 10. JOINING =====
            Console.WriteLine("\n10. JOINING - Join()");
            Console.WriteLine(new string('-', 60));

            var courses = new List<Course>
            {
                new Course(1, "Math"),
                new Course(2, "Physics"),
                new Course(3, "Chemistry"),
                new Course(4, "Biology")
            };

            var enrollments = new List<Enrollment>
            {
                new Enrollment(1, 101),
                new Enrollment(1, 102),
                new Enrollment(2, 101),
                new Enrollment(3, 103)
            };

            var query = from student in students
                        join enrollment in enrollments on student.Id equals enrollment.StudentId
                        join course in courses on enrollment.CourseId equals course.Id
                        select new { student.Name, course.CourseName };

            Console.WriteLine("Student enrollments:");
            foreach (var item in query)
                Console.WriteLine($"  {item.Name} enrolled in {item.CourseName}");

            // ===== 11. COMPLEX QUERIES =====
            Console.WriteLine("\n11. COMPLEX QUERIES");
            Console.WriteLine(new string('-', 60));

            // Students above average age in each major
            var result = students
                .GroupBy(s => s.Major)
                .Select(g => new
                {
                    Major = g.Key,
                    AverageAge = g.Average(s => s.Age),
                    AboveAverage = g.Where(s => s.Age > g.Average(a => a.Age))
                                    .Select(s => s.Name)
                });

            Console.WriteLine("Students above average age in their major:");
            foreach (var item in result)
            {
                Console.WriteLine($"  {item.Major} (avg age: {item.AverageAge:F1})");
                foreach (var name in item.AboveAverage)
                    Console.WriteLine($"    {name}");
            }

            // Top student in each major
            var topStudents = students
                .GroupBy(s => s.Major)
                .Select(g => g.OrderByDescending(s => s.Grade).First());

            Console.WriteLine("\nTop student in each major:");
            foreach (var s in topStudents)
                Console.WriteLine($"  {s.Name} ({s.Major}) - Grade: {s.Grade}");

            // ===== 12. PERFORMANCE TIPS =====
            Console.WriteLine("\n12. PERFORMANCE TIPS");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine("✓ LINQ queries are deferred - they execute when iterated");
            Console.WriteLine("✓ Use ToList()/ToArray() to cache results");
            Console.WriteLine("✓ Order Where clauses - put most restrictive first");
            Console.WriteLine("✓ Use Any() instead of Count() > 0 for existence");
            Console.WriteLine("✓ Consider performance for large datasets");

            // Deferred execution demo
            var deferred = numbers.Where(n => n > 5);
            Console.WriteLine("\nDeferred execution demo:");
            Console.WriteLine("Query defined but not executed yet");
            
            numbers.Add(11);
            numbers.Add(12);
            Console.WriteLine($"After adding numbers: [{string.Join(", ", deferred)}]");
        }

        static List<Student> GetSampleStudents()
        {
            return new List<Student>
            {
                new Student(101, "Alice", 20, "Computer Science", 92),
                new Student(102, "Bob", 22, "Mathematics", 85),
                new Student(103, "Charlie", 19, "Computer Science", 88),
                new Student(104, "David", 21, "Physics", 91),
                new Student(105, "Eve", 23, "Mathematics", 79),
                new Student(106, "Frank", 20, "Physics", 86),
                new Student(107, "Grace", 22, "Computer Science", 95),
                new Student(108, "Henry", 21, "Chemistry", 83),
                new Student(109, "Ivy", 20, "Chemistry", 89),
                new Student(110, "Jack", 23, "Biology", 77)
            };
        }
    }

    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }
        public int Grade { get; set; }

        public Student(int id, string name, int age, string major, int grade)
        {
            Id = id;
            Name = name;
            Age = age;
            Major = major;
            Grade = grade;
        }
    }

    class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }

        public Course(int id, string name)
        {
            Id = id;
            CourseName = name;
        }
    }

    class Enrollment
    {
        public int CourseId { get; set; }
        public int StudentId { get; set; }

        public Enrollment(int courseId, int studentId)
        {
            CourseId = courseId;
            StudentId = studentId;
        }
    }
}