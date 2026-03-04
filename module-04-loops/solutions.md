# Module 04: Loops - Solutions

## Solution 1: Counting Program

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== COUNTING PROGRAM ===\n");

        // Part A: Count from 1 to 10
        Console.Write("Part A (1 to 10): ");
        for (int i = 1; i <= 10; i++)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // Part B: Count from 10 to 1
        Console.Write("Part B (10 to 1): ");
        for (int i = 10; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // Part C: Even numbers from 2 to 20
        Console.Write("Part C (even 2-20): ");
        for (int i = 2; i <= 20; i += 2)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // Part D: Odd numbers from 1 to 19
        Console.Write("Part D (odd 1-19): ");
        for (int i = 1; i <= 19; i += 2)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // Bonus: Using while loops
        Console.WriteLine("\n--- Using while loops ---");
        
        // While loop version
        Console.Write("While (1-10): ");
        int j = 1;
        while (j <= 10)
        {
            Console.Write(j + " ");
            j++;
        }
        Console.WriteLine();

        // Do-while version
        Console.Write("Do-while (1-10): ");
        int k = 1;
        do
        {
            Console.Write(k + " ");
            k++;
        } while (k <= 10);
        Console.WriteLine();
    }
}
```

## Solution 2: Sum Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SUM CALCULATOR ===\n");

        // Get range from user
        Console.Write("Enter start: ");
        if (!int.TryParse(Console.ReadLine(), out int start))
        {
            Console.WriteLine("Invalid start number!");
            return;
        }

        Console.Write("Enter end: ");
        if (!int.TryParse(Console.ReadLine(), out int end))
        {
            Console.WriteLine("Invalid end number!");
            return;
        }

        // Ensure start <= end
        if (start > end)
        {
            Console.WriteLine("Start must be less than or equal to end!");
            return;
        }

        // Calculate sum using loop
        int sum = 0;
        for (int i = start; i <= end; i++)
        {
            sum += i;
        }

        // Display result
        Console.WriteLine($"\nSum of numbers from {start} to {end} is: {sum}");

        // Show the calculation
        Console.Write("Calculation: ");
        for (int i = start; i <= end; i++)
        {
            Console.Write(i);
            if (i < end) Console.Write(" + ");
        }
        Console.WriteLine($" = {sum}");

        // Bonus: Formula method (Gauss sum)
        int formulaSum = (end - start + 1) * (start + end) / 2;
        Console.WriteLine($"\nUsing formula: {formulaSum} (verification)");

        // Bonus: Sum of even numbers only
        int evenSum = 0;
        for (int i = start; i <= end; i++)
        {
            if (i % 2 == 0)
                evenSum += i;
        }
        Console.WriteLine($"Sum of even numbers only: {evenSum}");

        // Bonus: Sum of odd numbers only
        int oddSum = 0;
        for (int i = start; i <= end; i++)
        {
            if (i % 2 != 0)
                oddSum += i;
        }
        Console.WriteLine($"Sum of odd numbers only: {oddSum}");
    }
}
```

## Solution 3: Multiplication Table

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MULTIPLICATION TABLE ===\n");

        // Get number from user
        Console.Write("Enter a number: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 0)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        // Display multiplication table
        Console.WriteLine($"\nMultiplication Table for {number}:");
        Console.WriteLine(new string('-', 20));

        for (int i = 1; i <= 10; i++)
        {
            int result = number * i;
            Console.WriteLine($"{number} × {i,2} = {result,3}");
        }

        // Bonus: Extended table (1-20)
        Console.WriteLine("\n--- Extended Table (1-20) ---");
        for (int i = 1; i <= 20; i++)
        {
            int result = number * i;
            Console.WriteLine($"{number} × {i,2} = {result,4}");
        }

        // Bonus: Table in reverse
        Console.WriteLine("\n--- Reverse Order ---");
        for (int i = 10; i >= 1; i--)
        {
            int result = number * i;
            Console.WriteLine($"{number} × {i,2} = {result,3}");
        }

        // Bonus: Complete multiplication table up to 10x10
        Console.WriteLine("\n--- Complete Multiplication Table (1-10) ---");
        Console.Write("    ");
        for (int i = 1; i <= 10; i++)
            Console.Write($"{i,4}");
        Console.WriteLine("\n" + new string('-', 45));

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i,2} |");
            for (int j = 1; j <= 10; j++)
            {
                Console.Write($"{i * j,4}");
            }
            Console.WriteLine();
        }
    }
}
```

## Solution 4: Factorial Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== FACTORIAL CALCULATOR ===\n");

        // Get number from user
        Console.Write("Enter a positive integer: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 0)
        {
            Console.WriteLine("Invalid input! Please enter a non-negative integer.");
            return;
        }

        // Calculate factorial
        long factorial = 1;
        
        // Special case: 0! = 1
        if (number == 0)
        {
            Console.WriteLine("0! = 1 (by definition)");
            return;
        }

        // Calculate using loop
        Console.Write($"{number}! = ");
        for (int i = 1; i <= number; i++)
        {
            factorial *= i;
            
            // Show calculation
            Console.Write(i);
            if (i < number)
                Console.Write(" × ");
        }
        
        Console.WriteLine($" = {factorial:N0}");

        // Bonus: Calculate using while loop
        long factorial2 = 1;
        int counter = 1;
        while (counter <= number)
        {
            factorial2 *= counter;
            counter++;
        }
        Console.WriteLine($"While loop result: {factorial2:N0}");

        // Bonus: Calculate using recursion
        long factorialRecursive = FactorialRecursive(number);
        Console.WriteLine($"Recursive result: {factorialRecursive:N0}");

        // Bonus: Table of factorials
        Console.WriteLine("\n--- Factorial Table ---");
        Console.WriteLine("n\tn!");
        Console.WriteLine(new string('-', 15));
        
        long fact = 1;
        for (int i = 0; i <= 10; i++)
        {
            if (i > 0) fact *= i;
            Console.WriteLine($"{i}\t{fact:N0}");
        }

        // Bonus: Handle large numbers
        Console.WriteLine("\n--- Large Factorials ---");
        try
        {
            for (int i = 15; i <= 20; i++)
            {
                long largeFact = 1;
                for (int j = 1; j <= i; j++)
                    largeFact *= j;
                Console.WriteLine($"{i}! = {largeFact:N0}");
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("Factorial too large for long! Use System.Numerics.BigInteger for larger numbers.");
        }
    }

    static long FactorialRecursive(int n)
    {
        if (n <= 1) return 1;
        return n * FactorialRecursive(n - 1);
    }
}
```

