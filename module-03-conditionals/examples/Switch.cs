using System;

namespace Module03.Examples
{
    class SwitchExample
    {
        static void Main()
        {
            Console.WriteLine("=== SWITCH STATEMENTS ===\n");

            // ===== 1. BASIC SWITCH =====
            Console.WriteLine("1. BASIC SWITCH");
            Console.WriteLine(new string('-', 40));

            Console.Write("Enter a day number (1-7): ");
            int dayNum = int.Parse(Console.ReadLine());

            string dayName;
            switch (dayNum)
            {
                case 1:
                    dayName = "Monday";
                    break;
                case 2:
                    dayName = "Tuesday";
                    break;
                case 3:
                    dayName = "Wednesday";
                    break;
                case 4:
                    dayName = "Thursday";
                    break;
                case 5:
                    dayName = "Friday";
                    break;
                case 6:
                    dayName = "Saturday";
                    break;
                case 7:
                    dayName = "Sunday";
                    break;
                default:
                    dayName = "Invalid day";
                    break;
            }

            Console.WriteLine($"Day {dayNum}: {dayName}");

            // ===== 2. SWITCH WITH MULTIPLE CASES =====
            Console.WriteLine("\n2. SWITCH WITH MULTIPLE CASES");
            Console.WriteLine(new string('-', 40));

            Console.Write("Enter a month number (1-12): ");
            int month = int.Parse(Console.ReadLine());

            string season;
            switch (month)
            {
                case 12:
                case 1:
                case 2:
                    season = "Winter";
                    break;
                case 3:
                case 4:
                case 5:
                    season = "Spring";
                    break;
                case 6:
                case 7:
                case 8:
                    season = "Summer";
                    break;
                case 9:
                case 10:
                case 11:
                    season = "Fall";
                    break;
                default:
                    season = "Invalid month";
                    break;
            }

            Console.WriteLine($"Month {month} is in {season}");

            // ===== 3. SWITCH WITH STRINGS =====
            Console.WriteLine("\n3. SWITCH WITH STRINGS");
            Console.WriteLine(new string('-', 40));

            Console.Write("Enter a command (start/stop/pause/resume): ");
            string command = Console.ReadLine().ToLower();

            switch (command)
            {
                case "start":
                    Console.WriteLine("Starting process...");
                    break;
                case "stop":
                    Console.WriteLine("Stopping process...");
                    break;
                case "pause":
                    Console.WriteLine("Pausing process...");
                    break;
                case "resume":
                    Console.WriteLine("Resuming process...");
                    break;
                default:
                    Console.WriteLine($"Unknown command: {command}");
                    break;
            }

            // ===== 4. SWITCH WITH ENUMS =====
            Console.WriteLine("\n4. SWITCH WITH ENUMS");
            Console.WriteLine(new string('-', 40));

            TrafficLight light = TrafficLight.Green;

            switch (light)
            {
                case TrafficLight.Red:
                    Console.WriteLine("STOP!");
                    break;
                case TrafficLight.Yellow:
                    Console.WriteLine("CAUTION!");
                    break;
                case TrafficLight.Green:
                    Console.WriteLine("GO!");
                    break;
                default:
                    Console.WriteLine("Invalid light");
                    break;
            }

            // ===== 5. SWITCH EXPRESSIONS (C# 8.0+) =====
            Console.WriteLine("\n5. SWITCH EXPRESSIONS (Modern C#)");
            Console.WriteLine(new string('-', 40));

            int score = 85;
            
            // Traditional switch
            string grade1;
            switch (score / 10)
            {
                case 10:
                case 9:
                    grade1 = "A";
                    break;
                case 8:
                    grade1 = "B";
                    break;
                case 7:
                    grade1 = "C";
                    break;
                case 6:
                    grade1 = "D";
                    break;
                default:
                    grade1 = "F";
                    break;
            }

            // Switch expression (more concise)
            string grade2 = score switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"  // _ is the discard pattern (default)
            };

            Console.WriteLine($"Score: {score}");
            Console.WriteLine($"Traditional grade: {grade1}");
            Console.WriteLine($"Switch expression grade: {grade2}");

