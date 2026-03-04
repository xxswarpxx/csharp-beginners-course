# Module 03: Conditionals - Solutions

## Solution 1: Even or Odd?

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EVEN OR ODD CHECKER ===\n");

        // Basic solution
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine($"{number} is even.");
        }
        else
        {
            Console.WriteLine($"{number} is odd.");
        }

        // Enhanced solution with validation
        Console.WriteLine("\n--- Enhanced Version ---");
        Console.Write("Enter a number: ");
        
        if (int.TryParse(Console.ReadLine(), out int validNumber))
        {
            string parity = validNumber % 2 == 0 ? "even" : "odd";
            Console.WriteLine($"{validNumber} is {parity}.");
            
            // Bonus: Show if it's divisible by other numbers
            if (validNumber % 3 == 0)
                Console.WriteLine($"It's also divisible by 3!");
            if (validNumber % 5 == 0)
                Console.WriteLine($"It's also divisible by 5!");
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }
}
```

## Solution 2: Age Classifier

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== AGE CLASSIFIER ===\n");

        Console.Write("Enter your age: ");
        
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            string category;
            
            if (age < 0)
            {
                category = "Invalid age";
            }
            else if (age <= 12)
            {
                category = "Child";
            }
            else if (age <= 19)
            {
                category = "Teenager";
            }
            else if (age <= 64)
            {
                category = "Adult";
            }
            else
            {
                category = "Senior";
            }
            
            Console.WriteLine($"You are a {category}.");
            
            // Bonus: Life stage details
            Console.WriteLine("\n--- Life Stage Details ---");
            if (age < 2)
                Console.WriteLine("Infant");
            else if (age < 5)
                Console.WriteLine("Toddler");
            else if (age < 13)
                Console.WriteLine("Child");
            else if (age < 20)
                Console.WriteLine("Adolescent");
            else if (age < 30)
                Console.WriteLine("Young Adult");
            else if (age < 50)
                Console.WriteLine("Middle Aged");
            else if (age < 70)
                Console.WriteLine("Senior");
            else
                Console.WriteLine("Elderly");
        }
        else
        {
            Console.WriteLine("Invalid age!");
        }
    }
}
```

## Solution 3: Grade Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GRADE CALCULATOR ===\n");

        Console.Write("Enter your grade (0-100): ");
        
        if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
        {
            // Basic letter grade
            string letterGrade;
            
            if (grade >= 90)
                letterGrade = "A";
            else if (grade >= 80)
                letterGrade = "B";
            else if (grade >= 70)
                letterGrade = "C";
            else if (grade >= 60)
                letterGrade = "D";
            else
                letterGrade = "F";
            
            Console.WriteLine($"Your grade: {letterGrade}");
            
            // Bonus: Add + and - modifiers
            Console.WriteLine("\n--- Detailed Grade ---");
            
            string detailedGrade;
            
            if (grade >= 97)
                detailedGrade = "A+";
            else if (grade >= 93)
                detailedGrade = "A";
            else if (grade >= 90)
                detailedGrade = "A-";
            else if (grade >= 87)
                detailedGrade = "B+";
            else if (grade >= 83)
                detailedGrade = "B";
            else if (grade >= 80)
                detailedGrade = "B-";
            else if (grade >= 77)
                detailedGrade = "C+";
            else if (grade >= 73)
                detailedGrade = "C";
            else if (grade >= 70)
                detailedGrade = "C-";
            else if (grade >= 67)
                detailedGrade = "D+";
            else if (grade >= 63)
                detailedGrade = "D";
            else if (grade >= 60)
                detailedGrade = "D-";
            else
                detailedGrade = "F";
            
            Console.WriteLine($"Detailed grade: {detailedGrade}");
            
            // Bonus: GPA calculation
            double gpa = grade switch
            {
                >= 90 => 4.0,
                >= 80 => 3.0,
                >= 70 => 2.0,
                >= 60 => 1.0,
                _ => 0.0
            };
            
            Console.WriteLine($"GPA: {gpa:F1}");
            
            // Bonus: Pass/Fail with additional info
            if (grade >= 60)
            {
                Console.WriteLine("Status: PASS");
                if (grade >= 70)
                    Console.WriteLine("Congratulations! You passed with a good grade.");
                else
                    Console.WriteLine("You passed, but could improve.");
            }
            else
            {
                Console.WriteLine("Status: FAIL");
                int pointsNeeded = 60 - grade;
                Console.WriteLine($"You needed {pointsNeeded} more points to pass.");
            }
        }
        else
        {
            Console.WriteLine("Invalid grade! Please enter a number between 0 and 100.");
        }
    }
}
```

## Solution 4: Leap Year Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== LEAP YEAR CALCULATOR ===\n");

        Console.Write("Enter year: ");
        
        if (int.TryParse(Console.ReadLine(), out int year) && year > 0)
        {
            // Method 1: Step-by-step logic
            bool isLeapYear = false;
            
            if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0)
                    {
                        isLeapYear = true;  // Divisible by 400
                    }
                    else
                    {
                        isLeapYear = false; // Divisible by 100 but not 400
                    }
                }
                else
                {
                    isLeapYear = true;      // Divisible by 4 but not 100
                }
            }
            
            Console.WriteLine($"{year} is {(isLeapYear ? "a leap year" : "not a leap year")}!");
            
            // Method 2: Single condition (more advanced)
            bool isLeapYear2 = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
            Console.WriteLine($"(Check 2) {year} is {(isLeapYear2 ? "a leap year" : "not a leap year")}!");
            
            // Bonus: Use DateTime.IsLeapYear
            bool isLeapYear3 = DateTime.IsLeapYear(year);
            Console.WriteLine($"(DateTime check) {year} is {(isLeapYear3 ? "a leap year" : "not a leap year")}!");
            
            // Bonus: Next 5 leap years
            if (!isLeapYear)
            {
                Console.WriteLine("\nNext 5 leap years:");
                int count = 0;
                int checkYear = year + 1;
                
                while (count < 5)
                {
                    if (DateTime.IsLeapYear(checkYear))
                    {
                        Console.WriteLine($"  {checkYear}");
                        count++;
                    }
                    checkYear++;
                }
            }
            
            // Bonus: Days in February
            int daysInFeb = isLeapYear ? 29 : 28;
            Console.WriteLine($"\nFebruary {year} has {daysInFeb} days.");
        }
        else
        {
            Console.WriteLine("Invalid year!");
        }
    }
}
```