## Solution 5: Number Guessing Game

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== NUMBER GUESSING GAME ===\n");

        Random random = new Random();
        bool playAgain = true;

        while (playAgain)
        {
            PlayGame(random);
            
            Console.Write("\nPlay again? (yes/no): ");
            string response = Console.ReadLine().ToLower();
            playAgain = response == "yes" || response == "y";
        }
        
        Console.WriteLine("Thanks for playing!");
    }

    static void PlayGame(Random random)
    {
        int targetNumber = random.Next(1, 101);
        int attempts = 0;
        bool guessed = false;
        const int QUIT_VALUE = 0;

        Console.WriteLine("\nI'm thinking of a number between 1-100.");
        Console.WriteLine($"Enter {QUIT_VALUE} to quit.");

        while (!guessed)
        {
            Console.Write("\nGuess: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Please enter a valid number!");
                continue;
            }

            if (guess == QUIT_VALUE)
            {
                Console.WriteLine($"Quitter! The number was {targetNumber}.");
                return;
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
                
                // Give rating based on attempts
                if (attempts == 1)
                    Console.WriteLine("AMAZING! First try! 🏆");
                else if (attempts <= 3)
                    Console.WriteLine("Excellent! You're a natural! 🌟");
                else if (attempts <= 7)
                    Console.WriteLine("Good job! Well played! 👍");
                else if (attempts <= 10)
                    Console.WriteLine("You got there! 😊");
                else
                    Console.WriteLine("Persistence pays off! 💪");
            }
            else if (guess < targetNumber)
            {
                Console.WriteLine("Too low!");
                
                // Give hints every 3 attempts
                if (attempts % 3 == 0)
                {
                    GiveHint(targetNumber, guess);
                }
            }
            else
            {
                Console.WriteLine("Too high!");
                
                // Give hints every 3 attempts
                if (attempts % 3 == 0)
                {
                    GiveHint(targetNumber, guess);
                }
            }
        }
    }

    static void GiveHint(int target, int lastGuess)
    {
        Console.Write("Hint: ");
        
        // Random hint selection
        Random random = new Random();
        int hintType = random.Next(1, 5);
        
        switch (hintType)
        {
            case 1:
                Console.WriteLine($"The number is {(target % 2 == 0 ? "even" : "odd")}.");
                break;
            case 2:
                int range = target <= 50 ? "lower half" : "upper half";
                Console.WriteLine($"Think {range} (1-100).");
                break;
            case 3:
                if (target % 5 == 0)
                    Console.WriteLine("It's a multiple of 5.");
                else
                    Console.WriteLine("It's not a multiple of 5.");
                break;
            case 4:
                int difference = Math.Abs(target - lastGuess);
                if (difference < 10)
                    Console.WriteLine("You're getting warm! 🔥");
                else if (difference < 20)
                    Console.WriteLine("You're getting closer!");
                else
                    Console.WriteLine("You're cold... ❄️");
                break;
        }
    }
}
```

## Solution 6: Pattern Printer

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PATTERN PRINTER ===\n");

        int size = 5;

        // Pattern A: Right Triangle
        Console.WriteLine("Pattern A - Right Triangle:");
        for (int i = 1; i <= size; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }

        // Pattern B: Inverted Triangle
        Console.WriteLine("\nPattern B - Inverted Triangle:");
        for (int i = size; i >= 1; i--)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }

        // Pattern C: Pyramid
        Console.WriteLine("\nPattern C - Pyramid:");
        for (int i = 1; i <= size; i++)
        {
            // Print spaces
            for (int j = 1; j <= size - i; j++)
            {
                Console.Write("  ");
            }
            // Print stars
            for (int k = 1; k <= 2 * i - 1; k++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }

        // Pattern D: Diamond
        Console.WriteLine("\nPattern D - Diamond:");
        
        // Top half
        for (int i = 1; i <= size; i++)
        {
            for (int j = 1; j <= size - i; j++)
                Console.Write("  ");
            for (int k = 1; k <= 2 * i - 1; k++)
                Console.Write("* ");
            Console.WriteLine();
        }
        
        // Bottom half
        for (int i = size - 1; i >= 1; i--)
        {
            for (int j = 1; j <= size - i; j++)
                Console.Write("  ");
            for (int k = 1; k <= 2 * i - 1; k++)
                Console.Write("* ");
            Console.WriteLine();
        }

        // Bonus: Number patterns
        Console.WriteLine("\nNumber Pattern - Floyd's Triangle:");
        int num = 1;
        for (int i = 1; i <= 4; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write($"{num,2} ");
                num++;
            }
            Console.WriteLine();
        }

        // Bonus: Alphabet pattern
        Console.WriteLine("\nAlphabet Pattern:");
        char letter = 'A';
        for (int i = 1; i <= 5; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write($"{letter} ");
                letter++;
            }
            Console.WriteLine();
        }

        // Bonus: Hollow square
        Console.WriteLine("\nHollow Square (5x5):");
        for (int i = 1; i <= 5; i++)
        {
            for (int j = 1; j <= 5; j++)
            {
                if (i == 1 || i == 5 || j == 1 || j == 5)
                    Console.Write("* ");
                else
                    Console.Write("  ");
            }
            Console.WriteLine();
        }

        // Bonus: Pascal's Triangle
        Console.WriteLine("\nPascal's Triangle:");
        int rows = 5;
        for (int i = 0; i < rows; i++)
        {
            // Print spaces
            for (int j = 0; j < rows - i - 1; j++)
                Console.Write("  ");
            
            // Calculate and print values
            int value = 1;
            for (int j = 0; j <= i; j++)
            {
                Console.Write($"{value,3} ");
                value = value * (i - j) / (j + 1);
            }
            Console.WriteLine();
        }
    }
}
```

