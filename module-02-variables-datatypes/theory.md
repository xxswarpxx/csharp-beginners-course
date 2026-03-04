# Module 02: Variables and Data Types - Theory

## 1. What are Variables? 📦

Think of variables as **labeled boxes** where you store information. Just like you might have a box labeled "Books" to store books, a variable is a container in your computer's memory that holds data.

### Real-World Analogy
```
Box Label: "age"     → Contains: 25
Box Label: "name"    → Contains: "John"
Box Label: "price"   → Contains: 19.99
```

### Variable Declaration
In C#, you must declare a variable before using it:
```csharp
// Syntax: type variableName;
int age;           // Declare an integer variable
string name;       // Declare a string variable
double price;      // Declare a decimal number variable
```

### Variable Initialization
After declaration, you can assign a value:
```csharp
age = 25;          // Assign value 25 to age
name = "John";     // Assign value "John" to name
price = 19.99;     // Assign value 19.99 to price
```

### Declaration + Initialization in One Line
```csharp
int age = 25;
string name = "John";
double price = 19.99;
```

## 2. Why Do We Need Data Types? 🏷️

Data types tell C#:
- **What kind of data** the variable can hold (numbers, text, true/false)
- **How much memory** to reserve
- **What operations** are allowed

Without data types, C# wouldn't know if you're trying to store "Hello" or 123.45.

## 3. Basic Data Types in C#

### Integer Types (Whole Numbers)

| Type | Size | Range | Example |
|------|------|-------|---------|
| `int` | 32-bit | -2.1B to 2.1B | `int count = 100;` |
| `long` | 64-bit | Huge numbers | `long population = 8_000_000_000;` |
| `short` | 16-bit | -32K to 32K | `short temperature = -5;` |
| `byte` | 8-bit | 0 to 255 | `byte age = 25;` |

```csharp
int students = 30;
long worldPopulation = 7_900_000_000;  // Underscores for readability
short roomTemperature = 22;
byte playerLevel = 99;
```

### Floating-Point Types (Decimal Numbers)

| Type | Size | Precision | Example |
|------|------|-----------|---------|
| `float` | 32-bit | 6-9 digits | `float price = 19.99f;` // 'f' suffix required |
| `double` | 64-bit | 15-17 digits | `double pi = 3.14159265359;` // Default for decimals |
| `decimal` | 128-bit | 28-29 digits | `decimal salary = 50000.50m;` // 'm' suffix required |

```csharp
float temperature = 36.6f;        // Note the 'f' suffix
double preciseValue = 123.456789; // No suffix needed
decimal bankBalance = 12345.67m;  // 'm' suffix for money
```

**When to use which:**
- `float`: When memory is limited (graphics, games)
- `double`: Default for scientific calculations
- `decimal`: Financial/monetary calculations (no rounding errors)

### Boolean Type (True/False)

| Type | Values | Example |
|------|--------|---------|
| `bool` | `true` or `false` | `bool isStudent = true;` |

```csharp
bool isRaining = false;
bool hasLicense = true;
bool isAdult = age >= 18;  // Results in true or false
```

### Character and String Types (Text)

| Type | Description | Example |
|------|-------------|---------|
| `char` | Single character | `char grade = 'A';` |
| `string` | Sequence of characters | `string name = "Alice";` |

```csharp
char firstLetter = 'A';        // Single quotes for char
char symbol = '$';
string fullName = "John Doe";  // Double quotes for string
string empty = "";              // Empty string
```

## 4. Type Inference with `var` 🔍

C# can figure out the type automatically using `var`:
```csharp
var age = 25;        // Compiler knows this is int
var name = "John";   // Compiler knows this is string
var price = 19.99;   // Compiler knows this is double
```

**Rules for `var`:**
- Must initialize immediately
- Cannot use without initialization
- Use when type is obvious
- Improves readability for complex types

## 5. Constants (Values That Never Change) 🔒

Use `const` for values that should remain the same:
```csharp
const double PI = 3.14159;
const int DAYS_IN_WEEK = 7;
const string COMPANY_NAME = "Microsoft";

// PI = 3.14;  // ERROR! Cannot modify a constant
```

**Naming Convention:** Constants are often in ALL_CAPS with underscores.

## 6. Type Conversion 🔄

### Implicit Conversion (Automatic)
When no data loss is possible:
```csharp
int num = 100;
double bigNum = num;  // int → double (safe, automatic)

char letter = 'A';
int asciiValue = letter;  // char → int (ASCII value)
```

### Explicit Conversion (Casting)
When data loss might occur:
```csharp
double pi = 3.14159;
int approxPi = (int)pi;  // Explicit cast: 3 (loss of decimal)

decimal price = 19.99m;
float approxPrice = (float)price;  // Explicit cast
```

