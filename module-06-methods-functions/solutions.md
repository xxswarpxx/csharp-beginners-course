# Module 06: Methods and Functions - Solutions

## Solution 1: Basic Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== CALCULATOR ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "5") break;

            if (choice != "1" && choice != "2" && choice != "3" && choice != "4")
            {
                Console.WriteLine("Invalid choice!\n");
                continue;
            }

            Console.Write("Enter first number: ");
            if (!double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.WriteLine("Invalid number!\n");
                continue;
            }

            Console.Write("Enter second number: ");
            if (!double.TryParse(Console.ReadLine(), out double num2))
            {
                Console.WriteLine("Invalid number!\n");
                continue;
            }

            double result = 0;
            bool validOperation = true;

            switch (choice)
            {
                case "1":
                    result = Add(num1, num2);
                    Console.WriteLine($"Result: {num1} + {num2} = {result}");
                    break;
                case "2":
                    result = Subtract(num1, num2);
                    Console.WriteLine($"Result: {num1} - {num2} = {result}");
                    break;
                case "3":
                    result = Multiply(num1, num2);
                    Console.WriteLine($"Result: {num1} × {num2} = {result}");
                    break;
                case "4":
                    result = Divide(num1, num2);
                    if (double.IsNaN(result))
                        Console.WriteLine("Error: Cannot divide by zero!");
                    else
                        Console.WriteLine($"Result: {num1} ÷ {num2} = {result}");
                    break;
            }

            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Calculator ===");
        Console.WriteLine("1. Add");
        Console.WriteLine("2. Subtract");
        Console.WriteLine("3. Multiply");
        Console.WriteLine("4. Divide");
        Console.WriteLine("5. Exit");
    }

    static double Add(double a, double b) => a + b;

    static double Subtract(double a, double b) => a - b;

    static double Multiply(double a, double b) => a * b;

    static double Divide(double a, double b)
    {
        if (b == 0) return double.NaN;
        return a / b;
    }
}
```

## Solution 2: Greeting Methods

```csharp
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GREETING METHODS ===\n");

        // Test all overloads
        Console.WriteLine("Greet():");
        Greet();
        Console.WriteLine();

        Console.WriteLine("Greet(\"Alice\"):");
        Greet("Alice");
        Console.WriteLine();

        Console.WriteLine("Greet(\"Bob\", \"Hi\"):");
        Greet("Bob", "Hi");
        Console.WriteLine();

        Console.WriteLine("Greet(\"Charlie\", 3):");
        Greet("Charlie", 3);
        Console.WriteLine();

        // Interactive testing
        Console.WriteLine("--- Test your own ---");
        while (true)
        {
            Console.Write("Enter name (or 'quit'): ");
            string name = Console.ReadLine();
            if (name.ToLower() == "quit") break;

            Console.Write("Use custom greeting? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                Console.Write("Enter greeting: ");
                string greeting = Console.ReadLine();
                Greet(name, greeting);
            }
            else
            {
                Greet(name);
            }
            Console.WriteLine();
        }
    }

    // Overload 1: No parameters
    static void Greet()
    {
        Console.WriteLine("Hello!");
    }

    // Overload 2: Name only
    static void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    // Overload 3: Name and custom greeting
    static void Greet(string name, string greeting)
    {
        Console.WriteLine($"{greeting}, {name}!");
    }

    // Overload 4: Name and repeat count
    static void Greet(string name, int times)
    {
        for (int i = 0; i < times; i++)
        {
            Console.WriteLine($"Hello, {name}!");
            Thread.Sleep(500); // Half second delay
        }
    }

    // Bonus overload: Time-based greeting
    static void Greet(string name, DateTime time)
    {
        string greeting = time.Hour switch
        {
            < 12 => "Good morning",
            < 18 => "Good afternoon",
            _ => "Good evening"
        };
        Console.WriteLine($"{greeting}, {name}!");
    }
}
```

## Solution 3: Temperature Converter

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TEMPERATURE CONVERTER ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice (or 0 to exit): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
                break;

            if (choice < 1 || choice > 6)
            {
                Console.WriteLine("Invalid choice!\n");
                continue;
            }

            Console.Write("Enter temperature: ");
            if (!double.TryParse(Console.ReadLine(), out double temp))
            {
                Console.WriteLine("Invalid temperature!\n");
                continue;
            }

            double result = 0;
            string fromUnit = "", toUnit = "";

            switch (choice)
            {
                case 1: // C to F
                    result = CelsiusToFahrenheit(temp);
                    fromUnit = "°C";
                    toUnit = "°F";
                    break;
                case 2: // F to C
                    result = FahrenheitToCelsius(temp);
                    fromUnit = "°F";
                    toUnit = "°C";
                    break;
                case 3: // C to K
                    result = CelsiusToKelvin(temp);
                    fromUnit = "°C";
                    toUnit = "K";
                    break;
                case 4: // K to C
                    result = KelvinToCelsius(temp);
                    fromUnit = "K";
                    toUnit = "°C";
                    break;
                case 5: // F to K
                    result = FahrenheitToKelvin(temp);
                    fromUnit = "°F";
                    toUnit = "K";
                    break;
                case 6: // K to F
                    result = KelvinToFahrenheit(temp);
                    fromUnit = "K";
                    toUnit = "°F";
                    break;
            }

            Console.WriteLine($"{temp:F2}{fromUnit} = {result:F2}{toUnit}\n");
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Temperature Converter");
        Console.WriteLine("1. Celsius to Fahrenheit");
        Console.WriteLine("2. Fahrenheit to Celsius");
        Console.WriteLine("3. Celsius to Kelvin");
        Console.WriteLine("4. Kelvin to Celsius");
        Console.WriteLine("5. Fahrenheit to Kelvin");
        Console.WriteLine("6. Kelvin to Fahrenheit");
        Console.WriteLine("0. Exit");
    }

    // Conversion methods
    static double CelsiusToFahrenheit(double celsius) => celsius * 9 / 5 + 32;

    static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;

    static double CelsiusToKelvin(double celsius) => celsius + 273.15;

    static double KelvinToCelsius(double kelvin) => kelvin - 273.15;

    static double FahrenheitToKelvin(double fahrenheit) => (fahrenheit - 32) * 5 / 9 + 273.15;

    static double KelvinToFahrenheit(double kelvin) => (kelvin - 273.15) * 9 / 5 + 32;

    // Bonus: All conversions in one method
    static double ConvertTemperature(double value, string from, string to)
    {
        // First convert to Celsius
        double celsius = from switch
        {
            "C" => value,
            "F" => FahrenheitToCelsius(value),
            "K" => KelvinToCelsius(value),
            _ => throw new ArgumentException("Invalid unit")
        };

        // Then convert from Celsius to target
        return to switch
        {
            "C" => celsius,
            "F" => CelsiusToFahrenheit(celsius),
            "K" => CelsiusToKelvin(celsius),
            _ => throw new ArgumentException("Invalid unit")
        };
    }
}
```

## Solution 4: Array Utilities

```csharp
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ARRAY UTILITIES ===\n");

        int[] numbers = { 5, 2, 8, 1, 9, 3, 7 };
        Console.WriteLine($"Array: [{string.Join(", ", numbers)}]\n");

        // Test all utilities
        Console.WriteLine($"Maximum: {FindMax(numbers)}");
        Console.WriteLine($"Minimum: {FindMin(numbers)}");
        Console.WriteLine($"Average: {CalculateAverage(numbers):F1}");

        int[] reversed = ReverseArray(numbers);
        Console.WriteLine($"Reversed: [{string.Join(", ", reversed)}]");

        Console.WriteLine($"Contains 8? {Contains(numbers, 8)}");
        Console.WriteLine($"Contains 10? {Contains(numbers, 10)}");
        Console.WriteLine($"Occurrences of 3: {CountOccurrences(numbers, 3)}");

        // Test with empty array
        int[] empty = new int[0];
        Console.WriteLine($"\nEmpty array - Max: {FindMax(empty)} (returns int.MinValue)");

        // Test with duplicates
        int[] duplicates = { 1, 2, 2, 3, 3, 3, 4 };
        Console.WriteLine($"\nDuplicates: [{string.Join(", ", duplicates)}]");
        Console.WriteLine($"Occurrences of 3: {CountOccurrences(duplicates, 3)}");

        // Interactive testing
        Console.Write("\nEnter numbers separated by spaces: ");
        string input = Console.ReadLine();
        int[] userArray = input.Split(' ').Select(int.Parse).ToArray();

        Console.WriteLine($"Max: {FindMax(userArray)}");
        Console.WriteLine($"Min: {FindMin(userArray)}");
        Console.WriteLine($"Avg: {CalculateAverage(userArray):F1}");
    }

    static int FindMax(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            return int.MinValue;

        int max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
        }
        return max;
    }

    static int FindMin(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            return int.MaxValue;

        int min = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < min)
                min = numbers[i];
        }
        return min;
    }

    static double CalculateAverage(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            return 0;

        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return (double)sum / numbers.Length;
    }

    static int[] ReverseArray(int[] numbers)
    {
        if (numbers == null) return null;

        int[] result = new int[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            result[i] = numbers[numbers.Length - 1 - i];
        }
        return result;
    }

    static bool Contains(int[] numbers, int value)
    {
        foreach (int num in numbers)
        {
            if (num == value)
                return true;
        }
        return false;
    }

    static int CountOccurrences(int[] numbers, int value)
    {
        int count = 0;
        foreach (int num in numbers)
        {
            if (num == value)
                count++;
        }
        return count;
    }

    // Bonus: Generic version
    static T FindMaxGeneric<T>(T[] items) where T : IComparable<T>
    {
        if (items == null || items.Length == 0)
            return default(T);

        T max = items[0];
        for (int i = 1; i < items.Length; i++)
        {
            if (items[i].CompareTo(max) > 0)
                max = items[i];
        }
        return max;
    }
}
```

