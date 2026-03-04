# Module 03: Conditionals - Theory

## 1. What are Conditionals? 🤔

Conditionals allow your program to **make decisions**. They're like forks in the road - depending on conditions, your program takes different paths.

### Real-World Analogy
```
IF it's raining:
    Take an umbrella
ELSE:
    Wear sunglasses

IF you're hungry:
    IF you have ingredients:
        Cook a meal
    ELSE:
        Order food
ELSE:
    Keep working
```

### Why Conditionals Matter
- Programs need to react to different situations
- User input varies
- Different data requires different handling
- Business rules need to be enforced
- Error handling requires decisions

## 2. The if Statement 📝

The simplest conditional - executes code ONLY if a condition is true.

### Basic Syntax
```csharp
if (condition)
{
    // Code to execute if condition is true
}
```

### Example
```csharp
int age = 18;

if (age >= 18)
{
    Console.WriteLine("You are an adult.");
}
```

### Flow Diagram
```
        Start
          |
          v
    ┌─────────┐
    │ Condition│
    │  true?   │
    └────┬────┘
         │
    True │    False
         │
         v
    ┌─────────┐
    │ Execute │
    │  Code   │
    └─────────┘
         │
         v
       End
```

## 3. The if-else Statement 🔀

Provides an alternative path when condition is false.

### Syntax
```csharp
if (condition)
{
    // Code if condition is true
}
else
{
    // Code if condition is false
}
```

### Example
```csharp
int temperature = 25;

if (temperature > 30)
{
    Console.WriteLine("It's hot! Stay hydrated.");
}
else
{
    Console.WriteLine("It's not too hot. Enjoy your day!");
}
```

### Flow Diagram
```
        Start
          |
          v
    ┌─────────┐
    │ Condition│
    │  true?   │
    └────┬────┘
         │
    True │    False
         │        │
         v        v
    ┌─────────┐ ┌─────────┐
    │ if block │ │ else    │
    │  code   │ │ block   │
    └─────────┘ └─────────┘
         │        │
         └────┬───┘
              v
             End
```

## 4. The if-else if-else Ladder 📶

For multiple conditions to check in sequence.

### Syntax
```csharp
if (condition1)
{
    // Code if condition1 is true
}
else if (condition2)
{
    // Code if condition2 is true
}
else if (condition3)
{
    // Code if condition3 is true
}
else
{
    // Code if none of the above are true
}
```

### Example
```csharp
int score = 85;

if (score >= 90)
{
    Console.WriteLine("Grade: A");
}
else if (score >= 80)
{
    Console.WriteLine("Grade: B");
}
else if (score >= 70)
{
    Console.WriteLine("Grade: C");
}
else if (score >= 60)
{
    Console.WriteLine("Grade: D");
}
else
{
    Console.WriteLine("Grade: F");
}
```

### Important Notes
- Conditions are checked from top to bottom
- Once a condition is true, its block executes and the rest are skipped
- The `else` at the end is optional
- Order matters! Put most specific conditions first

## 5. The switch Statement 🔌

An alternative to long if-else ladders when comparing a single value.

### Basic Syntax
```csharp
switch (variable)
{
    case value1:
        // Code for value1
        break;
    case value2:
        // Code for value2
        break;
    case value3:
        // Code for value3
        break;
    default:
        // Code if no match
        break;
}
```

### Example
```csharp
string day = "Monday";

switch (day)
{
    case "Monday":
        Console.WriteLine("Start of work week");
        break;
    case "Friday":
        Console.WriteLine("TGIF!");
        break;
    case "Saturday":
    case "Sunday":
        Console.WriteLine("Weekend!");
        break;
    default:
        Console.WriteLine("Regular weekday");
        break;
}
```

