# Module 06: Methods and Functions - Theory

## 1. What are Methods? 🛠️

A method is a **reusable block of code** that performs a specific task. Think of it as a recipe - you write the instructions once, and then you can "call" it whenever you need to perform that task.

### Real-World Analogy
```
Recipe Book:
┌─────────────────────┐
│ makeSandwich()      │
│ 1. Get bread        │
│ 2. Add filling      │ ← Write once
│ 3. Close sandwich   │
└─────────────────────┘
         ↓
You can make sandwiches anytime by following the recipe!
```

### Why Methods Matter
- **Reusability**: Write once, use many times
- **Organization**: Break complex programs into smaller pieces
- **Maintainability**: Fix bugs in one place
- **Readability**: Code becomes self-documenting
- **Abstraction**: Hide complex logic behind simple names

## 2. Method Structure 📐

### Basic Syntax
```csharp
returnType MethodName(parameterType parameterName)
{
    // Method body
    // Code to execute
    return value; // If returnType is not void
}
```

### Example Breakdown
```csharp
public int Add(int a, int b)
{
    int sum = a + b;
    return sum;
}
```

| Part | Description | Example |
|------|-------------|---------|
| `public` | Access modifier (who can call this) | `public`, `private`, `static` |
| `int` | Return type (what it gives back) | `int`, `string`, `void`, `bool` |
| `Add` | Method name (what it does) | Use verb-noun convention |
| `(int a, int b)` | Parameters (inputs) | What data it needs |
| `{ ... }` | Method body | The code that runs |
| `return sum;` | Return statement | Sends result back |

## 3. Types of Methods 🔢

### Void Methods (No Return Value)
```csharp
// Method that just does something, returns nothing
public void PrintGreeting(string name)
{
    Console.WriteLine($"Hello, {name}!");
    // No return statement needed
}

// Calling the method
PrintGreeting("Alice");  // Output: Hello, Alice!
```

### Value-Returning Methods
```csharp
// Method that calculates and returns a value
public int Add(int a, int b)
{
    return a + b;
}

// Using the returned value
int result = Add(5, 3);  // result = 8
Console.WriteLine($"5 + 3 = {result}");
```

### Methods with Multiple Returns
```csharp
public string GetGrade(int score)
{
    if (score >= 90)
        return "A";
    else if (score >= 80)
        return "B";
    else if (score >= 70)
        return "C";
    else if (score >= 60)
        return "D";
    else
        return "F";
}
```

## 4. Parameters and Arguments 📨

### Positional Parameters
```csharp
// Method definition with parameters
public void DisplayInfo(string name, int age, string city)
{
    Console.WriteLine($"Name: {name}, Age: {age}, City: {city}");
}

// Calling with arguments (must match order)
DisplayInfo("Alice", 25, "New York");
```

### Default Parameters
```csharp
// Parameters with default values (optional parameters)
public void Greet(string name, string greeting = "Hello")
{
    Console.WriteLine($"{greeting}, {name}!");
}

// Can omit optional parameters
Greet("Bob");              // Uses default: "Hello, Bob!"
Greet("Bob", "Hi");        // Overrides default: "Hi, Bob!"
```

### Named Arguments
```csharp
public void CreateProfile(string name, int age, string country = "USA")
{
    Console.WriteLine($"{name}, {age}, {country}");
}

// Can specify arguments by name (order doesn't matter)
CreateProfile(age: 30, name: "Charlie");
CreateProfile(name: "Diana", country: "Canada", age: 28);
```

### Parameter Passing Modes

#### Pass by Value (Default)
```csharp
public void Increment(int number)
{
    number++;  // Only modifies the COPY
    Console.WriteLine($"Inside method: {number}");
}

int x = 5;
Increment(x);  // Passes a COPY of x
Console.WriteLine($"After method: {x}");  // Still 5!
```

#### Pass by Reference (ref)
```csharp
public void IncrementRef(ref int number)
{
    number++;  // Modifies the ORIGINAL
}

int x = 5;
IncrementRef(ref x);  // Passes REFERENCE to x
Console.WriteLine($"After method: {x}");  // Now 6!
```

#### Output Parameters (out)
```csharp
public bool TryParse(string input, out int result)
{
    if (int.TryParse(input, out result))
    {
        return true;
    }
    result = 0;
    return false;
}

// Using out parameter
if (TryParse("123", out int number))
{
    Console.WriteLine($"Parsed: {number}");
}
```

#### In Parameters (read-only reference)
```csharp
public void Display(in int number)
{
    // number is read-only reference
    Console.WriteLine(number);
    // number = 10; // ERROR! Cannot modify in parameter
}
```

## 5. Method Overloading 🔁

Multiple methods with the **same name** but different parameters.