## Solution 5: Password Validator

```csharp
using System;
using System.Linq;
using System.Text;

class Program
{
    static Random random = new Random();

    static void Main()
    {
        Console.WriteLine("=== PASSWORD VALIDATOR ===\n");

        while (true)
        {
            Console.WriteLine("1. Check password strength");
            Console.WriteLine("2. Generate password");
            Console.WriteLine("3. Exit");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CheckPassword();
                    break;
                case "2":
                    GeneratePassword();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice!\n");
                    break;
            }
        }
    }

    static void CheckPassword()
    {
        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        Console.WriteLine("\n--- Password Analysis ---");
        
        bool lengthOk = IsLongEnough(password, 8);
        bool hasUpper = HasUppercase(password);
        bool hasLower = HasLowercase(password);
        bool hasDigit = HasDigit(password);
        bool hasSpecial = HasSpecialChar(password);

        Console.WriteLine($"Length (≥8): {(lengthOk ? "✓" : "✗")} ({password.Length} chars)");
        Console.WriteLine($"Uppercase:   {(hasUpper ? "✓" : "✗")}");
        Console.WriteLine($"Lowercase:   {(hasLower ? "✓" : "✗")}");
        Console.WriteLine($"Digit:       {(hasDigit ? "✓" : "✗")}");
        Console.WriteLine($"Special:     {(hasSpecial ? "✓" : "✗")}");

        string strength = GetPasswordStrength(password);
        Console.ForegroundColor = strength switch
        {
            "Very Strong" => ConsoleColor.Green,
            "Strong" => ConsoleColor.Cyan,
            "Medium" => ConsoleColor.Yellow,
            "Weak" => ConsoleColor.Red,
            _ => ConsoleColor.Gray
        };
        Console.WriteLine($"\nStrength: {strength}");
        Console.ResetColor();

        // Suggestions
        if (!lengthOk)
            Console.WriteLine("• Add more characters (minimum 8)");
        if (!hasUpper)
            Console.WriteLine("• Add uppercase letters");
        if (!hasLower)
            Console.WriteLine("• Add lowercase letters");
        if (!hasDigit)
            Console.WriteLine("• Add numbers");
        if (!hasSpecial)
            Console.WriteLine("• Add special characters (!@#$%^&*)");

        Console.WriteLine();
    }

    static void GeneratePassword()
    {
        Console.Write("Password length (8-20): ");
        if (!int.TryParse(Console.ReadLine(), out int length) || length < 8 || length > 20)
        {
            Console.WriteLine("Invalid length! Using 12.\n");
            length = 12;
        }

        string password = GenerateRandomPassword(length);
        Console.WriteLine($"Generated password: {password}");
        Console.WriteLine($"Strength: {GetPasswordStrength(password)}\n");
    }

    // Validation methods
    static bool IsLongEnough(string password, int minLength) => password.Length >= minLength;

    static bool HasUppercase(string password) => password.Any(char.IsUpper);

    static bool HasLowercase(string password) => password.Any(char.IsLower);

    static bool HasDigit(string password) => password.Any(char.IsDigit);

    static bool HasSpecialChar(string password) => 
        password.Any(c => !char.IsLetterOrDigit(c));

    static string GetPasswordStrength(string password)
    {
        int criteria = 0;
        if (IsLongEnough(password, 8)) criteria++;
        if (HasUppercase(password)) criteria++;
        if (HasLowercase(password)) criteria++;
        if (HasDigit(password)) criteria++;
        if (HasSpecialChar(password)) criteria++;

        return criteria switch
        {
            5 => "Very Strong",
            4 => "Strong",
            3 => "Medium",
            _ => "Weak"
        };
    }

    static string GenerateRandomPassword(int length)
    {
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string special = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        StringBuilder password = new StringBuilder();
        
        // Ensure at least one of each type
        password.Append(upper[random.Next(upper.Length)]);
        password.Append(lower[random.Next(lower.Length)]);
        password.Append(digits[random.Next(digits.Length)]);
        password.Append(special[random.Next(special.Length)]);

        // Fill the rest
        string allChars = upper + lower + digits + special;
        for (int i = password.Length; i < length; i++)
        {
            password.Append(allChars[random.Next(allChars.Length)]);
        }

        // Shuffle
        return new string(password.ToString().OrderBy(c => random.Next()).ToArray());
    }
}
```

