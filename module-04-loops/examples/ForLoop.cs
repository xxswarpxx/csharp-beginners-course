using System;

namespace Module04.Examples
{
    class DoWhileLoopExample
    {
        static void Main()
        {
            Console.WriteLine("=== DO-WHILE LOOP EXAMPLES ===\n");
            Console.WriteLine("Note: do-while ALWAYS executes at least once!\n");

            // ===== 1. BASIC DO-WHILE LOOP =====
            Console.WriteLine("1. BASIC DO-WHILE LOOP");
            Console.WriteLine(new string('-', 40));

            int count = 1;
            do
            {
                Console.WriteLine($"Count: {count}");
                count++;
            } while (count <= 5);

            // ===== 2. GUARANTEED EXECUTION =====
            Console.WriteLine("\n2. GUARANTEED EXECUTION");
            Console.WriteLine(new string('-', 40));

            int x = 10;
            Console.WriteLine("While loop (condition false initially):");
            while (x < 5)
            {
                Console.WriteLine("This won't execute");
            }

            Console.WriteLine("\nDo-while loop (executes at least once):");
            do
            {
                Console.WriteLine("This executes even though condition is false");
            } while (x < 5);

            // ===== 3. MENU SYSTEM =====
            Console.WriteLine("\n3. MENU SYSTEM");
            Console.WriteLine(new string('-', 40));

            int choice;
            do
            {
                Console.WriteLine("\nCalculator Menu:");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Subtract");
                Console.WriteLine("3. Multiply");
                Console.WriteLine("4. Divide");
                Console.WriteLine("5. Exit");
                Console.Write("Choice: ");
                
                choice = int.Parse(Console.ReadLine());
                
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("You chose Addition");
                        break;
                    case 2:
                        Console.WriteLine("You chose Subtraction");
                        break;
                    case 3:
                        Console.WriteLine("You chose Multiplication");
                        break;
                    case 4:
                        Console.WriteLine("You chose Division");
                        break;
                    case 5:
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            } while (choice != 5);

            // ===== 4. NUMBER GUESSING =====
            Console.WriteLine("\n4. NUMBER GUESSING");
            Console.WriteLine(new string('-', 40));

            Random random = new Random();
            int secret = random.Next(1, 11);
            int guess;
            int attempts = 0;

            Console.WriteLine("Guess the number (1-10):");
            
            do
            {
                Console.Write("Guess: ");
                guess = int.Parse(Console.ReadLine());
                attempts++;

                if (guess < secret)
                    Console.WriteLine("Too low!");
                else if (guess > secret)
                    Console.WriteLine("Too high!");
                    
            } while (guess != secret);
            
            Console.WriteLine($"Correct! You got it in {attempts} attempts.");

            // ===== 5. INPUT VALIDATION =====
            Console.WriteLine("\n5. INPUT VALIDATION");
            Console.WriteLine(new string('-', 40));

            int age;
            do
            {
                Console.Write("Enter your age (0-150): ");
            } while (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 150);
            
            Console.WriteLine($"Valid age: {age}");

            // ===== 6. SIMPLE GAME LOOP =====
            Console.WriteLine("\n6. SIMPLE GAME LOOP");
            Console.WriteLine(new string('-', 40));

            int playerHealth = 100;
            int enemyHealth = 80;
            string action;
            
            Console.WriteLine("Battle Start!");
            
            do
            {
                Console.WriteLine($"\nPlayer HP: {playerHealth}, Enemy HP: {enemyHealth}");
                Console.Write("Action (attack/heal/run): ");
                action = Console.ReadLine().ToLower();
                
                switch (action)
                {
                    case "attack":
                        int damage = random.Next(10, 21);
                        enemyHealth -= damage;
                        Console.WriteLine($"You dealt {damage} damage!");
                        break;
                    case "heal":
                        int heal = random.Next(5, 16);
                        playerHealth += heal;
                        Console.WriteLine($"You healed {heal} HP!");
                        break;
                    case "run":
                        Console.WriteLine("You ran away!");
                        break;
                    default:
                        Console.WriteLine("Invalid action!");
                        break;
                }
                
                // Enemy turn
                if (action != "run" && enemyHealth > 0)
                {
                    int enemyDamage = random.Next(5, 16);
                    playerHealth -= enemyDamage;
                    Console.WriteLine($"Enemy dealt {enemyDamage} damage!");
                }
                
            } while (action != "run" && playerHealth > 0 && enemyHealth > 0);
            
            if (playerHealth <= 0)
                Console.WriteLine("You lost!");
            else if (enemyHealth <= 0)
                Console.WriteLine("You won!");
            else if (action == "run")
                Console.WriteLine("You escaped!");

            // ===== 7. ATM SIMULATION =====
            Console.WriteLine("\n7. ATM SIMULATION");
            Console.WriteLine(new string('-', 40));

            decimal balance = 1000;
            int transactionChoice;
            
            do
            {
                Console.WriteLine($"\nCurrent balance: ${balance:F2}");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Check Balance");
                Console.WriteLine("4. Exit");
                Console.Write("Choice: ");
                
                transactionChoice = int.Parse(Console.ReadLine());
                
                switch (transactionChoice)
                {
                    case 1:
                        Console.Write("Deposit amount: $");
                        decimal deposit = decimal.Parse(Console.ReadLine());
                        balance += deposit;
                        Console.WriteLine($"Deposited ${deposit:F2}");
                        break;
                    case 2:
                        Console.Write("Withdrawal amount: $");
                        decimal withdrawal = decimal.Parse(Console.ReadLine());
                        if (withdrawal <= balance)
                        {
                            balance -= withdrawal;
                            Console.WriteLine($"Withdrew ${withdrawal:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient funds!");
                        }
                        break;
                    case 3:
                        Console.WriteLine($"Your balance: ${balance:F2}");
                        break;
                    case 4:
                        Console.WriteLine("Thank you for banking with us!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            } while (transactionChoice != 4);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}