### Switch with Multiple Cases
```csharp
int month = 4;

switch (month)
{
    case 12:
    case 1:
    case 2:
        Console.WriteLine("Winter");
        break;
    case 3:
    case 4:
    case 5:
        Console.WriteLine("Spring");
        break;
    case 6:
    case 7:
    case 8:
        Console.WriteLine("Summer");
        break;
    case 9:
    case 10:
    case 11:
        Console.WriteLine("Fall");
        break;
    default:
        Console.WriteLine("Invalid month");
        break;
}
```

### Switch Expressions (C# 8.0+)
```csharp
// Modern switch expression syntax
string grade = score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    _ => "F"
};
```

## 6. Comparison Operators 🔍

Used to compare values in conditions.

| Operator | Meaning | Example | Result |
|----------|---------|---------|--------|
| `==` | Equal to | `5 == 5` | `true` |
| `!=` | Not equal to | `5 != 3` | `true` |
| `>` | Greater than | `5 > 3` | `true` |
| `<` | Less than | `5 < 3` | `false` |
| `>=` | Greater than or equal | `5 >= 5` | `true` |
| `<=` | Less than or equal | `5 <= 3` | `false` |

### Examples
```csharp
int x = 10, y = 20;

bool isEqual = (x == y);        // false
bool isNotEqual = (x != y);      // true
bool isGreater = (x > y);        // false
bool isLess = (x < y);           // true
bool isGreaterOrEqual = (x >= y); // false
bool isLessOrEqual = (x <= y);    // true
```

### Comparing Different Types
```csharp
int num = 10;
double dbl = 10.0;
string str = "10";

Console.WriteLine(num == dbl);     // true (different numeric types)
Console.WriteLine(num == str);     // Compiler error (different types)
Console.WriteLine(num.ToString() == str); // true (both strings)
```

## 7. Logical Operators 🔗

Combine multiple conditions.

| Operator | Name | Example | Result |
|----------|------|---------|--------|
| `&&` | AND | `true && true` | `true` |
| `||` | OR | `true || false` | `true` |
| `!` | NOT | `!true` | `false` |

### Truth Tables

**AND (&&)**
| A | B | A && B |
|---|---|--------|
| true | true | true |
| true | false | false |
| false | true | false |
| false | false | false |

**OR (||)**
| A | B | A || B |
|---|---|--------|
| true | true | true |
| true | false | true |
| false | true | true |
| false | false | false |

**NOT (!)**
| A | !A |
|---|----|
| true | false |
| false | true |

### Examples
```csharp
int age = 25;
bool hasLicense = true;
bool isWeekend = false;

// AND - both must be true
if (age >= 18 && hasLicense)
{
    Console.WriteLine("You can drive");
}

// OR - at least one must be true
if (isWeekend || isHoliday)
{
    Console.WriteLine("Day off!");
}

// NOT - reverses condition
if (!isWeekend)
{
    Console.WriteLine("It's a workday");
}

// Complex conditions
if ((age >= 18 && hasLicense) || (age >= 16 && hasPermit))
{
    Console.WriteLine("You can drive with restrictions");
}
```

### Short-Circuit Evaluation
```csharp
// && stops if first condition is false
if (IsValid() && ExpensiveOperation()) 
{
    // ExpensiveOperation won't run if IsValid is false
}

// || stops if first condition is true
if (IsCached() || LoadFromDatabase()) 
{
    // LoadFromDatabase won't run if IsCached is true
}
```

## 8. Conditional (Ternary) Operator ❓

A shorthand for simple if-else statements.

### Syntax
```csharp
condition ? value_if_true : value_if_false;
```

### Examples
```csharp
int age = 20;
string status = age >= 18 ? "Adult" : "Minor";
Console.WriteLine(status);  // "Adult"

// Can be used in expressions
int x = 5, y = 10;
int max = x > y ? x : y;  // max = 10

// Nested ternary (use sparingly)
string grade = score >= 90 ? "A" :
               score >= 80 ? "B" :
               score >= 70 ? "C" :
               score >= 60 ? "D" : "F";
```

### When to Use Ternary
- **Good**: Simple, single-line conditions
- **Bad**: Complex conditions that hurt readability
- **Rule of thumb**: If you need to nest ternaries, use if-else instead

