using System;

namespace Module02.Examples
{
    class VariablesExample
    {
        static void Main()
        {
            Console.WriteLine("=== VARIABLES IN C# ===\n");

            // ===== DECLARATION AND INITIALIZATION =====
            Console.WriteLine("1. DECLARATION AND INITIALIZATION");
            
            // Declaration only
            int age;
            string name;
            double salary;

            // Assignment
            age = 25;
            name = "John Doe";
            salary = 50000.50;

            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Salary: {salary:C}");

            // Declaration + initialization together
            int count = 100;
            string message = "Hello, World!";
            bool isActive = true;

            Console.WriteLine($"\nCount: {count}");
            Console.WriteLine($"Message: {message}");
            Console.WriteLine($"Is Active: {isActive}");

            // ===== MULTIPLE VARIABLES =====
            Console.WriteLine("\n2. MULTIPLE VARIABLES");

            // Same type, multiple variables
            int x = 5, y = 10, z = 15;
            Console.WriteLine($"x={x}, y={y}, z={z}");

            // Different types (separate lines for clarity)
            int id = 1;
            string product = "Laptop";
            double price = 999.99;
            bool inStock = true;

            Console.WriteLine($"Product {id}: {product}, Price: {price:C}, In Stock: {inStock}");

            // ===== VARIABLE REASSIGNMENT =====
            Console.WriteLine("\n3. VARIABLE REASSIGNMENT");

            int counter = 0;
            Console.WriteLine($"Initial: {counter}");

            counter = 5;
            Console.WriteLine($"After first assignment: {counter}");

            counter = counter + 3;
            Console.WriteLine($"After adding 3: {counter}");

            counter = 100;
            Console.WriteLine($"Final value: {counter}");

            // ===== USING VAR FOR TYPE INFERENCE =====
            Console.WriteLine("\n4. USING 'var' FOR TYPE INFERENCE");

            var city = "New York";        // string
            var population = 8_400_000;   // int
            var area = 783.8;              // double
            var isCapital = false;         // bool

            Console.WriteLine($"City: {city} (Type: {city.GetType()})");
            Console.WriteLine($"Population: {population} (Type: {population.GetType()})");
            Console.WriteLine($"Area: {area} sq km (Type: {area.GetType()})");
            Console.WriteLine($"Is Capital: {isCapital} (Type: {isCapital.GetType()})");

            // ===== CONSTANTS =====
            Console.WriteLine("\n5. CONSTANTS (values that never change)");

            const double PI = 3.14159;
            const int DAYS_IN_WEEK = 7;
            const string COMPANY_NAME = "TechCorp";

            Console.WriteLine($"PI: {PI}");
            Console.WriteLine($"Days in week: {DAYS_IN_WEEK}");
            Console.WriteLine($"Company: {COMPANY_NAME}");

            // The following line would cause an error:
            // PI = 3.14; // ERROR! Cannot modify a constant

            // ===== VARIABLE SCOPE DEMONSTRATION =====
            Console.WriteLine("\n6. VARIABLE SCOPE");

            int outerScope = 100;  // Available throughout Main method
            Console.WriteLine($"Outer scope variable: {outerScope}");

            if (true)
            {
                int innerScope = 200;  // Only available inside this block
                Console.WriteLine($"  Inside block - outer: {outerScope}");
                Console.WriteLine($"  Inside block - inner: {innerScope}");
                outerScope = 300;  // Can modify outer variable
            }

            // Console.WriteLine(innerScope); // ERROR! innerScope doesn't exist here
            Console.WriteLine($"After block - outer: {outerScope}");

            // ===== NULLABLE VARIABLES =====
            Console.WriteLine("\n7. NULLABLE VARIABLES");

            // Reference types can be null by default
            string nullableString = null;
            Console.WriteLine($"Nullable string: {nullableString ?? "null"}");

            // Value types need ? to be nullable
            int? nullableInt = null;
            Console.WriteLine($"Nullable int: {nullableInt ?? 0}");

            nullableInt = 42;
            Console.WriteLine($"Nullable int after assignment: {nullableInt}");

            // ===== PRACTICAL EXAMPLE: STUDENT GRADES =====
            Console.WriteLine("\n8. PRACTICAL EXAMPLE: STUDENT GRADES");

            // Variables for a student
            string studentName = "Alice Johnson";
            int studentId = 12345;
            double exam1 = 85.5;
            double exam2 = 92.0;
            double exam3 = 78.5;
            const double PASSING_GRADE = 60.0;

            // Calculate average
            double average = (exam1 + exam2 + exam3) / 3;
            bool passed = average >= PASSING_GRADE;

            // Display results
            Console.WriteLine($"Student: {studentName} (ID: {studentId})");
            Console.WriteLine($"Exam 1: {exam1:F1}");
            Console.WriteLine($"Exam 2: {exam2:F1}");
            Console.WriteLine($"Exam 3: {exam3:F1}");
            Console.WriteLine($"Average: {average:F1}");
            Console.WriteLine($"Passed: {passed}");

            // ===== VARIABLE NAMING DEMONSTRATION =====
            Console.WriteLine("\n9. VARIABLE NAMING CONVENTIONS");

            // Good variable names (descriptive)
            int numberOfStudents = 30;
            double averageTemperature = 23.5;
            bool isWeekend = false;

            // Bad variable names (avoid these)
            int a = 30;        // What is 'a'?
            double b = 23.5;   // What is 'b'?
            bool c = false;    // What is 'c'?

            Console.WriteLine($"Good: numberOfStudents = {numberOfStudents}");
            Console.WriteLine($"Bad: a = {a} (not descriptive)");

            // Camel case convention
            int studentAge = 20;
            string firstName = "Jane";
            bool hasGraduated = false;

            Console.WriteLine($"\nCamel case examples:");
            Console.WriteLine($"studentAge: {studentAge}");
            Console.WriteLine($"firstName: {firstName}");
            Console.WriteLine($"hasGraduated: {hasGraduated}");

            // ===== TYPE DISPLAY =====
            Console.WriteLine("\n10. CHECKING VARIABLE TYPES");

            object[] variables = { 42, 3.14, "Hello", true, 'A', 123.45m };
            
            foreach (var item in variables)
            {
                Console.WriteLine($"Value: {item,-10} Type: {item.GetType().Name}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