## Solution 5: Simple Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SIMPLE CALCULATOR ===\n");

        // Get first number
        Console.Write("Enter first number: ");
        if (!double.TryParse(Console.ReadLine(), out double num1))
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        // Get second number
        Console.Write("Enter second number: ");
        if (!double.TryParse(Console.ReadLine(), out double num2))
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        // Get operation
        Console.Write("Enter operation (+, -, *, /): ");
        string operation = Console.ReadLine();

        // Perform calculation
        double result = 0;
        bool validOperation = true;
        string errorMessage = "";

        switch (operation)
        {
            case "+":
                result = num1 + num2;
                break;
            case "-":
                result = num1 - num2;
                break;
            case "*":
                result = num1 * num2;
                break;
            case "/":
                if (num2 == 0)
                {
                    validOperation = false;
                    errorMessage = "Error: Cannot divide by zero!";
                }
                else
                {
                    result = num1 / num2;
                }
                break;
            default:
                validOperation = false;
                errorMessage = "Error: Invalid operation!";
                break;
        }

        // Display result
        if (validOperation)
        {
            Console.WriteLine($"\n{num1} {operation} {num2} = {result}");
            
            // Bonus: Show remainder for division
            if (operation == "/" && num1 % num2 != 0)
            {
                double remainder = num1 % num2;
                Console.WriteLine($"Remainder: {remainder}");
            }
        }
        else
        {
            Console.WriteLine(errorMessage);
        }

        // Bonus: Advanced calculator with more operations
        Console.WriteLine("\n--- Advanced Calculator ---");
        Console.WriteLine("More operations available:");
        Console.WriteLine("^ - power");
        Console.WriteLine("% - modulo");
        Console.WriteLine("√ - square root (first number only)");
        
        Console.Write("\nChoose operation: ");
        string advOp = Console.ReadLine().ToLower();

        switch (advOp)
        {
            case "^":
                result = Math.Pow(num1, num2);
                Console.WriteLine($"{num1} ^ {num2} = {result}");
                break;
            case "%":
                result = num1 % num2;
                Console.WriteLine($"{num1} % {num2} = {result}");
                break;
            case "√":
            case "sqrt":
                if (num1 < 0)
                {
                    Console.WriteLine("Cannot calculate square root of negative number!");
                }
                else
                {
                    result = Math.Sqrt(num1);
                    Console.WriteLine($"√{num1} = {result}");
                }
                break;
        }
    }
}
```

## Solution 6: Triangle Type

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TRIANGLE TYPE DETERMINER ===\n");

        // Get three sides
        Console.Write("Enter side 1: ");
        if (!double.TryParse(Console.ReadLine(), out double s1) || s1 <= 0)
        {
            Console.WriteLine("Invalid side length!");
            return;
        }

        Console.Write("Enter side 2: ");
        if (!double.TryParse(Console.ReadLine(), out double s2) || s2 <= 0)
        {
            Console.WriteLine("Invalid side length!");
            return;
        }

        Console.Write("Enter side 3: ");
        if (!double.TryParse(Console.ReadLine(), out double s3) || s3 <= 0)
        {
            Console.WriteLine("Invalid side length!");
            return;
        }

        // Check if valid triangle (triangle inequality)
        bool isValidTriangle = 
            (s1 + s2 > s3) &&
            (s1 + s3 > s2) &&
            (s2 + s3 > s1);

        if (!isValidTriangle)
        {
            Console.WriteLine("Invalid triangle - does not satisfy triangle inequality!");
            
            // Show which condition failed
            if (s1 + s2 <= s3)
                Console.WriteLine($"{s1} + {s2} = {s1 + s2} <= {s3}");
            if (s1 + s3 <= s2)
                Console.WriteLine($"{s1} + {s3} = {s1 + s3} <= {s2}");
            if (s2 + s3 <= s1)
                Console.WriteLine($"{s2} + {s3} = {s2 + s3} <= {s1}");
            
            return;
        }

        // Determine triangle type
        string triangleType;
        
        if (s1 == s2 && s2 == s3)
        {
            triangleType = "Equilateral";
        }
        else if (s1 == s2 || s1 == s3 || s2 == s3)
        {
            triangleType = "Isosceles";
        }
        else
        {
            triangleType = "Scalene";
        }

        Console.WriteLine($"\nTriangle type: {triangleType}");

        // Bonus: Determine triangle by angles
        Console.WriteLine("\n--- Angle Analysis ---");
        
        // Using law of cosines to find angles
        double angleA = Math.Acos((s2 * s2 + s3 * s3 - s1 * s1) / (2 * s2 * s3)) * 180 / Math.PI;
        double angleB = Math.Acos((s1 * s1 + s3 * s3 - s2 * s2) / (2 * s1 * s3)) * 180 / Math.PI;
        double angleC = 180 - angleA - angleB;

        Console.WriteLine($"Angles: {angleA:F1}°, {angleB:F1}°, {angleC:F1}°");

        if (angleA == 90 || angleB == 90 || angleC == 90)
        {
            Console.WriteLine("This is a RIGHT triangle!");
        }
        else if (angleA > 90 || angleB > 90 || angleC > 90)
        {
            Console.WriteLine("This is an OBTUSE triangle!");
        }
        else
        {
            Console.WriteLine("This is an ACUTE triangle!");
        }

        // Bonus: Calculate area using Heron's formula
        double s = (s1 + s2 + s3) / 2;
        double area = Math.Sqrt(s * (s - s1) * (s - s2) * (s - s3));
        Console.WriteLine($"\nArea: {area:F2} square units");
    }
}
```