```csharp
public class Calculator
{
    // Same name, different parameters
    public int Add(int a, int b)
    {
        return a + b;
    }
    
    public double Add(double a, double b)
    {
        return a + b;
    }
    
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }
    
    public string Add(string a, string b)
    {
        return a + " " + b;
    }
}

// Usage
Calculator calc = new Calculator();
Console.WriteLine(calc.Add(5, 3));        // 8 (int version)
Console.WriteLine(calc.Add(5.5, 3.3));    // 8.8 (double version)
Console.WriteLine(calc.Add(1, 2, 3));     // 6 (three ints)
Console.WriteLine(calc.Add("Hello", "World")); // "Hello World"
```

### Rules for Overloading
- Methods must have different **signatures**
- Signature = method name + parameter types (order matters)
- Return type alone is NOT enough for overloading

```csharp
// Valid overloads
void Process(int x) { }
void Process(double x) { }  // Different parameter type
void Process(int x, int y) { }  // Different number of parameters
void Process(string x) { }  // Different parameter type

// INVALID - same signature
// int Calculate(int x) { return x; }
// double Calculate(int y) { return y; } // ERROR! Same signature
```

## 6. Scope and Lifetime 🌐

### Local Variables
```csharp
public void Example()
{
    int localVar = 10;  // Local variable - only exists in this method
    
    if (localVar > 5)
    {
        string blockVar = "Inside block";  // Only exists in this block
        Console.WriteLine(blockVar);
    }
    
    // Console.WriteLine(blockVar); // ERROR! blockVar doesn't exist here
} // localVar dies here
```

### Class-Level Variables (Fields)
```csharp
public class Person
{
    private string name;  // Field - exists as long as the object exists
    private int age;      // Field
    
    public void SetName(string newName)
    {
        name = newName;  // Accessing field
    }
    
    public void Display()
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }
}
```

### Static Variables
```csharp
public class Counter
{
    public static int Count = 0;  // Shared across ALL instances
    
    public Counter()
    {
        Count++;  // Increments same variable for all objects
    }
}

// Usage
Counter c1 = new Counter();
Counter c2 = new Counter();
Console.WriteLine(Counter.Count);  // 2 (shared by both)
```

## 7. Static Methods vs Instance Methods ⚡

### Instance Methods
Need an object to call them:
```csharp
public class Person
{
    public string Name { get; set; }
    
    public void Introduce()  // Instance method
    {
        Console.WriteLine($"Hi, I'm {Name}");
    }
}

// Usage
Person p = new Person();
p.Name = "Alice";
p.Introduce();  // Call on instance
```

### Static Methods
Called on the class itself:
```csharp
public class MathHelper
{
    public static int Add(int a, int b)  // Static method
    {
        return a + b;
    }
    
    public static double Pi = 3.14159;  // Static field
}

// Usage - no object needed!
int sum = MathHelper.Add(5, 3);
double pi = MathHelper.Pi;
```

### When to Use Static
- Utility/helper methods (Math, Console)
- Factory methods (creating objects)
- Methods that don't depend on instance state
- Performance critical (no object creation overhead)

## 8. Recursion 🔄

A method that calls itself.

### Basic Recursion - Factorial
```csharp
public static int Factorial(int n)
{
    // Base case - stops recursion
    if (n <= 1)
        return 1;
    
    // Recursive case - calls itself
    return n * Factorial(n - 1);
}

// How it works for Factorial(4):
// Factorial(4) = 4 * Factorial(3)
// Factorial(3) = 3 * Factorial(2)
// Factorial(2) = 2 * Factorial(1)
// Factorial(1) = 1 (base case)
// Then unwinds: 1 * 2 * 3 * 4 = 24
```

### Fibonacci Sequence
```csharp
public static int Fibonacci(int n)
{
    if (n <= 1)
        return n;
    
    return Fibonacci(n - 1) + Fibonacci(n - 2);
}
```

### When to Use Recursion
- Tree-like structures (file systems, XML)
- Divide-and-conquer algorithms
- Mathematical sequences
- **But**: Can be slower and use more memory than iteration

## 9. Method Best Practices 🌟

### 1. Single Responsibility
```csharp
// BAD - does too many things
public void ProcessUser(string name, int age, string email)
{
    ValidateName(name);
    ValidateAge(age);
    ValidateEmail(email);
    SaveToDatabase(name, age, email);
    SendWelcomeEmail(email);
}

// GOOD - each method does one thing
public void CreateUser(string name, int age, string email)
{
    if (IsValidUser(name, age, email))
    {
        SaveUser(name, age, email);
        SendWelcomeEmail(email);
    }
}

private bool IsValidUser(string name, int age, string email)
{
    return IsValidName(name) && IsValidAge(age) && IsValidEmail(email);
}
```

### 2. Meaningful Names
```csharp
// BAD - unclear
public int DoStuff(int x, int y)
{
    return x * y;
}

// GOOD - self-documenting
public int CalculateArea(int length, int width)
{
    return length * width;
}
```

### 3. Keep Methods Short
```csharp
// BAD - too long
public void ProcessOrder(Order order)
{
    // 100 lines of code...
}

// GOOD - break into smaller methods
public void ProcessOrder(Order order)
{
    ValidateOrder(order);
    CalculateTotals(order);
    ApplyDiscounts(order);
    ProcessPayment(order);
    UpdateInventory(order);
    SendConfirmation(order);
}
```