## Solution 7: Prime Number Finder

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PRIME NUMBER FINDER ===\n");

        // Get limit from user
        Console.Write("Enter limit: ");
        if (!int.TryParse(Console.ReadLine(), out int limit) || limit < 2)
        {
            Console.WriteLine("Please enter a number >= 2");
            return;
        }

        List<int> primes = new List<int>();

        // Find primes
        for (int num = 2; num <= limit; num++)
        {
            if (IsPrime(num))
            {
                primes.Add(num);
            }
        }

        // Display results
        Console.WriteLine($"\nPrime numbers up to {limit}:");
        for (int i = 0; i < primes.Count; i++)
        {
            Console.Write(primes[i]);
            if (i < primes.Count - 1)
                Console.Write(", ");
            
            // New line every 10 numbers for readability
            if ((i + 1) % 10 == 0)
                Console.WriteLine();
        }
        
        Console.WriteLine($"\n\nTotal primes found: {primes.Count}");

        // Bonus: Prime factorization
        Console.WriteLine("\n--- Prime Factorization ---");
        Console.Write("Enter a number to factorize: ");
        if (int.TryParse(Console.ReadLine(), out int number) && number > 1)
        {
            List<int> factors = PrimeFactors(number);
            Console.Write($"{number} = ");
            for (int i = 0; i < factors.Count; i++)
            {
                Console.Write(factors[i]);
                if (i < factors.Count - 1)
                    Console.Write(" × ");
            }
            Console.WriteLine();
        }

        // Bonus: First N primes
        Console.WriteLine("\n--- First N Primes ---");
        Console.Write("How many primes to show? ");
        if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
        {
            Console.WriteLine($"First {count} primes:");
            List<int> firstPrimes = GetFirstPrimes(count);
            for (int i = 0; i < firstPrimes.Count; i++)
            {
                Console.Write(firstPrimes[i]);
                if (i < firstPrimes.Count - 1)
                    Console.Write(", ");
                
                if ((i + 1) % 10 == 0)
                    Console.WriteLine();
            }
            Console.WriteLine();
        }

        // Bonus: Twin primes
        Console.WriteLine("\n--- Twin Primes (pairs with difference 2) ---");
        int twinCount = 0;
        for (int i = 0; i < primes.Count - 1; i++)
        {
            if (primes[i + 1] - primes[i] == 2)
            {
                Console.Write($"({primes[i]}, {primes[i + 1]}) ");
                twinCount++;
                if (twinCount % 5 == 0)
                    Console.WriteLine();
            }
        }
        Console.WriteLine($"\nFound {twinCount} twin prime pairs.");

        // Bonus: Prime distribution
        Console.WriteLine("\n--- Prime Distribution ---");
        int[] ranges = { 10, 50, 100, 500, 1000, limit };
        for (int i = 0; i < ranges.Length - 1; i++)
        {
            if (ranges[i] < limit)
            {
                int rangePrimes = primes.FindAll(p => p <= ranges[i + 1] && p > ranges[i]).Count;
                Console.WriteLine($"Primes between {ranges[i] + 1} and {ranges[i + 1]}: {rangePrimes}");
            }
        }
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        // Check divisors up to square root
        int limit = (int)Math.Sqrt(n);
        for (int i = 3; i <= limit; i += 2)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    static List<int> PrimeFactors(int n)
    {
        List<int> factors = new List<int>();
        
        // Check 2 separately
        while (n % 2 == 0)
        {
            factors.Add(2);
            n /= 2;
        }

        // Check odd factors
        for (int i = 3; i <= Math.Sqrt(n); i += 2)
        {
            while (n % i == 0)
            {
                factors.Add(i);
                n /= i;
            }
        }

        // If n is still > 1, it's prime
        if (n > 1)
            factors.Add(n);

        return factors;
    }

    static List<int> GetFirstPrimes(int count)
    {
        List<int> primes = new List<int>();
        int num = 2;
        
        while (primes.Count < count)
        {
            if (IsPrime(num))
                primes.Add(num);
            num++;
        }
        
        return primes;
    }
}
```

## Solution 8: Fibonacci Sequence

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== FIBONACCI SEQUENCE ===\n");

        // Get number of terms
        Console.Write("How many Fibonacci terms? ");
        if (!int.TryParse(Console.ReadLine(), out int terms) || terms < 1)
        {
            Console.WriteLine("Please enter a positive integer.");
            return;
        }

        // Generate Fibonacci sequence
        Console.WriteLine($"\nFibonacci sequence ({terms} terms):");

        long first = 0, second = 1;

        if (terms >= 1)
            Console.Write(first);
        if (terms >= 2)
            Console.Write($", {second}");

        for (int i = 3; i <= terms; i++)
        {
            long next = first + second;
            Console.Write($", {next}");
            first = second;
            second = next;

            // Add line break for readability
            if (i % 10 == 0)
                Console.WriteLine();
        }
        Console.WriteLine();

        // Bonus: Fibonacci up to a limit
        Console.WriteLine("\n--- Fibonacci up to 1000 ---");
        first = 0; second = 1;
        Console.Write(first);
        
        while (second <= 1000)
        {
            Console.Write($", {second}");
            long next = first + second;
            first = second;
            second = next;
        }
        Console.WriteLine();

        // Bonus: Nth Fibonacci number
        Console.WriteLine("\n--- Nth Fibonacci Number ---");
        Console.Write("Which position? ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            long nth = GetNthFibonacci(n);
            Console.WriteLine($"Fibonacci({n}) = {nth:N0}");
        }

        // Bonus: Golden ratio approximation
        Console.WriteLine("\n--- Golden Ratio Approximation ---");
        first = 0; second = 1;
        for (int i = 2; i <= 20; i++)
        {
            long next = first + second;
            double ratio = (double)next / second;
            Console.WriteLine($"F({i})/F({i - 1}) = {ratio:F10}");
            first = second;
            second = next;
        }
        Console.WriteLine("Golden ratio φ ≈ 1.6180339887");

        // Bonus: Even Fibonacci sum
        Console.WriteLine("\n--- Sum of Even Fibonacci Numbers ---");
        Console.Write("Limit: ");
        if (int.TryParse(Console.ReadLine(), out int limit))
        {
            long sum = 0;
            first = 0; second = 1;
            
            while (second <= limit)
            {
                if (second % 2 == 0)
                    sum += second;
                
                long next = first + second;
                first = second;
                second = next;
            }
            
            Console.WriteLine($"Sum of even Fibonacci numbers ≤ {limit}: {sum:N0}");
        }

        // Bonus: Fibonacci spiral visualization (text)
        Console.WriteLine("\n--- Fibonacci Spiral (simplified) ---");
        DisplayFibonacciSpiral(8);
    }

    static long GetNthFibonacci(int n)
    {
        if (n <= 0) return 0;
        if (n == 1) return 0;
        if (n == 2) return 1;

        long first = 0, second = 1;
        for (int i = 3; i <= n; i++)
        {
            long next = first + second;
            first = second;
            second = next;
        }
        return second;
    }

    static void DisplayFibonacciSpiral(int terms)
    {
        int width = 1;
        int height = 1;
        
        for (int i = 1; i <= terms; i++)
        {
            int fib = (int)GetNthFibonacci(i);
            
            if (i % 2 == 1)
                width += fib;
            else
                height += fib;
        }

        Console.WriteLine($"Spiral dimensions: {width} x {height}");
        Console.WriteLine("(Imagine squares of Fibonacci sizes arranged in a spiral)");
    }
}
```

