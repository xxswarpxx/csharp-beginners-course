# Module 02: Variables and Data Types - Solutions

## Solution 1: Personal Information Card

```csharp
using System;

class Program
{
    static void Main()
    {
        // Create variables
        string name = "John Doe";
        int age = 25;
        double height = 1.75;
        bool isStudent = true;

        // Display formatted card
        Console.WriteLine("=== PERSONAL INFO CARD ===");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Height: {height} m");
        Console.WriteLine($"Student: {isStudent}");
        Console.WriteLine("==========================");

        // Alternative with user input
        Console.WriteLine("\n--- Now let's create YOUR card ---");
        
        Console.Write("Enter your name: ");
        string userName = Console.ReadLine();
        
        Console.Write("Enter your age: ");
        int userAge = int.Parse(Console.ReadLine());
        
        Console.Write("Enter your height in meters: ");
        double userHeight = double.Parse(Console.ReadLine());
        
        Console.Write("Are you a student? (true/false): ");
        bool userIsStudent = bool.Parse(Console.ReadLine());

        Console.WriteLine("\n=== YOUR PERSONAL INFO CARD ===");
        Console.WriteLine($"Name: {userName}");
        Console.WriteLine($"Age: {userAge}");
        Console.WriteLine($"Height: {userHeight} m");
        Console.WriteLine($"Student: {userIsStudent}");
        Console.WriteLine("===============================");
    }
}
```

## Solution 2: Temperature Converter

```csharp
using System;

class Program
{
    static void Main()
    {
        // Ask for temperature in Celsius
        Console.Write("Enter temperature in Celsius: ");
        double celsius = double.Parse(Console.ReadLine());

        // Convert to Fahrenheit and Kelvin
        double fahrenheit = (celsius * 9 / 5) + 32;
        double kelvin = celsius + 273.15;

        // Display results
        Console.WriteLine("\nTemperature Conversions:");
        Console.WriteLine($"Celsius: {celsius:F1}°C");
        Console.WriteLine($"Fahrenheit: {fahrenheit:F1}°F");
        Console.WriteLine($"Kelvin: {kelvin:F2}K");

        // Bonus: Add input validation
        Console.WriteLine("\n--- With validation ---");
        Console.Write("Enter temperature in Celsius: ");
        if (double.TryParse(Console.ReadLine(), out double validCelsius))
        {
            double validF = (validCelsius * 9 / 5) + 32;
            double validK = validCelsius + 273.15;
            Console.WriteLine($"C: {validCelsius:F1}°C | F: {validF:F1}°F | K: {validK:F2}K");
        }
        else
        {
            Console.WriteLine("Invalid temperature input!");
        }
    }
}
```

## Solution 3: Rectangle Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RECTANGLE CALCULATOR ===\n");

        // Get input
        Console.Write("Enter length: ");
        double length = double.Parse(Console.ReadLine());

        Console.Write("Enter width: ");
        double width = double.Parse(Console.ReadLine());

        // Calculate
        double area = length * width;
        double perimeter = 2 * (length + width);

        // Display with 2 decimal places
        Console.WriteLine("\nRectangle Measurements:");
        Console.WriteLine($"Length: {length:F2}");
        Console.WriteLine($"Width: {width:F2}");
        Console.WriteLine($"Area: {area:F2} square units");
        Console.WriteLine($"Perimeter: {perimeter:F2} units");

        // Bonus: Calculate diagonal using Pythagorean theorem
        double diagonal = Math.Sqrt(Math.Pow(length, 2) + Math.Pow(width, 2));
        Console.WriteLine($"Diagonal: {diagonal:F2} units");
    }
}
```

## Solution 4: Bank Account Balance

```csharp
using System;

