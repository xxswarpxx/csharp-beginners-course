using System;
using System.Threading;

namespace Module04.Examples
{
    class WhileLoopExample
    {
        static void Main()
        {
            Console.WriteLine("=== WHILE LOOP EXAMPLES ===\n");
            Console.WriteLine("The while loop repeats code WHILE a condition is true.");
            Console.WriteLine("It checks the condition BEFORE each iteration.\n");

            // ===== 1. BASIC COUNTER =====
            Console.WriteLine("1. BASIC COUNTER");
            Console.WriteLine(new string('-', 50));

            int counter = 1;
            while (counter <= 5)
            {
                Console.WriteLine($"Counter: {counter}");
                counter++; // DON'T FORGET THIS!
            }
            Console.WriteLine("Loop finished!\n");

            // ===== 2. COUNTDOWN =====
            Console.WriteLine("2. COUNTDOWN");
            Console.WriteLine(new string('-', 50));

            int countdown = 5;
            while (countdown > 0)
            {
                Console.WriteLine($"T-minus {countdown}...");
                countdown--;
                Thread.Sleep(500); // Wait half a second
            }
            Console.WriteLine("Liftoff! 🚀\n");

            // ===== 3. USER INPUT VALIDATION =====
            Console.WriteLine("3. USER INPUT VALIDATION");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("Enter a number between 1 and 10:");
            int number;
            
            Console.Write("Your number: ");
            while (!int.TryParse(Console.ReadLine(), out number) || number < 1 || number > 10)
            {
                Console.Write("Invalid! Enter a number between 1 and 10: ");
            }
            Console.WriteLine($"Valid number entered: {number}\n");

            // ===== 4. SUM CALCULATOR =====
            Console.WriteLine("4. SUM CALCULATOR");
            Console.WriteLine(new string('-', 50));

            int sum = 0;
            int num = 1;
            
            while (num <= 10)
            {
                sum += num;
                Console.WriteLine($"Adding {num}, current sum: {sum}");
                num++;
            }
            Console.WriteLine($"Final sum of 1-10: {sum}\n");

            // ===== 5. GUESSING GAME =====
            Console.WriteLine("5. GUESSING GAME");
            Console.WriteLine(new string('-', 50));

            Random random = new Random();
            int secret = random.Next(1, 21); // 1-20
            int guess = 0;
            int attempts = 0;

            Console.WriteLine("I'm thinking of a number between 1-20.");
            
            while (guess != secret)
            {
                Console.Write("Your guess: ");
                if (int.TryParse(Console.ReadLine(), out guess))
                {
                    attempts++;
                    
                    if (guess < secret)
                        Console.WriteLine("Too low!");
                    else if (guess > secret)
                        Console.WriteLine("Too high!");
                }
                else
                {
                    Console.WriteLine("Please enter a valid number!");
                }
            }
            
            Console.WriteLine($"Correct! You got it in {attempts} attempts!\n");

            // ===== 6. MENU SYSTEM =====
            Console.WriteLine("6. MENU SYSTEM");
            Console.WriteLine(new string('-', 50));

            int choice = 0;
            
            while (choice != 4)
            {
                Console.WriteLine("\n--- MAIN MENU ---");
                Console.WriteLine("1. Say Hello");
                Console.WriteLine("2. Tell Time");
                Console.WriteLine("3. Random Fact");
                Console.WriteLine("4. Exit");
                Console.Write("Choice: ");
                
                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Hello there! 👋");
                            break;
                        case 2:
                            Console.WriteLine($"Current time: {DateTime.Now:hh:mm tt}");
                            break;
                        case 3:
                            string[] facts = {
                                "Honey never spoils!",
                                "Octopuses have three hearts!",
                                "Bananas are berries!",
                                "A day on Venus is longer than its year!"
                            };
                            Console.WriteLine($"Fact: {facts[random.Next(facts.Length)]}");
                            break;
                        case 4:
                            Console.WriteLine("Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
            }
            Console.WriteLine();

            // ===== 7. AVERAGE CALCULATOR =====
            Console.WriteLine("7. AVERAGE CALCULATOR");
            Console.WriteLine(new string('-', 50));

            double total = 0;
            int count = 0;
            double inputNum;
            
            Console.WriteLine("Enter numbers to average (enter 0 to finish):");
            
            Console.Write($"Number {count + 1}: ");
            while (double.TryParse(Console.ReadLine(), out inputNum) && inputNum != 0)
            {
                total += inputNum;
                count++;
                Console.Write($"Number {count + 1}: ");
            }
            
            if (count > 0)
            {
                double average = total / count;
                Console.WriteLine($"Average of {count} numbers: {average:F2}");
            }
            else
            {
                Console.WriteLine("No numbers entered.");
            }
            Console.WriteLine();

            // ===== 8. FIBONACCI SEQUENCE =====
            Console.WriteLine("8. FIBONACCI SEQUENCE");
            Console.WriteLine(new string('-', 50));

            Console.Write("How many Fibonacci numbers? ");
            if (int.TryParse(Console.ReadLine(), out int terms) && terms > 0)
            {
                long first = 0, second = 1;
                int currentTerm = 1;
                
                Console.Write("Sequence: ");
                while (currentTerm <= terms)
                {
                    Console.Write(first + " ");
                    
                    long next = first + second;
                    first = second;
                    second = next;
                    
                    currentTerm++;
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // ===== 9. BANK INTEREST CALCULATOR =====
            Console.WriteLine("9. BANK INTEREST CALCULATOR");
            Console.WriteLine(new string('-', 50));

            decimal balance = 1000m;
            decimal target = 2000m;
            double rate = 0.05; // 5% annual interest
            int years = 0;
            
            Console.WriteLine($"Starting balance: ${balance:F2}");
            Console.WriteLine($"Target: ${target:F2}");
            Console.WriteLine($"Interest rate: {rate:P}");
            Console.WriteLine();
            
            while (balance < target)
            {
                years++;
                decimal interest = balance * (decimal)rate;
                balance += interest;
                Console.WriteLine($"Year {years}: ${balance:F2} (Interest: ${interest:F2})");
            }
            
            Console.WriteLine($"\nReached target after {years} years!\n");

            // ===== 10. COMMON PITFALLS =====
            Console.WriteLine("10. COMMON PITFALLS (What to avoid)");
            Console.WriteLine(new string('-', 50));

            // Pitfall 1: Infinite loop
            Console.WriteLine("Pitfall 1: Forgetting to update the condition");
            Console.WriteLine("// BAD: while (i < 10) { Console.WriteLine(i); } // i never changes!");
            Console.WriteLine("// GOOD: while (i < 10) { Console.WriteLine(i); i++; }\n");

            // Pitfall 2: Off-by-one
            Console.WriteLine("Pitfall 2: Off-by-one errors");
            int[] numbers = { 10, 20, 30, 40, 50 };
            int index = 0;
            
            Console.WriteLine("Correct way to iterate array:");
            while (index < numbers.Length)
            {
                Console.WriteLine($"numbers[{index}] = {numbers[index]}");
                index++;
            }
            Console.WriteLine();

            // Pitfall 3: Complex conditions
            Console.WriteLine("Pitfall 3: Too complex conditions");
            int a = 5, b = 10, c = 15;
            
            // Hard to read
            while (a < b && b < c && a + b > c && c % 2 == 0) { /* ... */ }
            
            // Better - break it down
            bool isValid = a < b && b < c;
            bool meetsCriteria = a + b > c && c % 2 == 0;
            while (isValid && meetsCriteria) { /* ... */ }
            Console.WriteLine("✓ Break complex conditions into boolean variables\n");

            // ===== 11. PRACTICAL: DATA PROCESSING =====
            Console.WriteLine("11. PRACTICAL: DATA PROCESSING");
            Console.WriteLine(new string('-', 50));

            // Simulate sensor readings
            Console.WriteLine("Reading temperature sensor (enter 'q' to quit):");
            string reading;
            double maxTemp = double.MinValue;
            double minTemp = double.MaxValue;
            double totalTemp = 0;
            int readingCount = 0;
            
            while (true)
            {
                Console.Write("Temperature reading: ");
                reading = Console.ReadLine();
                
                if (reading.ToLower() == "q")
                    break;
                
                if (double.TryParse(reading, out double temp))
                {
                    totalTemp += temp;
                    readingCount++;
                    
                    if (temp > maxTemp) maxTemp = temp;
                    if (temp < minTemp) minTemp = temp;
                    
                    Console.WriteLine($"Recorded: {temp}°C");
                }
                else
                {
                    Console.WriteLine("Invalid reading! Use numbers or 'q' to quit.");
                }
            }
            
            if (readingCount > 0)
            {
                double avgTemp = totalTemp / readingCount;
                Console.WriteLine($"\n--- Summary ---");
                Console.WriteLine($"Readings: {readingCount}");
                Console.WriteLine($"Average: {avgTemp:F1}°C");
                Console.WriteLine($"Maximum: {maxTemp:F1}°C");
                Console.WriteLine($"Minimum: {minTemp:F1}°C");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}