## Solution 6: Recursive Functions

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RECURSIVE FUNCTIONS ===\n");

        // Test factorial
        Console.WriteLine("Factorial:");
        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"  {i}! = {Factorial(i)}");
        }

        // Test Fibonacci
        Console.WriteLine("\nFibonacci:");
        for (int i = 0; i <= 15; i++)
        {
            Console.WriteLine($"  F({i}) = {Fibonacci(i)}");
        }

        // Test SumOfDigits
        Console.WriteLine("\nSum of Digits:");
        int[] numbers = { 123, 4567, 98765, 0, 5 };
        foreach (int n in numbers)
        {
            Console.WriteLine($"  SumOfDigits({n}) = {SumOfDigits(n)}");
        }

        // Test Power
        Console.WriteLine("\nPower:");
        Console.WriteLine($"  2^8 = {Power(2, 8)}");
        Console.WriteLine($"  3^4 = {Power(3, 4)}");
        Console.WriteLine($"  5^0 = {Power(5, 0)}");
        Console.WriteLine($"  10^3 = {Power(10, 3)}");

        // Test CountDigits
        Console.WriteLine("\nCount Digits:");
        int[] nums = { 123, 45678, 0, 1000000, -12345 };
        foreach (int n in nums)
        {
            Console.WriteLine($"  CountDigits({n}) = {CountDigits(Math.Abs(n))}");
        }

        // Performance comparison
        Console.WriteLine("\nPerformance Comparison:");
        Console.WriteLine("Iterative vs Recursive Fibonacci(30):");
        
        var watch = System.Diagnostics.Stopwatch.StartNew();
        long fibRecursive = Fibonacci(30);
        watch.Stop();
        Console.WriteLine($"  Recursive: {fibRecursive} in {watch.ElapsedMilliseconds}ms");

        watch.Restart();
        long fibIterative = FibonacciIterative(30);
        watch.Stop();
        Console.WriteLine($"  Iterative: {fibIterative} in {watch.ElapsedMilliseconds}ms");
    }

    // Recursive factorial
    static long Factorial(int n)
    {
        // Base case
        if (n <= 1) return 1;
        
        // Recursive case
        return n * Factorial(n - 1);
    }

    // Recursive Fibonacci (inefficient for large n)
    static long Fibonacci(int n)
    {
        // Base cases
        if (n <= 0) return 0;
        if (n == 1) return 1;
        
        // Recursive case
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    // Iterative Fibonacci (more efficient)
    static long FibonacciIterative(int n)
    {
        if (n <= 0) return 0;
        if (n == 1) return 1;

        long prev = 0;
        long current = 1;

        for (int i = 2; i <= n; i++)
        {
            long next = prev + current;
            prev = current;
            current = next;
        }
        return current;
    }

    // Recursive sum of digits
    static int SumOfDigits(int n)
    {
        // Base case
        if (n < 10) return n;
        
        // Recursive case: last digit + sum of remaining digits
        return n % 10 + SumOfDigits(n / 10);
    }

    // Recursive power
    static long Power(int baseNum, int exponent)
    {
        // Base cases
        if (exponent == 0) return 1;
        if (exponent == 1) return baseNum;
        
        // Recursive case
        return baseNum * Power(baseNum, exponent - 1);
    }

    // Recursive count digits
    static int CountDigits(int n)
    {
        // Base case
        if (n < 10) return 1;
        
        // Recursive case
        return 1 + CountDigits(n / 10);
    }

    // Recursive GCD (Greatest Common Divisor)
    static int GCD(int a, int b)
    {
        if (b == 0) return a;
        return GCD(b, a % b);
    }

    // Recursive binary search
    static int BinarySearch(int[] arr, int target, int left, int right)
    {
        if (left > right) return -1;

        int mid = left + (right - left) / 2;

        if (arr[mid] == target) return mid;
        if (arr[mid] > target) return BinarySearch(arr, target, left, mid - 1);
        return BinarySearch(arr, target, mid + 1, right);
    }
}
```

## Solution 7: String Manipulation

```csharp
using System;
using System.Text;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== STRING MANIPULATION ===\n");

        // Test strings
        string test1 = "Hello World";
        string test2 = "racecar";
        string test3 = "programming";
        string test4 = "hello world from csharp";

        Console.WriteLine($"Original: \"{test1}\"");
        Console.WriteLine($"Reverse: \"{ReverseString(test1)}\"");
        Console.WriteLine($"Vowels: {CountVowels(test1)}");
        Console.WriteLine($"Consonants: {CountConsonants(test1)}");
        Console.WriteLine();

        Console.WriteLine($"Original: \"{test2}\"");
        Console.WriteLine($"IsPalindrome: {IsPalindrome(test2)}");
        Console.WriteLine();

        Console.WriteLine($"Original: \"{test3}\"");
        Console.WriteLine($"RemoveDuplicates: \"{RemoveDuplicates(test3)}\"");
        Console.WriteLine();

        Console.WriteLine($"Original: \"{test4}\"");
        Console.WriteLine($"ToPascalCase: \"{ToPascalCase(test4)}\"");
        Console.WriteLine();

        // Interactive testing
        while (true)
        {
            Console.Write("\nEnter a string (or 'quit'): ");
            string input = Console.ReadLine();
            if (input.ToLower() == "quit") break;

            Console.WriteLine($"\n--- Analysis of \"{input}\" ---");
            Console.WriteLine($"Length: {input.Length}");
            Console.WriteLine($"Reverse: \"{ReverseString(input)}\"");
            Console.WriteLine($"Vowels: {CountVowels(input)}");
            Console.WriteLine($"Consonants: {CountConsonants(input)}");
            Console.WriteLine($"IsPalindrome: {IsPalindrome(input)}");
            Console.WriteLine($"PascalCase: \"{ToPascalCase(input)}\"");
            Console.WriteLine($"RemoveDuplicates: \"{RemoveDuplicates(input)}\"");
        }
    }

    static string ReverseString(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        
        char[] chars = s.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    static int CountVowels(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        
        string vowels = "aeiouAEIOU";
        int count = 0;
        foreach (char c in s)
        {
            if (vowels.Contains(c))
                count++;
        }
        return count;
    }

    static int CountConsonants(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        
        int count = 0;
        foreach (char c in s)
        {
            if (char.IsLetter(c) && !"aeiouAEIOU".Contains(c))
                count++;
        }
        return count;
    }

    static string ToPascalCase(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;

        // Split into words
        string[] words = s.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
        
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                // Capitalize first letter, lowercase the rest
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }
        }
        
        return string.Join("", words);
    }

    static bool IsPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s)) return true;

        // Remove non-alphanumeric characters and convert to lowercase
        string cleaned = new string(s.Where(c => char.IsLetterOrDigit(c))
                                     .Select(char.ToLower)
                                     .ToArray());

        // Compare with reverse
        string reversed = ReverseString(cleaned);
        return cleaned == reversed;
    }

    static string RemoveDuplicates(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;

        StringBuilder result = new StringBuilder();
        foreach (char c in s)
        {
            // Add if not already in result
            if (result.ToString().IndexOf(c) == -1)
                result.Append(c);
        }
        return result.ToString();
    }

    // Bonus: Count words
    static int CountWords(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        return s.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    // Bonus: Truncate with ellipsis
    static string Truncate(string s, int maxLength)
    {
        if (string.IsNullOrEmpty(s) || s.Length <= maxLength) return s;
        return s.Substring(0, maxLength - 3) + "...";
    }

    // Bonus: Capitalize first letter of each sentence
    static string CapitalizeSentences(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;

        char[] chars = s.ToCharArray();
        bool newSentence = true;

        for (int i = 0; i < chars.Length; i++)
        {
            if (char.IsLetter(chars[i]))
            {
                if (newSentence)
                {
                    chars[i] = char.ToUpper(chars[i]);
                    newSentence = false;
                }
            }
            else if (chars[i] == '.' || chars[i] == '?' || chars[i] == '!')
            {
                newSentence = true;
            }
        }
        return new string(chars);
    }
}
```

## Solution 8: Bank Account System

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BANK ACCOUNT SYSTEM ===\n");

        // Create accounts
        Console.WriteLine("Creating account for Alice with $1000");
        BankAccount alice = CreateAccount("Alice", 1000m);
        
        Console.WriteLine("Creating account for Bob with $500");
        BankAccount bob = CreateAccount("Bob", 500m);

        Console.WriteLine();

        // Test transactions
        Console.WriteLine("Deposit $200 to Alice:");
        Deposit(alice, 200m);
        Console.WriteLine($"  New balance: {GetBalance(alice):C}");

        Console.WriteLine("\nWithdraw $100 from Bob:");
        if (Withdraw(bob, 100m))
            Console.WriteLine($"  New balance: {GetBalance(bob):C}");
        else
            Console.WriteLine("  Withdrawal failed!");

        Console.WriteLine("\nTransfer $300 from Alice to Bob:");
        if (Transfer(alice, bob, 300m))
        {
            Console.WriteLine($"  Alice's balance: {GetBalance(alice):C}");
            Console.WriteLine($"  Bob's balance: {GetBalance(bob):C}");
        }

        Console.WriteLine("\n" + GetTransactionHistory(alice));
        Console.WriteLine("\n" + GetTransactionHistory(bob));

        // Interactive testing
        RunInteractiveMode();
    }

    static BankAccount CreateAccount(string owner, decimal initialBalance)
    {
        return new BankAccount
        {
            AccountNumber = GenerateAccountNumber(),
            Owner = owner,
            Balance = initialBalance,
            Transactions = new List<Transaction>
            {
                new Transaction
                {
                    Type = "Deposit",
                    Amount = initialBalance,
                    Description = "Initial deposit",
                    Timestamp = DateTime.Now
                }
            }
        };
    }

    static string GenerateAccountNumber()
    {
        return $"ACC-{DateTime.Now.Ticks % 10000:D4}";
    }

    static void Deposit(BankAccount account, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive");

        account.Balance += amount;
        account.Transactions.Add(new Transaction
        {
            Type = "Deposit",
            Amount = amount,
            Description = $"Deposit of {amount:C}",
            Timestamp = DateTime.Now
        });
    }

    static bool Withdraw(BankAccount account, decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive");
            return false;
        }

        if (amount > account.Balance)
        {
            Console.WriteLine("Insufficient funds");
            return false;
        }

        account.Balance -= amount;
        account.Transactions.Add(new Transaction
        {
            Type = "Withdrawal",
            Amount = -amount,
            Description = $"Withdrawal of {amount:C}",
            Timestamp = DateTime.Now
        });
        return true;
    }

    static bool Transfer(BankAccount from, BankAccount to, decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be positive");
            return false;
        }

        if (amount > from.Balance)
        {
            Console.WriteLine("Insufficient funds for transfer");
            return false;
        }

        // Withdraw from source
        from.Balance -= amount;
        from.Transactions.Add(new Transaction
        {
            Type = "Transfer Out",
            Amount = -amount,
            Description = $"Transfer to {to.Owner}",
            Timestamp = DateTime.Now
        });

        // Deposit to destination
        to.Balance += amount;
        to.Transactions.Add(new Transaction
        {
            Type = "Transfer In",
            Amount = amount,
            Description = $"Transfer from {from.Owner}",
            Timestamp = DateTime.Now
        });

        return true;
    }

    static decimal GetBalance(BankAccount account) => account.Balance;

    static string GetTransactionHistory(BankAccount account)
    {
        string history = $"Transaction History for {account.Owner} (Account: {account.AccountNumber})\n";
        history += new string('-', 60) + "\n";
        history += $"{"Date",-20} {"Type",-12} {"Amount",12} {"Balance",12}\n";
        history += new string('-', 60) + "\n";

        decimal runningBalance = 0;
        foreach (var t in account.Transactions)
        {
            runningBalance += t.Amount;
            history += $"{t.Timestamp:yyyy-MM-dd HH:mm,-20} {t.Type,-12} {t.Amount,12:C2} {runningBalance,12:C2}\n";
        }
        history += new string('-', 60) + "\n";
        history += $"Current Balance: {account.Balance:C2}";

        return history;
    }

    static void RunInteractiveMode()
    {
        Console.WriteLine("\n=== Interactive Banking ===\n");
        
        Dictionary<string, BankAccount> accounts = new Dictionary<string, BankAccount>();
        
        while (true)
        {
            Console.WriteLine("\n1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer");
            Console.WriteLine("5. View Balance");
            Console.WriteLine("6. View History");
            Console.WriteLine("7. Exit");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateAccountInteractive(accounts);
                    break;
                case "2":
                    DepositInteractive(accounts);
                    break;
                case "3":
                    WithdrawInteractive(accounts);
                    break;
                case "4":
                    TransferInteractive(accounts);
                    break;
                case "5":
                    ViewBalanceInteractive(accounts);
                    break;
                case "6":
                    ViewHistoryInteractive(accounts);
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }

    static void CreateAccountInteractive(Dictionary<string, BankAccount> accounts)
    {
        Console.Write("Owner name: ");
        string owner = Console.ReadLine();
        
        Console.Write("Initial deposit: $");
        if (decimal.TryParse(Console.ReadLine(), out decimal deposit) && deposit >= 0)
        {
            BankAccount account = CreateAccount(owner, deposit);
            accounts[account.AccountNumber] = account;
            Console.WriteLine($"Account created! Number: {account.AccountNumber}");
        }
    }

    static void DepositInteractive(Dictionary<string, BankAccount> accounts)
    {
        Console.Write("Account number: ");
        string accNum = Console.ReadLine();
        
        if (accounts.TryGetValue(accNum, out BankAccount account))
        {
            Console.Write("Amount: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                Deposit(account, amount);
                Console.WriteLine($"New balance: {account.Balance:C}");
            }
        }
        else
        {
            Console.WriteLine("Account not found");
        }
    }

    static void WithdrawInteractive(Dictionary<string, BankAccount> accounts)
    {
        Console.Write("Account number: ");
        string accNum = Console.ReadLine();
        
        if (accounts.TryGetValue(accNum, out BankAccount account))
        {
            Console.Write("Amount: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (Withdraw(account, amount))
                    Console.WriteLine($"New balance: {account.Balance:C}");
            }
        }
        else
        {
            Console.WriteLine("Account not found");
        }
    }

    static void TransferInteractive(Dictionary<string, BankAccount> accounts)
    {
        Console.Write("From account: ");
        string fromNum = Console.ReadLine();
        
        Console.Write("To account: ");
        string toNum = Console.ReadLine();
        
        if (accounts.TryGetValue(fromNum, out BankAccount from) && 
            accounts.TryGetValue(toNum, out BankAccount to))
        {
            Console.Write("Amount: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                if (Transfer(from, to, amount))
                    Console.WriteLine("Transfer successful");
            }
        }
        else
        {
            Console.WriteLine("One or both accounts not found");
        }
    }

    static void ViewBalanceInteractive(Dictionary<string, BankAccount> accounts)
    {
        Console.Write("Account number: ");
        string accNum = Console.ReadLine();
        
        if (accounts.TryGetValue(accNum, out BankAccount account))
        {
            Console.WriteLine($"Balance: {account.Balance:C}");
        }
        else
        {
            Console.WriteLine("Account not found");
        }
    }

    static void ViewHistoryInteractive(Dictionary<string, BankAccount> accounts)
    {
        Console.Write("Account number: ");
        string accNum = Console.ReadLine();
        
        if (accounts.TryGetValue(accNum, out BankAccount account))
        {
            Console.WriteLine(GetTransactionHistory(account));
        }
        else
        {
            Console.WriteLine("Account not found");
        }
    }
}

class BankAccount
{
    public string AccountNumber { get; set; }
    public string Owner { get; set; }
    public decimal Balance { get; set; }
    public List<Transaction> Transactions { get; set; }
}

class Transaction
{
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public DateTime Timestamp { get; set; }
}
```