class Program
{
    static void Main()
    {
        // Initial balance
        decimal balance = 1000.00m;
        Console.WriteLine($"Initial Balance: {balance:C}\n");

        // Deposit
        Console.Write("Enter deposit amount: ");
        decimal deposit = decimal.Parse(Console.ReadLine());
        
        if (deposit > 0)
        {
            balance += deposit;
            Console.WriteLine($"Deposited: {deposit:C}");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount!");
        }

        // Withdrawal
        Console.Write("\nEnter withdrawal amount: ");
        decimal withdrawal = decimal.Parse(Console.ReadLine());

        if (withdrawal > 0 && withdrawal <= balance)
        {
            balance -= withdrawal;
            Console.WriteLine($"Withdrew: {withdrawal:C}");
        }
        else if (withdrawal > balance)
        {
            Console.WriteLine("Insufficient funds!");
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount!");
        }

        // Final balance
        Console.WriteLine($"\nFinal Balance: {balance:C}");

        // Bonus: Transaction history
        Console.WriteLine("\n=== TRANSACTION SUMMARY ===");
        Console.WriteLine($"Starting Balance: {1000.00m:C}");
        Console.WriteLine($"Deposit: +{deposit:C}");
        Console.WriteLine($"Withdrawal: -{(withdrawal <= 1000.00m ? withdrawal : 0m):C}");
        Console.WriteLine($"Ending Balance: {balance:C}");
    }
}
```

## Solution 5: Type Conversion Practice

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TYPE CONVERSION PRACTICE ===\n");

        // 1. int to double (implicit)
        int intValue = 100;
        double doubleFromInt = intValue; // Implicit conversion
        Console.WriteLine($"int to double: {intValue} → {doubleFromInt:F2}");

        // 2. double to int (explicit)
        double doubleValue = 99.99;
        int intFromDouble = (int)doubleValue; // Explicit cast (truncates)
        Console.WriteLine($"double to int: {doubleValue} → {intFromDouble} (decimal lost!)");

        // 3. string to int using Parse()
        string intString = "123";
        int parsedInt = int.Parse(intString);
        Console.WriteLine($"string to int (Parse): \"{intString}\" → {parsedInt}");

        // 4. string to double using TryParse()
        string doubleString = "45.67";
        if (double.TryParse(doubleString, out double parsedDouble))
        {
            Console.WriteLine($"string to double (TryParse): \"{doubleString}\" → {parsedDouble}");
        }

        // 5. Additional conversions
        Console.WriteLine("\n--- More Conversions ---");
        
        // bool to string
        bool boolValue = true;
        string boolString = boolValue.ToString();
        Console.WriteLine($"bool to string: {boolValue} → \"{boolString}\"");

        // int to bool (0 is false, non-zero is true)
        int zero = 0;
        int nonZero = 42;
        bool boolFromZero = Convert.ToBoolean(zero);
        bool boolFromNonZero = Convert.ToBoolean(nonZero);
        Console.WriteLine($"int to bool: {zero} → {boolFromZero}, {nonZero} → {boolFromNonZero}");

        // char to int (ASCII)
        char letter = 'A';
        int asciiValue = letter;
        Console.WriteLine($"char to int: '{letter}' → {asciiValue}");

        // Convert class
        int converted = Convert.ToInt32("456");
        Console.WriteLine($"Convert.ToInt32(\"456\"): {converted}");
    }
}
```

## Solution 6: Character ASCII Values

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ASCII VALUE EXPLORER ===\n");

        // Get character from user
        Console.Write("Enter a character: ");
        string input = Console.ReadLine();
        
        if (!string.IsNullOrEmpty(input))
        {
            char character = input[0]; // Take first character
            int asciiValue = (int)character;

            Console.WriteLine($"\n'{character}' ASCII value: {asciiValue}");

            // Show next 3 characters
            Console.WriteLine("\nNext characters in ASCII sequence:");
            for (int i = 1; i <= 3; i++)
            {
                char nextChar = (char)(asciiValue + i);
                Console.WriteLine($"{nextChar} ({asciiValue + i})");
            }

            // Bonus: Show previous 3 characters
            Console.WriteLine("\nPrevious characters:");
            for (int i = 1; i <= 3; i++)
            {
                char prevChar = (char)(asciiValue - i);
                Console.WriteLine($"{prevChar} ({asciiValue - i})");
            }

            // Bonus: Show if it's a letter, digit, or symbol
            Console.WriteLine("\nCharacter type:");
            if (char.IsLetter(character))
                Console.WriteLine($"'{character}' is a letter");
            else if (char.IsDigit(character))
                Console.WriteLine($"'{character}' is a digit");
            else
                Console.WriteLine($"'{character}' is a symbol/punctuation");
        }
        else
        {
            Console.WriteLine("No character entered!");
        }
    }
}
```

## Solution 7: Circle Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        // Constants
        const double PI = 3.14159;

        Console.WriteLine("=== CIRCLE CALCULATOR ===\n");

        // Get radius
        Console.Write("Enter radius: ");
        double radius = double.Parse(Console.ReadLine());

        // Calculations
        double diameter = 2 * radius;
        double circumference = 2 * PI * radius;
        double area = PI * radius * radius;

        // Display results
        Console.WriteLine($"\nCircle with radius {radius}:");
        Console.WriteLine($"Diameter: {diameter:F2} units");
        Console.WriteLine($"Circumference: {circumference:F2} units");
        Console.WriteLine($"Area: {area:F2} square units");

        // Bonus: Use Math.PI for more precision
        Console.WriteLine("\n--- Using Math.PI (more precise) ---");
        double preciseCircumference = 2 * Math.PI * radius;
        double preciseArea = Math.PI * radius * radius;
        Console.WriteLine($"Circumference: {preciseCircumference:F2} units");
        Console.WriteLine($"Area: {preciseArea:F2} square units");

        // Bonus: Calculate volume of sphere
        double volume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        Console.WriteLine($"\nSphere Volume: {volume:F2} cubic units");
    }
}
```

