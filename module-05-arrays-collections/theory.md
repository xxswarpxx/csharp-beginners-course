# Module 05: Arrays and Collections - Theory

## 1. What are Arrays? 📚

An array is a **collection of variables of the same type**, stored in contiguous memory locations and accessed using an index. Think of it like a row of lockers, each containing a value and each with a number.

### Real-World Analogy
```
Lockers in a school hallway:
┌────┬────┬────┬────┬────┐
│ 0  │ 1  │ 2  │ 3  │ 4  │ ← Index numbers
├────┼────┼────┼────┼────┤
│ 85 │ 92 │ 78 │ 95 │ 88 │ ← Values (test scores)
└────┴────┴────┴────┴────┘
```

### Why Arrays Matter
- Store multiple related values
- Process collections of data efficiently
- Access elements by position
- Perfect for lists, sequences, and matrices

## 2. Array Basics 🎯

### Declaring Arrays
```csharp
// Syntax: type[] arrayName;
int[] numbers;           // Declaration only
string[] names;          // Declaration only
double[] prices;         // Declaration only
```

### Creating Arrays
```csharp
// Method 1: Specify size
int[] numbers = new int[5];        // Creates array of 5 integers (all 0)
string[] names = new string[3];    // Creates array of 3 strings (all null)

// Method 2: Initialize with values
int[] scores = new int[] { 85, 92, 78, 95, 88 };
int[] scores2 = { 85, 92, 78, 95, 88 };  // Shorthand syntax

// Method 3: Size from initialization
int[] numbers2 = new int[3] { 10, 20, 30 };  // Size must match
```

### Default Values
When arrays are created, elements get default values:
- Numeric types: `0`
- `bool`: `false`
- `char`: `'\0'` (null character)
- Reference types: `null`

### Accessing Array Elements
```csharp
int[] numbers = { 10, 20, 30, 40, 50 };

// Read elements
int first = numbers[0];      // 10 (arrays are 0-indexed)
int third = numbers[2];       // 30
int last = numbers[4];        // 50

// Write elements
numbers[1] = 25;              // Change 20 to 25
numbers[0] = numbers[0] + 5;  // Increase first by 5

// Console.WriteLine(numbers[5]); // ERROR! Index out of range
```

### Array Length
```csharp
int[] numbers = { 10, 20, 30, 40, 50 };
int length = numbers.Length;  // 5

// Safe iteration
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine($"Element {i}: {numbers[i]}");
}
```

## 3. Iterating Through Arrays 🔄

### Using for Loop
```csharp
int[] scores = { 85, 92, 78, 95, 88 };

// Forward iteration
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"Score {i + 1}: {scores[i]}");
}

// Backward iteration
for (int i = scores.Length - 1; i >= 0; i--)
{
    Console.WriteLine($"Score {i + 1}: {scores[i]}");
}

// Modify elements (need index)
for (int i = 0; i < scores.Length; i++)
{
    scores[i] = scores[i] + 5;  // Add 5 points to each score
}
```

### Using foreach Loop
```csharp
int[] scores = { 85, 92, 78, 95, 88 };

// Read-only iteration (simpler)
foreach (int score in scores)
{
    Console.WriteLine($"Score: {score}");
}

// Cannot modify elements with foreach
// foreach (int score in scores)
// {
//     score = score + 5;  // ERROR! score is read-only
// }
```

### Which to Use?
- **for loop**: Need index, need to modify elements, need custom iteration pattern
- **foreach loop**: Simpler, just reading values, don't need index

## 4. Common Array Operations 🔧

### Finding Maximum/Minimum
```csharp
int[] numbers = { 45, 23, 67, 12, 89, 34 };

int max = numbers[0];
int min = numbers[0];

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max)
        max = numbers[i];
    if (numbers[i] < min)
        min = numbers[i];
}

Console.WriteLine($"Max: {max}, Min: {min}");
```

### Calculating Average
```csharp
int[] numbers = { 45, 23, 67, 12, 89, 34 };
int sum = 0;

foreach (int num in numbers)
{
    sum += num;
}

double average = (double)sum / numbers.Length;
Console.WriteLine($"Average: {average:F2}");
```

### Searching for a Value
```csharp
int[] numbers = { 45, 23, 67, 12, 89, 34 };
int searchFor = 67;
bool found = false;
int position = -1;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] == searchFor)
    {
        found = true;
        position = i;
        break;  // Stop searching once found
    }
}

if (found)
    Console.WriteLine($"Found {searchFor} at index {position}");
else
    Console.WriteLine($"{searchFor} not found");
```

