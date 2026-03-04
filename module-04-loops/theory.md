# Module 04: Loops - Theory

## 1. What are Loops? 🔄

Loops allow you to **repeat a block of code multiple times**. They're essential for automating repetitive tasks, processing collections of data, and creating efficient programs.

### Real-World Analogy
Imagine you need to write "I will not chew gum in class" 100 times:
- **Without loop**: Write it 100 times manually (tedious, error-prone)
- **With loop**: Tell the computer "do this 100 times" (efficient, consistent)

### Why Loops Matter
- Process items in arrays/lists
- Repeat until a condition is met
- Create patterns and animations
- Handle user input validation
- Generate repetitive output

## 2. Types of Loops in C#

C# provides four main types of loops:

| Loop Type | When to Use |
|-----------|-------------|
| `for` | When you know how many times to repeat |
| `while` | When you don't know how many times, repeat UNTIL condition is false |
| `do-while` | When you need to execute AT LEAST once |
| `foreach` | When processing collections (arrays, lists) |

## 3. The for Loop 🔢

The most common loop when you know the number of iterations in advance.

### Syntax
```csharp
for (initialization; condition; iteration)
{
    // Code to repeat
}
```

### Components
1. **Initialization**: Runs once at the beginning (e.g., `int i = 0`)
2. **Condition**: Checked before each iteration (e.g., `i < 10`)
3. **Iteration**: Runs after each iteration (e.g., `i++`)

### Flow Diagram
```
        Start
          |
          v
    ┌─────────────┐
    │ initialization│
    └─────────────┘
          |
          v
    ┌─────────────┐
    │  condition  │────┐
    │   true?     │    │ false
    └──────┬──────┘    │
           │ true      │
           v           v
    ┌─────────────┐    │
    │ loop body   │    │
    └─────────────┘    │
           │           │
           v           │
    ┌─────────────┐    │
    │ iteration   │    │
    └─────────────┘    │
           │           │
           └───────────┘
                        │
                        v
                      End
```

### Examples
```csharp
// Count from 1 to 5
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Count: {i}");
}

// Count down from 5 to 1
for (int i = 5; i >= 1; i--)
{
    Console.WriteLine($"Countdown: {i}");
}

// Step by 2
for (int i = 0; i <= 10; i += 2)
{
    Console.WriteLine($"Even: {i}");
}
```

### Common Patterns

**Forward loop (0 to n-1)**
```csharp
for (int i = 0; i < array.Length; i++)
{
    // Process array[i]
}
```

**Backward loop**
```csharp
for (int i = array.Length - 1; i >= 0; i--)
{
    // Process array[i] backwards
}
```

**Nested loops**
```csharp
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.WriteLine($"i={i}, j={j}");
    }
}
```

## 4. The while Loop 🔁

Repeats while a condition is true. Use when you don't know the number of iterations in advance.

### Syntax
```csharp
while (condition)
{
    // Code to repeat
}
```

### Flow Diagram
```
        Start
          |
          v
    ┌─────────────┐
    │  condition  │────┐
    │   true?     │    │ false
    └──────┬──────┘    │
           │ true      │
           v           │
    ┌─────────────┐    │
    │ loop body   │    │
    └─────────────┘    │
           │           │
           └───────────┘
                        │
                        v
                      End
```

### Examples
```csharp
// Count to 5
int count = 1;
while (count <= 5)
{
    Console.WriteLine($"Count: {count}");
    count++;
}

// Read until valid input
string input = "";
while (input != "quit")
{
    Console.Write("Enter command (or 'quit' to exit): ");
    input = Console.ReadLine();
    Console.WriteLine($"You entered: {input}");
}
```

### Infinite Loops (Be Careful!)
```csharp
// This never ends! (unless you break)
while (true)
{
    Console.WriteLine("Press Ctrl+C to stop");
    // Must have break condition inside
    if (Console.ReadKey().Key == ConsoleKey.Escape)
        break;
}
```

## 5. The do-while Loop 🔂

Similar to while, but guarantees at least one execution.

### Syntax
```csharp
do
{
    // Code to repeat
} while (condition);
```

### Flow Diagram
```
        Start
          |
          v
    ┌─────────────┐
    │ loop body   │
    └─────────────┘
          |
          v
    ┌─────────────┐
    │  condition  │────┐
    │   true?     │    │ false
    └─────────────┘    │
           │ true      │
           │           v
           └────────── End
```