## Solution 8: Grade Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GRADE CALCULATOR ===\n");

        // Get test scores
        Console.Write("Enter test score 1: ");
        double score1 = double.Parse(Console.ReadLine());

        Console.Write("Enter test score 2: ");
        double score2 = double.Parse(Console.ReadLine());

        Console.Write("Enter test score 3: ");
        double score3 = double.Parse(Console.ReadLine());

        // Calculate average
        double average = (score1 + score2 + score3) / 3;

        // Determine letter grade
        string letterGrade;
        if (average >= 90)
            letterGrade = "A";
        else if (average >= 80)
            letterGrade = "B";
        else if (average >= 70)
            letterGrade = "C";
        else if (average >= 60)
            letterGrade = "D";
        else
            letterGrade = "F";

        // Display results
        Console.WriteLine($"\nAverage Score: {average:F1}");
        Console.WriteLine($"Letter Grade: {letterGrade}");

        // Bonus: Plus/minus system
        Console.WriteLine("\n--- Detailed Grade ---");
        string detailedGrade;
        if (average >= 90)
        {
            if (average >= 97)
                detailedGrade = "A+";
            else if (average >= 93)
                detailedGrade = "A";
            else
                detailedGrade = "A-";
        }
        else if (average >= 80)
        {
            if (average >= 87)
                detailedGrade = "B+";
            else if (average >= 83)
                detailedGrade = "B";
            else
                detailedGrade = "B-";
        }
        // ... continue for other grades
        else
        {
            detailedGrade = letterGrade;
        }
        Console.WriteLine($"Detailed Grade: {detailedGrade}");

        // Bonus: GPA calculation
        double gpa = average / 25; // Simplified GPA (0-4 scale)
        Console.WriteLine($"Estimated GPA: {gpa:F2}");
    }
}
```

## Solution 9: Time Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TIME CALCULATOR ===\n");

        // Get seconds from user
        Console.Write("Enter seconds: ");
        int totalSeconds = int.Parse(Console.ReadLine());

        // Calculate hours, minutes, seconds
        int hours = totalSeconds / 3600;
        int remainingSeconds = totalSeconds % 3600;
        int minutes = remainingSeconds / 60;
        int seconds = remainingSeconds % 60;

        // Display in HH:MM:SS format
        Console.WriteLine($"\n{totalSeconds} seconds = {hours:D2}:{minutes:D2}:{seconds:D2}");
        Console.WriteLine($"({hours} hour{(hours != 1 ? "s" : "")}, {minutes} minute{(minutes != 1 ? "s" : "")}, {seconds} second{(seconds != 1 ? "s" : "")})");

        // Bonus: Convert to different formats
        Console.WriteLine("\n--- Other Formats ---");
        Console.WriteLine($"Minutes: {totalSeconds / 60.0:F2} minutes");
        Console.WriteLine($"Hours: {totalSeconds / 3600.0:F2} hours");
        Console.WriteLine($"Days: {totalSeconds / 86400.0:F4} days");

        // Bonus: Countdown display
        Console.WriteLine("\n--- Countdown Preview ---");
        Console.Write("Countdown from 10: ");
        for (int i = 10; i > 0; i--)
        {
            Console.Write($"{i}... ");
        }
        Console.WriteLine("Liftoff! 🚀");
    }
}
```

## Solution 10: Currency Converter