### Copying Arrays
```csharp
int[] source = { 1, 2, 3, 4, 5 };
int[] destination = new int[source.Length];

// Method 1: Manual loop
for (int i = 0; i < source.Length; i++)
{
    destination[i] = source[i];
}

// Method 2: CopyTo
source.CopyTo(destination, 0);

// Method 3: Array.Copy
Array.Copy(source, destination, source.Length);

// Method 4: Clone (returns object, needs cast)
int[] cloned = (int[])source.Clone();
```

## 5. Multidimensional Arrays 📊

### Two-Dimensional Arrays (Rectangular)
```csharp
// Declaration: type[,] arrayName;
int[,] matrix = new int[3, 4];  // 3 rows, 4 columns

// Initialize with values
int[,] grid = {
    { 1, 2, 3, 4 },
    { 5, 6, 7, 8 },
    { 9, 10, 11, 12 }
};

// Accessing elements
int value = grid[1, 2];  // Row 1, Column 2 = 7
grid[0, 0] = 99;         // Change top-left corner

// Get dimensions
int rows = grid.GetLength(0);    // 3
int cols = grid.GetLength(1);    // 4

// Iterate through 2D array
for (int i = 0; i < grid.GetLength(0); i++)
{
    for (int j = 0; j < grid.GetLength(1); j++)
    {
        Console.Write($"{grid[i, j],4}");
    }
    Console.WriteLine();  // New line after each row
}
```

### Jagged Arrays (Array of Arrays)
```csharp
// Declaration: type[][] arrayName;
int[][] jagged = new int[3][];  // 3 rows, each row can have different length

// Initialize each row
jagged[0] = new int[] { 1, 2 };
jagged[1] = new int[] { 3, 4, 5 };
jagged[2] = new int[] { 6, 7, 8, 9 };

// Accessing elements
int value = jagged[1][2];  // Row 1, Column 2 = 5

// Iterate through jagged array
for (int i = 0; i < jagged.Length; i++)
{
    for (int j = 0; j < jagged[i].Length; j++)
    {
        Console.Write($"{jagged[i][j]} ");
    }
    Console.WriteLine();
}
```

### Rectangular vs Jagged Arrays

| Feature | Rectangular Array | Jagged Array |
|---------|-------------------|--------------|
| Syntax | `int[,]` | `int[][]` |
| Shape | Fixed rectangle | Each row can have different length |
| Memory | Contiguous block | Separate arrays |
| Performance | Slightly faster | Slightly slower |
| Use case | Matrices, grids | Ragged data, rows of different lengths |

## 6. Introducing Collections 🧰