## Solution 9: Validation Methods

```csharp
using System;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== VALIDATION METHODS ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice (or 0 to exit): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
                break;

            switch (choice)
            {
                case 1:
                    TestEmail();
                    break;
                case 2:
                    TestPhone();
                    break;
                case 3:
                    TestDate();
                    break;
                case 4:
                    TestAge();
                    break;
                case 5:
                    TestPostalCode();
                    break;
                case 6:
                    TestCreditCard();
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Validation Tester");
        Console.WriteLine("1. Validate Email");
        Console.WriteLine("2. Validate Phone");
        Console.WriteLine("3. Validate Date");
        Console.WriteLine("4. Validate Age");
        Console.WriteLine("5. Validate Postal Code");
        Console.WriteLine("6. Validate Credit Card");
        Console.WriteLine("0. Exit");
    }

    // Email validation
    static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            // Basic format check
            if (!email.Contains("@") || !email.Contains("."))
                return false;

            // More thorough check using Regex
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    static void TestEmail()
    {
        Console.Write("Enter email: ");
        string email = Console.ReadLine();
        
        bool valid = IsValidEmail(email);
        Console.WriteLine($"Email '{email}' is {(valid ? "VALID" : "INVALID")}");
        
        if (!valid)
        {
            if (!email.Contains("@"))
                Console.WriteLine("  Missing @ symbol");
            else if (!email.Contains("."))
                Console.WriteLine("  Missing dot in domain");
            else if (email.Count(c => c == '@') > 1)
                Console.WriteLine("  Multiple @ symbols");
        }
    }

    // Phone validation
    static bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        // Remove common formatting characters
        string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
        
        // US/Canada: 10 digits
        return digitsOnly.Length == 10;
    }

    static void TestPhone()
    {
        Console.Write("Enter phone number: ");
        string phone = Console.ReadLine();
        
        bool valid = IsValidPhone(phone);
        Console.WriteLine($"Phone '{phone}' is {(valid ? "VALID" : "INVALID")}");
        
        if (!valid)
        {
            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            Console.WriteLine($"  Found {digitsOnly.Length} digits, need 10");
        }
    }

    // Date validation
    static bool IsValidDate(int year, int month, int day)
    {
        try
        {
            DateTime date = new DateTime(year, month, day);
            return true;
        }
        catch
        {
            return false;
        }
    }

    static void TestDate()
    {
        Console.Write("Enter year: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Invalid year");
            return;
        }

        Console.Write("Enter month: ");
        if (!int.TryParse(Console.ReadLine(), out int month))
        {
            Console.WriteLine("Invalid month");
            return;
        }

        Console.Write("Enter day: ");
        if (!int.TryParse(Console.ReadLine(), out int day))
        {
            Console.WriteLine("Invalid day");
            return;
        }

        bool valid = IsValidDate(year, month, day);
        Console.WriteLine($"Date {year}-{month:D2}-{day:D2} is {(valid ? "VALID" : "INVALID")}");
        
        if (!valid)
        {
            if (month < 1 || month > 12)
                Console.WriteLine("  Month must be 1-12");
            else if (day < 1 || day > 31)
                Console.WriteLine("  Day must be 1-31");
            else
                Console.WriteLine("  Invalid combination (e.g., Feb 30)");
        }
    }

    // Age validation
    static bool IsValidAge(int age)
    {
        return age >= 0 && age <= 150;
    }

    static void TestAge()
    {
        Console.Write("Enter age: ");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Invalid age");
            return;
        }

        bool valid = IsValidAge(age);
        Console.WriteLine($"Age {age} is {(valid ? "VALID" : "INVALID")}");
        
        if (!valid)
        {
            if (age < 0)
                Console.WriteLine("  Age cannot be negative");
            else if (age > 150)
                Console.WriteLine("  Age exceeds maximum (150)");
        }
    }

    // Postal code validation (US)
    static bool IsValidPostalCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Format: 12345 or 12345-6789
        string pattern = @"^\d{5}(-\d{4})?$";
        return Regex.IsMatch(code, pattern);
    }

    static void TestPostalCode()
    {
        Console.Write("Enter postal code: ");
        string code = Console.ReadLine();
        
        bool valid = IsValidPostalCode(code);
        Console.WriteLine($"Postal code '{code}' is {(valid ? "VALID" : "INVALID")}");
        
        if (!valid)
        {
            if (code.Length < 5)
                Console.WriteLine("  Too short (minimum 5 digits)");
            else if (!code.Any(char.IsDigit))
                Console.WriteLine("  Must contain digits");
            else
                Console.WriteLine("  Format should be 12345 or 12345-6789");
        }
    }

    // Credit card validation (Luhn algorithm)
    static bool IsValidCreditCard(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            return false;

        // Remove spaces and dashes
        string digitsOnly = new string(number.Where(char.IsDigit).ToArray());
        
        if (digitsOnly.Length < 13 || digitsOnly.Length > 19)
            return false;

        // Luhn algorithm
        int sum = 0;
        bool alternate = false;

        for (int i = digitsOnly.Length - 1; i >= 0; i--)
        {
            int digit = digitsOnly[i] - '0';

            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                    digit = digit - 9;
            }

            sum += digit;
            alternate = !alternate;
        }

        return sum % 10 == 0;
    }

    static void TestCreditCard()
    {
        Console.Write("Enter credit card number: ");
        string card = Console.ReadLine();
        
        bool valid = IsValidCreditCard(card);
        Console.WriteLine($"Card '{card}' is {(valid ? "VALID" : "INVALID")}");
        
        if (!valid)
        {
            string digitsOnly = new string(card.Where(char.IsDigit).ToArray());
            
            if (digitsOnly.Length < 13)
                Console.WriteLine("  Too short (minimum 13 digits)");
            else if (digitsOnly.Length > 19)
                Console.WriteLine("  Too long (maximum 19 digits)");
            else
                Console.WriteLine("  Failed Luhn algorithm check");
        }
    }

    // Bonus: Password validation
    static bool IsValidPassword(string password)
    {
        if (password.Length < 8) return false;
        if (!password.Any(char.IsUpper)) return false;
        if (!password.Any(char.IsLower)) return false;
        if (!password.Any(char.IsDigit)) return false;
        return true;
    }

    // Bonus: URL validation
    static bool IsValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) &&
               (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}
```

