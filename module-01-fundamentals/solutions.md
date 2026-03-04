# Module 01: Fundamentals - Solutions

## Solution 1: Personalized Greeting

```csharp
// Basic solution
Console.Write("What is your name? ");
string name = Console.ReadLine();

Console.Write("What is your favorite color? ");
string color = Console.ReadLine();

Console.WriteLine("Hello " + name + "! Your favorite color is " + color + ".");

// Alternative solution using string interpolation (cleaner!)
Console.Write("What is your name? ");
string name = Console.ReadLine();

Console.Write("What is your favorite color? ");
string color = Console.ReadLine();

Console.WriteLine($"Hello {name}! Your favorite color is {color}.");
```

## Solution 2: Simple Calculator Display

```csharp
Console.Write("Enter first number: ");
string firstNumber = Console.ReadLine();

Console.Write("Enter second number: ");
string secondNumber = Console.ReadLine();

Console.WriteLine($"{firstNumber} + {secondNumber} = ?");
// Note: This just displays the numbers, doesn't calculate
```

## Solution 3: Story Template

```csharp
Console.Write("Enter a name: ");
string name = Console.ReadLine();

Console.Write("Enter an age: ");
string age = Console.ReadLine();

Console.Write("Enter a city: ");
string city = Console.ReadLine();

Console.Write("Enter a profession: ");
string profession = Console.ReadLine();

Console.WriteLine($"Once upon a time, there was a {age}-year-old {profession} named {name} who lived in {city}.");
```

## Solution 4: Restaurant Order System

```csharp
Console.Write("Customer name: ");
string name = Console.ReadLine();

Console.Write("Main dish: ");
string dish = Console.ReadLine();

Console.Write("Drink: ");
string drink = Console.ReadLine();

Console.WriteLine($"\nThank you {name}! You ordered {dish} with {drink}. Your order will be ready soon.");
```

## Solution 5: ASCII Art Generator

```csharp
Console.Write("Enter a symbol: ");
string symbol = Console.ReadLine();

Console.Write("Enter size (small/medium/large): ");
string size = Console.ReadLine();

if (size == "small")
{
    Console.WriteLine(symbol + symbol + symbol);
}
else if (size == "medium")
{
    Console.WriteLine(symbol + symbol + symbol + symbol + symbol);
}
else if (size == "large")
{
    Console.WriteLine(symbol + symbol + symbol + symbol + symbol + symbol + symbol);
}
else
{
    Console.WriteLine("Invalid size!");
}

// Alternative solution using a loop (more advanced)
Console.Write("Enter a symbol: ");
char symbolChar = Console.ReadLine()[0]; // Get first character

Console.Write("Enter size (small/medium/large): ");
string size = Console.ReadLine();

int count = 0;
if (size == "small") count = 3;
else if (size == "medium") count = 5;
else if (size == "large") count = 7;

for (int i = 0; i < count; i++)
{
    Console.Write(symbolChar);
}
```

## Solution 6: Personal Information Card

```csharp
Console.Write("Name: ");
string name = Console.ReadLine();

Console.Write("Age: ");
string age = Console.ReadLine();

Console.Write("Email: ");
string email = Console.ReadLine();

Console.Write("Phone: ");
string phone = Console.ReadLine();

Console.WriteLine("\n========================");
Console.WriteLine("    PERSONAL CARD");
Console.WriteLine("========================");
Console.WriteLine($"Name: {name}");
Console.WriteLine($"Age: {age}");
Console.WriteLine($"Email: {email}");
Console.WriteLine($"Phone: {phone}");
Console.WriteLine("========================");
```

## Solution 7: Mad Libs Game

```csharp
Console.Write("Enter an adjective: ");
string adjective = Console.ReadLine();

Console.Write("Enter a noun: ");
string noun = Console.ReadLine();

Console.Write("Enter a past tense verb: ");
string verb = Console.ReadLine();

Console.Write("Enter an adverb: ");
string adverb = Console.ReadLine();

Console.WriteLine($"\nThe {adjective} {noun} {verb} {adverb} down the street.");
```

## Solution 8: Temperature Converter Display

```csharp
Console.Write("Enter temperature in Celsius: ");
string celsiusInput = Console.ReadLine();

// Convert string to double for calculation
double celsius = double.Parse(celsiusInput);
double fahrenheit = (celsius * 9 / 5) + 32;

Console.WriteLine($"{celsius}°C is {fahrenheit}°F");

// Alternative with error handling (Module 08 content)
Console.Write("Enter temperature in Celsius: ");
if (double.TryParse(Console.ReadLine(), out double celsius))
{
    double fahrenheit = (celsius * 9 / 5) + 32;
    Console.WriteLine($"{celsius}°C is {fahrenheit}°F");
}
else
{
    Console.WriteLine("Invalid temperature input!");
}
```

## Solution 9: Character Counter

```csharp
Console.Write("Enter a word or phrase: ");
string input = Console.ReadLine();

Console.WriteLine($"Length: {input.Length} characters");
Console.WriteLine($"First character: {input[0]}");
Console.WriteLine($"Last character: {input[^1]}"); // C# 8.0+ syntax

// Alternative for older C# versions
Console.WriteLine($"Last character: {input[input.Length - 1]}");
```