## Solution 7: Rock, Paper, Scissors

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ROCK, PAPER, SCISSORS ===\n");

        // Get player choices
        Console.Write("Player 1 (rock/paper/scissors): ");
        string p1 = Console.ReadLine().ToLower().Trim();
        
        Console.Write("Player 2 (rock/paper/scissors): ");
        string p2 = Console.ReadLine().ToLower().Trim();

        // Validate input
        bool validChoices = 
            (p1 == "rock" || p1 == "paper" || p1 == "scissors") &&
            (p2 == "rock" || p2 == "paper" || p2 == "scissors");

        if (!validChoices)
        {
            Console.WriteLine("Invalid choice! Use rock, paper, or scissors.");
            return;
        }

        // Determine winner
        string result;
        string reason = "";

        if (p1 == p2)
        {
            result = "It's a tie!";
        }
        else if (
            (p1 == "rock" && p2 == "scissors") ||
            (p1 == "paper" && p2 == "rock") ||
            (p1 == "scissors" && p2 == "paper")
        )
        {
            result = "Player 1 wins!";
            
            // Set reason
            if (p1 == "rock") reason = "Rock crushes scissors";
            else if (p1 == "paper") reason = "Paper covers rock";
            else reason = "Scissors cuts paper";
        }
        else
        {
            result = "Player 2 wins!";
            
            // Set reason
            if (p2 == "rock") reason = "Rock crushes scissors";
            else if (p2 == "paper") reason = "Paper covers rock";
            else reason = "Scissors cuts paper";
        }

        Console.WriteLine($"\n{result}");
        if (!string.IsNullOrEmpty(reason))
        {
            Console.WriteLine(reason);
        }

        // Bonus: Best of 3 series
        Console.WriteLine("\n=== Best of 3 Series ===");
        int p1Wins = 0, p2Wins = 0;
        
        for (int round = 1; round <= 3; round++)
        {
            Console.WriteLine($"\nRound {round}:");
            
            // Simulate random choices
            string[] choices = { "rock", "paper", "scissors" };
            Random rand = new Random();
            string roundP1 = choices[rand.Next(3)];
            string roundP2 = choices[rand.Next(3)];
            
            Console.WriteLine($"Player 1: {roundP1}");
            Console.WriteLine($"Player 2: {roundP2}");
            
            if (roundP1 == roundP2)
            {
                Console.WriteLine("Round tied");
            }
            else if (
                (roundP1 == "rock" && roundP2 == "scissors") ||
                (roundP1 == "paper" && roundP2 == "rock") ||
                (roundP1 == "scissors" && roundP2 == "paper")
            )
            {
                Console.WriteLine("Player 1 wins round");
                p1Wins++;
            }
            else
            {
                Console.WriteLine("Player 2 wins round");
                p2Wins++;
            }
        }
        
        Console.WriteLine($"\nFinal Score: Player 1: {p1Wins}, Player 2: {p2Wins}");
        if (p1Wins > p2Wins)
            Console.WriteLine("Player 1 wins the series!");
        else if (p2Wins > p1Wins)
            Console.WriteLine("Player 2 wins the series!");
        else
            Console.WriteLine("Series tied!");
    }
}
```

## Solution 8: Ticket Price Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MOVIE TICKET PRICE CALCULATOR ===\n");

        // Constants
        const decimal BASE_PRICE = 10.00m;
        const decimal CHILD_PRICE = 5.00m;
        const decimal SENIOR_PRICE = 7.00m;
        const decimal FREE_AGE = 5;
        const decimal CHILD_AGE = 12;
        const decimal SENIOR_AGE = 60;
        const decimal TUESDAY_DISCOUNT = 0.20m; // 20% off
        const decimal THURSDAY_DISCOUNT = 0.15m; // 15% off
        const decimal THREED_EXTRA = 3.00m;

        // Get age
        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age < 0)
        {
            Console.WriteLine("Invalid age!");
            return;
        }

        // Get day
        Console.Write("Day (Monday-Sunday): ");
        string day = Console.ReadLine().ToLower().Trim();

        // Get 3D preference
        Console.Write("3D? (yes/no): ");
        string is3D = Console.ReadLine().ToLower().Trim();

        // Calculate base price based on age
        decimal basePrice;
        string ageCategory;

        if (age < FREE_AGE)
        {
            basePrice = 0;
            ageCategory = "Free (under 5)";
        }
        else if (age <= CHILD_AGE)
        {
            basePrice = CHILD_PRICE;
            ageCategory = "Child (5-12)";
        }
        else if (age <= SENIOR_AGE)
        {
            basePrice = BASE_PRICE;
            ageCategory = "Adult (13-59)";
        }
        else
        {
            basePrice = SENIOR_PRICE;
            ageCategory = "Senior (60+)";
        }

        // Apply day discount
        decimal discount = 0;
        string discountReason = "";

        if (day == "tuesday")
        {
            discount = basePrice * TUESDAY_DISCOUNT;
            discountReason = "Tuesday discount (20%)";
        }
        else if (day == "thursday")
        {
            discount = basePrice * THURSDAY_DISCOUNT;
            discountReason = "Thursday discount (15%)";
        }

        decimal afterDiscount = basePrice - discount;

        // Add 3D surcharge
        decimal surcharge = 0;
        if (is3D == "yes" || is3D == "y")
        {
            surcharge = THREED_EXTRA;
        }

        decimal finalPrice = afterDiscount + surcharge;

        // Display receipt
        Console.WriteLine("\n" + new string('-', 40));
        Console.WriteLine("TICKET RECEIPT");
        Console.WriteLine(new string('-', 40));

        Console.WriteLine($"Age Category: {ageCategory}");
        Console.WriteLine($"Day: {char.ToUpper(day[0]) + day.Substring(1)}");
        Console.WriteLine($"3D: {(is3D == "yes" ? "Yes" : "No")}");
        Console.WriteLine(new string('-', 40));

        Console.WriteLine($"Base Price: {basePrice,15:C2}");

        if (discount > 0)
        {
            Console.WriteLine($"{discountReason}: -{discount,11:C2}");
            Console.WriteLine($"After Discount: {afterDiscount,13:C2}");
        }

        if (surcharge > 0)
        {
            Console.WriteLine($"3D Surcharge: +{surcharge,13:C2}");
        }

        Console.WriteLine(new string('=', 40));
        Console.WriteLine($"FINAL PRICE: {finalPrice,15:C2}");
        Console.WriteLine(new string('=', 40));

        // Bonus: Group discount
        Console.WriteLine("\n--- Group Discount ---");
        Console.Write("Number of tickets: ");
        if (int.TryParse(Console.ReadLine(), out int tickets) && tickets > 0)
        {
            decimal groupTotal = finalPrice * tickets;
            
            if (tickets >= 5)
            {
                decimal groupDiscount = groupTotal * 0.10m; // 10% group discount
                groupTotal -= groupDiscount;
                Console.WriteLine($"Group discount (10%): -{groupDiscount:C2}");
            }
            
            Console.WriteLine($"Total for {tickets} tickets: {groupTotal:C2}");
        }
    }
}
```