### Examples
```csharp
// Menu system (always show menu at least once)
int choice;
do
{
    Console.WriteLine("\nMenu:");
    Console.WriteLine("1. Option 1");
    Console.WriteLine("2. Option 2");
    Console.WriteLine("3. Exit");
    Console.Write("Choose: ");
    choice = int.Parse(Console.ReadLine());
    
    switch (choice)
    {
        case 1: Console.WriteLine("You chose option 1"); break;
        case 2: Console.WriteLine("You chose option 2"); break;
        case 3: Console.WriteLine("Goodbye!"); break;
        default: Console.WriteLine("Invalid choice"); break;
    }
} while (choice != 3);

// Number guessing (at least one guess)
int secret = 42;
int guess;
do
{
    Console.Write("Guess the number (1-100): ");
    guess = int.Parse(Console.ReadLine());
    
    if (guess < secret)
        Console.WriteLine("Too low!");
    else if (guess > secret)
        Console.WriteLine("Too high!");
} while (guess != secret);
Console.WriteLine("Correct!");
```

## 6. The foreach Loop 📋

Designed for iterating over collections (arrays, lists, etc.).

### Syntax
```csharp
foreach (type variable in collection)
{
    // Use variable
}
```

### Examples
```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

foreach (int num in numbers)
{
    Console.WriteLine(num);
}

string[] names = { "Alice", "Bob", "Charlie" };
foreach (string name in names)
{
    Console.WriteLine($"Hello, {name}!");
}
```

### Important Notes
- Read-only: Cannot modify collection during iteration
- No index variable (use for loop if you need index)
- Works with any IEnumerable type
- Safe and readable for collections

## 7. Loop Control Statements 🎮

### break - Exit Loop Immediately
```csharp
for (int i = 1; i <= 10; i++)
{
    if (i == 5)
        break;  // Exits loop when i=5
    
    Console.WriteLine(i);  // Prints 1,2,3,4
}
```

### continue - Skip to Next Iteration
```csharp
for (int i = 1; i <= 10; i++)
{
    if (i % 2 == 0)
        continue;  // Skip even numbers
    
    Console.WriteLine(i);  // Prints 1,3,5,7,9
}
```

### return - Exit Method Entirely
```csharp
static void FindNumber(int[] numbers, int target)
{
    foreach (int num in numbers)
    {
        if (num == target)
        {
            Console.WriteLine($"Found {target}!");
            return;  // Exits the whole method
        }
    }
    Console.WriteLine("Not found");
}
```

### goto - Jump to Label (Avoid!)
```csharp
// Avoid using goto - makes code hard to follow
for (int i = 0; i < 10; i++)
{
    for (int j = 0; j < 10; j++)
    {
        if (i * j > 50)
            goto found;
    }
}
found:
Console.WriteLine("Found combination > 50");
```

## 8. Nested Loops 🪆

Loops inside loops - useful for 2D structures.

### Example: Multiplication Table
```csharp
for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= 5; j++)
    {
        Console.Write($"{i * j,4}");
    }
    Console.WriteLine();  // New line after each row
}
```

Output:
```
   1   2   3   4   5
   2   4   6   8  10
   3   6   9  12  15
   4   8  12  16  20
   5  10  15  20  25
```

### Example: Triangle Pattern
```csharp
int rows = 5;
for (int i = 1; i <= rows; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}
```

Output:
```
* 
* * 
* * * 
* * * * 
* * * * * 
```

## 9. Common Patterns 🎯

### Pattern 1: Accumulation
```csharp
int sum = 0;
for (int i = 1; i <= 100; i++)
{
    sum += i;  // Add each number to sum
}
Console.WriteLine($"Sum 1-100: {sum}");
```

### Pattern 2: Searching
```csharp
int[] numbers = { 5, 12, 8, 3, 15, 7 };
int searchFor = 8;
bool found = false;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] == searchFor)
    {
        Console.WriteLine($"Found at index {i}");
        found = true;
        break;
    }
}

if (!found)
    Console.WriteLine("Not found");
```

### Pattern 3: Validation Loop
```csharp
int age;
bool validInput = false;

while (!validInput)
{
    Console.Write("Enter your age: ");
    string input = Console.ReadLine();
    
    if (int.TryParse(input, out age) && age > 0 && age < 150)
    {
        Console.WriteLine($"Age set to {age}");
        validInput = true;
    }
    else
    {
        Console.WriteLine("Invalid age. Try again.");
    }
}
```

### Pattern 4: Processing Until Condition
```csharp
Random random = new Random();
int target = random.Next(1, 101);
int attempts = 0;
int guess;

do
{
    Console.Write("Guess (1-100): ");
    guess = int.Parse(Console.ReadLine());
    attempts++;
    
    if (guess < target)
        Console.WriteLine("Too low!");
    else if (guess > target)
        Console.WriteLine("Too high!");
    
} while (guess != target);

Console.WriteLine($"Correct! Took {attempts} attempts.");
```

## 10. Common Pitfalls ⚠️

### Pitfall 1: Infinite Loops
```csharp
// Wrong - condition never becomes false
int i = 0;
while (i < 10)
{
    Console.WriteLine(i);
    // Forgot to increment i!
}

// Correct
int i = 0;
while (i < 10)
{
    Console.WriteLine(i);
    i++;  // Increment!
}
```

