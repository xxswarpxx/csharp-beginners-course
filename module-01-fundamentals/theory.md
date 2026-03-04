# Module 01: C# Fundamentals - Theory

## 1. What is Programming? 🤔

Programming is simply **giving instructions to a computer** to perform tasks. Think of it like writing a recipe:
- The recipe (your code) tells the computer (the cook) what to do
- The computer follows these instructions exactly
- If instructions are wrong, the result is wrong

### Real-World Analogy
Imagine teaching someone to make a sandwich:
1. Get two slices of bread
2. Put butter on one slice
3. Add cheese
4. Close with the other slice

Programming is similar - you give step-by-step instructions that leave no room for interpretation.

## 2. What is C#? 

C# (pronounced "C Sharp") is a modern programming language created by Microsoft. It's used for:
- Desktop applications
- Web applications
- Mobile apps
- Games (with Unity)
- Cloud services

### Why Learn C#?
- **Beginner-friendly** - Clear syntax, great learning resources
- **In-demand** - Lots of job opportunities
- **Versatile** - Can build almost anything
- **Strong community** - Easy to find help

## 3. Your First C# Program Structure

Every C# program has certain fundamental elements:

### The "Hello, World!" Program
```csharp
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
```

### Breaking It Down:

| Code | What It Does |
|------|--------------|
| `using System;` | Imports basic functionality (like Console) |
| `class Program` | Creates a container for your code |
| `static void Main()` | The entry point - where program starts |
| `{ ... }` | Curly braces group blocks of code |
| `Console.WriteLine()` | Prints text to the console |
| `;` | Ends a statement (like a period in English) |

### Modern C# (Top-Level Statements)
Since C# 9, you can write simpler code:

```csharp
// No extra lines needed!
Console.WriteLine("Hello, World!");
```

This course will use modern C# syntax for simplicity.

## 4. Basic Syntax Rules 📝

### 1. Statements End with Semicolon
```csharp
Console.WriteLine("This is a statement");
int number = 10;
```

### 2. Code Blocks Use Curly Braces
```csharp
if (condition) 
{
    // This is a code block
    Console.WriteLine("Inside the block");
}
```

### 3. C# is Case-Sensitive
```csharp
Console.WriteLine("Hello");  // ✅ Correct
console.writeline("Hello");  // ❌ Wrong - wrong case
```

### 4. Whitespace is Flexible
These are all the same:
```csharp
int x=5;
int x = 5;
int 
x
=
5
;
```

## 5. Comments 📌

Comments are notes for humans - the computer ignores them.

### Single-Line Comments
```csharp
// This is a single-line comment
int age = 25; // Comments can be at the end of a line
```

### Multi-Line Comments
```csharp
/*
   This is a multi-line comment.
   It can span several lines.
   Useful for longer explanations.
*/
```

### Why Use Comments?
- Explain complex logic
- Document your code
- Leave notes for yourself/future you
- Temporarily disable code

## 6. Console Input/Output 📥📤

### Output: Showing Information
```csharp
// WriteLine - adds a new line at the end
Console.WriteLine("This text will have a line break after it");
Console.WriteLine("This appears on a new line");

// Write - no new line at the end
Console.Write("This text ");
Console.Write("continues on the same line");
```

### Input: Getting Information from User
```csharp
// ReadLine - gets what the user types (as a string)
Console.Write("Please enter your name: ");
string userName = Console.ReadLine();

Console.WriteLine("Hello, " + userName);
```

### Complete Example
```csharp
Console.Write("What's your age? ");
string ageInput = Console.ReadLine();
Console.WriteLine("You are " + ageInput + " years old!");
```

## 7. Common Errors and How to Fix Them 🐛

### 1. Missing Semicolon
```csharp
// ❌ Error
Console.WriteLine("Hello")

// ✅ Fix
Console.WriteLine("Hello");
```

### 2. Missing Curly Braces
```csharp
// ❌ Error
class Program
    static void Main()
    {
        Console.WriteLine("Hello");
    }
}

// ✅ Fix
class Program
{
    static void Main()
    {
        Console.WriteLine("Hello");
    }
}
```

### 3. Using Wrong Case
```csharp
// ❌ Error
console.Writeline("Hello");

// ✅ Fix
Console.WriteLine("Hello");
```

### 4. Unclosed String
```csharp
// ❌ Error
Console.WriteLine("Hello);

// ✅ Fix
Console.WriteLine("Hello");
```

## 8. Key Takeaways 🎯

After this module, you should understand:
- ✅ What programming is and why we use it
- ✅ The basic structure of a C# program
- ✅ How to print text to the console
- ✅ How to get input from users
- ✅ C# syntax rules (semicolons, curly braces, case-sensitivity)
- ✅ How to write comments
- ✅ Common errors and how to fix them

## 9. Practice Before Exercises

Try to answer these questions:
1. What's the difference between `Console.Write()` and `Console.WriteLine()`?
2. Why do we need semicolons?
3. What happens if you forget to close a string with quotes?
4. What is the entry point of a C# program?

## 10. What's Next?

In Module 02, you'll learn about **variables and data types** - how to store different kinds of information in your programs.