## Solution 9: Username and Password System

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ACCOUNT CREATION SYSTEM ===\n");

        // Username validation
        Console.Write("Create username: ");
        string username = Console.ReadLine();

        bool usernameValid = true;
        string usernameError = "";

        if (string.IsNullOrWhiteSpace(username))
        {
            usernameValid = false;
            usernameError = "Username cannot be empty!";
        }
        else if (username.Length < 5)
        {
            usernameValid = false;
            usernameError = $"Username too short (min 5 characters). Current length: {username.Length}";
        }
        else if (username.Length > 20)
        {
            usernameValid = false;
            usernameError = $"Username too long (max 20 characters). Current length: {username.Length}";
        }
        else if (username.Contains(" "))
        {
            usernameValid = false;
            usernameError = "Username cannot contain spaces!";
        }

        if (!usernameValid)
        {
            Console.WriteLine($"✗ {usernameError}");
            return;
        }

        Console.WriteLine($"✓ Username '{username}' is valid.");

        // Password validation
        Console.Write("\nCreate password: ");
        string password = Console.ReadLine();

        bool passwordValid = true;
        string passwordError = "";

        // Check length
        if (string.IsNullOrWhiteSpace(password))
        {
            passwordValid = false;
            passwordError = "Password cannot be empty!";
        }
        else if (password.Length < 8)
        {
            passwordValid = false;
            passwordError = $"Password too short (min 8 characters). Current length: {password.Length}";
        }

        // Check for uppercase
        bool hasUppercase = false;
        foreach (char c in password)
        {
            if (char.IsUpper(c))
            {
                hasUppercase = true;
                break;
            }
        }
        
        if (!hasUppercase)
        {
            passwordValid = false;
            passwordError = "Password must contain at least one uppercase letter!";
        }

        // Check for number
        bool hasNumber = false;
        foreach (char c in password)
        {
            if (char.IsDigit(c))
            {
                hasNumber = true;
                break;
            }
        }
        
        if (!hasNumber)
        {
            passwordValid = false;
            passwordError = "Password must contain at least one number!";
        }

        // Check for special character (bonus)
        bool hasSpecial = false;
        string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";
        foreach (char c in password)
        {
            if (specialChars.Contains(c))
            {
                hasSpecial = true;
                break;
            }
        }

        if (!passwordValid)
        {
            Console.WriteLine($"✗ {passwordError}");
            
            // Show password strength
            int strength = 0;
            if (password.Length >= 8) strength++;
            if (hasUppercase) strength++;
            if (hasNumber) strength++;
            if (hasSpecial) strength++;
            
            Console.WriteLine($"Password strength: {strength}/4");
            return;
        }

        // Password confirmation
        Console.Write("Confirm password: ");
        string confirmPassword = Console.ReadLine();

        if (password != confirmPassword)
        {
            Console.WriteLine("✗ Passwords do not match!");
            return;
        }

        // Success!
        Console.WriteLine("\n" + new string('✓', 40));
        Console.WriteLine("✓✓✓ ACCOUNT CREATED SUCCESSFULLY! ✓✓✓");
        Console.WriteLine(new string('✓', 40));

        Console.WriteLine($"\nUsername: {username}");
        Console.WriteLine($"Password strength: {(hasSpecial ? "Strong" : "Medium")}");

        // Security tips
        Console.WriteLine("\n--- Security Tips ---");
        if (!hasSpecial)
        {
            Console.WriteLine("• Add special characters (!@#$%) for stronger password");
        }
        if (!password.Any(char.IsLower))
        {
            Console.WriteLine("• Add lowercase letters for stronger password");
        }
    }
}
```

## Solution 10: Tax Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TAX CALCULATOR ===\n");

        // Tax brackets
        const decimal BRACKET1_LIMIT = 10000m;
        const decimal BRACKET2_LIMIT = 40000m;
        const decimal BRACKET3_LIMIT = 80000m;
        
        const decimal BRACKET1_RATE = 0.00m;  // 0%
        const decimal BRACKET2_RATE = 0.10m;  // 10%
        const decimal BRACKET3_RATE = 0.20m;  // 20%
        const decimal BRACKET4_RATE = 0.30m;  // 30%

        Console.Write("Enter your annual income: $");
        if (!decimal.TryParse(Console.ReadLine(), out decimal income) || income < 0)
        {
            Console.WriteLine("Invalid income!");
            return;
        }

        decimal tax = 0;
        decimal remainingIncome = income;

        Console.WriteLine("\nTax calculation:");

        // Bracket 1: $0 - $10,000 (0%)
        decimal bracket1 = Math.Min(remainingIncome, BRACKET1_LIMIT);
        decimal tax1 = bracket1 * BRACKET1_RATE;
        Console.WriteLine($"First {BRACKET1_LIMIT:C0}: {tax1,12:C2} ({BRACKET1_RATE:P0})");
        remainingIncome -= bracket1;

        // Bracket 2: $10,001 - $40,000 (10%)
        if (remainingIncome > 0)
        {
            decimal bracket2 = Math.Min(remainingIncome, BRACKET2_LIMIT - BRACKET1_LIMIT);
            decimal tax2 = bracket2 * BRACKET2_RATE;
            Console.WriteLine($"Next {BRACKET2_LIMIT - BRACKET1_LIMIT:C0}: {tax2,12:C2} ({BRACKET2_RATE:P0})");
            tax += tax2;
            remainingIncome -= bracket2;
        }

        // Bracket 3: $40,001 - $80,000 (20%)
        if (remainingIncome > 0)
        {
            decimal bracket3 = Math.Min(remainingIncome, BRACKET3_LIMIT - BRACKET2_LIMIT);
            decimal tax3 = bracket3 * BRACKET3_RATE;
            Console.WriteLine($"Next {BRACKET3_LIMIT - BRACKET2_LIMIT:C0}: {tax3,12:C2} ({BRACKET3_RATE:P0})");
            tax += tax3;
            remainingIncome -= bracket3;
        }

        // Bracket 4: Above $80,000 (30%)
        if (remainingIncome > 0)
        {
            decimal tax4 = remainingIncome * BRACKET4_RATE;
            Console.WriteLine($"Remaining {remainingIncome,8:C0}: {tax4,12:C2} ({BRACKET4_RATE:P0})");
            tax += tax4;
        }

        decimal netIncome = income - tax;
        decimal effectiveRate = income > 0 ? (tax / income) * 100 : 0;

        Console.WriteLine(new string('-', 40));
        Console.WriteLine($"Total tax: {tax,18:C2}");
        Console.WriteLine($"Net income: {netIncome,17:C2}");
        Console.WriteLine($"Effective tax rate: {effectiveRate,11:F1}%");

        // Bonus: Monthly breakdown
        Console.WriteLine("\n--- Monthly Breakdown ---");
        decimal monthlyGross = income / 12;
        decimal monthlyNet = netIncome / 12;
        decimal monthlyTax = tax / 12;

        Console.WriteLine($"Monthly gross: {monthlyGross,12:C2}");
        Console.WriteLine($"Monthly tax:   {monthlyTax,12:C2}");
        Console.WriteLine($"Monthly net:   {monthlyNet,12:C2}");

        // Bonus: Tax withholding recommendation
        Console.WriteLine("\n--- Withholding Recommendation ---");
        if (income <= BRACKET1_LIMIT)
        {
            Console.WriteLine("No withholding needed (income below taxable threshold)");
        }
        else if (income <= BRACKET2_LIMIT)
        {
            Console.WriteLine($"Recommended withholding: ${monthlyTax:F2}/month");
        }
        else if (income <= BRACKET3_LIMIT)
        {
            Console.WriteLine($"Recommended withholding: ${monthlyTax:F2}/month");
            Console.WriteLine("Consider increasing withholding to avoid large tax bill");
        }
        else
        {
            Console.WriteLine($"Recommended withholding: ${monthlyTax:F2}/month");
            Console.WriteLine("⚠️ High income bracket - consult a tax professional");
        }
    }
}
```