```csharp
using System;

class Program
{
    static void Main()
    {
        // Exchange rate constants
        const decimal USD_TO_EUR = 0.85m;
        const decimal USD_TO_GBP = 0.73m;
        const decimal USD_TO_JPY = 110.25m;
        const decimal USD_TO_CAD = 1.25m;
        const decimal USD_TO_AUD = 1.35m;

        Console.WriteLine("=== CURRENCY CONVERTER ===\n");

        // Get USD amount
        Console.Write("Enter amount in USD: ");
        decimal usdAmount = decimal.Parse(Console.ReadLine());

        // Convert to different currencies
        decimal eurAmount = usdAmount * USD_TO_EUR;
        decimal gbpAmount = usdAmount * USD_TO_GBP;
        decimal jpyAmount = usdAmount * USD_TO_JPY;
        decimal cadAmount = usdAmount * USD_TO_CAD;
        decimal audAmount = usdAmount * USD_TO_AUD;

        // Display conversions
        Console.WriteLine("\nCurrency Conversions:");
        Console.WriteLine($"EUR: {eurAmount:C2} (using € symbol)");
        Console.WriteLine($"GBP: {gbpAmount:C2} (using £ symbol)");
        Console.WriteLine($"JPY: {jpyAmount:C0} (Japanese Yen, no decimals)");
        Console.WriteLine($"CAD: {cadAmount:C2} (Canadian Dollar)");
        Console.WriteLine($"AUD: {audAmount:C2} (Australian Dollar)");

        // Bonus: Show exchange rates
        Console.WriteLine("\n--- Exchange Rates (1 USD =) ---");
        Console.WriteLine($"EUR: {USD_TO_EUR:F2}");
        Console.WriteLine($"GBP: {USD_TO_GBP:F2}");
        Console.WriteLine($"JPY: {USD_TO_JPY:F0}");
        Console.WriteLine($"CAD: {USD_TO_CAD:F2}");
        Console.WriteLine($"AUD: {USD_TO_AUD:F2}");

        // Bonus: Reverse conversion
        Console.WriteLine("\n--- Reverse Conversion (Foreign to USD) ---");
        Console.Write("Enter amount in EUR to convert to USD: ");
        decimal eurInput = decimal.Parse(Console.ReadLine());
        decimal usdFromEur = eurInput / USD_TO_EUR;
        Console.WriteLine($"{eurInput:C2} EUR = {usdFromEur:C2} USD");
    }
}
```

## Solution 11: BMI Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BMI CALCULATOR ===\n");

        // Get user input
        Console.Write("Enter weight (kg): ");
        double weight = double.Parse(Console.ReadLine());

        Console.Write("Enter height (m): ");
        double height = double.Parse(Console.ReadLine());

        // Calculate BMI
        double bmi = weight / (height * height);

        // Determine category
        string category;
        if (bmi < 18.5)
            category = "Underweight";
        else if (bmi < 25)
            category = "Normal weight";
        else if (bmi < 30)
            category = "Overweight";
        else
            category = "Obese";

        // Display results
        Console.WriteLine($"\nYour BMI: {bmi:F1}");
        Console.WriteLine($"Category: {category}");

        // Bonus: Healthy weight range
        double minHealthyWeight = 18.5 * height * height;
        double maxHealthyWeight = 24.9 * height * height;
        Console.WriteLine($"\nHealthy weight range for your height:");
        Console.WriteLine($"{minHealthyWeight:F1} kg - {maxHealthyWeight:F1} kg");

        // Bonus: BMI Prime (ratio to upper limit of normal)
        double bmiPrime = bmi / 25;
        Console.WriteLine($"BMI Prime: {bmiPrime:F2} (normal = 1.0)");

        // Bonus: Ponderal Index (alternative measure)
        double ponderalIndex = weight / Math.Pow(height, 3);
        Console.WriteLine($"Ponderal Index: {ponderalIndex:F2} kg/m³");
    }
}
```

## Solution 12: Shopping Cart

```csharp
using System;