            // ===== 6. SWITCH WITH WHEN CLAUSE =====
            Console.WriteLine("\n6. SWITCH WITH WHEN CLAUSE (C# 7.0+)");
            Console.WriteLine(new string('-', 40));

            object obj = 42;

            switch (obj)
            {
                case int i when i > 0:
                    Console.WriteLine($"Positive integer: {i}");
                    break;
                case int i when i < 0:
                    Console.WriteLine($"Negative integer: {i}");
                    break;
                case int i:
                    Console.WriteLine($"Zero");
                    break;
                case string s:
                    Console.WriteLine($"String: {s}");
                    break;
                case null:
                    Console.WriteLine("Null value");
                    break;
                default:
                    Console.WriteLine($"Unknown type: {obj.GetType()}");
                    break;
            }

            // ===== 7. PATTERN MATCHING SWITCH =====
            Console.WriteLine("\n7. PATTERN MATCHING SWITCH");
            Console.WriteLine(new string('-', 40));

            object[] items = { 42, "Hello", 3.14, true, null, new Person("John", 25) };

            foreach (object item in items)
            {
                string description = item switch
                {
                    int i => $"Integer: {i}",
                    string s => $"String: {s}",
                    double d => $"Double: {d}",
                    bool b => $"Boolean: {b}",
                    Person p => $"Person: {p.Name}, {p.Age} years old",
                    null => "Null value",
                    _ => $"Unknown type: {item?.GetType()}"
                };
                
                Console.WriteLine(description);
            }

            // ===== 8. PRACTICAL EXAMPLE: CALCULATOR =====
            Console.WriteLine("\n8. PRACTICAL EXAMPLE: CALCULATOR");
            Console.WriteLine(new string('-', 40));

            Console.Write("Enter first number: ");
            double a = double.Parse(Console.ReadLine());
            
            Console.Write("Enter second number: ");
            double b = double.Parse(Console.ReadLine());
            
            Console.Write("Enter operation (+, -, *, /): ");
            string op = Console.ReadLine();

            double result = op switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" when b != 0 => a / b,
                "/" => double.NaN, // Division by zero
                _ => double.NaN     // Invalid operation
            };

            if (double.IsNaN(result))
            {
                Console.WriteLine("Invalid operation or division by zero");
            }
            else
            {
                Console.WriteLine($"{a} {op} {b} = {result}");
            }

            // ===== 9. SWITCH WITH TUPLES =====
            Console.WriteLine("\n9. SWITCH WITH TUPLES");
            Console.WriteLine(new string('-', 40));

            var point = (x: 5, y: 3);

            string quadrant = point switch
            {
                (0, 0) => "Origin",
                (0, _) => "On Y-axis",
                (_, 0) => "On X-axis",
                ( > 0, > 0) => "Quadrant I",
                ( < 0, > 0) => "Quadrant II",
                ( < 0, < 0) => "Quadrant III",
                ( > 0, < 0) => "Quadrant IV",
                _ => "Unknown"
            };

            Console.WriteLine($"Point ({point.x}, {point.y}) is at: {quadrant}");

            // ===== 10. PERFORMANCE COMPARISON =====
            Console.WriteLine("\n10. WHEN TO USE SWITCH VS IF-ELSE");
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("Use SWITCH when:");
            Console.WriteLine("  • Comparing a single variable against many constants");
            Console.WriteLine("  • Working with enums");
            Console.WriteLine("  • You have 3+ cases (switch can be optimized)");
            Console.WriteLine("  • Using pattern matching (C# 7+)");
            
            Console.WriteLine("\nUse IF-ELSE when:");
            Console.WriteLine("  • Testing complex conditions (ranges, combinations)");
            Console.WriteLine("  • Conditions are not simple equality checks");
            Console.WriteLine("  • You have only 1-2 conditions");
            Console.WriteLine("  • Using boolean logic (&&, ||)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    enum TrafficLight
    {
        Red,
        Yellow,
        Green
    }

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
