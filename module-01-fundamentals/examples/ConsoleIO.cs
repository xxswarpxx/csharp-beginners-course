// ==============================================
// Module 01: Fundamentals - Console Input/Output
// ==============================================

using System;

// ========== 1. BASIC OUTPUT ==========
Console.WriteLine("=== Console Output ===\n");

// WriteLine() - adds a new line after printing
Console.WriteLine("This is line 1");
Console.WriteLine("This is line 2");
Console.WriteLine("This is line 3");

// Write() - stays on the same line
Console.Write("This is ");
Console.Write("all on ");
Console.Write("the same line.");
Console.WriteLine(); // Move to next line

// ========== 2. FORMATTED OUTPUT ==========
Console.WriteLine("\n=== Formatted Output ===");

string name = "Alice";
int age = 25;
double height = 5.6;

// Method 1: String concatenation (+)
Console.WriteLine("Name: " + name + ", Age: " + age + ", Height: " + height);

// Method 2: String interpolation ($) - BEST METHOD
Console.WriteLine($"Name: {name}, Age: {age}, Height: {height}");

// Method 3: Composite formatting
Console.WriteLine("Name: {0}, Age: {1}, Height: {2}", name, age, height);

// Formatting numbers
double price = 19.95;
Console.WriteLine($"Price: ${price}");                    // Simple
Console.WriteLine($"Price: ${price:F2}");                  // 2 decimal places
Console.WriteLine($"Price: ${price,10}");                   // Right-aligned, width 10
Console.WriteLine($"Price: ${price,-10}");                  // Left-aligned, width 10

// Formatting dates
DateTime today = DateTime.Now;
Console.WriteLine($"Today: {today}");                       // Default format
Console.WriteLine($"Today: {today:yyyy-MM-dd}");            // Custom format
Console.WriteLine($"Today: {today:dddd, MMMM d, yyyy}");    // Long format

// ========== 3. BASIC INPUT ==========
Console.WriteLine("\n=== Console Input ===");

// ReadLine() - gets a line of text from the user
Console.Write("What is your name? ");
string userName = Console.ReadLine();  // Waits for user to type and press Enter

Console.WriteLine($"Nice to meet you, {userName}!");

// Reading numbers (input comes as string, need to convert)
Console.Write("How old are you? ");
string ageInput = Console.ReadLine();
int userAge = int.Parse(ageInput);  // Convert string to int

Console.WriteLine($"You are {userAge} years old. Next year you'll be {userAge + 1}!");

// Reading multiple values
Console.WriteLine("\n--- Let's get your details ---");
Console.Write("First name: ");
string firstName = Console.ReadLine();

Console.Write("Last name: ");
string lastName = Console.ReadLine();

Console.Write("City: ");
string city = Console.ReadLine();

Console.WriteLine($"\nHello {firstName} {lastName} from {city}!");

// ========== 4. READING DIFFERENT DATA TYPES ==========
Console.WriteLine("\n=== Reading Different Types ===");

// Reading integers
Console.Write("Enter an integer: ");
int intValue = int.Parse(Console.ReadLine());
Console.WriteLine($"You entered: {intValue}, double is {intValue * 2}");

// Reading doubles
Console.Write("Enter a decimal number: ");
double doubleValue = double.Parse(Console.ReadLine());
Console.WriteLine($"You entered: {doubleValue}, half is {doubleValue / 2}");

// Reading boolean (true/false)
Console.Write("Enter true or false: ");
bool boolValue = bool.Parse(Console.ReadLine());
Console.WriteLine($"You entered: {boolValue}, opposite is {!boolValue}");

// ========== 5. SAFE INPUT READING ==========
Console.WriteLine("\n=== Safe Input Reading ===");

// int.Parse() will crash if user enters non-numbers
// TryParse() is safer - it returns true/false instead of crashing

Console.Write("Enter a number (TryParse version): ");
string input = Console.ReadLine();

if (int.TryParse(input, out int safeNumber))
{
    Console.WriteLine($"Success! You entered: {safeNumber}");
}
else
{
    Console.WriteLine("That wasn't a valid number!");
}

// ========== 6. READING KEYS ==========
Console.WriteLine("\n=== Reading Keys ===");

Console.WriteLine("Press any key to continue...");
Console.ReadKey();  // Waits for any key press
Console.WriteLine("\nKey pressed!");

