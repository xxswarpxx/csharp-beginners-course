using System;

namespace Module02.Examples
{
    class ConstantsExample
    {
        // Class-level constants
        const string COURSE_NAME = "C# Programming";
        const int MAX_STUDENTS = 30;
        const double VERSION = 1.0;

        // Readonly fields (can be set in constructor, then readonly)
        static readonly DateTime COURSE_START_DATE = new DateTime(2024, 1, 15);
        static readonly string INSTITUTION_NAME;

        // Static constructor for readonly fields
        static ConstantsExample()
        {
            INSTITUTION_NAME = "CodeCademy University";
        }

        static void Main()
        {
            Console.WriteLine("=== CONSTANTS IN C# ===\n");

            // ===== 1. BASIC CONSTANTS =====
            Console.WriteLine("1. BASIC CONSTANTS");
            Console.WriteLine(new string('-', 50));

            // Local constants
            const int DAYS_IN_WEEK = 7;
            const double PI = 3.14159;
            const string GREETING = "Hello, World!";

            Console.WriteLine($"DAYS_IN_WEEK: {DAYS_IN_WEEK}");
            Console.WriteLine($"PI: {PI}");
            Console.WriteLine($"GREETING: {GREETING}");

            // The following line would cause a compile error:
            // PI = 3.14; // ERROR! Cannot modify a constant

            // ===== 2. MATHEMATICAL CONSTANTS =====
            Console.WriteLine("\n2. MATHEMATICAL CONSTANTS");
            Console.WriteLine(new string('-', 50));

            // Using Math constants
            Console.WriteLine($"Math.PI: {Math.PI}");
            Console.WriteLine($"Math.E (Euler's number): {Math.E}");
            Console.WriteLine($"Math.Tau (2π): {Math.Tau}");

            // Custom mathematical constants
            const double GOLDEN_RATIO = 1.618033988749895;
            const double SPEED_OF_LIGHT = 299_792_458; // meters per second
            const double GRAVITY = 9.80665; // m/s²

            Console.WriteLine($"Golden Ratio (φ): {GOLDEN_RATIO}");
            Console.WriteLine($"Speed of Light: {SPEED_OF_LIGHT:N0} m/s");
            Console.WriteLine($"Gravity (g): {GRAVITY} m/s²");

            // ===== 3. PHYSICAL CONSTANTS =====
            Console.WriteLine("\n3. PHYSICAL CONSTANTS");
            Console.WriteLine(new string('-', 50));

            const double PLANCK_CONSTANT = 6.62607015e-34; // J⋅s
            const double BOLTZMANN_CONSTANT = 1.380649e-23; // J/K
            const double AVOGADRO_NUMBER = 6.02214076e23; // mol⁻¹

            Console.WriteLine($"Planck's Constant: {PLANCK_CONSTANT:E} J⋅s");
            Console.WriteLine($"Boltzmann Constant: {BOLTZMANN_CONSTANT:E} J/K");
            Console.WriteLine($"Avogadro's Number: {AVOGADRO_NUMBER:E} mol⁻¹");

            // ===== 4. PROGRAM CONFIGURATION CONSTANTS =====
            Console.WriteLine("\n4. PROGRAM CONFIGURATION CONSTANTS");
            Console.WriteLine(new string('-', 50));

            const string APPLICATION_NAME = "Banking System";
            const int MAX_LOGIN_ATTEMPTS = 3;
            const int SESSION_TIMEOUT_MINUTES = 20;
            const decimal MINIMUM_BALANCE = 100.00m;
            const double INTEREST_RATE = 0.025; // 2.5%

            Console.WriteLine($"Application: {APPLICATION_NAME}");
            Console.WriteLine($"Max Login Attempts: {MAX_LOGIN_ATTEMPTS}");
            Console.WriteLine($"Session Timeout: {SESSION_TIMEOUT_MINUTES} minutes");
            Console.WriteLine($"Minimum Balance: {MINIMUM_BALANCE:C}");
            Console.WriteLine($"Interest Rate: {INTEREST_RATE:P1}");

            // ===== 5. ENUMERATION CONSTANTS =====
            Console.WriteLine("\n5. ENUMERATION CONSTANTS");
            Console.WriteLine(new string('-', 50));

            // Using enum for related constants
            Days today = Days.Wednesday;
            Status currentStatus = Status.Active;

            Console.WriteLine($"Today is: {today} (Value: {(int)today})");
            Console.WriteLine($"Status: {currentStatus} (Value: {(int)currentStatus})");

            // Loop through enum values
            Console.WriteLine("\nAll Days:");
            foreach (Days day in Enum.GetValues(typeof(Days)))
            {
                Console.WriteLine($"  {day} = {(int)day}");
            }

            // ===== 6. CONSTANTS VS READONLY =====
            Console.WriteLine("\n6. CONSTANTS VS READONLY FIELDS");
            Console.WriteLine(new string('-', 50));

            // Constants are compile-time constants
            Console.WriteLine($"COURSE_NAME (const): {COURSE_NAME}");
            Console.WriteLine($"MAX_STUDENTS (const): {MAX_STUDENTS}");
            Console.WriteLine($"VERSION (const): {VERSION}");

            // Readonly fields are runtime constants
            Console.WriteLine($"COURSE_START_DATE (readonly): {COURSE_START_DATE:d}");
            Console.WriteLine($"INSTITUTION_NAME (readonly): {INSTITUTION_NAME}");

            // ===== 7. PRACTICAL EXAMPLES WITH CONSTANTS =====
            Console.WriteLine("\n7. PRACTICAL EXAMPLES");
            Console.WriteLine(new string('-', 50));

            // Example 1: Circle calculations
            const double PI_VALUE = 3.14159;
            double radius = 5.0;

            double area = PI_VALUE * radius * radius;
            double circumference = 2 * PI_VALUE * radius;

            Console.WriteLine($"Circle with radius {radius}:");
            Console.WriteLine($"  Area: {area:F2}");
            Console.WriteLine($"  Circumference: {circumference:F2}");

            // Example 2: Temperature conversion
            const double ABSOLUTE_ZERO_C = -273.15;
            double celsius = 25.0;
            double kelvin = celsius - ABSOLUTE_ZERO_C;

            Console.WriteLine($"\nTemperature:");
            Console.WriteLine($"  {celsius}°C = {kelvin}K");
            Console.WriteLine($"  Absolute zero: {ABSOLUTE_ZERO_C}°C");

            // Example 3: Loan calculator
            const decimal INTEREST_RATE_ANNUAL = 0.05m; // 5%
            const int MONTHS_IN_YEAR = 12;

            decimal principal = 10000m;
            int years = 5;

            decimal monthlyRate = INTEREST_RATE_ANNUAL / MONTHS_IN_YEAR;
            int totalMonths = years * MONTHS_IN_YEAR;

            // Simple interest calculation
            decimal totalInterest = principal * INTEREST_RATE_ANNUAL * years;
            decimal totalAmount = principal + totalInterest;

            Console.WriteLine($"\nLoan of {principal:C} for {years} years at {INTEREST_RATE_ANNUAL:P0}:");
            Console.WriteLine($"  Total Interest: {totalInterest:C}");
            Console.WriteLine($"  Total to Pay: {totalAmount:C}");
            Console.WriteLine($"  Monthly Payment: {totalAmount / totalMonths:C}");

            // Example 4: Data validation
            const int MIN_AGE = 0;
            const int MAX_AGE = 150;
            const int MIN_SCORE = 0;
            const int MAX_SCORE = 100;

            int testAge = 25;
            int testScore = 85;

            Console.WriteLine($"\nValidation Ranges:");
            Console.WriteLine($"  Age {testAge} is valid: {testAge >= MIN_AGE && testAge <= MAX_AGE}");
            Console.WriteLine($"  Score {testScore} is valid: {testScore >= MIN_SCORE && testScore <= MAX_SCORE}");

            // Example 5: Unit conversion
            const double CM_PER_INCH = 2.54;
            const double KG_PER_LB = 0.453592;

            double inches = 12;
            double pounds = 150;

            double centimeters = inches * CM_PER_INCH;
            double kilograms = pounds * KG_PER_LB;

            Console.WriteLine($"\nUnit Conversions:");
            Console.WriteLine($"  {inches} inches = {centimeters:F2} cm");
            Console.WriteLine($"  {pounds} pounds = {kilograms:F2} kg");

            // ===== 8. MAGIC NUMBERS VS CONSTANTS =====
            Console.WriteLine("\n8. MAGIC NUMBERS VS CONSTANTS");
            Console.WriteLine(new string('-', 50));

            // Bad practice - magic numbers
            Console.WriteLine("Bad (magic numbers):");
            double badTotal = 100 * 1.08 * 0.9; // What do these numbers mean?

            // Good practice - named constants
            const decimal PRICE = 100m;
            const decimal TAX_RATE = 0.08m;
            const decimal DISCOUNT_RATE = 0.10m;

            decimal goodTotal = PRICE * (1 + TAX_RATE) * (1 - DISCOUNT_RATE);
            Console.WriteLine($"Good (named constants):");
            Console.WriteLine($"  Price: {PRICE:C}");
            Console.WriteLine($"  Tax Rate: {TAX_RATE:P0}");
            Console.WriteLine($"  Discount: {DISCOUNT_RATE:P0}");
            Console.WriteLine($"  Total: {goodTotal:C}");

            // ===== 9. CONSTANTS IN DIFFERENT SCOPES =====
            Console.WriteLine("\n9. CONSTANTS IN DIFFERENT SCOPES");
            Console.WriteLine(new string('-', 50));

            // Class-level constants (visible throughout class)
            Console.WriteLine($"Class-level constant: {COURSE_NAME}");

            // Method-level constants (visible only in this method)
            const string METHOD_CONSTANT = "I'm only visible in Main";
            Console.WriteLine($"Method-level constant: {METHOD_CONSTANT}");

            // Block-level constants
            if (true)
            {
                const string BLOCK_CONSTANT = "I'm only visible in this block";
                Console.WriteLine($"  Block-level constant: {BLOCK_CONSTANT}");
            }
            // The following line would cause an error:
            // Console.WriteLine(BLOCK_CONSTANT); // Not accessible here

            // ===== 10. CONSTANT EXPRESSIONS =====
            Console.WriteLine("\n10. CONSTANT EXPRESSIONS");
            Console.WriteLine(new string('-', 50));

            // Constants can be initialized with constant expressions
            const int HOURS_PER_DAY = 24;
            const int MINUTES_PER_DAY = HOURS_PER_DAY * 60;
            const int SECONDS_PER_DAY = MINUTES_PER_DAY * 60;

            Console.WriteLine($"Hours in day: {HOURS_PER_DAY}");
            Console.WriteLine($"Minutes in day: {MINUTES_PER_DAY:N0}");
            Console.WriteLine($"Seconds in day: {SECONDS_PER_DAY:N0}");

            // More complex constant expressions
            const double AREA_OF_UNIT_CIRCLE = PI * 1 * 1;
            const double CIRCUMFERENCE_OF_UNIT_CIRCLE = 2 * PI * 1;

            Console.WriteLine($"Area of unit circle: {AREA_OF_UNIT_CIRCLE:F4}");
            Console.WriteLine($"Circumference of unit circle: {CIRCUMFERENCE_OF_UNIT_CIRCLE:F4}");

            // ===== SUMMARY =====
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("KEY POINTS ABOUT CONSTANTS");
            Console.WriteLine(new string('=', 60));

            Console.WriteLine("✓ Constants are immutable (cannot change)");
            Console.WriteLine("✓ Use ALL_CAPS naming convention for constants");
            Console.WriteLine("✓ Constants improve code readability");
            Console.WriteLine("✓ Constants make code easier to maintain");
            Console.WriteLine("✓ Use 'const' for compile-time constants");
            Console.WriteLine("✓ Use 'static readonly' for runtime constants");
            Console.WriteLine("✓ Avoid magic numbers - use named constants");
            Console.WriteLine("✓ Constants can be at class, method, or block level");
        }
    }

    // Enum for days of week
    enum Days
    {
        Sunday = 1,
        Monday = 2,
        Tuesday = 3,
        Wednesday = 4,
        Thursday = 5,
        Friday = 6,
        Saturday = 7
    }

    // Enum for status
    enum Status
    {
        Inactive = 0,
        Active = 1,
        Suspended = 2,
        Deleted = 3
    }
}