class Program
{
    static void Main()
    {
        const decimal TAX_RATE = 0.08m; // 8%
        const decimal DISCOUNT_THRESHOLD = 100m;
        const decimal DISCOUNT_RATE = 0.10m; // 10%

        Console.WriteLine("=== SHOPPING CART ===\n");

        // Get item prices
        Console.Write("Item 1 price: ");
        decimal item1 = decimal.Parse(Console.ReadLine());

        Console.Write("Item 2 price: ");
        decimal item2 = decimal.Parse(Console.ReadLine());

        Console.Write("Item 3 price: ");
        decimal item3 = decimal.Parse(Console.ReadLine());

        // Calculate subtotal
        decimal subtotal = item1 + item2 + item3;

        // Calculate discount
        decimal discount = 0;
        if (subtotal > DISCOUNT_THRESHOLD)
        {
            discount = subtotal * DISCOUNT_RATE;
        }

        decimal afterDiscount = subtotal - discount;

        // Calculate tax
        decimal tax = afterDiscount * TAX_RATE;

        // Calculate total
        decimal total = afterDiscount + tax;

        // Display receipt
        Console.WriteLine("\n" + new string('-', 40));
        Console.WriteLine("RECEIPT".PadLeft(25));
        Console.WriteLine(new string('-', 40));

        Console.WriteLine($"Item 1: {item1,15:C2}");
        Console.WriteLine($"Item 2: {item2,15:C2}");
        Console.WriteLine($"Item 3: {item3,15:C2}");
        Console.WriteLine(new string('-', 40));
        Console.WriteLine($"Subtotal: {subtotal,15:C2}");

        if (discount > 0)
        {
            Console.WriteLine($"Discount ({DISCOUNT_RATE:P0}): -{discount,13:C2}");
            Console.WriteLine($"After discount: {afterDiscount,14:C2}");
        }

        Console.WriteLine($"Tax ({TAX_RATE:P0}): {tax,19:C2}");
        Console.WriteLine(new string('=', 40));
        Console.WriteLine($"TOTAL: {total,19:C2}");
        Console.WriteLine(new string('=', 40));

        // Bonus: Payment processing
        Console.Write("\nEnter payment amount: ");
        decimal payment = decimal.Parse(Console.ReadLine());

        if (payment >= total)
        {
            decimal change = payment - total;
            Console.WriteLine($"Change: {change:C2}");
            Console.WriteLine("Thank you for shopping!");
        }
        else
        {
            decimal shortAmount = total - payment;
            Console.WriteLine($"Insufficient payment. You need {shortAmount:C2} more.");
        }
    }
}
```

## Solution 13: Data Type Sizes

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== C# DATA TYPES ===\n");
        Console.WriteLine($"{"Type",-10} {"Size",-6} {"Min",-25} {"Max",-25}");
        Console.WriteLine(new string('-', 70));

        // Integer types
        Console.WriteLine($"{"byte",-10} {sizeof(byte),-6} {byte.MinValue,-25} {byte.MaxValue,-25}");
        Console.WriteLine($"{"sbyte",-10} {sizeof(sbyte),-6} {sbyte.MinValue,-25} {sbyte.MaxValue,-25}");
        Console.WriteLine($"{"short",-10} {sizeof(short),-6} {short.MinValue,-25} {short.MaxValue,-25}");
        Console.WriteLine($"{"ushort",-10} {sizeof(ushort),-6} {ushort.MinValue,-25} {ushort.MaxValue,-25}");
        Console.WriteLine($"{"int",-10} {sizeof(int),-6} {int.MinValue,-25} {int.MaxValue,-25}");
        Console.WriteLine($"{"uint",-10} {sizeof(uint),-6} {uint.MinValue,-25} {uint.MaxValue,-25}");
        Console.WriteLine($"{"long",-10} {sizeof(long),-6} {long.MinValue,-25} {long.MaxValue,-25}");
        Console.WriteLine($"{"ulong",-10} {sizeof(ulong),-6} {ulong.MinValue,-25} {ulong.MaxValue,-25}");

        // Floating point types
        Console.WriteLine($"{"float",-10} {sizeof(float),-6} {float.MinScientific(),-25} {float.MaxScientific(),-25}");
        Console.WriteLine($"{"double",-10} {sizeof(double),-6} {double.MinValue.ToString("E2"),-25} {double.MaxValue.ToString("E2"),-25}");
        
        // Decimal (sizeof doesn't work with decimal)
        Console.WriteLine($"{"decimal",-10} {"16",-6} {decimal.MinValue,-25} {decimal.MaxValue,-25}");

        // Other types
        Console.WriteLine($"{"bool",-10} {"1",-6} {"false",-25} {"true",-25}");
        Console.WriteLine($"{"char",-10} {sizeof(char),-6} {char.MinValue,-25} {char.MaxValue,-25}");

        // Bonus: Show actual memory usage with arrays
        Console.WriteLine("\n=== MEMORY USAGE EXAMPLES ===");
        Console.WriteLine($"int[1000] array: {1000 * sizeof(int)} bytes");
        Console.WriteLine($"double[1000] array: {1000 * sizeof(double)} bytes");
        Console.WriteLine($"string[1000] (references only): {1000 * IntPtr.Size} bytes + string data");
    }

    // Helper method to format float.MinValue/MaxValue
    static string MinScientific() => float.MinValue.ToString("E2");
    static string MaxScientific() => float.MaxValue.ToString("E2");
}
```