## Solution 9: Palindrome Checker

```csharp
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PALINDROME CHECKER ===\n");

        while (true)
        {
            Console.Write("Enter a word/phrase (or 'quit' to exit): ");
            string input = Console.ReadLine();

            if (input.ToLower() == "quit")
                break;

            CheckPalindrome(input);
            Console.WriteLine();
        }
    }

    static void CheckPalindrome(string text)
    {
        // Clean the text (remove spaces, punctuation, convert to lowercase)
        string cleaned = CleanText(text);
        string reversed = ReverseString(cleaned);

        bool isPalindrome = cleaned == reversed;

        // Display results
        Console.WriteLine($"\nOriginal: \"{text}\"");
        Console.WriteLine($"Cleaned: \"{cleaned}\"");
        Console.WriteLine($"Reversed: \"{reversed}\"");

        if (isPalindrome)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ \"{text}\" IS a palindrome!");
            Console.ResetColor();

            // Visual verification for short strings
            if (cleaned.Length <= 10)
            {
                Console.Write("Verification: ");
                for (int i = 0; i < cleaned.Length / 2; i++)
                {
                    Console.Write($"{cleaned[i]} = {cleaned[cleaned.Length - 1 - i]}  ");
                }
                Console.WriteLine();
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ \"{text}\" is NOT a palindrome.");
            Console.ResetColor();

            // Show where it differs
            for (int i = 0; i < Math.Min(cleaned.Length, 20); i++)
            {
                if (i < cleaned.Length && i < reversed.Length)
                {
                    if (cleaned[i] != reversed[i])
                    {
                        Console.WriteLine($"First difference at position {i + 1}: '{cleaned[i]}' vs '{reversed[i]}'");
                        break;
                    }
                }
            }
        }

        // Bonus: Check if it's a perfect palindrome (including spaces/case)
        bool perfectPalindrome = text == ReverseString(text);
        if (perfectPalindrome && !isPalindrome)
        {
            Console.WriteLine("(Perfect palindrome including spaces!)");
        }
    }

    static string CleanText(string text)
    {
        // Remove punctuation and spaces, convert to lowercase
        return new string(text
            .Where(c => !char.IsPunctuation(c) && !char.IsWhiteSpace(c))
            .Select(char.ToLower)
            .ToArray());
    }

    static string ReverseString(string text)
    {
        char[] charArray = text.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    // Alternative manual reversal using loop
    static string ReverseStringManual(string text)
    {
        string result = "";
        for (int i = text.Length - 1; i >= 0; i--)
        {
            result += text[i];
        }
        return result;
    }
}
```

## Solution 10: ATM Withdrawal Simulation

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ATM WITHDRAWAL SIMULATION ===\n");

        // Initialize ATM
        ATM atm = new ATM(1000);
        atm.Run();
    }
}

class ATM
{
    private int balance;
    private readonly int[] denominations = { 50, 20, 10, 5 };
    private int totalWithdrawn = 0;
    private int transactionCount = 0;

    public ATM(int initialBalance)
    {
        balance = initialBalance;
    }

    public void Run()
    {
        Console.WriteLine($"Welcome to ATM");
        Console.WriteLine($"Initial balance: ${balance}\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Withdrawal amount (or 0 to quit): ");
            if (!int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.WriteLine("Invalid input! Please enter a number.\n");
                continue;
            }

            if (amount == 0)
            {
                ShowSummary();
                Console.WriteLine("Thank you for using ATM!");
                break;
            }

            ProcessWithdrawal(amount);
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine(new string('-', 30));
        Console.WriteLine($"Current balance: ${balance}");
        Console.WriteLine($"Denominations available: $50, $20, $10, $5");
        Console.WriteLine(new string('-', 30));
    }