## Solution 11: Season Finder

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SEASON FINDER ===\n");

        // Get month
        Console.Write("Enter month (1-12): ");
        if (!int.TryParse(Console.ReadLine(), out int month) || month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month!");
            return;
        }

        // Get day
        Console.Write("Enter day: ");
        if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > 31)
        {
            Console.WriteLine("Invalid day!");
            return;
        }

        // Validate day based on month
        bool validDate = true;
        int daysInMonth = month switch
        {
            2 => DateTime.IsLeapYear(DateTime.Now.Year) ? 29 : 28,
            4 or 6 or 9 or 11 => 30,
            _ => 31
        };

        if (day > daysInMonth)
        {
            Console.WriteLine($"Invalid day! {month}/{day} doesn't exist.");
            return;
        }

        // Determine season
        string season;
        
        if ((month == 12 && day >= 21) || (month == 1) || (month == 2) || (month == 3 && day <= 19))
        {
            season = "Winter";
        }
        else if ((month == 3 && day >= 20) || (month == 4) || (month == 5) || (month == 6 && day <= 20))
        {
            season = "Spring";
        }
        else if ((month == 6 && day >= 21) || (month == 7) || (month == 8) || (month == 9 && day <= 22))
        {
            season = "Summer";
        }
        else
        {
            season = "Fall";
        }

        // Get month name
        string monthName = month switch
        {
            1 => "January", 2 => "February", 3 => "March", 4 => "April",
            5 => "May", 6 => "June", 7 => "July", 8 => "August",
            9 => "September", 10 => "October", 11 => "November", 12 => "December",
            _ => ""
        };

        Console.WriteLine($"\n{monthName} {day} is in {season}");

        // Bonus: Seasonal activities
        Console.WriteLine("\n--- Seasonal Activities ---");
        switch (season)
        {
            case "Winter":
                Console.WriteLine("• Skiing");
                Console.WriteLine("• Ice skating");
                Console.WriteLine("• Building snowmen");
                Console.WriteLine("• Drinking hot chocolate");
                break;
            case "Spring":
                Console.WriteLine("• Hiking");
                Console.WriteLine("• Planting gardens");
                Console.WriteLine("• Bird watching");
                Console.WriteLine("• Easter egg hunting");
                break;
            case "Summer":
                Console.WriteLine("• Swimming");
                Console.WriteLine("• Beach trips");
                Console.WriteLine("• Barbecues");
                Console.WriteLine("• Camping");
                break;
            case "Fall":
                Console.WriteLine("• Apple picking");
                Console.WriteLine("• Leaf peeping");
                Console.WriteLine("• Pumpkin carving");
                Console.WriteLine("• Hayrides");
                break;
        }

        // Bonus: Days until next season
        Console.WriteLine("\n--- Days Until Next Season ---");
        
        DateTime today = new DateTime(DateTime.Now.Year, month, day);
        DateTime nextSeasonStart;
        
        if (season == "Winter")
            nextSeasonStart = new DateTime(DateTime.Now.Year, 3, 20);
        else if (season == "Spring")
            nextSeasonStart = new DateTime(DateTime.Now.Year, 6, 21);
        else if (season == "Summer")
            nextSeasonStart = new DateTime(DateTime.Now.Year, 9, 23);
        else // Fall
            nextSeasonStart = new DateTime(DateTime.Now.Year, 12, 21);

        if (today > nextSeasonStart)
            nextSeasonStart = nextSeasonStart.AddYears(1);

        int daysUntil = (nextSeasonStart - today).Days;
        Console.WriteLine($"Days until {GetNextSeason(season)}: {daysUntil}");
    }

    static string GetNextSeason(string currentSeason)
    {
        return currentSeason switch
        {
            "Winter" => "Spring",
            "Spring" => "Summer",
            "Summer" => "Fall",
            "Fall" => "Winter",
            _ => ""
        };
    }
}
```

## Solution 12: Number Guessing Game

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== NUMBER GUESSING GAME ===\n");
        Console.WriteLine("I'm thinking of a number between 1 and 100.");
        
        Random random = new Random();
        int targetNumber = random.Next(1, 101);
        int attempts = 0;
        bool guessed = false;

        // Game hints
        bool isEven = targetNumber % 2 == 0;
        bool isMultipleOf5 = targetNumber % 5 == 0;
        bool isMultipleOf10 = targetNumber % 10 == 0;
        int tensDigit = targetNumber / 10;

        Console.WriteLine("Try to guess it!");

        while (!guessed)
        {
            Console.Write("\nGuess: ");
            string input = Console.ReadLine();
            
            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Please enter a valid number!");
                continue;
            }

            attempts++;

            if (guess < 1 || guess > 100)
            {
                Console.WriteLine("Please guess between 1 and 100!");
                continue;
            }

            if (guess == targetNumber)
            {
                guessed = true;
                Console.WriteLine($"\n🎉 Correct! You got it in {attempts} attempts!");
                
                // Rating based on attempts
                if (attempts == 1)
                    Console.WriteLine("INCREDIBLE! First try! 🏆");
                else if (attempts <= 3)
                    Console.WriteLine("Amazing! You're a natural! 🌟");
                else if (attempts <= 7)
                    Console.WriteLine("Good job! Well played! 👍");
                else if (attempts <= 10)
                    Console.WriteLine("You got there eventually! 😊");
                else
                    Console.WriteLine("Persistence pays off! 💪");
            }
            else
            {
                // Give hint
                if (guess < targetNumber)
                    Console.Write("Too low! ");
                else
                    Console.Write("Too high! ");

                // Give additional hints every 3 attempts
                if (attempts % 3 == 0)
                {
                    Console.Write("\nHint: ");
                    
                    // Random hint selection
                    int hintType = random.Next(1, 5);
                    switch (hintType)
                    {
                        case 1:
                            Console.WriteLine($"The number is {(isEven ? "even" : "odd")}.");
                            break;
                        case 2:
                            if (isMultipleOf5)
                                Console.WriteLine("It's a multiple of 5.");
                            else
                                Console.WriteLine("It's not a multiple of 5.");
                            break;
                        case 3:
                            if (isMultipleOf10)
                                Console.WriteLine("It's a multiple of 10.");
                            else
                                Console.WriteLine($"The tens digit is {tensDigit}.");
                            break;
                        case 4:
                            int range = targetNumber <= 50 ? "lower" : "higher";
                            Console.WriteLine($"Think {range}!");
                            break;
                    }
                }
            }
        }

        // Play again?
        Console.Write("\nPlay again? (yes/no): ");
        string playAgain = Console.ReadLine().ToLower();
        if (playAgain == "yes" || playAgain == "y")
        {
            Console.Clear();
            Main();
        }
    }
}
```