## Solution 14: Variable Swap

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== VARIABLE SWAP ===\n");

        // Method 1: Using a temporary variable
        Console.WriteLine("Method 1: Using temporary variable");
        int a = 5, b = 10;
        Console.WriteLine($"Before swap: a = {a}, b = {b}");

        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"After swap:  a = {a}, b = {b}");

        // Method 2: Without temporary variable (arithmetic)
        Console.WriteLine("\nMethod 2: Arithmetic (works only with numbers)");
        int x = 5, y = 10;
        Console.WriteLine($"Before swap: x = {x}, y = {y}");

        x = x + y; // x = 15
        y = x - y; // y = 5
        x = x - y; // x = 10
        Console.WriteLine($"After swap:  x = {x}, y = {y}");

        // Method 3: XOR swap (bitwise, numbers only)
        Console.WriteLine("\nMethod 3: XOR bitwise");
        int p = 5, q = 10;
        Console.WriteLine($"Before swap: p = {p}, q = {q}");

        p = p ^ q;
        q = p ^ q;
        p = p ^ q;
        Console.WriteLine($"After swap:  p = {p}, q = {q}");

        // Method 4: Using tuples (C# 7.0+)
        Console.WriteLine("\nMethod 4: Using tuples (modern C#)");
        int m = 5, n = 10;
        Console.WriteLine($"Before swap: m = {m}, n = {n}");

        (m, n) = (n, m);
        Console.WriteLine($"After swap:  m = {m}, n = {n}");

        // Bonus: Swap strings
        Console.WriteLine("\n=== STRING SWAP ===");
        string str1 = "Hello", str2 = "World";
        Console.WriteLine($"Before swap: str1 = \"{str1}\", str2 = \"{str2}\"");

        (str1, str2) = (str2, str1);
        Console.WriteLine($"After swap:  str1 = \"{str1}\", str2 = \"{str2}\"");
    }
}
```

## Solution 15: Compound Interest Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== COMPOUND INTEREST CALCULATOR ===\n");

        // Get input
        Console.Write("Principal amount: $");
        decimal principal = decimal.Parse(Console.ReadLine());

        Console.Write("Annual interest rate (%): ");
        double ratePercent = double.Parse(Console.ReadLine());
        double rate = ratePercent / 100;

        Console.Write("Number of years: ");
        int years = int.Parse(Console.ReadLine());

        Console.Write("Compounds per year: ");
        int compoundsPerYear = int.Parse(Console.ReadLine());

        // Calculate compound interest
        // Formula: A = P(1 + r/n)^(nt)
        double ratePerPeriod = rate / compoundsPerYear;
        int totalPeriods = years * compoundsPerYear;
        
        double multiplier = Math.Pow(1 + ratePerPeriod, totalPeriods);
        decimal finalAmount = principal * (decimal)multiplier;
        decimal interestEarned = finalAmount - principal;

        // Display results
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("INVESTMENT SUMMARY");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Principal: {principal:C2}");
        Console.WriteLine($"Interest Rate: {ratePercent:F2}%");
        Console.WriteLine($"Time Period: {years} year{(years != 1 ? "s" : "")}");
        Console.WriteLine($"Compounding: {compoundsPerYear} time{(compoundsPerYear != 1 ? "s" : "")} per year");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine($"Final Amount: {finalAmount:C2}");
        Console.WriteLine($"Interest Earned: {interestEarned:C2}");
        Console.WriteLine($"Effective APY: {((double)finalAmount / (double)principal - 1) * 100:F2}%");

        // Bonus: Year-by-year breakdown
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("YEAR-BY-YEAR BREAKDOWN");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"{"Year",-6} {"Starting",12} {"Interest",12} {"Ending",12}");
        Console.WriteLine(new string('-', 42));

        decimal currentBalance = principal;
        for (int year = 1; year <= years; year++)
        {
            decimal startingBalance = currentBalance;
            decimal yearlyInterest = 0;

            for (int period = 1; period <= compoundsPerYear; period++)
            {
                decimal periodInterest = currentBalance * (decimal)ratePerPeriod;
                yearlyInterest += periodInterest;
                currentBalance += periodInterest;
            }

            Console.WriteLine($"{year,-6} {startingBalance,12:C2} {yearlyInterest,12:C2} {currentBalance,12:C2}");
        }

        // Bonus: Compare different compounding frequencies
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("COMPOUNDING FREQUENCY COMPARISON");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"{"Frequency",-12} {"Final Amount",-15} {"Interest",-15}");
        Console.WriteLine(new string('-', 42));

        int[] frequencies = { 1, 2, 4, 12, 365 };
        foreach (int freq in frequencies)
        {
            double freqRate = rate / freq;
            int freqPeriods = years * freq;
            double freqMultiplier = Math.Pow(1 + freqRate, freqPeriods);
            decimal freqAmount = principal * (decimal)freqMultiplier;
            
            string freqName = freq switch
            {
                1 => "Annually",
                2 => "Semi-annually",
                4 => "Quarterly",
                12 => "Monthly",
                365 => "Daily",
                _ => freq.ToString()
            };

            Console.WriteLine($"{freqName,-12} {freqAmount,15:C2} {freqAmount - principal,15:C2}");
        }
    }
}
```