## Solution 10: Math Utility Library

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MATH UTILITY LIBRARY ===\n");

        // Test prime functions
        Console.WriteLine("Prime Numbers:");
        for (int i = 1; i <= 20; i++)
        {
            if (IsPrime(i))
                Console.WriteLine($"  {i} is prime");
        }

        Console.WriteLine($"\nPrimes up to 20: {string.Join(", ", GetPrimes(20))}");

        // Test GCD/LCM
        Console.WriteLine($"\nGCD(48, 18) = {GCD(48, 18)}");
        Console.WriteLine($"LCM(12, 18) = {LCM(12, 18)}");
        Console.WriteLine($"GCD(1071, 462) = {GCD(1071, 462)}");

        // Test perfect numbers
        Console.WriteLine("\nPerfect Numbers up to 10000:");
        for (int i = 1; i <= 10000; i++)
        {
            if (IsPerfectNumber(i))
                Console.WriteLine($"  {i} is perfect");
        }

        // Test factors
        int num = 24;
        Console.WriteLine($"\nFactors of {num}: {string.Join(", ", GetFactors(num))}");

        // Test distance
        Console.WriteLine($"\nDistance between (1,2) and (4,6): {Distance(1, 2, 4, 6):F2}");

        // Test quadratic formula
        Console.WriteLine("\nQuadratic Equation: x² - 5x + 6 = 0");
        var roots = QuadraticFormula(1, -5, 6);
        Console.WriteLine($"Roots: x = {roots.Item1:F2}, x = {roots.Item2:F2}");

        // Test interactive mode
        RunInteractiveMode();
    }

    // Prime number checking
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        int limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    static List<int> GetPrimes(int limit)
    {
        List<int> primes = new List<int>();
        for (int i = 2; i <= limit; i++)
        {
            if (IsPrime(i))
                primes.Add(i);
        }
        return primes;
    }

    // Greatest Common Divisor (Euclidean algorithm)
    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    // Least Common Multiple
    static int LCM(int a, int b)
    {
        return a / GCD(a, b) * b;
    }

    // Perfect number check
    static bool IsPerfectNumber(int n)
    {
        if (n < 2) return false;

        int sum = 1; // 1 is always a divisor
        int limit = (int)Math.Sqrt(n);

        for (int i = 2; i <= limit; i++)
        {
            if (n % i == 0)
            {
                sum += i;
                int otherDivisor = n / i;
                if (otherDivisor != i)
                    sum += otherDivisor;
            }
        }

        return sum == n;
    }

    // Get all factors
    static List<int> GetFactors(int n)
    {
        List<int> factors = new List<int>();
        
        for (int i = 1; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
            {
                factors.Add(i);
                if (i != n / i)
                    factors.Add(n / i);
            }
        }
        
        factors.Sort();
        return factors;
    }

    // Distance between two points
    static double Distance(double x1, double y1, double x2, double y2)
    {
        double dx = x2 - x1;
        double dy = y2 - y1;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    // Quadratic formula: ax² + bx + c = 0
    static (double?, double?) QuadraticFormula(double a, double b, double c)
    {
        double discriminant = b * b - 4 * a * c;

        if (discriminant < 0)
            return (null, null);  // No real roots

        double sqrtDiscriminant = Math.Sqrt(discriminant);
        double root1 = (-b + sqrtDiscriminant) / (2 * a);
        double root2 = (-b - sqrtDiscriminant) / (2 * a);

        return (root1, root2);
    }

    // Bonus: Fibonacci
    static long Fibonacci(int n)
    {
        if (n <= 0) return 0;
        if (n == 1) return 1;

        long prev = 0;
        long current = 1;

        for (int i = 2; i <= n; i++)
        {
            long next = prev + current;
            prev = current;
            current = next;
        }
        return current;
    }

    // Bonus: Factorial
    static long Factorial(int n)
    {
        if (n <= 1) return 1;
        
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    // Bonus: Combination (n choose k)
    static long Combination(int n, int k)
    {
        if (k < 0 || k > n) return 0;
        if (k == 0 || k == n) return 1;

        k = Math.Min(k, n - k);
        long result = 1;

        for (int i = 1; i <= k; i++)
        {
            result *= n - k + i;
            result /= i;
        }
        return result;
    }

    static void RunInteractiveMode()
    {
        Console.WriteLine("\n=== Interactive Math Utility ===\n");

        while (true)
        {
            Console.WriteLine("\n1. Check if prime");
            Console.WriteLine("2. Find GCD");
            Console.WriteLine("3. Find LCM");
            Console.WriteLine("4. Find factors");
            Console.WriteLine("5. Check perfect number");
            Console.WriteLine("6. Solve quadratic");
            Console.WriteLine("7. Exit");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter number: ");
                    int n = int.Parse(Console.ReadLine());
                    Console.WriteLine($"{n} is {(IsPrime(n) ? "" : "not ")}prime");
                    break;

                case "2":
                    Console.Write("Enter first number: ");
                    int a = int.Parse(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = int.Parse(Console.ReadLine());
                    Console.WriteLine($"GCD({a}, {b}) = {GCD(a, b)}");
                    break;

                case "3":
                    Console.Write("Enter first number: ");
                    a = int.Parse(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    b = int.Parse(Console.ReadLine());
                    Console.WriteLine($"LCM({a}, {b}) = {LCM(a, b)}");
                    break;

                case "4":
                    Console.Write("Enter number: ");
                    n = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Factors: {string.Join(", ", GetFactors(n))}");
                    break;

                case "5":
                    Console.Write("Enter number: ");
                    n = int.Parse(Console.ReadLine());
                    Console.WriteLine($"{n} is {(IsPerfectNumber(n) ? "" : "not ")}perfect");
                    break;

                case "6":
                    Console.Write("Enter a: ");
                    double a2 = double.Parse(Console.ReadLine());
                    Console.Write("Enter b: ");
                    double b2 = double.Parse(Console.ReadLine());
                    Console.Write("Enter c: ");
                    double c2 = double.Parse(Console.ReadLine());
                    
                    var roots = QuadraticFormula(a2, b2, c2);
                    if (roots.Item1 == null)
                        Console.WriteLine("No real roots");
                    else
                        Console.WriteLine($"Roots: x = {roots.Item1:F2}, x = {roots.Item2:F2}");
                    break;

                case "7":
                    return;
            }
        }
    }
}
```

## Solution 11: Method Chaining

```csharp
using System;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== METHOD CHAINING ===\n");
        Console.WriteLine("Method chaining allows calling multiple methods in sequence.\n");

        // Test the StringProcessor
        string test = "  Hello World  ";
        Console.WriteLine($"Original: \"{test}\"\n");

        // Basic chaining
        var processor = new StringProcessor(test);
        
        string result = processor
            .Trim()
            .ToUpper()
            .Reverse()
            .GetResult();
        
        Console.WriteLine($"Trim().ToUpper().Reverse(): \"{result}\"");

        // More complex chaining
        result = new StringProcessor(test)
            .Trim()
            .ToLower()
            .RemoveVowels()
            .Prepend("*** ")
            .Append(" ***")
            .GetResult();
        
        Console.WriteLine($"Complex chain: \"{result}\"");

        // Chaining with multiple operations
        result = new StringProcessor("C# Programming is fun!")
            .RemoveVowels()
            .Reverse()
            .ToUpper()
            .Prepend("[START] ")
            .Append(" [END]")
            .GetResult();
        
        Console.WriteLine($"\nAnother example: \"{result}\"");

        // Demonstrate fluent interface
        Console.WriteLine("\n--- Fluent Interface Demo ---");
        string final = new StringProcessor("  method chaining  ")
            .Trim()
            .ToUpper()
            .Prepend(">>> ")
            .Append(" <<<")
            .Reverse()
            .RemoveVowels()
            .GetResult();
        
        Console.WriteLine($"Final: \"{final}\"");

        // Interactive demo
        Console.WriteLine("\n--- Try it yourself ---");
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        var interactive = new StringProcessor(input);
        
        Console.WriteLine("\nApplying operations one by one:");
        interactive = interactive.Trim();
        Console.WriteLine($"After Trim(): \"{interactive.GetResult()}\"");
        
        interactive = interactive.ToUpper();
        Console.WriteLine($"After ToUpper(): \"{interactive.GetResult()}\"");
        
        interactive = interactive.Reverse();
        Console.WriteLine($"After Reverse(): \"{interactive.GetResult()}\"");
        
        interactive = interactive.RemoveVowels();
        Console.WriteLine($"After RemoveVowels(): \"{interactive.GetResult()}\"");
    }
}

public class StringProcessor
{
    private string _value;

    public StringProcessor(string value)
    {
        _value = value ?? string.Empty;
    }

    // Core operations - each returns the processor for chaining
    public StringProcessor Trim()
    {
        _value = _value.Trim();
        return this;
    }

    public StringProcessor ToUpper()
    {
        _value = _value.ToUpper();
        return this;
    }

    public StringProcessor ToLower()
    {
        _value = _value.ToLower();
        return this;
    }

    public StringProcessor Reverse()
    {
        char[] chars = _value.ToCharArray();
        Array.Reverse(chars);
        _value = new string(chars);
        return this;
    }