## Solution 13: Bank Transaction System

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BANK TRANSACTION SYSTEM ===\n");

        // Account setup
        decimal checkingBalance = 1000.00m;
        decimal savingsBalance = 500.00m;
        
        const decimal DAILY_WITHDRAWAL_LIMIT = 500.00m;
        const decimal MIN_SAVINGS_BALANCE = 100.00m;
        
        decimal dailyWithdrawn = 0;
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("BANK MENU");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("1. Check balances");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer");
            Console.WriteLine("5. Daily summary");
            Console.WriteLine("6. Exit");
            Console.Write("\nChoice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": // Check balances
                    Console.WriteLine("\n--- Current Balances ---");
                    Console.WriteLine($"Checking: {checkingBalance,12:C2}");
                    Console.WriteLine($"Savings:  {savingsBalance,12:C2}");
                    Console.WriteLine($"Total:    {(checkingBalance + savingsBalance),12:C2}");
                    break;

                case "2": // Deposit
                    Console.WriteLine("\n--- Deposit ---");
                    Console.WriteLine("Select account:");
                    Console.WriteLine("1. Checking");
                    Console.WriteLine("2. Savings");
                    Console.Write("Choice: ");
                    
                    string accChoice = Console.ReadLine();
                    Console.Write("Deposit amount: $");
                    
                    if (decimal.TryParse(Console.ReadLine(), out decimal deposit) && deposit > 0)
                    {
                        if (accChoice == "1")
                        {
                            checkingBalance += deposit;
                            Console.WriteLine($"✓ Deposited {deposit:C2} to checking");
                        }
                        else if (accChoice == "2")
                        {
                            savingsBalance += deposit;
                            Console.WriteLine($"✓ Deposited {deposit:C2} to savings");
                        }
                        else
                        {
                            Console.WriteLine("Invalid account!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount!");
                    }
                    break;

                case "3": // Withdraw
                    Console.WriteLine("\n--- Withdraw ---");
                    
                    // Check daily limit
                    if (dailyWithdrawn >= DAILY_WITHDRAWAL_LIMIT)
                    {
                        Console.WriteLine("❌ Daily withdrawal limit reached!");
                        break;
                    }

                    Console.WriteLine("Select account:");
                    Console.WriteLine("1. Checking");
                    Console.WriteLine("2. Savings");
                    Console.Write("Choice: ");
                    
                    string withdrawAcc = Console.ReadLine();
                    Console.Write("Withdrawal amount: $");
                    
                    if (decimal.TryParse(Console.ReadLine(), out decimal withdrawal) && withdrawal > 0)
                    {
                        // Check daily limit
                        if (dailyWithdrawn + withdrawal > DAILY_WITHDRAWAL_LIMIT)
                        {
                            decimal remaining = DAILY_WITHDRAWAL_LIMIT - dailyWithdrawn;
                            Console.WriteLine($"❌ Would exceed daily limit. You can withdraw up to {remaining:C2} today.");
                            break;
                        }

                        if (withdrawAcc == "1") // Checking
                        {
                            if (withdrawal <= checkingBalance)
                            {
                                checkingBalance -= withdrawal;
                                dailyWithdrawn += withdrawal;
                                Console.WriteLine($"✓ Withdrew {withdrawal:C2} from checking");
                            }
                            else
                            {
                                Console.WriteLine("❌ Insufficient funds!");
                            }
                        }
                        else if (withdrawAcc == "2") // Savings
                        {
                            // Check minimum balance
                            if (savingsBalance - withdrawal < MIN_SAVINGS_BALANCE)
                            {
                                Console.WriteLine($"❌ Savings must maintain minimum balance of {MIN_SAVINGS_BALANCE:C2}");
                                Console.WriteLine($"Current balance: {savingsBalance:C2}");
                                Console.WriteLine($"Max withdrawal: {savingsBalance - MIN_SAVINGS_BALANCE:C2}");
                            }
                            else if (withdrawal <= savingsBalance)
                            {
                                savingsBalance -= withdrawal;
                                dailyWithdrawn += withdrawal;
                                Console.WriteLine($"✓ Withdrew {withdrawal:C2} from savings");
                            }
                            else
                            {
                                Console.WriteLine("❌ Insufficient funds!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid account!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount!");
                    }
                    
                    Console.WriteLine($"Daily remaining: {DAILY_WITHDRAWAL_LIMIT - dailyWithdrawn:C2}");
                    break;

                case "4": // Transfer
                    Console.WriteLine("\n--- Transfer ---");
                    Console.WriteLine("Transfer from:");
                    Console.WriteLine("1. Checking");
                    Console.WriteLine("2. Savings");
                    Console.Write("Choice: ");
                    
                    string fromAcc = Console.ReadLine();
                    
                    Console.WriteLine("Transfer to:");
                    Console.WriteLine("1. Checking");
                    Console.WriteLine("2. Savings");
                    Console.Write("Choice: ");
                    
                    string toAcc = Console.ReadLine();
                    
                    if (fromAcc == toAcc)
                    {
                        Console.WriteLine("Cannot transfer to same account!");
                        break;
                    }
                    
                    Console.Write("Transfer amount: $");
                    
                    if (decimal.TryParse(Console.ReadLine(), out decimal transfer) && transfer > 0)
                    {
                        if (fromAcc == "1") // From checking
                        {
                            if (transfer <= checkingBalance)
                            {
                                checkingBalance -= transfer;
                                
                                if (toAcc == "2") // To savings
                                {
                                    savingsBalance += transfer;
                                    Console.WriteLine($"✓ Transferred {transfer:C2} from Checking to Savings");
                                }
                            }
                            else
                            {
                                Console.WriteLine("❌ Insufficient funds!");
                            }
                        }
                        else if (fromAcc == "2") // From savings
                        {
                            // Check minimum balance for savings
                            if (savingsBalance - transfer < MIN_SAVINGS_BALANCE)
                            {
                                Console.WriteLine($"❌ Savings must maintain minimum balance of {MIN_SAVINGS_BALANCE:C2}");
                            }
                            else if (transfer <= savingsBalance)
                            {
                                savingsBalance -= transfer;
                                
                                if (toAcc == "1") // To checking
                                {
                                    checkingBalance += transfer;
                                    Console.WriteLine($"✓ Transferred {transfer:C2} from Savings to Checking");
                                }
                            }
                            else
                            {
                                Console.WriteLine("❌ Insufficient funds!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid account!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount!");
                    }
                    break;

                case "5": // Daily summary
                    Console.WriteLine("\n--- Daily Summary ---");
                    Console.WriteLine($"Total withdrawn today: {dailyWithdrawn:C2}");
                    Console.WriteLine($"Daily limit remaining: {DAILY_WITHDRAWAL_LIMIT - dailyWithdrawn:C2}");
                    Console.WriteLine($"\nCurrent balances:");
                    Console.WriteLine($"Checking: {checkingBalance,12:C2}");
                    Console.WriteLine($"Savings:  {savingsBalance,12:C2}");
                    
                    // Savings status
                    if (savingsBalance < MIN_SAVINGS_BALANCE + 100)
                    {
                        Console.WriteLine($"⚠️ Savings balance is getting close to minimum!");
                    }
                    break;

                case "6": // Exit
                    Console.WriteLine("\nThank you for banking with us!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
}
```

## Solution 14: Zodiac Sign Finder

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ZODIAC SIGN FINDER ===\n");

        // Get birth month
        Console.Write("Enter birth month (1-12): ");
        if (!int.TryParse(Console.ReadLine(), out int month) || month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month!");
            return;
        }

        // Get birth day
        Console.Write("Enter birth day: ");
        if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > 31)
        {
            Console.WriteLine("Invalid day!");
            return;
        }

        // Validate day based on month
        int daysInMonth = month switch
        {
            2 => 29, // Simplifying - we'll check exact range in zodiac logic
            4 or 6 or 9 or 11 => 30,
            _ => 31
        };

        if (day > daysInMonth)
        {
            Console.WriteLine("Invalid day for this month!");
            return;
        }

        // Determine zodiac sign
        string zodiac = "";
        string element = "";
        string quality = "";
        string rulingPlanet = "";

        if ((month == 3 && day >= 21) || (month == 4 && day <= 19))
        {
            zodiac = "Aries";
            element = "Fire";
            quality = "Cardinal";
            rulingPlanet = "Mars";
        }
        else if ((month == 4 && day >= 20) || (month == 5 && day <= 20))
        {
            zodiac = "Taurus";
            element = "Earth";
            quality = "Fixed";
            rulingPlanet = "Venus";
        }
        else if ((month == 5 && day >= 21) || (month == 6 && day <= 20))
        {
            zodiac = "Gemini";
            element = "Air";
            quality = "Mutable";
            rulingPlanet = "Mercury";
        }
        else if ((month == 6 && day >= 21) || (month == 7 && day <= 22))
        {
            zodiac = "Cancer";
            element = "Water";
            quality = "Cardinal";
            rulingPlanet = "Moon";
        }
        else if ((month == 7 && day >= 23) || (month == 8 && day <= 22))
        {
            zodiac = "Leo";
            element = "Fire";
            quality = "Fixed";
            rulingPlanet = "Sun";
        }
        else if ((month == 8 && day >= 23) || (month == 9 && day <= 22))
        {
            zodiac = "Virgo";
            element = "Earth";
            quality = "Mutable";
            rulingPlanet = "Mercury";
        }
        else if ((month == 9 && day >= 23) || (month == 10 && day <= 22))
        {
            zodiac = "Libra";
            element = "Air";
            quality = "Cardinal";
            rulingPlanet = "Venus";
        }
        else if ((month == 10 && day >= 23) || (month == 11 && day <= 21))
        {
            zodiac = "Scorpio";
            element = "Water";
            quality = "Fixed";
            rulingPlanet = "Pluto";
        }
        else if ((month == 11 && day >= 22) || (month == 12 && day <= 21))
        {
            zodiac = "Sagittarius";
            element = "Fire";
            quality = "Mutable";
            rulingPlanet = "Jupiter";
        }
        else if ((month == 12 && day >= 22) || (month == 1 && day <= 19))
        {
            zodiac = "Capricorn";
            element = "Earth";
            quality = "Cardinal";
            rulingPlanet = "Saturn";
        }
        else if ((month == 1 && day >= 20) || (month == 2 && day <= 18))
        {
            zodiac = "Aquarius";
            element = "Air";
            quality = "Fixed";
            rulingPlanet = "Uranus";
        }
        else if ((month == 2 && day >= 19) || (month == 3 && day <= 20))
        {
            zodiac = "Pisces";
            element = "Water";
            quality = "Mutable";
            rulingPlanet = "Neptune";
        }
        else
        {
            Console.WriteLine("Could not determine zodiac sign!");
            return;
        }

        // Get month name
        string monthName = month switch
        {
            1 => "January", 2 => "February", 3 => "March", 4 => "April",
            5 => "May", 6 => "June", 7 => "July", 8 => "August",
            9 => "September", 10 => "October", 11 => "November", 12 => "December",
            _ => ""
        };

        Console.WriteLine($"\n{monthName} {day} is {zodiac}");

        // Display zodiac details
        Console.WriteLine("\n--- Zodiac Details ---");
        Console.WriteLine($"Sign: {zodiac}");
        Console.WriteLine($"Element: {element}");
        Console.WriteLine($"Quality: {quality}");
        Console.WriteLine($"Ruling Planet: {rulingPlanet}");

        // Element characteristics
        Console.WriteLine("\n--- Element Characteristics ---");
        switch (element)
        {
            case "Fire":
                Console.WriteLine("• Energetic, passionate, assertive");
                Console.WriteLine("• Natural leaders, enthusiastic");
                Console.WriteLine("• Can be impatient or impulsive");
                break;
            case "Earth":
                Console.WriteLine("• Practical, grounded, reliable");
                Console.WriteLine("• Hardworking, patient, stable");
                Console.WriteLine("• Can be stubborn or rigid");
                break;
            case "Air":
                Console.WriteLine("• Intellectual, communicative, social");
                Console.WriteLine("• Objective, analytical, fair");
                Console.WriteLine("• Can be detached or indecisive");
                break;
            case "Water":
                Console.WriteLine("• Emotional, intuitive, sensitive");
                Console.WriteLine("• Compassionate, nurturing, empathetic");
                Console.WriteLine("• Can be moody or overly sensitive");
                break;
        }

        // Compatibility (simplified)
        Console.WriteLine("\n--- Compatible Signs ---");
        string compatibleElements = element switch
        {
            "Fire" => "Fire and Air signs",
            "Earth" => "Earth and Water signs",
            "Air" => "Air and Fire signs",
            "Water" => "Water and Earth signs",
            _ => ""
        };
        Console.WriteLine($"Most compatible with: {compatibleElements}");
    }
}
```

## Solution 15: Password Strength Checker

```csharp
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PASSWORD STRENGTH CHECKER ===\n");

        Console.Write("Enter password to check: ");
        string password = Console.ReadLine();

        // Check criteria
        bool hasLength = password.Length >= 8;
        bool hasUppercase = password.Any(char.IsUpper);
        bool hasLowercase = password.Any(char.IsLower);
        bool hasDigit = password.Any(char.IsDigit);
        bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));
        
        // Check for common patterns
        bool hasCommonPattern = CheckCommonPatterns(password);
        
        // Calculate score
        int score = 0;
        if (hasLength) score++;
        if (hasUppercase) score++;
        if (hasLowercase) score++;
        if (hasDigit) score++;
        if (hasSpecial) score++;
        if (!hasCommonPattern) score++;

        // Determine strength
        string strength;
        ConsoleColor color;

        if (score <= 2)
        {
            strength = "WEAK";
            color = ConsoleColor.Red;
        }
        else if (score <= 4)
        {
            strength = "MEDIUM";
            color = ConsoleColor.Yellow;
        }
        else
        {
            strength = "STRONG";
            color = ConsoleColor.Green;
        }

        // Display results
        Console.WriteLine("\n" + new string('=', 50));
        Console.Write("PASSWORD STRENGTH: ");
        Console.ForegroundColor = color;
        Console.WriteLine(strength);
        Console.ResetColor();
        Console.WriteLine($"Score: {score}/6");
        Console.WriteLine(new string('=', 50));

        // Show detailed breakdown
        Console.WriteLine("\n--- Criteria Check ---");
        PrintCriteria("Length (≥ 8)", hasLength);
        PrintCriteria("Uppercase letter", hasUppercase);
        PrintCriteria("Lowercase letter", hasLowercase);
        PrintCriteria("Number", hasDigit);
        PrintCriteria("Special character", hasSpecial);
        PrintCriteria("No common patterns", !hasCommonPattern);

        // Provide specific feedback
        Console.WriteLine("\n--- Feedback ---");
        
        if (!hasLength)
            Console.WriteLine("• Add more characters (minimum 8)");
        
        if (!hasUppercase)
            Console.WriteLine("• Include at least one uppercase letter");
        
        if (!hasLowercase)
            Console.WriteLine("• Include at least one lowercase letter");
        
        if (!hasDigit)
            Console.WriteLine("• Include at least one number");
        
        if (!hasSpecial)
            Console.WriteLine("• Include at least one special character (!@#$%^&*)");
        
        if (hasCommonPattern)
            Console.WriteLine("• Avoid common patterns (password, 123, qwerty, etc.)");

        // Calculate time to crack (estimated)
        Console.WriteLine("\n--- Estimated Time to Crack ---");
        string crackTime = EstimateCrackTime(score, password.Length);
        Console.WriteLine(crackTime);

        // Show examples of strong passwords
        if (score < 5)
        {
            Console.WriteLine("\n--- Example Strong Passwords ---");
            Console.WriteLine("• P@ssw0rd!2024");
            Console.WriteLine("• MyD0g!sFluffy");
            Console.WriteLine("• C#R0cks!2024");
        }
    }

    static void PrintCriteria(string criteria, bool met)
    {
        Console.Write($"  {(met ? "✓" : "✗")} ");
        Console.ForegroundColor = met ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"{criteria}");
        Console.ResetColor();
    }

    static bool CheckCommonPatterns(string password)
    {
        string lowerPassword = password.ToLower();
        
        string[] commonPatterns = {
            "password", "123456", "qwerty", "abc123",
            "admin", "letmein", "welcome", "monkey",
            "dragon", "master", "hello", "freedom",
            "whatever", "pass", "password123", "iloveyou"
        };

        foreach (string pattern in commonPatterns)
        {
            if (lowerPassword.Contains(pattern))
                return true;
        }

        // Check for sequential numbers
        for (int i = 0; i <= lowerPassword.Length - 3; i++)
        {
            if (i + 2 < lowerPassword.Length)
            {
                if (lowerPassword[i] + 1 == lowerPassword[i + 1] &&
                    lowerPassword[i + 1] + 1 == lowerPassword[i + 2])
                {
                    if (char.IsDigit(lowerPassword[i]))
                        return true;
                }
            }
        }

        // Check for repeated characters
        for (int i = 0; i <= lowerPassword.Length - 3; i++)
        {
            if (lowerPassword[i] == lowerPassword[i + 1] &&
                lowerPassword[i + 1] == lowerPassword[i + 2])
            {
                return true;
            }
        }

        return false;
    }

    static string EstimateCrackTime(int score, int length)
    {
        return score switch
        {
            0 or 1 => "Instant (less than a second)",
            2 => "Seconds to minutes",
            3 => "Hours to days",
            4 => "Months to years",
            5 or 6 when length >= 12 => "Centuries",
            5 or 6 => "Years to decades",
            _ => "Unknown"
        };
    }
}
```

## Bonus Challenge: Adventure Game

```csharp
using System;

class Program
{
    static void Main()
    {
        bool playAgain = true;

        while (playAgain)
        {
            PlayGame();
            
            Console.Write("\nPlay again? (yes/no): ");
            string response = Console.ReadLine().ToLower();
            playAgain = response == "yes" || response == "y";
            
            if (playAgain)
                Console.Clear();
        }
        
        Console.WriteLine("Thanks for playing!");
    }

    static void PlayGame()
    {
        Console.WriteLine("\n=================================");
        Console.WriteLine("    THE MYSTERIOUS HOUSE");
        Console.WriteLine("=================================\n");

        Console.WriteLine("You wake up in a dark room. Your head hurts.");
        Console.WriteLine("You see three doors in front of you:");
        Console.WriteLine("  Red door - left side");
        Console.WriteLine("  Blue door - center");
        Console.WriteLine("  Green door - right side");

        string door = GetChoice("Which door do you choose? (red/blue/green): ", 
            new[] { "red", "blue", "green" });

        switch (door)
        {
            case "red":
                RedDoorPath();
                break;
            case "blue":
                BlueDoorPath();
                break;
            case "green":
                GreenDoorPath();
                break;
        }
    }

    static void RedDoorPath()
    {
        Console.WriteLine("\n--- RED DOOR ---");
        Console.WriteLine("You enter a room with a sleeping dragon!");
        Console.WriteLine("It's huge, with scales that gleam in the torchlight.");

        string action = GetChoice("What do you do? (fight/run/talk): ", 
            new[] { "fight", "run", "talk" });

        switch (action)
        {
            case "fight":
                Console.WriteLine("\nYou grab a rusty sword from the wall and attack!");
                Console.WriteLine("The dragon wakes up, annoyed. With one puff of smoke,");
                Console.WriteLine("you're covered in soot. The dragon laughs and offers you");
                Console.WriteLine("a job as his royal soot-cleaner. Not the hero ending you expected!");
                Console.WriteLine("\n🎭 ENDING: The Dragon's Janitor");
                break;

            case "run":
                Console.WriteLine("\nYou turn and run, but trip over your own feet!");
                Console.WriteLine("The dragon wakes up and sees you on the floor.");
                Console.WriteLine("\"Another adventurer? Boring!\" he yawns.");
                Console.WriteLine("He gently picks you up and places you outside the house.");
                Console.WriteLine("You're safe, but you didn't find any treasure.");
                Console.WriteLine("\n🎭 ENDING: The Safe Exit");
                break;

            case "talk":
                Console.WriteLine("\n\"Hello there, majestic creature!\" you say.");
                Console.WriteLine("The dragon opens one eye. \"A polite one? How rare!\"");
                Console.WriteLine("He reveals he's actually a wizard under a spell.");
                Console.WriteLine("He gives you a magical amulet that grants one wish.");
                Console.WriteLine("You wish for treasure, and POOF! You're rich!");
                Console.WriteLine("\n🎭 ENDING: The Dragon's Blessing (BEST ENDING!)");
                break;
        }
    }

    static void BlueDoorPath()
    {
        Console.WriteLine("\n--- BLUE DOOR ---");
        Console.WriteLine("You enter a library filled with ancient books.");
        Console.WriteLine("In the center, a floating crystal glows mysteriously.");
        Console.WriteLine("A ghostly librarian floats toward you.");

        string action = GetChoice("What do you do? (touch crystal/read book/ask librarian): ", 
            new[] { "touch", "read", "ask" });

        switch (action)
        {
            case "touch":
                Console.WriteLine("\nYou reach out and touch the crystal.");
                Console.WriteLine("Suddenly, you're filled with knowledge!");
                Console.WriteLine("You now understand all languages of the world.");
                Console.WriteLine("You become a famous translator and live comfortably.");
                Console.WriteLine("\n🎭 ENDING: The Wise Scholar");
                break;

            case "read":
                Console.WriteLine("\nYou pick up a dusty old book.");
                Console.WriteLine("It's a spellbook! You accidentally cast a spell...");
                Console.WriteLine("...and turn yourself into a frog!");
                Console.WriteLine("The librarian sighs and turns you back, but keeps you");
                Console.WriteLine("as her assistant for a year. At least you learned magic!");
                Console.WriteLine("\n🎭 ENDING: The Apprentice");
                break;

            case "ask":
                Console.WriteLine("\n\"Excuse me, madam, can you help me?\" you ask politely.");
                Console.WriteLine("The librarian smiles. \"Such manners! Follow me.\"");
                Console.WriteLine("She leads you to a secret door behind a bookshelf.");
                Console.WriteLine("Behind it is the treasure room! You're rich!");
                Console.WriteLine("\n🎭 ENDING: The Polite Treasure Hunter");
                break;
        }
    }

    static void GreenDoorPath()
    {
        Console.WriteLine("\n--- GREEN DOOR ---");
        Console.WriteLine("You enter what looks like a mad scientist's laboratory!");
        Console.WriteLine("Beakers bubble, sparks fly, and there's a large machine in the corner.");
        Console.WriteLine("A sign reads: 'TIME MACHINE - USE WITH CAUTION'");

        string action = GetChoice("What do you do? (use machine/explore lab/take notes): ", 
            new[] { "use", "explore", "notes" });

        switch (action)
        {
            case "use":
                Console.WriteLine("\nYou step into the time machine and press the big red button.");
                Console.WriteLine("ZAP! You're now in the year 3024!");
                Console.WriteLine("Turns out, the future is pretty cool. You invent the");
                Console.WriteLine("first-ever time travel agency and get rich!");
                Console.WriteLine("\n🎭 ENDING: Time Travel Tycoon");
                break;

            case "explore":
                Console.WriteLine("\nYou start opening drawers and cabinets.");
                Console.WriteLine("You find a potion labeled 'DRINK ME'.");
                
                string drinkChoice = GetChoice("Do you drink it? (yes/no): ", new[] { "yes", "no" });
                
                if (drinkChoice == "yes")
                {
                    Console.WriteLine("\nYou drink the potion. Everything goes blurry...");
                    Console.WriteLine("You wake up as a cat! But a very smart cat.");
                    Console.WriteLine("You live a happy life chasing mice and napping in sunbeams.");
                    Console.WriteLine("\n🎭 ENDING: The Philosopher Cat");
                }
                else
                {
                    Console.WriteLine("\nSmart choice! You find a hidden safe instead.");
                    Console.WriteLine("Inside: gold coins and a note: 'FOR CLEVER ADVENTURERS'");
                    Console.WriteLine("You leave rich and in one piece!");
                    Console.WriteLine("\n🎭 ENDING: The Cautious Winner");
                }
                break;

            case "notes":
                Console.WriteLine("\nYou grab a notebook and start writing down everything.");
                Console.WriteLine("The scientist returns and is impressed by your curiosity.");
                Console.WriteLine("He offers you a job as his assistant with a generous salary.");
                Console.WriteLine("You become a famous scientist yourself years later!");
                Console.WriteLine("\n🎭 ENDING: The Scientist's Protege");
                break;
        }
    }

    static string GetChoice(string prompt, string[] validChoices)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine().ToLower().Trim();

            foreach (string choice in validChoices)
            {
                if (input == choice)
                    return choice;
            }

            Console.WriteLine($"Invalid choice. Please choose: {string.Join("/", validChoices)}");
        }
    }
}
```

## Key Learning Points from Module 3

### 1. Conditional Logic Fundamentals
- **if/else** for basic decision making
- **else if** ladders for multiple conditions
- **switch** for single-value multiple cases
- **ternary operator** for simple inline conditions

### 2. Comparison Operators
- `==` equality
- `!=` inequality
- `<`, `>`, `<=`, `>=` numeric comparisons
- Always use `==` not `=` in conditions

### 3. Logical Operators
- `&&` (AND) - both must be true
- `||` (OR) - at least one must be true
- `!` (NOT) - reverses boolean value
- Short-circuit evaluation for efficiency

### 4. Common Patterns
- Range checking (`x >= min && x <= max`)
- Input validation
- Guard clauses (early returns)
- State machines

### 5. Best Practices
- Put most specific conditions first
- Use meaningful variable names in conditions
- Avoid deep nesting
- Use switch for many related conditions
- Consider readability over cleverness

### 6. Common Pitfalls to Avoid
- Using `=` instead of `==`
- Forgetting curly braces
- Putting semicolon after if
- Wrong order in else-if ladders
- Floating point equality issues

### 7. Real-World Applications
- User input validation
- Business rule enforcement
- Game logic
- Menu systems
- Error handling
- State management