### Conversion Methods
```csharp
string numberStr = "123";
int number = int.Parse(numberStr);        // String to int
double dbl = double.Parse("45.67");        // String to double

// Safer conversion (no exception if invalid)
if (int.TryParse("123", out int result))
{
    Console.WriteLine($"Parsed: {result}");
}

// Convert class
int fromDouble = Convert.ToInt32(3.14);    // 3
string fromInt = Convert.ToString(123);     // "123"
```

## 7. Common Operations with Variables 🛠️

### Arithmetic Operations
```csharp
int a = 10, b = 3;
int sum = a + b;        // 13
int difference = a - b;  // 7
int product = a * b;     // 30
int quotient = a / b;    // 3 (integer division!)
int remainder = a % b;   // 1 (modulo)

double x = 10.0, y = 3.0;
double division = x / y;  // 3.3333... (floating-point division)
```

### String Operations
```csharp
string firstName = "John";
string lastName = "Doe";

// Concatenation
string fullName = firstName + " " + lastName;  // "John Doe"

// Interpolation (preferred)
string message = $"Hello, {firstName} {lastName}!";

// String methods
string upper = firstName.ToUpper();     // "JOHN"
string lower = firstName.ToLower();     // "john"
int length = firstName.Length;          // 4
```

## 8. Variable Scope 🌐

Where a variable exists in your code:

```csharp
class Program
{
    static int classVariable = 100;  // Class-level scope
    
    static void Main()
    {
        int localVariable = 50;      // Method-level scope
        
        if (true)
        {
            int blockVariable = 30;   // Block-level scope
            // Can access: localVariable and blockVariable
        }
        // blockVariable doesn't exist here anymore
    }
}
```

## 9. Naming Conventions 📝

### Rules (Must Follow)
- Start with letter or underscore (_)
- Can contain letters, digits, underscore
- Case-sensitive
- Cannot use C# keywords (int, class, etc.)

### Conventions (Should Follow)
- **Variables**: camelCase (starts lowercase)
  ```csharp
  int studentAge;
  string firstName;
  ```
- **Constants**: ALL_CAPS with underscores
  ```csharp
  const int MAX_SIZE = 100;
  ```
- **Meaningful names**: Be descriptive
  ```csharp
  int a;  // Bad - what is 'a'?
  int age;  // Good - clear purpose
  ```

## 10. Common Pitfalls ⚠️

### Pitfall 1: Uninitialized Variables
```csharp
int number;
Console.WriteLine(number);  // ERROR! Not initialized

// Fix
int number = 0;
Console.WriteLine(number);
```

### Pitfall 2: Integer Division
```csharp
int result = 5 / 2;  // Result is 2, not 2.5!

// Fix: Use double
double result = 5.0 / 2.0;  // 2.5
```

### Pitfall 3: Overflow
```csharp
int max = int.MaxValue;  // 2,147,483,647
max = max + 1;  // Overflows! Results in -2,147,483,648

// Fix: Use checked
checked
{
    int max = int.MaxValue;
    max = max + 1;  // Throws exception
}
```

### Pitfall 4: Precision Loss
```csharp
float f1 = 0.1f + 0.2f;  // Not exactly 0.3!
Console.WriteLine(f1 == 0.3f);  // False!

// Fix: Use decimal for money
decimal d1 = 0.1m + 0.2m;  // Exactly 0.3m
```

## 11. Memory and Performance 💾

Different types use different amounts of memory:
- `bool`: 1 byte
- `byte`: 1 byte
- `char`: 2 bytes
- `int`: 4 bytes
- `float`: 4 bytes
- `double`: 8 bytes
- `decimal`: 16 bytes
- `string`: Varies (2 bytes per character + overhead)

## 12. Best Practices 🌟

1. **Choose the right type**
   ```csharp
   // Bad
   int age = 25;  // Fine, but byte would be enough
   
   // Better
   byte age = 25;  // More memory efficient
   ```

2. **Use meaningful names**
   ```csharp
   // Bad
   int d = 10;
   
   // Good
   int daysUntilDeadline = 10;
   ```

3. **Initialize variables when declared**
   ```csharp
   // Bad
   int count;
   // ... many lines ...
   count = 5;
   
   // Good
   int count = 5;
   ```

4. **Use const for fixed values**
   ```csharp
   // Bad
   double area = radius * radius * 3.14159;
   
   // Good
   const double PI = 3.14159;
   double area = radius * radius * PI;
   ```

5. **Prefer decimal for money**
   ```csharp
   // Bad
   double price = 19.99;
   
   // Good
   decimal price = 19.99m;
   ```

## Key Takeaways 🎯

After this module, you should understand:
- ✅ What variables are and why we use them
- ✅ Different data types (int, double, string, bool, etc.)
- ✅ When to use each data type
- ✅ How to convert between types
- ✅ Variable naming rules and conventions
- ✅ Common pitfalls to avoid
- ✅ Best practices for variable usage

## Practice Questions 🤔

1. What's the difference between `int` and `double`?
2. Why would you use `decimal` instead of `double` for money?
3. What happens if you divide two integers?
4. When should you use `var`?
5. What's the difference between `=` and `==`?