While arrays are great, they have limitations:
- Fixed size (can't grow or shrink)
- Can only hold one type
- Limited built-in methods

**Collections** solve these problems!

### Common Collection Types

| Collection | Description | Use Case |
|------------|-------------|----------|
| `List<T>` | Dynamic array | When you need a resizable array |
| `Dictionary<TKey, TValue>` | Key-value pairs | When you need fast lookup by key |
| `HashSet<T>` | Unique values | When you need to avoid duplicates |
| `Queue<T>` | FIFO (First-In-First-Out) | Processing in order |
| `Stack<T>` | LIFO (Last-In-First-Out) | Undo operations, parsing |

## 7. List<T> - The Dynamic Array 📋

`List<T>` is like an array that can grow and shrink automatically.

### Creating Lists
```csharp
using System.Collections.Generic;

// Empty list
List<int> numbers = new List<int>();

// List with initial capacity
List<string> names = new List<string>(10);

// List initialized with values
List<int> scores = new List<int> { 85, 92, 78, 95, 88 };
```

### Common List Operations
```csharp
List<string> fruits = new List<string>();

// Adding elements
fruits.Add("apple");              // Add to end
fruits.Add("banana");
fruits.Add("cherry");
fruits.Insert(1, "blueberry");    // Insert at index 1

// Accessing elements
string first = fruits[0];          // "apple"
string last = fruits[^1];          // "cherry" (C# 8.0+)

// Updating
fruits[0] = "apricot";

// Removing
fruits.Remove("banana");           // Remove specific item
fruits.RemoveAt(1);                 // Remove at index
fruits.RemoveAll(f => f.StartsWith("c")); // Remove all matching

// Checking existence
bool hasApple = fruits.Contains("apple");
int index = fruits.IndexOf("cherry");

// Getting information
int count = fruits.Count;           // Number of elements
bool isEmpty = fruits.Count == 0;

// Clearing
fruits.Clear();                     // Remove all elements
```

### Iterating Through Lists
```csharp
List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

// foreach (read-only)
foreach (int num in numbers)
{
    Console.WriteLine(num);
}

// for loop (can modify)
for (int i = 0; i < numbers.Count; i++)
{
    numbers[i] = numbers[i] * 2;
}
```

### List Methods Overview

| Method | Description | Example |
|--------|-------------|---------|
| `Add(T)` | Adds to end | `list.Add(42);` |
| `AddRange(IEnumerable)` | Adds multiple | `list.AddRange(new[] {1,2,3});` |
| `Insert(int, T)` | Inserts at index | `list.Insert(0, "first");` |
| `Remove(T)` | Removes first match | `list.Remove("apple");` |
| `RemoveAt(int)` | Removes at index | `list.RemoveAt(3);` |
| `Clear()` | Removes all | `list.Clear();` |
| `Contains(T)` | Checks if exists | `if (list.Contains(42))` |
| `IndexOf(T)` | Finds index | `int i = list.IndexOf("hello");` |
| `Sort()` | Sorts elements | `list.Sort();` |
| `Reverse()` | Reverses order | `list.Reverse();` |
| `ToArray()` | Converts to array | `int[] arr = list.ToArray();` |

## 8. Dictionary<TKey, TValue> - Key-Value Pairs 🔑

A dictionary stores values by a key, like a phonebook (name → phone number).

### Creating Dictionaries
```csharp
// Empty dictionary
Dictionary<string, int> ages = new Dictionary<string, int>();

// Dictionary with initial capacity
Dictionary<string, string> phonebook = new Dictionary<string, string>(50);

// Initialize with values
Dictionary<string, double> prices = new Dictionary<string, double>
{
    {"apple", 0.99},
    {"banana", 0.59},
    {"cherry", 2.99}
};
```

### Common Dictionary Operations
```csharp
Dictionary<string, int> ages = new Dictionary<string, int>();

// Adding key-value pairs
ages.Add("Alice", 25);
ages.Add("Bob", 30);
ages["Charlie"] = 28;  // Alternative syntax (adds or updates)

// Accessing values
int aliceAge = ages["Alice"];  // 25

// Safe access
if (ages.TryGetValue("David", out int davidAge))
{
    Console.WriteLine($"David is {davidAge}");
}
else
{
    Console.WriteLine("David not found");
}

// Checking existence
bool hasAlice = ages.ContainsKey("Alice");
bool hasValue = ages.ContainsValue(25);  // Less efficient

// Updating
ages["Alice"] = 26;  // Updates if exists

// Removing
ages.Remove("Bob");

// Iterating
foreach (KeyValuePair<string, int> pair in ages)
{
    Console.WriteLine($"{pair.Key} is {pair.Value} years old");
}

// Iterating keys only
foreach (string name in ages.Keys)
{
    Console.WriteLine(name);
}

// Iterating values only
foreach (int age in ages.Values)
{
    Console.WriteLine(age);
}

// Getting count
int count = ages.Count;
```

### Dictionary Methods Overview

| Method/Property | Description | Example |
|-----------------|-------------|---------|
| `Add(key, value)` | Adds key-value pair | `dict.Add("key", 42);` |
| `Remove(key)` | Removes by key | `dict.Remove("key");` |
| `ContainsKey(key)` | Checks if key exists | `if (dict.ContainsKey("key"))` |
| `ContainsValue(value)` | Checks if value exists | `if (dict.ContainsValue(42))` |
| `TryGetValue(key, out value)` | Safe access | `dict.TryGetValue("key", out val)` |
| `Keys` | Gets all keys | `foreach (var k in dict.Keys)` |
| `Values` | Gets all values | `foreach (var v in dict.Values)` |
| `Count` | Number of pairs | `int c = dict.Count;` |
| `Clear()` | Removes all | `dict.Clear();` |

## 9. HashSet<T> - Unique Values 🔢

A HashSet stores unique values with fast lookup.

### Creating HashSets
```csharp
// Empty HashSet
HashSet<int> numbers = new HashSet<int>();

// Initialize with values
HashSet<string> names = new HashSet<string> { "Alice", "Bob", "Charlie" };
```

### Common HashSet Operations
```csharp
HashSet<int> set = new HashSet<int>();

// Adding (returns false if already exists)
bool added = set.Add(10);  // true
added = set.Add(10);        // false (already exists)

// Checking existence (very fast)
if (set.Contains(10))
{
    Console.WriteLine("Contains 10");
}

// Removing
set.Remove(10);

// Set operations
HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4, 5 };
HashSet<int> set2 = new HashSet<int> { 4, 5, 6, 7, 8 };

// Union (elements in either set)
set1.UnionWith(set2);  // set1 becomes {1,2,3,4,5,6,7,8}

// Intersection (elements in both)
set1.IntersectWith(set2);  // set1 becomes {4,5}

// Difference (elements in set1 but not set2)
set1.ExceptWith(set2);  // set1 becomes {1,2,3}

// Symmetric difference (elements in one but not both)
set1.SymmetricExceptWith(set2);  // set1 becomes {1,2,3,6,7,8}
```

## 10. Queue<T> and Stack<T> 📦

### Queue - First-In-First-Out (FIFO)
Like a line at a store: first person in line gets served first.

```csharp
Queue<string> queue = new Queue<string>();

// Enqueue (add to back)
queue.Enqueue("First");
queue.Enqueue("Second");
queue.Enqueue("Third");

// Peek (look at front without removing)
string front = queue.Peek();  // "First"

// Dequeue (remove from front)
string served = queue.Dequeue();  // "First" (removes it)
Console.WriteLine($"Served: {served}");

// Now queue contains: "Second", "Third"

// Check if empty
if (queue.Count > 0)
{
    // Process more
}
```

### Stack - Last-In-First-Out (LIFO)
Like a stack of plates: last plate placed is first one taken.

```csharp
Stack<string> stack = new Stack<string>();

// Push (add to top)
stack.Push("Bottom");
stack.Push("Middle");
stack.Push("Top");

// Peek (look at top without removing)
string top = stack.Peek();  // "Top"

// Pop (remove from top)
string popped = stack.Pop();  // "Top" (removes it)
Console.WriteLine($"Popped: {popped}");

// Now stack contains: "Bottom", "Middle" (from bottom to top)

// Common use: undo operations
Stack<string> undoStack = new Stack<string>();
undoStack.Push("Action 1");
undoStack.Push("Action 2");
string lastAction = undoStack.Pop();  // Undo last action
```

## 11. Array vs Collection Comparison ⚖️

| Feature | Array | List<T> | Dictionary<TKey,TValue> |
|---------|-------|---------|------------------------|
| Size | Fixed | Dynamic | Dynamic |
| Access by index | O(1) | O(1) | O(1) by key |
| Access by key | No | No | O(1) |
| Insert/delete | O(n) | O(n) | O(1) average |
| Memory | Efficient | Slightly more | More |
| When to use | Fixed size, performance critical | Dynamic list, need index | Lookup by key |

## 12. Common Patterns and Best Practices 🌟

### Pattern 1: Safe Element Access
```csharp
// Array
if (index >= 0 && index < array.Length)
{
    value = array[index];
}

// List
if (index >= 0 && index < list.Count)
{
    value = list[index];
}

// Dictionary
if (dictionary.TryGetValue(key, out value))
{
    // Use value
}
```

### Pattern 2: Processing Collections
```csharp
// Process all items
foreach (var item in collection)
{
    Process(item);
}

// Process with index
for (int i = 0; i < list.Count; i++)
{
    Console.WriteLine($"Item {i}: {list[i]}");
}

// Filter and process
foreach (var item in list.Where(x => x > 10))
{
    Console.WriteLine(item);
}
```

### Pattern 3: Transforming Collections
```csharp
// Map to new values
List<int> doubled = new List<int>();
foreach (int num in numbers)
{
    doubled.Add(num * 2);
}

// Or using LINQ
List<int> doubled2 = numbers.Select(x => x * 2).ToList();
```

### Pattern 4: Aggregating
```csharp
// Sum
int sum = 0;
foreach (int num in numbers)
{
    sum += num;
}

// Or using LINQ
int sum2 = numbers.Sum();
```

## 13. Performance Considerations ⚡

### Choose the Right Collection
- **Array**: Fastest, smallest memory, fixed size
- **List<T>**: Good all-purpose, dynamic size
- **Dictionary<TKey,TValue>**: Fast key lookup
- **HashSet<T>**: Fast uniqueness checking
- **Queue<T>/Stack<T>**: Specific access patterns

### Time Complexities

| Operation | Array | List<T> | Dictionary | HashSet |
|-----------|-------|---------|------------|---------|
| Access by index/key | O(1) | O(1) | O(1) | O(1) |
| Search | O(n) | O(n) | O(1) | O(1) |
| Insert at end | O(1)* | O(1)* | O(1) | O(1) |
| Insert at beginning | O(n) | O(n) | - | - |
| Delete | O(n) | O(n) | O(1) | O(1) |

*Amortized O(1) - may need to resize occasionally

## Key Takeaways 🎯

After this module, you should understand:
- ✅ How to create and use arrays
- ✅ How to iterate through arrays
- ✅ The difference between single and multidimensional arrays
- ✅ When to use List<T> vs arrays
- ✅ How to store key-value pairs with Dictionary
- ✅ Specialized collections (HashSet, Queue, Stack)
- ✅ Performance characteristics of each collection
- ✅ Common patterns for working with collections

## Practice Questions 🤔

1. When would you use an array instead of a List<T>?
2. What's the difference between a rectangular and jagged array?
3. Why is Dictionary lookup faster than searching a list?
4. How do you safely access a Dictionary value?
5. What happens if you access an array index that doesn't exist?
6. When would you use a HashSet instead of a List?
7. What's the difference between Queue and Stack?
8. How do you modify elements while iterating?