### 4. Validate Parameters
```csharp
public void SetAge(int age)
{
    if (age < 0 || age > 150)
    {
        throw new ArgumentException("Age must be between 0 and 150");
    }
    
    this.age = age;
}
```

### 5. Return Early (Guard Clauses)
```csharp
// BAD - nested conditions
public string GetCategory(int age)
{
    if (age >= 0)
    {
        if (age < 13)
        {
            return "Child";
        }
        else
        {
            // More nested logic
        }
    }
    return "Invalid";
}

// GOOD - return early
public string GetCategory(int age)
{
    if (age < 0 || age > 150)
        return "Invalid";
    
    if (age < 13) return "Child";
    if (age < 20) return "Teen";
    if (age < 65) return "Adult";
    
    return "Senior";
}
```

## 10. Common Pitfalls ⚠️

### Pitfall 1: Not Returning in All Paths
```csharp
// WRONG - missing return for else path
public string GetMessage(bool isValid)
{
    if (isValid)
    {
        return "Valid";
    }
    // ERROR! No return if isValid is false
}

// CORRECT
public string GetMessage(bool isValid)
{
    if (isValid)
    {
        return "Valid";
    }
    return "Invalid";  // Always returns something
}
```

### Pitfall 2: Infinite Recursion
```csharp
// WRONG - no base case
public int BadRecursion(int n)
{
    return BadRecursion(n - 1);  // Never stops!
}

// CORRECT
public int GoodRecursion(int n)
{
    if (n <= 1) return 1;  // Base case
    return n * GoodRecursion(n - 1);
}
```

### Pitfall 3: Modifying Parameters
```csharp
// WRONG - modifies input (unexpected side effect)
public void BadProcess(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        numbers[i] = numbers[i] * 2;  // Modifies original array!
    }
}

// BETTER - return new array
public int[] GoodProcess(int[] numbers)
{
    int[] result = new int[numbers.Length];
    for (int i = 0; i < numbers.Length; i++)
    {
        result[i] = numbers[i] * 2;
    }
    return result;
}
```

### Pitfall 4: Confusing Pass by Value/Reference
```csharp
public void Increment(int number)
{
    number++;  // Won't affect original!
}

int x = 5;
Increment(x);
Console.WriteLine(x);  // Still 5 - not what user might expect!

// Better - return value or use ref
public int IncrementAndReturn(int number)
{
    return number + 1;
}
```

## 11. Advanced Method Features 🚀

### Local Functions (C# 7.0+)
```csharp
public int CalculateComplex(int x, int y)
{
    // Helper function only visible inside this method
    int Add(int a, int b) => a + b;
    
    int Multiply(int a, int b) 
    {
        return a * b;
    }
    
    int sum = Add(x, y);
    return Multiply(sum, 2);
}
```

### Expression-Bodied Members
```csharp
// For simple methods
public int Add(int a, int b) => a + b;

public bool IsEven(int number) => number % 2 == 0;

public string GetGreeting(string name) => $"Hello, {name}!";

// For properties
private string _name;
public string Name 
{
    get => _name;
    set => _name = value;
}
```

### Extension Methods
```csharp
// Add methods to existing types
public static class StringExtensions
{
    public static bool IsPalindrome(this string str)
    {
        string reversed = new string(str.Reverse().ToArray());
        return str.Equals(reversed, StringComparison.OrdinalIgnoreCase);
    }
    
    public static string Reverse(this string str)
    {
        char[] chars = str.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}

// Usage
string word = "racecar";
bool isPal = word.IsPalindrome();  // Called like an instance method!
string reversed = word.Reverse();
```

## 12. Method Signatures and Overloading Rules 📝

### What Makes a Signature?
```csharp
// Method signature includes:
// - Method name
// - Number of parameters
// - Types of parameters
// - Order of parameters
// - Parameter modifiers (ref, out, in)

// Different signatures:
void Process(int x)                 // Signature: Process(int)
void Process(ref int x)              // Signature: Process(ref int)
void Process(int x, int y)           // Signature: Process(int, int)
void Process(int x, string y)        // Signature: Process(int, string)
void Process(string y, int x)        // Signature: Process(string, int)

// Return type is NOT part of signature for overloading
```

## Key Takeaways 🎯

After this module, you should understand:
- ✅ What methods are and why they're useful
- ✅ How to define and call methods
- ✅ Different types of parameters (value, ref, out, in)
- ✅ Method overloading and when to use it
- ✅ Static vs instance methods
- ✅ Variable scope and lifetime
- ✅ Recursion basics
- ✅ Best practices for method design
- ✅ Common pitfalls to avoid

## Practice Questions 🤔

1. What's the difference between pass by value and pass by reference?
2. When would you use an out parameter vs returning a value?
3. How does method overloading work?
4. What's the difference between static and instance methods?
5. When should you use recursion vs iteration?
6. Why should methods be short and focused?
7. What are guard clauses and why use them?
8. How do extension methods work?