    private void ProcessWithdrawal(int amount)
    {
        // Validation
        if (amount < 0)
        {
            Console.WriteLine("Cannot withdraw negative amount!\n");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine($"Insufficient funds! Maximum withdrawal: ${balance}\n");
            return;
        }

        if (amount % 5 != 0)
        {
            Console.WriteLine("Amount must be multiple of $5 (smallest bill).\n");
            return;
        }

        // Calculate denominations
        int remaining = amount;
        int[] bills = new int[denominations.Length];

        for (int i = 0; i < denominations.Length; i++)
        {
            bills[i] = remaining / denominations[i];
            remaining %= denominations[i];
        }

        // Check if we can dispense exact amount
        if (remaining != 0)
        {
            Console.WriteLine("Cannot dispense exact amount with available denominations.\n");
            return;
        }

        // Process withdrawal
        balance -= amount;
        totalWithdrawn += amount;
        transactionCount++;

        // Display breakdown
        Console.WriteLine("\nDispensing:");
        for (int i = 0; i < denominations.Length; i++)
        {
            if (bills[i] > 0)
            {
                Console.WriteLine($"  ${denominations[i]} bills: {bills[i]}");
            }
        }
        Console.WriteLine($"Total dispensed: ${amount}");
        Console.WriteLine($"Remaining in machine: ${balance}\n");

        // Warning for low balance
        if (balance < 100)
        {
            Console.WriteLine($"⚠️  Low balance warning: only ${balance} left in machine!\n");
        }

        // Receipt option
        Console.Write("Print receipt? (yes/no): ");
        if (Console.ReadLine().ToLower() == "yes")
        {
            PrintReceipt(amount, bills);
        }
    }

    private void PrintReceipt(int amount, int[] bills)
    {
        Console.WriteLine("\n" + new string('=', 35));
        Console.WriteLine("          ATM RECEIPT");
        Console.WriteLine(new string('=', 35));
        Console.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Transaction #: {transactionCount}");
        Console.WriteLine(new string('-', 35));
        Console.WriteLine($"Withdrawal: ${amount}");
        Console.WriteLine("Breakdown:");
        for (int i = 0; i < denominations.Length; i++)
        {
            if (bills[i] > 0)
            {
                Console.WriteLine($"  ${denominations[i]} × {bills[i]} = ${denominations[i] * bills[i]}");
            }
        }
        Console.WriteLine(new string('-', 35));
        Console.WriteLine($"New balance: ${balance}");
        Console.WriteLine(new string('=', 35) + "\n");
    }

    private void ShowSummary()
    {
        Console.WriteLine("\n" + new string('=', 35));
        Console.WriteLine("      TRANSACTION SUMMARY");
        Console.WriteLine(new string('=', 35));
        Console.WriteLine($"Total transactions: {transactionCount}");
        Console.WriteLine($"Total withdrawn: ${totalWithdrawn}");
        Console.WriteLine($"Final balance: ${balance}");
        Console.WriteLine(new string('=', 35));
    }
}
```

## Solution 11: Grade Statistics

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GRADE STATISTICS ===\n");

        List<int> grades = new List<int>();
        int grade;
        
        Console.WriteLine("Enter grades (-1 to finish):");
        
        // Input loop
        for (int i = 1; ; i++)
        {
            Console.Write($"Grade {i}: ");
            string input = Console.ReadLine();
            
            if (!int.TryParse(input, out grade))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                i--; // Don't increment counter
                continue;
            }

            if (grade == -1)
                break;

            if (grade < 0 || grade > 100)
            {
                Console.WriteLine("Grade must be between 0 and 100!");
                i--; // Don't increment counter
                continue;
            }

            grades.Add(grade);
        }

        if (grades.Count == 0)
        {
            Console.WriteLine("\nNo grades entered.");
            return;
        }

        // Calculate statistics
        int sum = 0;
        int highest = grades[0];
        int lowest = grades[0];
        int passed = 0;
        int failed = 0;
        
        // Grade distribution
        int[] distribution = new int[5]; // A, B, C, D, F

        foreach (int g in grades)
        {
            sum += g;
            
            if (g > highest) highest = g;
            if (g < lowest) lowest = g;
            
            if (g >= 60)
                passed++;
            else
                failed++;
            
            // Distribution
            if (g >= 90) distribution[0]++;
            else if (g >= 80) distribution[1]++;
            else if (g >= 70) distribution[2]++;
            else if (g >= 60) distribution[3]++;
            else distribution[4]++;
        }

        double average = (double)sum / grades.Count;

        // Display statistics
        Console.WriteLine("\n" + new string('=', 40));
        Console.WriteLine("        GRADE STATISTICS");
        Console.WriteLine(new string('=', 40));
        
        Console.WriteLine($"Number of grades: {grades.Count}");
        Console.WriteLine($"Average: {average:F1}");
        Console.WriteLine($"Highest: {highest}");
        Console.WriteLine($"Lowest: {lowest}");
        Console.WriteLine($"Passed: {passed}, Failed: {failed}");
        
        Console.WriteLine($"Pass rate: {(double)passed / grades.Count * 100:F1}%");
        
        Console.WriteLine("\nDistribution:");
        Console.WriteLine($"A (90-100): {distribution[0]} {GetBar(distribution[0], grades.Count)}");
        Console.WriteLine($"B (80-89):  {distribution[1]} {GetBar(distribution[1], grades.Count)}");
        Console.WriteLine($"C (70-79):  {distribution[2]} {GetBar(distribution[2], grades.Count)}");
        Console.WriteLine($"D (60-69):  {distribution[3]} {GetBar(distribution[3], grades.Count)}");
        Console.WriteLine($"F (0-59):   {distribution[4]} {GetBar(distribution[4], grades.Count)}");

        // Sort and display all grades
        grades.Sort();
        Console.WriteLine("\nSorted grades:");
        for (int i = 0; i < grades.Count; i++)
        {
            Console.Write(grades[i]);
            if (i < grades.Count - 1)
                Console.Write(", ");
            
            if ((i + 1) % 10 == 0)
                Console.WriteLine();
        }
        Console.WriteLine();

        // Bonus: Median
        double median;
        if (grades.Count % 2 == 0)
        {
            median = (grades[grades.Count / 2 - 1] + grades[grades.Count / 2]) / 2.0;
        }
        else
        {
            median = grades[grades.Count / 2];
        }
        Console.WriteLine($"\nMedian: {median:F1}");

        // Bonus: Mode
        var mode = grades.GroupBy(x => x)
                        .OrderByDescending(g => g.Count())
                        .First();
        Console.WriteLine($"Mode: {mode.Key} (appeared {mode.Count()} times)");

        // Bonus: Standard deviation
        double variance = 0;
        foreach (int g in grades)
        {
            variance += Math.Pow(g - average, 2);
        }
        variance /= grades.Count;
        double stdDev = Math.Sqrt(variance);
        Console.WriteLine($"Standard deviation: {stdDev:F2}");
    }

    static string GetBar(int count, int total, int maxLength = 20)
    {
        int barLength = (int)((double)count / total * maxLength);
        return new string('█', barLength) + new string('░', maxLength - barLength);
    }
}
```