    public StringProcessor RemoveVowels()
    {
        var vowels = new[] { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
        _value = new string(_value.Where(c => !vowels.Contains(c)).ToArray());
        return this;
    }

    public StringProcessor RemoveConsonants()
    {
        _value = new string(_value.Where(c => !char.IsLetter(c) || 
            "aeiouAEIOU".Contains(c)).ToArray());
        return this;
    }

    public StringProcessor RemoveDigits()
    {
        _value = new string(_value.Where(c => !char.IsDigit(c)).ToArray());
        return this;
    }

    public StringProcessor RemovePunctuation()
    {
        _value = new string(_value.Where(c => !char.IsPunctuation(c)).ToArray());
        return this;
    }

    public StringProcessor Prepend(string prefix)
    {
        _value = prefix + _value;
        return this;
    }

    public StringProcessor Append(string suffix)
    {
        _value = _value + suffix;
        return this;
    }

    public StringProcessor Replace(string oldValue, string newValue)
    {
        _value = _value.Replace(oldValue, newValue);
        return this;
    }

    public StringProcessor PadLeft(int totalWidth)
    {
        _value = _value.PadLeft(totalWidth);
        return this;
    }

    public StringProcessor PadRight(int totalWidth)
    {
        _value = _value.PadRight(totalWidth);
        return this;
    }

    public StringProcessor Substring(int startIndex)
    {
        if (startIndex >= 0 && startIndex < _value.Length)
            _value = _value.Substring(startIndex);
        return this;
    }

    public StringProcessor Substring(int startIndex, int length)
    {
        if (startIndex >= 0 && startIndex + length <= _value.Length)
            _value = _value.Substring(startIndex, length);
        return this;
    }

    // Get the final result
    public string GetResult() => _value;

    // Implicit conversion to string
    public static implicit operator string(StringProcessor processor) => processor._value;

    // Override ToString
    public override string ToString() => _value;
}

// Bonus: Numeric processor with chaining
public class NumberProcessor
{
    private double _value;

    public NumberProcessor(double value)
    {
        _value = value;
    }

    public NumberProcessor Add(double x)
    {
        _value += x;
        return this;
    }

    public NumberProcessor Subtract(double x)
    {
        _value -= x;
        return this;
    }

    public NumberProcessor Multiply(double x)
    {
        _value *= x;
        return this;
    }

    public NumberProcessor Divide(double x)
    {
        if (x != 0)
            _value /= x;
        return this;
    }

    public NumberProcessor Power(double exponent)
    {
        _value = Math.Pow(_value, exponent);
        return this;
    }

    public NumberProcessor SquareRoot()
    {
        if (_value >= 0)
            _value = Math.Sqrt(_value);
        return this;
    }

    public NumberProcessor Absolute()
    {
        _value = Math.Abs(_value);
        return this;
    }

    public NumberProcessor Round(int decimals)
    {
        _value = Math.Round(_value, decimals);
        return this;
    }

    public double GetResult() => _value;