Console.WriteLine("Press 'Y' or 'N':");
ConsoleKeyInfo keyInfo = Console.ReadKey();  // Gets info about the key
Console.WriteLine($"\nYou pressed: {keyInfo.KeyChar}");
Console.WriteLine($"Key: {keyInfo.Key}");
Console.WriteLine($"Modifiers: {keyInfo.Modifiers}");

// ========== 7. CLEARING THE CONSOLE ==========
Console.WriteLine("\n=== Clearing Console ===");
Console.WriteLine("Press any key to clear the screen...");
Console.ReadKey();
Console.Clear();  // Clears all text from the console

// ========== 8. COMPLETE EXAMPLE - PERSONAL INFO ==========
Console.WriteLine("=== PERSONAL INFORMATION SYSTEM ===\n");

// Get user information
Console.Write("Enter your full name: ");
string fullName = Console.ReadLine();

Console.Write("Enter your age: ");
int personAge = int.Parse(Console.ReadLine());

Console.Write("Enter your height in meters (e.g., 1.75): ");
double heightMeters = double.Parse(Console.ReadLine());

Console.Write("Enter your favorite color: ");
string favoriteColor = Console.ReadLine();

Console.Write("Do you like programming? (true/false): ");
bool likesProgramming = bool.Parse(Console.ReadLine());

// Display summary
Console.WriteLine("\n" + new string('=', 40));
Console.WriteLine("YOUR INFORMATION SUMMARY");
Console.WriteLine(new string('=', 40));

Console.WriteLine($"Name: {fullName}");
Console.WriteLine($"Age: {personAge}");
Console.WriteLine($"Height: {heightMeters:F2} meters");
Console.WriteLine($"Favorite color: {favoriteColor}");
Console.WriteLine($"Likes programming: {likesProgramming}");

// Calculate some things
int birthYear = DateTime.Now.Year - personAge;
Console.WriteLine($"Birth year (approx): {birthYear}");

if (likesProgramming)
{
    Console.WriteLine("Great! You're on the right path!");
}
else
{
    Console.WriteLine("Don't worry, you'll learn to love it!");
}

Console.WriteLine(new string('=', 40));

// ========== 9. TABLE FORMATTING EXAMPLE ==========
Console.WriteLine("\n=== Table Formatting ===");

Console.WriteLine("ID  | Name                | Score | Grade");
Console.WriteLine("----|---------------------|-------|------");

Console.WriteLine($"{"1",-4}| {"Alice Johnson",-20}| {"95",-5}| {"A",-5}");
Console.WriteLine($"{"2",-4}| {"Bob Smith",-20}| {"87",-5}| {"B",-5}");
Console.WriteLine($"{"3",-4}| {"Charlie Brown",-20}| {"72",-5}| {"C",-5}");

// ========== 10. PROGRESS BAR EXAMPLE ==========
Console.WriteLine("\n=== Simple Progress Bar ===");

Console.Write("Progress: [");
for (int i = 0; i < 10; i++)
{
    Console.Write("#");
    System.Threading.Thread.Sleep(100); // Wait 100ms
}
Console.WriteLine("] 100%");

// ========== SUMMARY ==========
Console.WriteLine("\n=== KEY POINTS ===");
Console.WriteLine("✓ Console.WriteLine() - prints with new line");
Console.WriteLine("✓ Console.Write() - prints without new line");
Console.WriteLine("✓ Console.ReadLine() - gets user input as string");
Console.WriteLine("✓ Use int.Parse() to convert string to number");
Console.WriteLine("✓ Use double.Parse() for decimal numbers");
Console.WriteLine("✓ Use bool.Parse() for true/false");
Console.WriteLine("✓ Console.ReadKey() - waits for a key press");
Console.WriteLine("✓ Console.Clear() - clears the screen");
Console.WriteLine("✓ String interpolation ($) is best for formatting");

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

// ========== COMMON ERRORS ==========
// 
// 1. Forgetting to convert string input:
//    int age = Console.ReadLine(); // ERROR - can't assign string to int
//    int age = int.Parse(Console.ReadLine()); // CORRECT
//
// 2. Not handling invalid input:
//    int.Parse("abc") // CRASH! "abc" isn't a number
//    Use TryParse() for safer code
//
// 3. Forgetting that ReadLine() returns string:
//    double price = Console.ReadLine(); // ERROR
//    double price = double.Parse(Console.ReadLine()); // CORRECT
// ====================================