## Solution 12: Digital Root Calculator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== DIGITAL ROOT CALCULATOR ===\n");

        while (true)
        {
            Console.Write("Enter a positive integer (or 0 to quit): ");
            string input = Console.ReadLine();

            if (input == "0")
                break;

            if (!long.TryParse(input, out long number) || number < 0)
            {
                Console.WriteLine("Please enter a valid positive integer.\n");
                continue;
            }

            CalculateDigitalRoot(number);
            Console.WriteLine();
        }
    }

    static void CalculateDigitalRoot(long number)
    {
        Console.WriteLine($"\nCalculating digital root of {number}:");
        
        long current = number;
        int step = 1;

        while (current >= 10)
        {
            long sum = 0;
            long temp = current;
            
            // Calculate sum of digits
            Console.Write($"Step {step}: ");
            while (temp > 0)
            {
                long digit = temp % 10;
                sum += digit;
                Console.Write(digit);
                temp /= 10;
                if (temp > 0) Console.Write(" + ");
            }
            
            Console.WriteLine($" = {sum}");
            current = sum;
            step++;
        }

        Console.WriteLine($"\nDigital root: {current}");

        // Bonus: Mathematical formula
        long formulaRoot = 1 + (number - 1) % 9;
        if (number == 0) formulaRoot = 0;
        
        Console.WriteLine($"Formula method: {formulaRoot} (verification)");

        // Bonus: Recursive method
        long recursiveRoot = DigitalRootRecursive(number);
        Console.WriteLine($"Recursive method: {recursiveRoot}");

        // Bonus: Check if it's a magic number
        if (current == 9)
        {
            Console.WriteLine($"✨ {number} is a magic number! (digital root = 9)");
        }
    }

    static long DigitalRootRecursive(long n)
    {
        if (n < 10) return n;
        
        long sum = 0;
        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }
        return DigitalRootRecursive(sum);
    }
}
```

## Solution 13: Matrix Operations

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MATRIX OPERATIONS ===\n");

        // Create 3x3 matrix
        int[,] matrix = new int[3, 3];

        // Get input
        Console.WriteLine("Enter values for 3x3 matrix:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Row {i + 1}, col {j + 1}: ");
                if (!int.TryParse(Console.ReadLine(), out int value))
                {
                    Console.WriteLine("Invalid input! Using 0.");
                    value = 0;
                }
                matrix[i, j] = value;
            }
        }

        // Display matrix
        Console.WriteLine("\nMatrix:");
        DisplayMatrix(matrix);

        // Calculate sums
        int totalSum = 0;
        int[] rowSums = new int[3];
        int[] colSums = new int[3];
        int mainDiagonal = 0;
        int antiDiagonal = 0;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int value = matrix[i, j];
                totalSum += value;
                rowSums[i] += value;
                colSums[j] += value;
                
                if (i == j)
                    mainDiagonal += value;
                
                if (i + j == 2)
                    antiDiagonal += value;
            }
        }

        // Display results
        Console.WriteLine($"\nSum all: {totalSum}");
        
        Console.Write("Row sums: ");
        for (int i = 0; i < 3; i++)
        {
            Console.Write(rowSums[i]);
            if (i < 2) Console.Write(", ");
        }
        Console.WriteLine();
        
        Console.Write("Column sums: ");
        for (int i = 0; i < 3; i++)
        {
            Console.Write(colSums[i]);
            if (i < 2) Console.Write(", ");
        }
        Console.WriteLine();
        
        Console.WriteLine($"Main diagonal ({matrix[0,0]}+{matrix[1,1]}+{matrix[2,2]}): {mainDiagonal}");
        Console.WriteLine($"Anti-diagonal ({matrix[0,2]}+{matrix[1,1]}+{matrix[2,0]}): {antiDiagonal}");

        // Bonus: Transpose matrix
        Console.WriteLine("\n--- Transpose Matrix ---");
        int[,] transpose = new int[3, 3];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                transpose[j, i] = matrix[i, j];
            }
        }
        DisplayMatrix(transpose);

        // Bonus: Check if magic square
        bool isMagic = CheckMagicSquare(matrix);
        Console.WriteLine($"\nMagic square: {isMagic}");

        // Bonus: Matrix multiplication with identity
        Console.WriteLine("\n--- Matrix × Identity ---");
        int[,] identity = { {1,0,0}, {0,1,0}, {0,0,1} };
        int[,] product = MultiplyMatrices(matrix, identity);
        DisplayMatrix(product);
    }

    static void DisplayMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            Console.Write("[");
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],3}");
                if (j < matrix.GetLength(1) - 1)
                    Console.Write(" ");
            }
            Console.WriteLine(" ]");
        }
    }

    static bool CheckMagicSquare(int[,] matrix)
    {
        // Check if all rows, columns, and diagonals sum to same value
        int targetSum = 0;
        for (int j = 0; j < 3; j++)
            targetSum += matrix[0, j];

        // Check rows
        for (int i = 1; i < 3; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < 3; j++)
                rowSum += matrix[i, j];
            if (rowSum != targetSum)
                return false;
        }

        // Check columns
        for (int j = 0; j < 3; j++)
        {
            int colSum = 0;
            for (int i = 0; i < 3; i++)
                colSum += matrix[i, j];
            if (colSum != targetSum)
                return false;
        }

        // Check diagonals
        int diag1 = matrix[0,0] + matrix[1,1] + matrix[2,2];
        int diag2 = matrix[0,2] + matrix[1,1] + matrix[2,0];
        
        return diag1 == targetSum && diag2 == targetSum;
    }

    static int[,] MultiplyMatrices(int[,] a, int[,] b)
    {
        int[,] result = new int[3, 3];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                result[i, j] = 0;
                for (int k = 0; k < 3; k++)
                {
                    result[i, j] += a[i, k] * b[k, j];
                }
            }
        }
        return result;
    }
}
```

