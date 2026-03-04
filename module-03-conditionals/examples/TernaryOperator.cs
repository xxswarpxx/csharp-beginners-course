using System;

namespace Module03.Examples
{
    class TernaryOperatorExample
    {
        static void Main()
        {
            Console.WriteLine("=== TERNARY OPERATOR (? :) ===\n");
            Console.WriteLine("Syntax: condition ? value_if_true : value_if_false\n");

            // ===== 1. BASIC TERNARY =====
            Console.WriteLine("1. BASIC TERNARY");
            Console.WriteLine(new string('-', 40));

            int age = 20;
            string status = age >= 18 ? "Adult" : "Minor";
            Console.WriteLine($"Age {age}: {status}");

            age = 15;
            status = age >= 18 ? "Adult" : "Minor";
            Console.WriteLine($"Age {age}: {status}");

            // ===== 2. TERNARY FOR ASSIGNMENT =====
            Console.WriteLine("\n2. TERNARY FOR ASSIGNMENT");
            Console.WriteLine(new string('-', 40));

            int x = 10, y = 20;
            int max = x > y ? x : y;
            Console.WriteLine($"Max of {x} and {y} is {max}");

            int min = x < y ? x : y;
            Console.WriteLine($"Min of {x} and {y} is {min}");

            // ===== 3. TERNARY WITH DIFFERENT TYPES =====
            Console.WriteLine("\n3. TERNARY WITH DIFFERENT TYPES");
            Console.WriteLine(new string('-', 40));

            bool isRaining = true;
            string activity = isRaining ? "Read a book" : "Go for a walk";
            Console.WriteLine($"Weather: {(isRaining ? "Rainy" : "Sunny")}");
            Console.WriteLine($"Activity: {activity}");

            int temperature = 25;
            string weather = temperature > 30 ? "Hot" :
                             temperature > 20 ? "Warm" :
                             temperature > 10 ? "Cool" : "Cold";
            Console.WriteLine($"Temperature {temperature}°C: {weather}");

            // ===== 4. TERNARY IN CONSOLE.WRITELINE =====
            Console.WriteLine("\n4. TERNARY IN CONSOLE.WRITELINE");
            Console.WriteLine(new string('-', 40));

            int number = 7;
            Console.WriteLine($"{number} is {(number % 2 == 0 ? "even" : "odd")}");

            int year = 2024;
            Console.WriteLine($"{year} is {(DateTime.IsLeapYear(year) ? "a leap year" : "not a leap year")}");

            // ===== 5. NESTED TERNARY OPERATORS =====
            Console.WriteLine("\n5. NESTED TERNARY OPERATORS");
            Console.WriteLine(new string('-', 40));

            int score = 85;
            
            // Nested ternary (use sparingly!)
            string grade = score >= 90 ? "A" :
                          score >= 80 ? "B" :
                          score >= 70 ? "C" :
                          score >= 60 ? "D" : "F";
            
            Console.WriteLine($"Score {score}: Grade {grade}");

            // Equivalent if-else (more readable for complex logic)
            string grade2;
            if (score >= 90)
                grade2 = "A";
            else if (score >= 80)
                grade2 = "B";
            else if (score >= 70)
                grade2 = "C";
            else if (score >= 60)
                grade2 = "D";
            else
                grade2 = "F";

            Console.WriteLine($"Score {score}: Grade {grade2} (if-else)");

            // ===== 6. TERNARY FOR NULL CHECKING =====
            Console.WriteLine("\n6. TERNARY FOR NULL CHECKING");
            Console.WriteLine(new string('-', 40));

            string name = null;
            string displayName = name != null ? name : "Unknown";
            Console.WriteLine($"Name: {displayName}");

            name = "John";
            displayName = name != null ? name : "Unknown";
            Console.WriteLine($"Name: {displayName}");

            // Modern C#: null-coalescing operator (??)
            string modernDisplay = name ?? "Unknown";
            Console.WriteLine($"Using ?? operator: {modernDisplay}");

            // ===== 7. TERNARY FOR BOOLEAN CONVERSION =====
            Console.WriteLine("\n7. TERNARY FOR BOOLEAN CONVERSION");
            Console.WriteLine(new string('-', 40));

            bool isLoggedIn = true;
            string message = isLoggedIn ? "Welcome back!" : "Please log in";
            Console.WriteLine(message);

            // Converting bool to yes/no
            bool isAvailable = true;
            string availability = isAvailable ? "Yes" : "No";
            Console.WriteLine($"Is available: {availability}");

            // ===== 8. TERNARY IN EXPRESSIONS =====
            Console.WriteLine("\n8. TERNARY IN EXPRESSIONS");
            Console.WriteLine(new string('-', 40));

            int a = 5, b = 10;
            
            // Use ternary in calculations
            int result = (a > b ? a : b) * 2;
            Console.WriteLine($"Double the larger number: {result}");

            // Ternary with method calls
            string input = "123";
            int parsedValue = int.TryParse(input, out int value) ? value : 0;
            Console.WriteLine($"Parsed value: {parsedValue}");

            // ===== 9. TERNARY FOR DEFAULT VALUES =====
            Console.WriteLine("\n9. TERNARY FOR DEFAULT VALUES");
            Console.WriteLine(new string('-', 40));

            int? nullableAge = null;
            int actualAge = nullableAge.HasValue ? nullableAge.Value : 18;
            Console.WriteLine($"Age: {actualAge}");

            // Multiple defaults
            string userInput = "";
            string result2 = string.IsNullOrEmpty(userInput) ? "Default value" : userInput;
            Console.WriteLine($"Input: {result2}");

            // ===== 10. PRACTICAL EXAMPLES =====
            Console.WriteLine("\n10. PRACTICAL EXAMPLES");
            Console.WriteLine(new string('-', 40));

            // Example 1: Price with discount
            decimal price = 100m;
            bool isMember = true;
            decimal finalPrice = isMember ? price * 0.9m : price;
            Console.WriteLine($"Price: {price:C}, Member: {isMember}, Final: {finalPrice:C}");

            // Example 2: Shipping cost
            decimal orderTotal = 75m;
            decimal shipping = orderTotal > 50 ? 0 : 5.99m;
            Console.WriteLine($"Order: {orderTotal:C}, Shipping: {shipping:C}");

            // Example 3: Access level
            string role = "admin";
            string accessLevel = role == "admin" ? "Full" :
                                role == "editor" ? "Edit" :
                                role == "viewer" ? "View" : "None";
            Console.WriteLine($"Role: {role}, Access: {accessLevel}");

            // Example 4: Form validation
            string email = "user@example.com";
            bool isValidEmail = email.Contains("@") && email.Contains(".");
            string validationMessage = isValidEmail ? "Valid email" : "Invalid email";
            Console.WriteLine($"Email: {email} - {validationMessage}");

            // ===== 11. WHEN TO USE TERNARY =====
            Console.WriteLine("\n11. WHEN TO USE TERNARY OPERATOR");
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("✅ GOOD uses:");
            Console.WriteLine("  • Simple assignment based on condition");
            Console.WriteLine("  • Inline in Console.WriteLine");
            Console.WriteLine("  • Setting default values");
            Console.WriteLine("  • Simple binary choices");

            Console.WriteLine("\n❌ BAD uses:");
            Console.WriteLine("  • Complex nested ternaries (hard to read)");
            Console.WriteLine("  • Side effects (method calls with side effects)");
            Console.WriteLine("  • When if-else is clearer");
            Console.WriteLine("  • More than 2-3 nested levels");

            // ===== 12. COMPARISON: IF-ELSE VS TERNARY =====
            Console.WriteLine("\n12. IF-ELSE VS TERNARY COMPARISON");
            Console.WriteLine(new string('-', 40));

            int testScore = 75;

            // If-else version
            string result3;
            if (testScore >= 60)
                result3 = "Pass";
            else
                result3 = "Fail";
            Console.WriteLine($"If-else: {result3}");

            // Ternary version
            string result4 = testScore >= 60 ? "Pass" : "Fail";
            Console.WriteLine($"Ternary: {result4}");

            // When ternary is better: simple conditions
            // When if-else is better: complex logic, multiple statements

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}