## Solution 10: Mini Biography System

```csharp
Console.Write("Full name: ");
string name = Console.ReadLine();

Console.Write("Birth year: ");
int birthYear = int.Parse(Console.ReadLine());

Console.Write("Current year: ");
int currentYear = int.Parse(Console.ReadLine());

Console.Write("Hobby: ");
string hobby = Console.ReadLine();

Console.Write("Dream job: ");
string dreamJob = Console.ReadLine();

int age = currentYear - birthYear;

Console.WriteLine("\n=== BIOGRAPHY ===");
Console.WriteLine($"Name: {name}");
Console.WriteLine($"Age: {age}");
Console.WriteLine($"Hobby: {hobby}");
Console.WriteLine($"Dream: To become a {dreamJob}");
Console.WriteLine();
Console.WriteLine($"{name} enjoys {hobby} and dreams of becoming a {dreamJob}.");
Console.WriteLine($"At age {age}, they're working hard to achieve their goals!");
```

## Bonus Challenge: Formatted Receipt

```csharp
Console.Write("Store name: ");
string storeName = Console.ReadLine();

Console.Write("Item 1 name: ");
string item1Name = Console.ReadLine();
Console.Write("Item 1 price: ");
double item1Price = double.Parse(Console.ReadLine());

Console.Write("Item 2 name: ");
string item2Name = Console.ReadLine();
Console.Write("Item 2 price: ");
double item2Price = double.Parse(Console.ReadLine());

Console.Write("Payment method (cash/card): ");
string paymentMethod = Console.ReadLine();

double subtotal = item1Price + item2Price;
double tax = subtotal * 0.10; // 10% tax
double total = subtotal + tax;

Console.WriteLine("\n==================================");
Console.WriteLine($"          {storeName.ToUpper()}");
Console.WriteLine("==================================");
Console.WriteLine($"{item1Name,-15}.............${item1Price,6:F2}");
Console.WriteLine($"{item2Name,-15}.............${item2Price,6:F2}");
Console.WriteLine("----------------------------------");
Console.WriteLine($"{"Subtotal",-15}.............${subtotal,6:F2}");
Console.WriteLine($"{"Tax (10%)",-15}.............${tax,6:F2}");
Console.WriteLine("==================================");
Console.WriteLine($"{"Total",-15}.............${total,6:F2}");
Console.WriteLine($"Payment: {paymentMethod}");
Console.WriteLine("Thank you for shopping!");
Console.WriteLine("==================================");
```

## Common Mistakes to Avoid ⚠️

### Mistake 1: Forgetting to convert strings
```csharp
// Wrong - can't calculate with strings
string age = Console.ReadLine();
int nextYear = age + 1; // Error!

// Correct
int age = int.Parse(Console.ReadLine());
int nextYear = age + 1;
```

### Mistake 2: Not handling spaces in input
```csharp
// If user enters "Maria Smith"
string name = Console.ReadLine(); // Works fine - gets whole line
```

### Mistake 3: Confusing Write() and WriteLine()
```csharp
Console.Write("Hello ");  // Stays on same line
Console.Write("World");   // Output: Hello World
Console.WriteLine();      // Moves to next line
```

## Alternative Approaches 💡

Many problems have multiple valid solutions. Here are some examples:

### Exercise 1: Different ways to combine strings
```csharp
// Method 1: + operator
string message = "Hello " + name + "!";

// Method 2: string interpolation
string message = $"Hello {name}!";

// Method 3: string.Format (older style)
string message = string.Format("Hello {0}!", name);
```

### Exercise 8: Different number conversion methods
```csharp
// Method 1: Parse (throws error if invalid)
double num = double.Parse(input);

// Method 2: TryParse (safer, returns bool)
if (double.TryParse(input, out double num))
{
    // Use num
}

// Method 3: Convert class
double num = Convert.ToDouble(input);
```

## Learning Points 📝

From these exercises, you should have learned:

1. **Input/Output Basics**
   - Console.ReadLine() gets strings from users
   - Console.WriteLine() displays output with new line
   - Console.Write() displays without new line

2. **String Manipulation**
   - Combining strings with + operator
   - Using string interpolation with $
   - Accessing characters with [index]

3. **Type Conversion**
   - Converting strings to numbers with int.Parse() and double.Parse()
   - Understanding that user input always comes as strings

4. **Program Flow**
   - Using if/else for decisions
   - Basic structure of a C# program

5. **Problem-Solving**
   - Breaking problems into steps
   - Testing with different inputs
   - Debugging common errors

## Reflection Questions Answered 🤔

**Q: Which exercise was the most challenging and why?**
A: Many students find Exercise 5 (ASCII Art) challenging because it requires decision-making with if/else and thinking about repetition before learning loops.

**Q: What concept needs more practice?**
A: Type conversion (string to number) is a common area needing practice. Try Exercise 8 again with different inputs.

**Q: Alternative solutions found?**
A: Yes! Exercise 5 can be solved with if/else OR with loops. Both are valid - loops are more efficient for large repetitions.

---

**Remember**: The journey of learning programming is filled with "Aha!" moments. Keep practicing! 🌟