## Solution 14: Password Generator

```csharp
using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PASSWORD GENERATOR ===\n");

        bool generateMore = true;

        while (generateMore)
        {
            // Get user preferences
            Console.Write("Length: ");
            if (!int.TryParse(Console.ReadLine(), out int length) || length < 4)
            {
                Console.WriteLine("Length must be at least 4.\n");
                continue;
            }

            Console.Write("Include uppercase? (y/n): ");
            bool includeUpper = Console.ReadLine().ToLower() == "y";
            
            Console.Write("Include lowercase? (y/n): ");
            bool includeLower = Console.ReadLine().ToLower() == "y";
            
            Console.Write("Include numbers? (y/n): ");
            bool includeNumbers = Console.ReadLine().ToLower() == "y";
            
            Console.Write("Include special? (y/n): ");
            bool includeSpecial = Console.ReadLine().ToLower() == "y";

            // Validate at least one type selected
            if (!includeUpper && !includeLower && !includeNumbers && !includeSpecial)
            {
                Console.WriteLine("You must select at least one character type!\n");
                continue;
            }

            // Generate 5 passwords
            Console.WriteLine("\nGenerated passwords:");
            for (int i = 1; i <= 5; i++)
            {
                string password = GeneratePassword(length, includeUpper, includeLower, 
                                                  includeNumbers, includeSpecial);
                Console.WriteLine($"{i}: {password}");
                
                // Show password strength
                int strength = EvaluatePasswordStrength(password);
                string strengthText = strength switch
                {
                    1 => "Weak",
                    2 => "Fair",
                    3 => "Good",
                    4 => "Strong",
                    _ => "Very Strong"
                };
                Console.WriteLine($"   Strength: {strengthText}");
            }

            Console.Write("\nGenerate more? (y/n): ");
            generateMore = Console.ReadLine().ToLower() == "y";
            Console.WriteLine();
        }
    }

    static string GeneratePassword(int length, bool upper, bool lower, bool numbers, bool special)
    {
        const string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowerChars = "abcdefghijklmnopqrstuvwxyz";
        const string numberChars = "0123456789";
        const string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        StringBuilder charSet = new StringBuilder();
        if (upper) charSet.Append(upperChars);
        if (lower) charSet.Append(lowerChars);
        if (numbers) charSet.Append(numberChars);
        if (special) charSet.Append(specialChars);

        Random random = new Random();
        StringBuilder password = new StringBuilder();

        // Ensure at least one of each selected type
        if (upper) password.Append(upperChars[random.Next(upperChars.Length)]);
        if (lower) password.Append(lowerChars[random.Next(lowerChars.Length)]);
        if (numbers) password.Append(numberChars[random.Next(numberChars.Length)]);
        if (special) password.Append(specialChars[random.Next(specialChars.Length)]);

        // Fill the rest randomly
        for (int i = password.Length; i < length; i++)
        {
            password.Append(charSet[random.Next(charSet.Length)]);
        }

        // Shuffle the password
        return ShuffleString(password.ToString());
    }

    static string ShuffleString(string input)
    {
        char[] array = input.ToCharArray();
        Random random = new Random();
        
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            char temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
        
        return new string(array);
    }

    static int EvaluatePasswordStrength(string password)
    {
        int score = 0;
        
        // Length
        if (password.Length >= 12) score += 2;
        else if (password.Length >= 8) score += 1;
        
        // Character types
        if (password.Any(char.IsUpper)) score++;
        if (password.Any(char.IsLower)) score++;
        if (password.Any(char.IsDigit)) score++;
        if (password.Any(c => !char.IsLetterOrDigit(c))) score++;
        
        return score;
    }
}
```