## Bonus Challenge: Scientific Calculator (Precision Comparison)

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PRECISION COMPARISON: float vs double vs decimal ===\n");
        Console.WriteLine("This demonstrates why decimal is better for financial calculations");
        Console.WriteLine(new string('=', 70));

        // 1. Division example (1/3)
        Console.WriteLine("\n1. 1/3 Calculation:");
        float floatThird = 1f / 3f;
        double doubleThird = 1.0 / 3.0;
        decimal decimalThird = 1m / 3m;

        Console.WriteLine($"float:   {floatThird:F20}");
        Console.WriteLine($"double:  {doubleThird:F20}");
        Console.WriteLine($"decimal: {decimalThird:F20}");
        Console.WriteLine($"Note: float loses precision after 7 digits, double after 15, decimal is exact");

        // 2. The famous 0.1 + 0.2 problem
        Console.WriteLine("\n2. 0.1 + 0.2:");
        float floatSum = 0.1f + 0.2f;
        double doubleSum = 0.1 + 0.2;
        decimal decimalSum = 0.1m + 0.2m;

        Console.WriteLine($"float:   {floatSum:F20} {(floatSum == 0.3f ? "✓" : "❌")}");
        Console.WriteLine($"double:  {doubleSum:F20} {(doubleSum == 0.3 ? "✓" : "❌")}");
        Console.WriteLine($"decimal: {decimalSum:F20} {(decimalSum == 0.3m ? "✓" : "❌")}");
        Console.WriteLine("Only decimal represents 0.1 + 0.2 exactly!");

        // 3. Accumulated error example
        Console.WriteLine("\n3. Accumulated Error: Add 0.1 ten times (should be 1.0)");
        
        float floatAccum = 0f;
        double doubleAccum = 0.0;
        decimal decimalAccum = 0m;

        for (int i = 0; i < 10; i++)
        {
            floatAccum += 0.1f;
            doubleAccum += 0.1;
            decimalAccum += 0.1m;
        }

        Console.WriteLine($"float:   {floatAccum:F20} (error: {Math.Abs(floatAccum - 1.0f):E2})");
        Console.WriteLine($"double:  {doubleAccum:F20} (error: {Math.Abs(doubleAccum - 1.0):E2})");
        Console.WriteLine($"decimal: {decimalAccum:F20} (error: {Math.Abs(decimalAccum - 1.0m):E2})");

        // 4. Multiplication accumulation
        Console.WriteLine("\n4. Multiplication Accumulation: Multiply 0.1 by 10 ten times");
        
        float floatMult = 0.1f;
        double doubleMult = 0.1;
        decimal decimalMult = 0.1m;

        for (int i = 0; i < 10; i++)
        {
            floatMult *= 10;
            doubleMult *= 10;
            decimalMult *= 10;
        }

        Console.WriteLine($"float:   {floatMult:F20} (should be 100,000,000?)");
        Console.WriteLine($"double:  {doubleMult:F20}");
        Console.WriteLine($"decimal: {decimalMult:F20}");

        // 5. Very small vs very large numbers
        Console.WriteLine("\n5. Extreme Values:");
        
        float floatSmall = 1e-45f; // Smallest possible float
        double doubleSmall = 1e-324; // Smallest possible double
        // decimal has fixed precision

        Console.WriteLine($"float min positive: {floatSmall:E}");
        Console.WriteLine($"double min positive: {doubleSmall:E}");
        Console.WriteLine($"decimal min positive: {1e-28m:E}");

        // 6. Practical example: Financial calculation
        Console.WriteLine("\n6. Financial Calculation: $0.10 added 1000 times");
        
        decimal financialDecimal = 0m;
        double financialDouble = 0.0;

        for (int i = 0; i < 1000; i++)
        {
            financialDecimal += 0.10m;
            financialDouble += 0.10;
        }

        Console.WriteLine($"decimal: {financialDecimal:C} (exact)");
        Console.WriteLine($"double:  {financialDouble:C} (error: {financialDouble - 100.0:C})");
        
        double error = Math.Abs(financialDouble - 100.0);
        Console.WriteLine($"Error with double: {error:C}");

        // Summary
        Console.WriteLine("\n" + new string('=', 70));
        Console.WriteLine("SUMMARY");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("✓ float:  Fast, low precision (6-9 digits), use for graphics/games");
        Console.WriteLine("✓ double: Default, good balance (15-17 digits), use for science");
        Console.WriteLine("✓ decimal: Slow, exact decimal representation, USE FOR MONEY!");
        Console.WriteLine("\nRule of thumb: Use decimal whenever you're dealing with money!");
    }
}
```

## Common Mistakes and Solutions

### Mistake 1: Integer Division
```csharp
// Wrong
double result = 5 / 2;  // result = 2.0, not 2.5!