## 9. Nested Conditionals 🪆

Conditionals inside conditionals.

### Example
```csharp
bool isAuthenticated = true;
string userRole = "admin";

if (isAuthenticated)
{
    Console.WriteLine("Welcome!");
    
    if (userRole == "admin")
    {
        Console.WriteLine("You have full access");
        // Admin-specific code
    }
    else if (userRole == "editor")
    {
        Console.WriteLine("You can edit content");
        // Editor-specific code
    }
    else
    {
        Console.WriteLine("You have read-only access");
        // Regular user code
    }
}
else
{
    Console.WriteLine("Please log in");
}
```

### Deep Nesting (Avoid This!)
```csharp
// Bad - too deep, hard to read
if (condition1)
{
    if (condition2)
    {
        if (condition3)
        {
            if (condition4)
            {
                // Very deep nesting
            }
        }
    }
}

// Better - combine conditions
if (condition1 && condition2 && condition3 && condition4)
{
    // All conditions met
}
```

## 10. Common Patterns 🎯

### Pattern 1: Range Checking
```csharp
int age = 25;

if (age >= 0 && age <= 120)
{
    Console.WriteLine("Valid age");
}

if (age < 13)
    Console.WriteLine("Child");
else if (age < 20)
    Console.WriteLine("Teenager");
else if (age < 65)
    Console.WriteLine("Adult");
else
    Console.WriteLine("Senior");
```

### Pattern 2: Input Validation
```csharp
Console.Write("Enter a number between 1 and 10: ");
if (int.TryParse(Console.ReadLine(), out int number))
{
    if (number >= 1 && number <= 10)
    {
        Console.WriteLine($"Valid input: {number}");
    }
    else
    {
        Console.WriteLine("Number out of range");
    }
}
else
{
    Console.WriteLine("Invalid number format");
}
```

### Pattern 3: Guard Clauses
```csharp
public void ProcessOrder(Order order)
{
    // Guard clauses - check invalid conditions first
    if (order == null)
    {
        Console.WriteLine("Order is null");
        return;
    }
    
    if (!order.IsPaid)
    {
        Console.WriteLine("Order not paid");
        return;
    }
    
    if (order.Items.Count == 0)
    {
        Console.WriteLine("Order has no items");
        return;
    }
    
    // Main logic here - all guards passed
    Console.WriteLine("Processing order...");
}
```

### Pattern 4: State Machine
```csharp
string state = "start";

if (state == "start")
{
    Console.WriteLine("Starting...");
    state = "processing";
}
else if (state == "processing")
{
    Console.WriteLine("Processing...");
    state = "completed";
}
else if (state == "completed")
{
    Console.WriteLine("Done!");
}
```

## 11. Common Pitfalls ⚠️

### Pitfall 1: Using = instead of ==
```csharp
// Wrong - assignment instead of comparison
if (x = 5)  // Compiler error or unexpected behavior
{
}

// Correct
if (x == 5)
{
}
```

### Pitfall 2: Forgetting Curly Braces
```csharp
// Wrong - only first line is conditional
if (condition)
    Console.WriteLine("This line is conditional");
    Console.WriteLine("This line ALWAYS runs!"); // Not in if block!

// Correct
if (condition)
{
    Console.WriteLine("Both lines");
    Console.WriteLine("Are conditional");
}
```

### Pitfall 3: Semicolon After if
```csharp
// Wrong - empty if statement
if (condition);  // <-- Semicolon ends the statement
{
    Console.WriteLine("This ALWAYS runs!");
}

// Correct
if (condition)
{
    Console.WriteLine("This runs conditionally");
}
```

### Pitfall 4: Floating Point Equality
```csharp
// Wrong - floating point precision issues
if (0.1 + 0.2 == 0.3)  // Might be false!

// Correct - use tolerance
double result = 0.1 + 0.2;
double expected = 0.3;
double tolerance = 0.0001;
if (Math.Abs(result - expected) < tolerance)
{
    Console.WriteLine("Close enough!");
}
```