## Solution 15: ASCII Art Generator

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ASCII ART GENERATOR ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid choice!\n");
                continue;
            }

            if (choice == 0) break;

            Console.Write("Character: ");
            char ch = Console.ReadLine()[0];

            switch (choice)
            {
                case 1:
                    DrawRectangle(ch);
                    break;
                case 2:
                    DrawHollowRectangle(ch);
                    break;
                case 3:
                    DrawTriangle(ch);
                    break;
                case 4:
                    DrawPyramid(ch);
                    break;
                case 5:
                    DrawDiamond(ch);
                    break;
                case 6:
                    DrawCheckerboard(ch);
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
        Console.WriteLine(new string('=', 30));
        Console.WriteLine("ASCII Art Generator");
        Console.WriteLine(new string('=', 30));
        Console.WriteLine("1. Rectangle");
        Console.WriteLine("2. Hollow Rectangle");
        Console.WriteLine("3. Right Triangle");
        Console.WriteLine("4. Pyramid");
        Console.WriteLine("5. Diamond");
        Console.WriteLine("6. Checkerboard");
        Console.WriteLine("0. Exit");
        Console.WriteLine(new string('-', 30));
    }

    static void DrawRectangle(char ch)
    {
        Console.Write("Width: ");
        int width = int.Parse(Console.ReadLine());
        Console.Write("Height: ");
        int height = int.Parse(Console.ReadLine());

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write(ch + " ");
            }
            Console.WriteLine();
        }
    }

    static void DrawHollowRectangle(char ch)
    {
        Console.Write("Width: ");
        int width = int.Parse(Console.ReadLine());
        Console.Write("Height: ");
        int height = int.Parse(Console.ReadLine());

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (i == 0 || i == height - 1 || j == 0 || j == width - 1)
                    Console.Write(ch + " ");
                else
                    Console.Write("  ");
            }
            Console.WriteLine();
        }
    }

    static void DrawTriangle(char ch)
    {
        Console.Write("Height: ");
        int height = int.Parse(Console.ReadLine());

        for (int i = 1; i <= height; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(ch + " ");
            }
            Console.WriteLine();
        }
    }

    static void DrawPyramid(char ch)
    {
        Console.Write("Height: ");
        int height = int.Parse(Console.ReadLine());

        for (int i = 1; i <= height; i++)
        {
            // Spaces
            for (int j = 1; j <= height - i; j++)
            {
                Console.Write("  ");
            }
            // Stars
            for (int k = 1; k <= 2 * i - 1; k++)
            {
                Console.Write(ch + " ");
            }
            Console.WriteLine();
        }
    }

    static void DrawDiamond(char ch)
    {
        Console.Write("Size: ");
        int size = int.Parse(Console.ReadLine());

        // Top half
        for (int i = 1; i <= size; i++)
        {
            for (int j = 1; j <= size - i; j++)
                Console.Write("  ");
            for (int k = 1; k <= 2 * i - 1; k++)
                Console.Write(ch + " ");
            Console.WriteLine();
        }
        
        // Bottom half
        for (int i = size - 1; i >= 1; i--)
        {
            for (int j = 1; j <= size - i; j++)
                Console.Write("  ");
            for (int k = 1; k <= 2 * i - 1; k++)
                Console.Write(ch + " ");
            Console.WriteLine();
        }
    }

    static void DrawCheckerboard(char ch)
    {
        Console.Write("Size: ");
        int size = int.Parse(Console.ReadLine());

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if ((i + j) % 2 == 0)
                    Console.Write(ch + " ");
                else
                    Console.Write("  ");
            }
            Console.WriteLine();
        }
    }
}
```

## Bonus Challenge: Maze Generator

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MAZE GENERATOR ===\n");

        while (true)
        {
            Console.Write("Width (odd, min 5): ");
            if (!int.TryParse(Console.ReadLine(), out int width) || width < 5 || width % 2 == 0)
            {
                Console.WriteLine("Width must be odd and at least 5!");
                continue;
            }

            Console.Write("Height (odd, min 5): ");
            if (!int.TryParse(Console.ReadLine(), out int height) || height < 5 || height % 2 == 0)
            {
                Console.WriteLine("Height must be odd and at least 5!");
                continue;
            }

            Maze maze = new Maze(width, height);
            maze.Generate();
            maze.Display();

            Console.Write("\nGenerate another? (y/n): ");
            if (Console.ReadLine().ToLower() != "y")
                break;
        }
    }
}

class Maze
{
    private readonly int width;
    private readonly int height;
    private readonly char[,] grid;
    private readonly Random random = new Random();

    public Maze(int width, int height)
    {
        this.width = width;
        this.height = height;
        grid = new char[height, width];
        
        // Initialize with walls
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                grid[y, x] = '#';
    }

    public void Generate()
    {
        // Start at (1,1)
        Carve(1, 1);
        
        // Set start and end
        grid[1, 1] = 'S';
        grid[height - 2, width - 2] = 'E';
    }

    private void Carve(int x, int y)
    {
        grid[y, x] = ' ';

        // Directions: up, right, down, left
        int[] dx = { 0, 2, 0, -2 };
        int[] dy = { -2, 0, 2, 0 };

        // Shuffle directions
        for (int i = 0; i < 4; i++)
        {
            int rand = random.Next(i, 4);
            (dx[i], dx[rand]) = (dx[rand], dx[i]);
            (dy[i], dy[rand]) = (dy[rand], dy[i]);
        }

        // Try each direction
        for (int i = 0; i < 4; i++)
        {
            int nx = x + dx[i];
            int ny = y + dy[i];

            if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1 && grid[ny, nx] == '#')
            {
                // Carve through wall
                grid[y + dy[i] / 2, x + dx[i] / 2] = ' ';
                Carve(nx, ny);
            }
        }
    }

    public void Display()
    {
        Console.WriteLine();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Console.Write(grid[y, x]);
            }
            Console.WriteLine();
        }
    }
}
```

## Key Learning Points from Module 4

### 1. Loop Types and Their Use Cases
- **for**: Known iteration count, need index
- **while**: Unknown iterations, condition at start
- **do-while**: Must execute at least once
- **foreach**: Collections, read-only iteration

### 2. Loop Control
- **break**: Exit loop immediately
- **continue**: Skip to next iteration
- **return**: Exit method entirely
- **nested loops**: Multi-dimensional processing

### 3. Common Patterns
- **Accumulation**: Sum, product, count
- **Search**: Linear search, find conditions
- **Validation**: Input until valid
- **Generation**: Patterns, sequences
- **Processing**: Collections, matrices

### 4. Performance Tips
- Calculate conditions outside loops when possible
- Break early when found
- Use appropriate loop type
- Avoid expensive operations inside loops

### 5. Debugging Loops
- Watch for infinite loops
- Check off-by-one errors
- Verify loop variables
- Test boundary conditions