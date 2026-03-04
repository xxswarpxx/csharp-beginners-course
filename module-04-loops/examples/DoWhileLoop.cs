using System;
using System.Text;

namespace Module04.Examples
{
    class DoWhileLoopExample
    {
        static void Main()
        {
            Console.WriteLine("=== DO-WHILE LOOP EXAMPLES ===\n");
            Console.WriteLine("The do-while loop ALWAYS executes at least once.");
            Console.WriteLine("It checks the condition AFTER each iteration.\n");

            // ===== 1. BASIC EXAMPLE - GUARANTEED EXECUTION =====
            Console.WriteLine("1. GUARANTEED EXECUTION");
            Console.WriteLine(new string('-', 60));

            int x = 100;
            
            Console.WriteLine("While loop (checks first):");
            while (x < 10)
            {
                Console.WriteLine("This will NEVER execute");
            }
            
            Console.WriteLine("\nDo-while loop (executes first, then checks):");
            do
            {
                Console.WriteLine("This executes ONCE even though condition is false");
            } while (x < 10);
            
            Console.WriteLine();

            // ===== 2. MENU SYSTEM (PERFECT FOR DO-WHILE) =====
            Console.WriteLine("2. MENU SYSTEM");
            Console.WriteLine(new string('-', 60));

            int choice;
            do
            {
                Console.WriteLine("\n=== RESTAURANT ORDER SYSTEM ===");
                Console.WriteLine("1. View Menu");
                Console.WriteLine("2. Place Order");
                Console.WriteLine("3. View Cart");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice (1-5): ");
                
                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            ShowMenu();
                            break;
                        case 2:
                            PlaceOrder();
                            break;
                        case 3:
                            ViewCart();
                            break;
                        case 4:
                            Checkout();
                            break;
                        case 5:
                            Console.WriteLine("Thank you for visiting!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice! Please enter 1-5.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    choice = 0; // Keep loop running
                }
                
            } while (choice != 5);
            
            Console.WriteLine();

            // ===== 3. NUMBER GUESSING GAME =====
            Console.WriteLine("3. NUMBER GUESSING GAME");
            Console.WriteLine(new string('-', 60));

            Random random = new Random();
            int secretNumber = random.Next(1, 101);
            int guess;
            int attempts = 0;
            
            Console.WriteLine("I'm thinking of a number between 1 and 100.");
            Console.WriteLine("Can you guess it?\n");
            
            do
            {
                Console.Write("Your guess: ");
                if (int.TryParse(Console.ReadLine(), out guess))
                {
                    attempts++;
                    
                    if (guess < secretNumber)
                        Console.WriteLine("Too low! Try again.");
                    else if (guess > secretNumber)
                        Console.WriteLine("Too high! Try again.");
                }
                else
                {
                    Console.WriteLine("Please enter a valid number!");
                }
                
            } while (guess != secretNumber);
            
            Console.WriteLine($"\nCongratulations! You got it in {attempts} attempts!\n");

            // ===== 4. INPUT VALIDATION =====
            Console.WriteLine("4. INPUT VALIDATION");
            Console.WriteLine(new string('-', 60));

            int age;
            do
            {
                Console.Write("Please enter your age (1-120): ");
            } while (!int.TryParse(Console.ReadLine(), out age) || age < 1 || age > 120);
            
            Console.WriteLine($"Valid age entered: {age}\n");

            // ===== 5. PASSWORD CONFIRMATION =====
            Console.WriteLine("5. PASSWORD CONFIRMATION");
            Console.WriteLine(new string('-', 60));

            string password;
            string confirmPassword;
            
            do
            {
                Console.Write("Create password: ");
                password = ReadPassword();
                Console.WriteLine();
                
                Console.Write("Confirm password: ");
                confirmPassword = ReadPassword();
                Console.WriteLine();
                
                if (password != confirmPassword)
                {
                    Console.WriteLine("Passwords don't match! Try again.\n");
                }
                else if (password.Length < 6)
                {
                    Console.WriteLine("Password too short! Minimum 6 characters.\n");
                    password = ""; // Force loop to continue
                    confirmPassword = "";
                }
                
            } while (password != confirmPassword || password.Length < 6);
            
            Console.WriteLine("Password set successfully!\n");

            // ===== 6. CALCULATOR WITH REPEAT OPTION =====
            Console.WriteLine("6. CALCULATOR");
            Console.WriteLine(new string('-', 60));

            string again;
            do
            {
                Console.WriteLine("\n--- Simple Calculator ---");
                
                // Get first number
                double num1;
                Console.Write("Enter first number: ");
                while (!double.TryParse(Console.ReadLine(), out num1))
                {
                    Console.Write("Invalid! Enter first number: ");
                }
                
                // Get second number
                double num2;
                Console.Write("Enter second number: ");
                while (!double.TryParse(Console.ReadLine(), out num2))
                {
                    Console.Write("Invalid! Enter second number: ");
                }
                
                // Get operation
                Console.Write("Enter operation (+, -, *, /): ");
                string op = Console.ReadLine();
                
                // Calculate
                double result = 0;
                bool validOp = true;
                
                switch (op)
                {
                    case "+": result = num1 + num2; break;
                    case "-": result = num1 - num2; break;
                    case "*": result = num1 * num2; break;
                    case "/":
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            Console.WriteLine("Error: Division by zero!");
                            validOp = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid operation!");
                        validOp = false;
                        break;
                }
                
                if (validOp)
                {
                    Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
                }
                
                Console.Write("\nCalculate again? (yes/no): ");
                again = Console.ReadLine().ToLower();
                
            } while (again == "yes" || again == "y");
            
            Console.WriteLine("Calculator closed.\n");

            // ===== 7. SIMPLE GAME LOOP =====
            Console.WriteLine("7. SIMPLE GAME LOOP");
            Console.WriteLine(new string('-', 60));

            int playerHealth = 100;
            int enemyHealth = 80;
            string action;
            
            Console.WriteLine("Battle Start!\n");
            
            do
            {
                Console.WriteLine($"Player HP: {playerHealth}  |  Enemy HP: {enemyHealth}");
                Console.WriteLine("Actions: [a]ttack, [h]eal, [r]un");
                Console.Write("What do you do? ");
                
                action = Console.ReadLine().ToLower();
                
                switch (action)
                {
                    case "a":
                    case "attack":
                        int damage = random.Next(10, 21);
                        enemyHealth -= damage;
                        Console.WriteLine($"You hit the enemy for {damage} damage!");
                        
                        // Enemy counter-attack
                        if (enemyHealth > 0)
                        {
                            int enemyDamage = random.Next(5, 16);
                            playerHealth -= enemyDamage;
                            Console.WriteLine($"Enemy hits you for {enemyDamage} damage!");
                        }
                        break;
                        
                    case "h":
                    case "heal":
                        int heal = random.Next(10, 26);
                        playerHealth += heal;
                        Console.WriteLine($"You heal for {heal} HP!");
                        
                        // Enemy still attacks
                        int enemyAttack = random.Next(5, 16);
                        playerHealth -= enemyAttack;
                        Console.WriteLine($"Enemy hits you for {enemyAttack} damage!");
                        break;
                        
                    case "r":
                    case "run":
                        Console.WriteLine("You run away!");
                        break;
                        
                    default:
                        Console.WriteLine("Invalid action!");
                        break;
                }
                
                Console.WriteLine();
                
            } while (action != "r" && action != "run" && playerHealth > 0 && enemyHealth > 0);
            
            // Game result
            if (playerHealth <= 0)
                Console.WriteLine("💀 You were defeated! Game Over.");
            else if (enemyHealth <= 0)
                Console.WriteLine("🎉 You defeated the enemy! Victory!");
            else if (action == "r" || action == "run")
                Console.WriteLine("🏃 You escaped safely.");
            
            Console.WriteLine();

            // ===== 8. PASSWORD GENERATOR WITH REGENERATION =====
            Console.WriteLine("8. PASSWORD GENERATOR");
            Console.WriteLine(new string('-', 60));

            string regenerate;
            do
            {
                Console.Write("Enter password length (8-20): ");
                if (int.TryParse(Console.ReadLine(), out int length) && length >= 8 && length <= 20)
                {
                    string newPassword = GeneratePassword(length);
                    Console.WriteLine($"Generated password: {newPassword}");
                    Console.WriteLine($"Strength: {CheckPasswordStrength(newPassword)}");
                }
                else
                {
                    Console.WriteLine("Invalid length! Using default (12).");
                    string newPassword = GeneratePassword(12);
                    Console.WriteLine($"Generated password: {newPassword}");
                    Console.WriteLine($"Strength: {CheckPasswordStrength(newPassword)}");
                }
                
                Console.Write("\nGenerate another? (yes/no): ");
                regenerate = Console.ReadLine().ToLower();
                
            } while (regenerate == "yes" || regenerate == "y");
            
            Console.WriteLine();

            // ===== 9. COMPARISON: WHILE VS DO-WHILE =====
            Console.WriteLine("9. WHILE VS DO-WHILE COMPARISON");
            Console.WriteLine(new string('-', 60));
            
            Console.WriteLine("Scenario: Getting user input that must be valid");
            Console.WriteLine("\nUsing WHILE loop (condition first):");
            int validNumber;
            Console.Write("Enter a positive number: ");
            while (!int.TryParse(Console.ReadLine(), out validNumber) || validNumber <= 0)
            {
                Console.Write("Invalid! Enter a positive number: ");
            }
            Console.WriteLine($"Got: {validNumber}");
            
            Console.WriteLine("\nUsing DO-WHILE loop (executes first):");
            int anotherNumber;
            do
            {
                Console.Write("Enter a positive number: ");
            } while (!int.TryParse(Console.ReadLine(), out anotherNumber) || anotherNumber <= 0);
            Console.WriteLine($"Got: {anotherNumber}");
            
            Console.WriteLine("\n✓ Do-while is cleaner when you need at least one input attempt!\n");

            // ===== 10. TIMER/COUNTDOWN =====
            Console.WriteLine("10. TIMER/COUNTDOWN");
            Console.WriteLine(new string('-', 60));

            Console.Write("Enter countdown seconds: ");
            if (int.TryParse(Console.ReadLine(), out int seconds) && seconds > 0)
            {
                int remaining = seconds;
                
                do
                {
                    Console.Write($"\rTime remaining: {remaining--} seconds   ");
                    Thread.Sleep(1000);
                    
                } while (remaining > 0);
                
                Console.WriteLine("\r⏰ Time's up!                    ");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Helper method to show menu
        static void ShowMenu()
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("🍔 Burger - $8.99");
            Console.WriteLine("🍟 Fries - $3.49");
            Console.WriteLine("🥤 Soda - $1.99");
            Console.WriteLine("🍦 Ice Cream - $4.49");
        }

        static void PlaceOrder()
        {
            Console.WriteLine("\nOrder placed! (simulation)");
        }

        static void ViewCart()
        {
            Console.WriteLine("\nYour cart is empty.");
        }

        static void Checkout()
        {
            Console.WriteLine("\nProceeding to checkout...");
        }

        // Helper method to read password without showing characters
        static string ReadPassword()
        {
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo keyInfo;

            do
            {
                keyInfo = Console.ReadKey(true);
                
                if (keyInfo.Key != ConsoleKey.Backspace && keyInfo.Key != ConsoleKey.Enter)
                {
                    password.Append(keyInfo.KeyChar);
                    Console.Write("*");
                }
                else if (keyInfo.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
            } while (keyInfo.Key != ConsoleKey.Enter);

            return password.ToString();
        }

        // Helper method to generate random password
        static string GeneratePassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            Random random = new Random();
            char[] password = new char[length];
            
            for (int i = 0; i < length; i++)
            {
                password[i] = chars[random.Next(chars.Length)];
            }
            
            return new string(password);
        }

        // Helper method to check password strength
        static string CheckPasswordStrength(string password)
        {
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }
            
            int score = (hasUpper ? 1 : 0) + (hasLower ? 1 : 0) + 
                       (hasDigit ? 1 : 0) + (hasSpecial ? 1 : 0);
            
            return score switch
            {
                4 => "Very Strong",
                3 => "Strong",
                2 => "Medium",
                _ => "Weak"
            };
        }
    }
}