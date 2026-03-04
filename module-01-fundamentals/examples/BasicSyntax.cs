// ==============================================
// Module 01: Fundamentals - Basic Syntax Examples
// ==============================================

using System;

// ========== 1. STATEMENTS AND SEMICOLONS ==========
Console.WriteLine("=== Statements and Semicolons ===");

// Every complete instruction (statement) must end with a semicolon ;
Console.WriteLine("This is a statement");
int x = 10;                     // Variable declaration and assignment
string name = "John";           // Another statement
Console.WriteLine($"x = {x}, name = {name}");

// Multiple statements can be on one line (not recommended for readability)
Console.Write("Hello "); Console.WriteLine("World");

// ========== 2. CODE BLOCKS AND CURLY BRACES ==========
Console.WriteLine("\n=== Code Blocks ===");

// Curly braces {} group multiple statements into a block
{
    Console.WriteLine("This is inside a block");
    Console.WriteLine("So is this");
    int y = 20;
    Console.WriteLine($"y = {y}");
} // y is not accessible outside this block

// Blocks are used with control structures
if (true)
{
    Console.WriteLine("This block runs because condition is true");
}

// ========== 3. CASE SENSITIVITY ==========
Console.WriteLine("\n=== Case Sensitivity ===");

// C# is case-sensitive - uppercase and lowercase are different
string myVariable = "lowercase";
string MyVariable = "Uppercase"; // Different variable!

Console.WriteLine($"myVariable: {myVariable}");
Console.WriteLine($"MyVariable: {MyVariable}");

// Console.WriteLine is correct
// console.writeline would cause an error!

// ========== 4. WHITESPACE ==========
Console.WriteLine("\n=== Whitespace ===");

// Whitespace (spaces, tabs, new lines) is mostly ignored
// These all work the same:
int a=5;
int b = 10;
int 
c 
= 
15;

Console.WriteLine($"a={a}, b={b}, c={c}");

// But whitespace helps readability!
// Hard to read:
Console.WriteLine("Result:"+(a+b+c));

// Easy to read:
Console.WriteLine("Result: " + (a + b + c));

// ========== 5. IDENTIFIERS (NAMES) ==========
Console.WriteLine("\n=== Identifiers (Naming) ===");

// Rules for naming:
// ✓ Can contain letters, digits, underscore
// ✓ Must start with letter or underscore
// ✓ Cannot use reserved keywords (like class, if, for)
// ✓ Case-sensitive

// Good names:
int studentAge = 20;
string firstName = "Jane";
double _price = 19.99;
int counter1 = 0;

// Bad names (these would cause errors):
// int 1stNumber = 10;     // Can't start with digit
// string class = "Math";   // Can't use keyword
// double my-name = 5.5;    // Can't use hyphen

// Convention: Use camelCase for variables
int thisIsCamelCase = 100;

Console.WriteLine($"studentAge: {studentAge}");
Console.WriteLine($"firstName: {firstName}");
Console.WriteLine($"price: {_price}");
Console.WriteLine($"counter1: {counter1}");

// ========== 6. LITERALS ==========
Console.WriteLine("\n=== Literals ===");

// Literals are fixed values written directly in code
Console.WriteLine("String literal");     // String literal
Console.WriteLine(123);                   // Integer literal
Console.WriteLine(3.14);                   // Double literal
Console.WriteLine('X');                     // Character literal
Console.WriteLine(true);                    // Boolean literal

// ========== 7. ESCAPE SEQUENCES ==========
Console.WriteLine("\n=== Escape Sequences ===");

// Escape sequences start with \ and have special meaning
Console.WriteLine("Line 1\nLine 2");                    // \n = new line
Console.WriteLine("Tab\tseparated\tvalues");            // \t = tab
Console.WriteLine("She said, \"Hello!\"");               // \" = quote
Console.WriteLine("Backslash: \\");                      // \\ = backslash

// Verbatim string literal (@) - ignores escape sequences
Console.WriteLine(@"This is a verbatim string
It can span multiple lines
And ignores \n and \t");

// ========== 8. CONSOLE COLORS ==========
Console.WriteLine("\n=== Console Colors ===");

// We can change console colors for better output
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("This is green text");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("This is yellow text");

// Reset to default color
Console.ResetColor();
Console.WriteLine("Back to normal");

// ========== SUMMARY ==========
Console.WriteLine("\n=== KEY POINTS ===");
Console.WriteLine("✓ Every statement ends with ;");
Console.WriteLine("✓ Code blocks use {}");
Console.WriteLine("✓ C# is case-sensitive");
Console.WriteLine("✓ Whitespace is flexible but important for readability");
Console.WriteLine("✓ Names must start with letter or underscore");
Console.WriteLine("✓ Use camelCase for variable names");

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

// TRY THESE MODIFICATIONS:
// 1. Create a variable with an invalid name and see the error
// 2. Try different escape sequences
// 3. Experiment with console colors
// 4. Create a block and try to access variables outside it