// Correct
double result = 5.0 / 2.0;  // result = 2.5
double result = (double)5 / 2;  // Also works
```

### Mistake 2: Forgetting 'm' suffix for decimal
```csharp
// Wrong
decimal price = 19.99;  // Compiler error!

// Correct
decimal price = 19.99m;
```

### Mistake 3: Not handling Parse exceptions
```csharp
// Wrong - crashes if user enters "abc"
int age = int.Parse(Console.ReadLine());

// Better
if (int.TryParse(Console.ReadLine(), out int age))
{
    Console.WriteLine($"Age: {age}");
}
else
{
    Console.WriteLine("Invalid input!");
}
```

### Mistake 4: Using double for money
```csharp
// Wrong - accumulates errors
double total = 0;
for (int i = 0; i < 100; i++)
    total += 0.10;  // Not exactly 10.00!

// Correct
decimal total = 0m;
for (int i = 0; i < 100; i++)
    total += 0.10m;  // Exactly 10.00!
```

## Performance Comparison

```csharp
// This shows why different types exist
class PerformanceDemo
{
    static void Main()
    {
        const int ITERATIONS = 10_000_000;
        
        // Test float performance
        var watch = System.Diagnostics.Stopwatch.StartNew();
        float floatResult = 0;
        for (int i = 0; i < ITERATIONS; i++)
            floatResult += i * 0.1f;
        watch.Stop();
        Console.WriteLine($"float: {watch.ElapsedMilliseconds}ms");

        // Test double performance
        watch.Restart();
        double doubleResult = 0;
        for (int i = 0; i < ITERATIONS; i++)
            doubleResult += i * 0.1;
        watch.Stop();
        Console.WriteLine($"double: {watch.ElapsedMilliseconds}ms");

        // Test decimal performance
        watch.Restart();
        decimal decimalResult = 0;
        for (int i = 0; i < ITERATIONS; i++)
            decimalResult += i * 0.1m;
        watch.Stop();
        Console.WriteLine($"decimal: {watch.ElapsedMilliseconds}ms (much slower!)");
    }
}
```

## Key Learning Points

1. **Choose the right type for the job**
   - `int` for counting, ages, indices
   - `double` for scientific calculations, measurements
   - `decimal` for money, financial calculations
   - `bool` for true/false conditions
   - `string` for text

2. **Type conversion rules**
   - Implicit: when no data loss (int → double)
   - Explicit: when data loss possible (double → int)
   - Use Parse/TryParse for string conversions

3. **Precision matters**
   - float: ~7 digits precision
   - double: ~15 digits precision
   - decimal: 28-29 digits precision, exact decimal representation

4. **Constants** for fixed values improve code readability and maintainability

5. **Always validate user input** - never assume users will enter valid data