### Pitfall 2: Off-by-One Errors
```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

// Wrong - goes beyond array bounds
for (int i = 0; i <= numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);  // Error when i=5
}

// Correct
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}
```

### Pitfall 3: Modifying Collection in foreach
```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

// Wrong - cannot modify collection in foreach
foreach (int num in numbers)
{
    if (num % 2 == 0)
        numbers.Remove(num);  // Exception!
}

// Correct - use for loop
for (int i = numbers.Count - 1; i >= 0; i--)
{
    if (numbers[i] % 2 == 0)
        numbers.RemoveAt(i);
}
```

### Pitfall 4: Using = Instead of == in Condition
```csharp
int x = 5;
while (x = 10)  // Wrong - assignment, not comparison!
{
    // This creates infinite loop or error
}

while (x == 10)  // Correct - comparison
{
    // Runs only when x equals 10
}
```

### Pitfall 5: Semicolon After Loop
```csharp
for (int i = 0; i < 10; i++);  // <-- Semicolon ends the loop
{
    Console.WriteLine("This runs only once!");  // Not in loop!
}

// Correct
for (int i = 0; i < 10; i++)
{
    Console.WriteLine("In loop");  // Runs 10 times
}
```

## 11. Performance Considerations ⚡

### Choose the Right Loop
- **for**: Best when you know the count and need index
- **foreach**: Best for collections when you don't need index
- **while**: Best for unknown iterations
- **do-while**: Best when you need at least one iteration

### Avoid Expensive Operations Inside Loops
```csharp
// Bad - recalculates length each iteration
for (int i = 0; i < myArray.Length; i++)  // OK - Length is property
{
    // OK for arrays, but avoid complex calculations
}

// Good - calculate once
int count = GetExpensiveCount();
for (int i = 0; i < count; i++)
{
    // Use pre-calculated value
}
```

### Break Early When Possible
```csharp
// Search - break when found
foreach (var item in largeList)
{
    if (Matches(item))
    {
        Process(item);
        break;  // Stop searching once found
    }
}
```

## 12. Best Practices 🌟

### 1. Use Meaningful Loop Variables
```csharp
// Bad
for (int i = 0; i < 10; i++) { }

// Good
for (int studentIndex = 0; studentIndex < studentCount; studentIndex++) { }
```

### 2. Keep Loop Bodies Simple
```csharp
// Bad - too much in loop
for (int i = 0; i < data.Length; i++)
{
    Validate(data[i]);
    Transform(data[i]);
    Save(data[i]);
    Log(data[i]);
    Notify(data[i]);
}

// Good - extract methods
for (int i = 0; i < data.Length; i++)
{
    ProcessItem(data[i]);
}
```

### 3. Avoid Magic Numbers
```csharp
// Bad
for (int i = 0; i < 52; i++) { }  // What's 52?

// Good
const int CARDS_IN_DECK = 52;
for (int i = 0; i < CARDS_IN_DECK; i++) { }
```

### 4. Consider Readability
```csharp
// Hard to read
for (int i = 0; i < 10; i++) for (int j = 0; j < 10; j++) Console.WriteLine(i * j);

// Easy to read
for (int i = 0; i < 10; i++)
{
    for (int j = 0; j < 10; j++)
    {
        Console.WriteLine(i * j);
    }
}
```

### 5. Use foreach When Possible
```csharp
// More error-prone
for (int i = 0; i < names.Length; i++)
{
    Console.WriteLine(names[i]);
}

// Safer and cleaner
foreach (string name in names)
{
    Console.WriteLine(name);
}
```

## Loop Comparison Table

| Feature | for | while | do-while | foreach |
|---------|-----|-------|----------|---------|
| Known iterations | ✓ | ✗ | ✗ | ✗ |
| Unknown iterations | ✗ | ✓ | ✓ | ✗ |
| At least one run | ✗ | ✗ | ✓ | ✗ |
| Has index | ✓ | Manual | Manual | ✗ |
| Modify collection | ✓ | ✓ | ✓ | ✗ |
| Collections | Manual | Manual | Manual | ✓ |
| Readability | Good | Good | Good | Best |

## Key Takeaways 🎯

After this module, you should understand:
- ✅ The four types of loops and when to use each
- ✅ How to write for, while, do-while, and foreach loops
- ✅ Loop control statements (break, continue)
- ✅ Nested loops for multi-dimensional processing
- ✅ Common patterns (accumulation, searching, validation)
- ✅ How to avoid infinite loops and off-by-one errors
- ✅ Performance considerations and best practices

## Practice Questions 🤔

1. When would you use a for loop vs a while loop?
2. What's the difference between while and do-while?
3. Why can't you modify a collection in a foreach loop?
4. What is an off-by-one error and how do you avoid it?
5. How do break and continue differ?
6. When would you use nested loops?
7. How do you avoid infinite loops?
8. Why is foreach often preferred over for for collections?