    public override string ToString() => _value.ToString();
}
```

## Solution 12: Recursive Maze Solver


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RECURSIVE MAZE SOLVER ===\n");

        // Create a maze
        char[,] maze = {
            {'#','#','#','#','#','#','#','#','#','#'},
            {'#','S',' ',' ',' ',' ','#',' ',' ','#'},
            {'#',' ','#','#','#','#','#',' ','#','#'},
            {'#',' ','#',' ',' ',' ',' ',' ','#','#'},
            {'#',' ','#',' ','#','#',' ',' ','#','#'},
            {'#',' ',' ',' ','#','#',' ',' ',' ',' '},
            {'#','#','#',' ','#','#',' ','#','#','#'},
            {'#',' ',' ',' ','#',' ',' ','#','E','#'},
            {'#',' ','#','#','#','#','#','#','#','#'},
            {'#',' ',' ',' ',' ',' ',' ',' ',' ','#'}
        };

        Console.WriteLine("Original Maze:");
        DisplayMaze(maze);

        // Find start position
        (int startRow, int startCol) = FindStart(maze);
        Console.WriteLine($"\nStart found at: ({startRow}, {startCol})");

        // Solve the maze recursively
        bool solved = SolveMaze(maze, startRow, startCol);

        if (solved)
        {
            Console.WriteLine("\nMaze Solved! Path marked with '.'");
            DisplayMaze(maze);
        }
        else
        {
            Console.WriteLine("\nNo solution found!");
        }

        // Try another maze
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("Testing another maze...\n");

        char[,] maze2 = {
            {'#','#','#','#','#','#'},
            {'#','S',' ',' ',' ','#'},
            {'#','#','#',' ','#','#'},
            {'#',' ',' ',' ',' ','#'},
            {'#',' ','#','#',' ','#'},
            {'#',' ',' ',' ','E','#'},
            {'#','#','#','#','#','#'}
        };

        Console.WriteLine("Maze 2:");
        DisplayMaze(maze2);

        (startRow, startCol) = FindStart(maze2);
        solved = SolveMaze(maze2, startRow, startCol);

        if (solved)
        {
            Console.WriteLine("\nMaze Solved!");
            DisplayMaze(maze2);
        }
        else
        {
            Console.WriteLine("\nNo solution found!");
        }
    }

    static void DisplayMaze(char[,] maze)
    {
        for (int i = 0; i < maze.GetLength(0); i++)
        {
            for (int j = 0; j < maze.GetLength(1); j++)
            {
                Console.Write(maze[i, j]);
            }
            Console.WriteLine();
        }
    }

    static (int, int) FindStart(char[,] maze)
    {
        for (int i = 0; i < maze.GetLength(0); i++)
        {
            for (int j = 0; j < maze.GetLength(1); j++)
            {
                if (maze[i, j] == 'S')
                    return (i, j);
            }
        }
        return (-1, -1);
    }

    static bool SolveMaze(char[,] maze, int row, int col)
    {
        // Check if we're out of bounds
        if (row < 0 || row >= maze.GetLength(0) || col < 0 || col >= maze.GetLength(1))
            return false;

        // Check if we hit a wall
        if (maze[row, col] == '#')
            return false;

        // Check if we found the exit
        if (maze[row, col] == 'E')
            return true;

        // Check if we've already visited this cell
        if (maze[row, col] == '.')
            return false;

        // Mark current cell as part of path (if not start)
        if (maze[row, col] != 'S')
            maze[row, col] = '.';

        // Try all four directions (up, right, down, left)
        if (SolveMaze(maze, row - 1, col)) // Up
            return true;

        if (SolveMaze(maze, row, col + 1)) // Right
            return true;

        if (SolveMaze(maze, row + 1, col)) // Down
            return true;

        if (SolveMaze(maze, row, col - 1)) // Left
            return true;

        // If no direction works, backtrack (unmark if not start)
        if (maze[row, col] != 'S')
            maze[row, col] = ' ';

        return false;
    }

    // Bonus: Solve with visualization
    static bool SolveMazeWithVisualization(char[,] maze, int row, int col, int delay = 100)
    {
        if (row < 0 || row >= maze.GetLength(0) || col < 0 || col >= maze.GetLength(1))
            return false;

        if (maze[row, col] == '#')
            return false;

        if (maze[row, col] == 'E')
            return true;

        if (maze[row, col] == '.')
            return false;

        if (maze[row, col] != 'S')
            maze[row, col] = '.';

        // Visualize current state
        Console.Clear();
        DisplayMaze(maze);
        System.Threading.Thread.Sleep(delay);

        // Try directions in order: up, right, down, left
        if (SolveMazeWithVisualization(maze, row - 1, col, delay)) return true;
        if (SolveMazeWithVisualization(maze, row, col + 1, delay)) return true;
        if (SolveMazeWithVisualization(maze, row + 1, col, delay)) return true;
        if (SolveMazeWithVisualization(maze, row, col - 1, delay)) return true;

        // Backtrack
        if (maze[row, col] != 'S')
        {
            maze[row, col] = ' ';
            
            // Show backtracking
            Console.Clear();
            DisplayMaze(maze);
            System.Threading.Thread.Sleep(delay);
        }

        return false;
    }
}
```

## Solution 13: Function Composition


```csharp
using System;

class Program
{
    // Delegate types for functions
    delegate T Func<T>(T x);
    delegate bool Predicate<T>(T x);

    static void Main()
    {
        Console.WriteLine("=== FUNCTION COMPOSITION ===\n");

        // Define some basic functions
        Func<int> double_it = x => x * 2;
        Func<int> square = x => x * x;
        Func<int> increment = x => x + 1;
        Func<int> decrement = x => x - 1;
        Predicate<int> isEven = x => x % 2 == 0;

        // Test compose
        Console.WriteLine("Compose (f after g):");
        var doubleThenSquare = Compose(square, double_it);
        var squareThenDouble = Compose(double_it, square);
        
        Console.WriteLine($"  double(3) = {double_it(3)}");
        Console.WriteLine($"  square(3) = {square(3)}");
        Console.WriteLine($"  square(double(3)) = {doubleThenSquare(3)}");
        Console.WriteLine($"  double(square(3)) = {squareThenDouble(3)}");
        Console.WriteLine();

        // Test andThen
        Console.WriteLine("AndThen (g after f):");
        var doubleAndThenSquare = AndThen(double_it, square);
        var squareAndThenDouble = AndThen(square, double_it);
        
        Console.WriteLine($"  double then square(3) = {doubleAndThenSquare(3)}");
        Console.WriteLine($"  square then double(3) = {squareAndThenDouble(3)}");
        Console.WriteLine();

        // Test repeat
        Console.WriteLine("Repeat:");
        var increment5Times = Repeat(increment, 5);
        var double3Times = Repeat(double_it, 3);
        
        Console.WriteLine($"  increment 5 times starting at 10: {increment5Times(10)}");
        Console.WriteLine($"  double 3 times starting at 2: {double3Times(2)}");
        Console.WriteLine();

        // Test condition
        Console.WriteLine("Condition:");
        var ifEvenDoubleElseIncrement = Condition(isEven, double_it, increment);
        
        Console.WriteLine($"  isEven(4) true → double(4) = {ifEvenDoubleElseIncrement(4)}");
        Console.WriteLine($"  isEven(5) false → increment(5) = {ifEvenDoubleElseIncrement(5)}");
        Console.WriteLine();

        // Compose multiple functions
        Console.WriteLine("Complex composition:");
        
        // f(x) = ((x+1)*2)²
        var complex = Compose(
            square,
            Compose(double_it, increment)
        );
        Console.WriteLine($"  ((x+1)*2)² at x=3: {complex(3)} (should be 64)");

        // f(x) = ((x²)+1)*2
        var complex2 = Compose(
            Compose(double_it, increment),
            square
        );
        Console.WriteLine($"  (x²+1)*2 at x=3: {complex2(3)} (should be 20)");
        Console.WriteLine();

        // Function composition with different types
        Console.WriteLine("Cross-type composition:");
        
        Func<int, string> intToString = x => $"Number: {x}";
        Func<string, string> addExclamation = s => s + "!";
        Func<string, int> stringLength = s => s.Length;

        var intToExclamation = Compose(addExclamation, intToString);
        var toStringAndLength = Compose(stringLength, intToString);

        Console.WriteLine($"  intToExclamation(42): {intToExclamation(42)}");
        Console.WriteLine($"  toStringAndLength(42): {toStringAndLength(42)}");
    }

    // Compose: f ∘ g = f(g(x))
    static Func<T> Compose<T>(Func<T> f, Func<T> g)
    {
        return x => f(g(x));
    }

    // AndThen: f then g = g(f(x))
    static Func<T> AndThen<T>(Func<T> f, Func<T> g)
    {
        return x => g(f(x));
    }

    // Repeat: apply f n times
    static Func<T> Repeat<T>(Func<T> f, int n)
    {
        return x =>
        {
            T result = x;
            for (int i = 0; i < n; i++)
                result = f(result);
            return result;
        };
    }

    // Condition: if predicate true apply f, else apply g
    static Func<T> Condition<T>(Predicate<T> predicate, Func<T> f, Func<T> g)
    {
        return x => predicate(x) ? f(x) : g(x);
    }

    // Bonus: Compose multiple functions
    static Func<T> ComposeAll<T>(params Func<T>[] functions)
    {
        return x =>
        {
            T result = x;
            for (int i = functions.Length - 1; i >= 0; i--)
                result = functions[i](result);
            return result;
        };
    }

    // Bonus: Pipeline (like AndThen for multiple functions)
    static Func<T> Pipeline<T>(params Func<T>[] functions)
    {
        return x =>
        {
            T result = x;
            foreach (var f in functions)
                result = f(result);
            return result;
        };
    }
}
```

## Solution 14: Event Handler System


```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EVENT HANDLER SYSTEM ===\n");

        // Create event system
        EventSystem events = new EventSystem();

        // Create handlers
        EventHandler logClick = (sender, data) => 
            Console.WriteLine($"LogClick: Button {data} clicked");

        EventHandler playSound = (sender, data) => 
            Console.WriteLine($"PlaySound: Playing click sound for {data}");

        EventHandler showMessage = (sender, data) => 
            Console.WriteLine($"ShowMessage: Displaying '{data}'");

        EventHandler logKey = (sender, data) => 
            Console.WriteLine($"LogKey: Key '{data}' pressed");

        EventHandler saveData = (sender, data) => 
            Console.WriteLine($"SaveData: Saving '{data}' to database");

        // Register handlers
        Console.WriteLine("Registering handlers...");
        events.RegisterHandler("click", logClick);
        events.RegisterHandler("click", playSound);
        events.RegisterHandler("click", showMessage);
        events.RegisterHandler("keypress", logKey);
        events.RegisterHandler("save", saveData);
        events.RegisterHandler("save", showMessage);

        Console.WriteLine("\n--- Triggering events ---\n");

        // Trigger click event
        Console.WriteLine("Triggering 'click' with data 'button1':");
        events.TriggerEvent("click", "button1");

        Console.WriteLine("\nTriggering 'click' with data 'submit':");
        events.TriggerEvent("click", "submit");

        // Trigger keypress
        Console.WriteLine("\nTriggering 'keypress' with data 'A':");
        events.TriggerEvent("keypress", "A");

        // Trigger save
        Console.WriteLine("\nTriggering 'save' with data 'userdata.txt':");
        events.TriggerEvent("save", "userdata.txt");

        // Unregister a handler
        Console.WriteLine("\n--- Unregistering playSound from 'click' ---");
        events.UnregisterHandler("click", playSound);

        Console.WriteLine("\nTriggering 'click' again (sound should be gone):");
        events.TriggerEvent("click", "button2");

        // Show registered handlers
        Console.WriteLine("\n--- Registered Events ---");
        events.ListAllHandlers();

        // Advanced: Async events
        Console.WriteLine("\n--- Async Event Demo ---");
        EventHandler longTask = async (sender, data) =>
        {
            Console.WriteLine($"Starting long task for {data}...");
            await System.Threading.Tasks.Task.Delay(1000);
            Console.WriteLine($"Long task completed for {data}");
        };

        events.RegisterHandler("async", longTask);
        events.TriggerEvent("async", "background job");

        // Multiple handlers for same event
        Console.WriteLine("\n--- Multiple Handlers Order ---");
        events.RegisterHandler("order", (s, d) => Console.WriteLine("Handler 1"));
        events.RegisterHandler("order", (s, d) => Console.WriteLine("Handler 2"));
        events.RegisterHandler("order", (s, d) => Console.WriteLine("Handler 3"));
        
        events.TriggerEvent("order", null);
    }
}

// Delegate for event handlers
public delegate void EventHandler(object sender, object data);

// Event system class
public class EventSystem
{
    private Dictionary<string, List<EventHandler>> _handlers;

    public EventSystem()
    {
        _handlers = new Dictionary<string, List<EventHandler>>();
    }

    // Register a handler for an event
    public void RegisterHandler(string eventName, EventHandler handler)
    {
        if (!_handlers.ContainsKey(eventName))
        {
            _handlers[eventName] = new List<EventHandler>();
        }

        if (!_handlers[eventName].Contains(handler))
        {
            _handlers[eventName].Add(handler);
            Console.WriteLine($"  Handler registered for '{eventName}'");
        }
    }

    // Unregister a handler
    public void UnregisterHandler(string eventName, EventHandler handler)
    {
        if (_handlers.ContainsKey(eventName))
        {
            if (_handlers[eventName].Remove(handler))
            {
                Console.WriteLine($"  Handler unregistered from '{eventName}'");
                
                // Clean up empty lists
                if (_handlers[eventName].Count == 0)
                    _handlers.Remove(eventName);
            }
        }
    }

    // Trigger an event
    public void TriggerEvent(string eventName, object data)
    {
        if (_handlers.ContainsKey(eventName))
        {
            Console.WriteLine($"  [Triggering {eventName}]");
            foreach (var handler in _handlers[eventName])
            {
                try
                {
                    handler(this, data);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Error in handler: {ex.Message}");
                }
            }
        }
        else
        {
            Console.WriteLine($"  No handlers registered for '{eventName}'");
        }
    }

    // Check if event has handlers
    public bool HasHandlers(string eventName)
    {
        return _handlers.ContainsKey(eventName) && _handlers[eventName].Count > 0;
    }

    // Get all registered events
    public IEnumerable<string> GetRegisteredEvents()
    {
        return _handlers.Keys;
    }

    // Get handler count for an event
    public int GetHandlerCount(string eventName)
    {
        return _handlers.ContainsKey(eventName) ? _handlers[eventName].Count : 0;
    }

    // Clear all handlers
    public void ClearAllHandlers()
    {
        _handlers.Clear();
        Console.WriteLine("All handlers cleared");
    }

    // List all handlers
    public void ListAllHandlers()
    {
        if (_handlers.Count == 0)
        {
            Console.WriteLine("No events registered");
            return;
        }

        foreach (var kvp in _handlers)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value.Count} handler(s)");
        }
    }
}

// Bonus: Event publisher class
public class Button
{
    private EventSystem _events;
    private string _name;

    public Button(string name, EventSystem events)
    {
        _name = name;
        _events = events;
    }

    public void Click()
    {
        Console.WriteLine($"Button {_name} clicked");
        _events.TriggerEvent("click", _name);
    }

    public void DoubleClick()
    {
        Console.WriteLine($"Button {_name} double-clicked");
        _events.TriggerEvent("doubleclick", _name);
    }
}

// Bonus: Event subscriber
public class Logger
{
    public Logger(EventSystem events)
    {
        events.RegisterHandler("click", OnClick);
        events.RegisterHandler("keypress", OnKeyPress);
    }

    private void OnClick(object sender, object data)
    {
        Console.WriteLine($"[Logger] Click event: {data}");
    }

    private void OnKeyPress(object sender, object data)
    {
        Console.WriteLine($"[Logger] Key press: {data}");
    }
}
```

## Solution 15: Memoization Cache


```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MEMOIZATION CACHE ===\n");
        Console.WriteLine("Memoization caches function results to avoid recomputation.\n");

        // Demo with Fibonacci
        Console.WriteLine("Fibonacci with memoization:");
        var fibMemo = Memoize<int, long>(Fibonacci);
        
        TestFunction("Fibonacci(40)", () => fibMemo(40));
        TestFunction("Fibonacci(40) again", () => fibMemo(40));
        TestFunction("Fibonacci(41)", () => fibMemo(41));
        TestFunction("Fibonacci(40) again", () => fibMemo(40));

        // Show cache stats
        if (fibMemo is MemoizedFunc<int, long> memo)
        {
            Console.WriteLine($"\nCache stats: {memo.GetStats()}");
        }

        // Demo with expensive calculation
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("Expensive calculation with memoization:");
        
        var expensiveMemo = Memoize<int, int>(ExpensiveCalculation);
        
        TestFunction("Expensive(10)", () => expensiveMemo(10));
        TestFunction("Expensive(10) again", () => expensiveMemo(10));
        TestFunction("Expensive(20)", () => expensiveMemo(20));
        TestFunction("Expensive(10) again", () => expensiveMemo(10));

        // Demo with two parameters
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("Two-parameter function with memoization:");
        
        var addMemo = Memoize<Tuple<int, int>, int>(args => Add(args.Item1, args.Item2));
        
        TestFunction("Add(5,3)", () => addMemo(Tuple.Create(5, 3)));
        TestFunction("Add(5,3) again", () => addMemo(Tuple.Create(5, 3)));
        TestFunction("Add(5,4)", () => addMemo(Tuple.Create(5, 4)));

        // Demo with timeout
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("Memoization with timeout (5 seconds):");
        
        var timeMemo = MemoizeWithTimeout<int, DateTime>(_ => DateTime.Now, TimeSpan.FromSeconds(5));
        
        TestFunction("Time now", () => timeMemo(1));
        System.Threading.Thread.Sleep(2000);
        TestFunction("Time now (after 2s)", () => timeMemo(1));
        System.Threading.Thread.Sleep(4000);
        TestFunction("Time now (after 6s - should refresh)", () => timeMemo(1));

        // Demo with custom equality comparer
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("Case-insensitive memoization:");
        
        var lengthMemo = Memoize<string, int>(s => s.Length, StringComparer.OrdinalIgnoreCase);
        
        TestFunction("Length of 'hello'", () => lengthMemo("hello"));
        TestFunction("Length of 'HELLO'", () => lengthMemo("HELLO")); // Should use cache
    }

    // Basic memoization for one parameter
    static Func<T, TResult> Memoize<T, TResult>(Func<T, TResult> func)
    {
        var cache = new Dictionary<T, TResult>();
        
        return arg =>
        {
            if (cache.TryGetValue(arg, out TResult result))
            {
                Console.WriteLine($"  [CACHE HIT] for {arg}");
                return result;
            }
            
            Console.WriteLine($"  [CACHE MISS] for {arg} - calculating...");
            result = func(arg);
            cache[arg] = result;
            return result;
        };
    }

    // Memoization with custom equality comparer
    static Func<T, TResult> Memoize<T, TResult>(Func<T, TResult> func, IEqualityComparer<T> comparer)
    {
        var cache = new Dictionary<T, TResult>(comparer);
        
        return arg =>
        {
            if (cache.TryGetValue(arg, out TResult result))
            {
                Console.WriteLine($"  [CACHE HIT] for {arg}");
                return result;
            }
            
            Console.WriteLine($"  [CACHE MISS] for {arg} - calculating...");
            result = func(arg);
            cache[arg] = result;
            return result;
        };
    }

    // Memoization with timeout
    static Func<T, TResult> MemoizeWithTimeout<T, TResult>(Func<T, TResult> func, TimeSpan timeout)
    {
        var cache = new Dictionary<T, CacheItem<TResult>>();
        
        return arg =>
        {
            if (cache.TryGetValue(arg, out CacheItem<TResult> item) && 
                DateTime.Now - item.Timestamp < timeout)
            {
                Console.WriteLine($"  [CACHE HIT] for {arg} (age: {(DateTime.Now - item.Timestamp).TotalSeconds:F1}s)");
                return item.Value;
            }
            
            Console.WriteLine($"  [CACHE MISS] for {arg} - calculating...");
            var result = func(arg);
            cache[arg] = new CacheItem<TResult>(result, DateTime.Now);
            return result;
        };
    }

    // Memoization with size limit (LRU)
    static Func<T, TResult> MemoizeWithLimit<T, TResult>(Func<T, TResult> func, int maxSize)
    {
        var cache = new Dictionary<T, TResult>();
        var accessOrder = new LinkedList<T>();
        
        return arg =>
        {
            if (cache.TryGetValue(arg, out TResult result))
            {
                // Move to front (most recently used)
                accessOrder.Remove(arg);
                accessOrder.AddFirst(arg);
                Console.WriteLine($"  [CACHE HIT] for {arg}");
                return result;
            }
            
            Console.WriteLine($"  [CACHE MISS] for {arg} - calculating...");
            result = func(arg);
            
            if (cache.Count >= maxSize)
            {
                // Remove least recently used
                var lru = accessOrder.Last.Value;
                cache.Remove(lru);
                accessOrder.RemoveLast();
                Console.WriteLine($"  [CACHE EVICT] removed {lru}");
            }
            
            cache[arg] = result;
            accessOrder.AddFirst(arg);
            return result;
        };
    }

    // Helper to test function performance
    static void TestFunction<T>(string name, Func<T> func)
    {
        var sw = Stopwatch.StartNew();
        T result = func();
        sw.Stop();
        Console.WriteLine($"{name}: {result} (Time: {sw.ElapsedMilliseconds}ms)");
    }

    // Sample expensive functions
    static long Fibonacci(int n)
    {
        if (n <= 1) return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static int ExpensiveCalculation(int x)
    {
        // Simulate expensive calculation
        System.Threading.Thread.Sleep(1000);
        return x * x;
    }

    static int Add(int a, int b)
    {
        System.Threading.Thread.Sleep(500);
        return a + b;
    }

    // Cache item with timestamp
    class CacheItem<T>
    {
        public T Value { get; }
        public DateTime Timestamp { get; }

        public CacheItem(T value, DateTime timestamp)
        {
            Value = value;
            Timestamp = timestamp;
        }
    }
}

// Wrapper class for memoized functions with stats
public class MemoizedFunc<T, TResult>
{
    private readonly Dictionary<T, TResult> _cache;
    private readonly Func<T, TResult> _func;
    private int _hits;
    private int _misses;

    public MemoizedFunc(Func<T, TResult> func)
    {
        _func = func;
        _cache = new Dictionary<T, TResult>();
    }

    public TResult Invoke(T arg)
    {
        if (_cache.TryGetValue(arg, out TResult result))
        {
            _hits++;
            return result;
        }
        
        _misses++;
        result = _func(arg);
        _cache[arg] = result;
        return result;
    }

    public string GetStats()
    {
        return $"Hits: {_hits}, Misses: {_misses}, Cache size: {_cache.Count}";
    }

    public void ClearCache()
    {
        _cache.Clear();
        _hits = 0;
        _misses = 0;
    }
}
```

## Key Learning Points from Module 6

### 1. Method Basics
- Methods encapsulate reusable code
- Return type defines what the method gives back
- Parameters define what the method needs
- void methods perform actions without returning values

### 2. Parameter Passing
- By value: Default, works on copy
- ref: Works on original variable
- out: Similar to ref but doesn't need initialization
- in: Read-only reference
- params: Variable number of parameters

### 3. Method Overloading
- Multiple methods with same name but different parameters
- Compiler chooses correct version based on arguments
- Return type alone is not enough for overloading

### 4. Scope and Lifetime
- Local variables exist only within their block
- Class fields exist as long as the object exists
- Static members are shared across all instances

### 5. Static vs Instance
- Static: Called on class, no object needed
- Instance: Called on object, can access instance data
- Use static for utility methods, factory methods

### 6. Recursion
- Method calls itself
- Must have base case to stop recursion
- Elegant for tree-like structures, mathematical functions
- Can be less efficient than iteration

### 7. Best Practices
- Single Responsibility Principle
- Meaningful names
- Validate parameters
- Return early (guard clauses)
- Keep methods short and focused
- Document complex logic

### 8. Advanced Features
- Local functions
- Expression-bodied members
- Extension methods
- Method chaining (fluent interfaces)
- Function composition
- Memoization

### 9. Common Pitfalls
- Not returning in all paths
- Infinite recursion
- Modifying parameters unintentionally
- Confusing pass-by-value vs reference
- Side effects
- Too many parameters

### 10. Performance Considerations
- Method call overhead (minimal)
- Recursion vs iteration trade-offs
- Caching expensive operations
- Inlining small methods
- Avoiding boxing/unboxing