using System;

namespace Module03.Examples
{
    class IfElseExample
    {
        static void Main()
        {
            Console.WriteLine("=== IF/ELSE STATEMENTS ===\n");

            // ===== 1. BASIC IF STATEMENT =====
            Console.WriteLine("1. BASIC IF STATEMENT");
            Console.WriteLine(new string('-', 40));

            int age = 20;

            if (age >= 18)
            {
                Console.WriteLine("You are an adult.");
            }

            // Single line without braces (only one statement)
            if (age >= 18)
                Console.WriteLine("This also works for single statements");

            // ===== 2. IF-ELSE STATEMENT =====
            Console.WriteLine("\n2. IF-ELSE STATEMENT");
            Console.WriteLine(new string('-', 40));

            int temperature = 25;

            if (temperature > 30)
            {
                Console.WriteLine("It's hot! Stay hydrated.");
            }
            else
            {
                Console.WriteLine("It's not too hot. Enjoy your day!");
            }

            // ===== 3. IF-ELSE IF-ELSE LADDER =====
            Console.WriteLine("\n3. IF-ELSE IF-ELSE LADDER");
            Console.WriteLine(new string('-', 40));

            int score = 85;

            if (score >= 90)
            {
                Console.WriteLine("Grade: A");
            }
            else if (score >= 80)
            {
                Console.WriteLine("Grade: B");
            }
            else if (score >= 70)
            {
                Console.WriteLine("Grade: C");
            }
            else if (score >= 60)
            {
                Console.WriteLine("Grade: D");
            }
            else
            {
                Console.WriteLine("Grade: F");
            }

            // ===== 4. NESTED IF STATEMENTS =====
            Console.WriteLine("\n4. NESTED IF STATEMENTS");
            Console.WriteLine(new string('-', 40));

            bool isAuthenticated = true;
            string userRole = "admin";

            if (isAuthenticated)
            {
                Console.WriteLine("Welcome, user!");

                if (userRole == "admin")
                {
                    Console.WriteLine("You have full access to the system.");
                    Console.WriteLine("You can: create, read, update, delete");
                }
                else if (userRole == "editor")
                {
                    Console.WriteLine("You can edit content.");
                    Console.WriteLine("You cannot delete or manage users.");
                }
                else
                {
                    Console.WriteLine("You have read-only access.");
                    Console.WriteLine("You can only view content.");
                }
            }
            else
            {
                Console.WriteLine("Please log in to continue.");
            }

            // ===== 5. MULTIPLE CONDITIONS =====
            Console.WriteLine("\n5. MULTIPLE CONDITIONS");
            Console.WriteLine(new string('-', 40));

            int year = 2024;
            bool isLeapYear;

            // Method 1: Nested if
            if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0)
                    {
                        isLeapYear = true;
                    }
                    else
                    {
                        isLeapYear = false;
                    }
                }
                else
                {
                    isLeapYear = true;
                }
            }
            else
            {
                isLeapYear = false;
            }

            Console.WriteLine($"{year} is leap year: {isLeapYear}");

            // Method 2: Combined condition (better)
            isLeapYear = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
            Console.WriteLine($"(Combined condition) {year} is leap year: {isLeapYear}");

            // ===== 6. RANGE CHECKING =====
            Console.WriteLine("\n6. RANGE CHECKING");
            Console.WriteLine(new string('-', 40));

            int value = 42;

            // Check if within range
            if (value >= 0 && value <= 100)
            {
                Console.WriteLine($"{value} is between 0 and 100");
            }

            // Check if outside range
            if (value < 0 || value > 100)
            {
                Console.WriteLine($"{value} is outside 0-100 range");
            }

            // Multiple range checks
            int testScore = 75;

            if (testScore >= 90)
                Console.WriteLine("Excellent!");
            else if (testScore >= 80)
                Console.WriteLine("Very Good!");
            else if (testScore >= 70)
                Console.WriteLine("Good!");
            else if (testScore >= 60)
                Console.WriteLine("Passing");
            else
                Console.WriteLine("Need Improvement");

            // ===== 7. VALIDATION EXAMPLES =====
            Console.WriteLine("\n7. VALIDATION EXAMPLES");
            Console.WriteLine(new string('-', 40));

            // Input validation
            Console.Write("Enter a number between 1 and 10: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty!");
            }
            else if (!int.TryParse(input, out int number))
            {
                Console.WriteLine("Please enter a valid number!");
            }
            else if (number < 1 || number > 10)
            {
                Console.WriteLine("Number must be between 1 and 10!");
            }
            else
            {
                Console.WriteLine($"Valid input: {number}");
            }

            // ===== 8. GUARD CLAUSES =====
            Console.WriteLine("\n8. GUARD CLAUSES (Early Returns)");
            Console.WriteLine(new string('-', 40));

            ProcessOrder(null); // Test with null
            ProcessOrder(new Order { IsPaid = false, ItemsCount = 0 }); // Test with invalid

            // ===== 9. BOOLEAN FLAGS =====
            Console.WriteLine("\n9. BOOLEAN FLAGS");
            Console.WriteLine(new string('-', 40));

            bool isWeekend = true;
            bool isHoliday = false;
            bool hasWork = true;

            // Combine conditions
            bool canRelax = (isWeekend || isHoliday) && !hasWork;

            if (canRelax)
            {
                Console.WriteLine("Time to relax!");
            }
            else
            {
                Console.WriteLine("Time to work.");
            }

            // ===== 10. COMMON PITFALLS DEMONSTRATION =====
            Console.WriteLine("\n10. COMMON PITFALLS (What NOT to do)");
            Console.WriteLine(new string('-', 40));

            // Pitfall 1: Using = instead of ==
            int x = 5;
            // if (x = 10) // This would cause error or unexpected behavior!
            // {
            //     Console.WriteLine("This won't work as expected");
            // }

            // Pitfall 2: Forgetting braces
            if (x > 0)
                Console.WriteLine("This line is conditional");
                Console.WriteLine("This line ALWAYS runs! (Not in if block)");

            // Pitfall 3: Semicolon after if
            if (x > 0); // <-- This semicolon ends the if statement
            {
                Console.WriteLine("This ALWAYS runs because of the semicolon!");
            }

            // Pitfall 4: Wrong order in else-if
            int wrongScore = 95;
            if (wrongScore >= 60)
                Console.WriteLine("Pass (but this catches all passing grades)");
            else if (wrongScore >= 90)
                Console.WriteLine("A (never reaches here!)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void ProcessOrder(Order order)
        {
            // Guard clauses - check invalid conditions first
            if (order == null)
            {
                Console.WriteLine("Order is null - cannot process");
                return;
            }

            if (!order.IsPaid)
            {
                Console.WriteLine("Order not paid - cannot process");
                return;
            }

            if (order.ItemsCount == 0)
            {
                Console.WriteLine("Order has no items - cannot process");
                return;
            }

            // Main logic - only reaches here if all guards pass
            Console.WriteLine("Processing order... (all validations passed)");
        }
    }

    // Simple class for demonstration
    class Order
    {
        public bool IsPaid { get; set; }
        public int ItemsCount { get; set; }
    }
}