### Pitfall 5: Wrong Order in Else-If
```csharp
// Wrong - first condition catches all
int score = 95;
if (score >= 60)  // This is true, so rest are skipped
    Console.WriteLine("Pass");
else if (score >= 90)
    Console.WriteLine("A");  // Never reaches here!

// Correct - most specific first
if (score >= 90)
    Console.WriteLine("A");
else if (score >= 80)
    Console.WriteLine("B");
else if (score >= 70)
    Console.WriteLine("C");
else if (score >= 60)
    Console.WriteLine("D");
else
    Console.WriteLine("F");
```

## 12. Best Practices 🌟

### 1. Use Meaningful Conditions
```csharp
// Bad
if (a > 18 && b == true && c != null)

// Good
bool isAdult = age > 18;
bool hasPermission = isAuthorized;
bool hasData = data != null;

if (isAdult && hasPermission && hasData)
```

### 2. Avoid Deep Nesting
```csharp
// Bad
if (condition1)
{
    if (condition2)
    {
        if (condition3)
        {
            // Do something
        }
    }
}

// Good - early returns or combined conditions
if (!condition1 || !condition2 || !condition3) return;
// Do something
```

### 3. Use Switch for Multiple Values
```csharp
// Bad - long if-else
if (day == "Monday") ...
else if (day == "Tuesday") ...
else if (day == "Wednesday") ...

// Good - switch
switch (day)
{
    case "Monday": ...
    case "Tuesday": ...
    case "Wednesday": ...
}
```

### 4. Keep Conditions Simple
```csharp
// Bad - complex condition
if ((user.IsActive || user.IsTrial) && !user.IsSuspended && 
    user.LastLogin > DateTime.Now.AddDays(-30))

// Good - break it down
bool isActiveUser = user.IsActive || user.IsTrial;
bool notSuspended = !user.IsSuspended;
bool recentlyActive = user.LastLogin > DateTime.Now.AddDays(-30);

if (isActiveUser && notSuspended && recentlyActive)
```

### 5. Use Positive Conditions When Possible
```csharp
// Harder to read
if (!isInvalid)

// Easier to read
if (isValid)
```

### 6. Consider Readability Over Brevity
```csharp
// Too clever - hard to understand
var result = a ? (b ? c ? x : y : z) : w;

// Clear - easy to understand
if (a)
{
    if (b)
    {
        result = c ? x : y;
    }
    else
    {
        result = z;
    }
}
else
{
    result = w;
}
```

## 13. Performance Considerations ⚡

### Short-Circuit Evaluation
```csharp
// Put cheaper conditions first
if (IsCheapCheck() && IsExpensiveCheck())
{
    // Expensive check only runs if cheap check passes
}

// Put likely-true conditions first in OR
if (LikelyTrue() || UnlikelyTrue())
{
    // UnlikelyTrue only runs if LikelyTrue is false
}
```

### Switch vs If-Else
- Switch with many cases can be optimized by compiler
- If-else with few cases is fine
- For 3-5 cases, either is acceptable
- For >5 cases, switch is often better

## Key Takeaways 🎯

After this module, you should understand:
- ✅ How to make decisions in code using if/else
- ✅ How to use comparison operators (==, !=, <, >, etc.)
- ✅ How to combine conditions with logical operators (&&, ||, !)
- ✅ When to use switch statements
- ✅ How to use the ternary operator for simple conditions
- ✅ Common pitfalls and how to avoid them
- ✅ Best practices for clean conditional logic

## Practice Questions 🤔

1. What's the difference between `=` and `==`?
2. Why does order matter in if-else if ladders?
3. When would you use a switch instead of if-else?
4. What is short-circuit evaluation?
5. How do you compare floating point numbers safely?
6. When should you use the ternary operator?
7. Why should you avoid deep nesting?
