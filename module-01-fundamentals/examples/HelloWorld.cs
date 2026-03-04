// ==============================================
// Module 01: Fundamentals - Hello World Example
// ==============================================

// This is a single-line comment - it's ignored by the compiler
// Comments help explain what the code does

/*
   This is a multi-line comment.
   It can span multiple lines.
   Useful for longer explanations.
*/

// The using statement imports functionality from other namespaces
// System contains fundamental classes like Console
using System;

// In modern C#, you can write top-level statements without a class
// This is the simplest possible C# program

// Console.WriteLine prints text to the output window
Console.WriteLine("Hello, World!");

// We can print multiple lines
Console.WriteLine("This is my first C# program!");
Console.WriteLine("I'm learning to code!");

// Console.Write prints without adding a new line at the end
Console.Write("This text ");
Console.Write("will be ");
Console.Write("on the same line.");
Console.WriteLine(); // This just adds a new line

// We can print different types of data
Console.WriteLine(42);           // Numbers
Console.WriteLine(3.14159);      // Decimals
Console.WriteLine(true);         // Boolean (true/false)
Console.WriteLine('A');          // Single character

// We can combine text and numbers
Console.WriteLine("The answer is: " + 42);

// Using string interpolation (easier way to combine)
int number = 100;
Console.WriteLine($"The number is {number}");

// Waiting for user input before closing
// This is useful when running from outside an IDE
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey(); // Waits for a key press

// =============== EXPLANATION ===============
// 
// Line-by-line breakdown:
// 1. using System; - Imports the System namespace where Console lives
// 2. Console.WriteLine() - Prints text followed by a new line
// 3. Console.Write() - Prints text without a new line
// 4. Console.ReadKey() - Waits for user to press a key
// 5. // - Single-line comment
// 6. /* */ - Multi-line comment
// 
// Try these modifications:
// 1. Change the text inside the quotes
// 2. Add more WriteLine statements
// 3. Try printing different numbers
// 4. Remove the ReadKey() and see what happens
// ============================================
