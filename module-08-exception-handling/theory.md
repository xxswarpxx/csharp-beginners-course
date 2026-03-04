# Module 08: Exception Handling - Theory

## 1. What are Exceptions? 🚨

An **exception** is an error that occurs during program execution. When an exception occurs, the normal flow of the program is disrupted, and the program may crash if not handled properly.

### Real-World Analogy
```
Normal Flow:        Exceptional Situation:
┌─────────────┐     ┌─────────────┐
│ Open file   │     │ Open file   │
├─────────────┤     ├─────────────┤
│ Read data   │     │ File not    │
├─────────────┤  →  │ found!      │
│ Process data│     │ ───────────►│ Exception!
├─────────────┤     │ Program     │
│ Close file  │     │ crashes     │
└─────────────┘     └─────────────┘
```

### Why Exception Handling Matters
- Prevent program crashes
- Provide meaningful error messages
- Clean up resources (files, connections)
- Separate error handling from normal logic
- Gracefully handle unexpected situations

## 2. Exception Handling Basics 🔧

### The try-catch Block
```csharp
try
{
    // Code that might throw an exception
    int result = 10 / 0;  // This will throw DivideByZeroException
}
catch (Exception ex)
{
    // Handle the exception
    Console.WriteLine($"An error occurred: {ex.Message}");
}
```

### try-catch-finally
```csharp
try
{
    // Code that might throw exception
    File.OpenRead("file.txt");
}
catch (Exception ex)
{
    // Handle exception
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    // Always executes (whether exception occurred or not)
    Console.WriteLine("This always runs");
}
```

### Flow Diagram
```
        ┌─────────────────┐
        │    try block    │
        └────────┬────────┘
                 │
        Exception?│
            ┌────┴────┐
            ▼         ▼
        ┌────────┐ ┌─────────────────┐
        │  No    │ │      Yes        │
        └────────┘ └────────┬────────┘
                 │          │
                 ▼          ▼
        ┌─────────────────────────┐
        │      finally block      │
        │   (always executes)     │
        └─────────────────────────┘
```

## 3. Types of Exceptions 📋

### Common Built-in Exceptions

| Exception Type | When It Occurs |
|----------------|----------------|
| `DivideByZeroException` | Dividing by zero |
| `NullReferenceException` | Accessing null object |
| `IndexOutOfRangeException` | Array index out of bounds |
| `ArgumentException` | Invalid argument |
| `ArgumentNullException` | Null argument when not allowed |
| `FormatException` | Invalid string format |
| `FileNotFoundException` | File not found |
| `IOException` | Input/output error |
| `InvalidOperationException` | Invalid object state |
| `NotImplementedException` | Method not implemented |

### Example of Different Exceptions
```csharp
try
{
    // DivideByZeroException
    int x = 10;
    int y = 0;
    int result = x / y;
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Math error: {ex.Message}");
}

try
{
    // NullReferenceException
    string str = null;
    int length = str.Length;
}
catch (NullReferenceException ex)
{
    Console.WriteLine($"Null reference: {ex.Message}");
}

try
{
    // IndexOutOfRangeException
    int[] numbers = { 1, 2, 3 };
    int num = numbers[5];
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"Array error: {ex.Message}");
}
```

## 4. Multiple Catch Blocks 🎯

You can have multiple catch blocks for different exception types.

```csharp
try
{
    Console.Write("Enter a number: ");
    int number = int.Parse(Console.ReadLine());
    
    int result = 100 / number;
    
    int[] array = new int[5];
    array[number] = 42;
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Cannot divide by zero: {ex.Message}");
}
catch (FormatException ex)
{
    Console.WriteLine($"Invalid number format: {ex.Message}");
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"Array index out of range: {ex.Message}");
}
catch (Exception ex)  // Catch-all for any other exception
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
```

### Order Matters!
```csharp
// WRONG - specific exceptions must come first
try
{
    // some code
}
catch (Exception ex)  // This catches EVERYTHING!
{
    Console.WriteLine("Any error");
}
catch (DivideByZeroException ex)  // This will NEVER execute
{
    Console.WriteLine("Divide by zero");
}

// CORRECT - specific first, general last
try
{
    // some code
}
catch (DivideByZeroException ex)
{
    Console.WriteLine("Divide by zero");
}
catch (Exception ex)
{
    Console.WriteLine("Any other error");
}
```

## 5. The finally Block 🔚

The `finally` block always executes, whether an exception occurred or not.

### Use Cases for finally
- Closing files
- Releasing database connections
- Cleaning up resources
- Unlocking objects

```csharp
FileStream file = null;
try
{
    file = File.OpenRead("data.txt");
    // Process file...
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"File not found: {ex.Message}");
}
finally
{
    // This will ALWAYS execute
    if (file != null)
    {
        file.Close();
        Console.WriteLine("File closed");
    }
}
```

### try-finally without catch
```csharp
try
{
    // Do something
    Console.WriteLine("Working...");
}
finally
{
    // Always executes, but exceptions are NOT caught
    Console.WriteLine("Cleanup");
}
```

## 6. Throwing Exceptions 🎯

### Throwing Built-in Exceptions
```csharp
public void ValidateAge(int age)
{
    if (age < 0)
    {
        throw new ArgumentException("Age cannot be negative");
    }
    
    if (age > 150)
    {
        throw new ArgumentOutOfRangeException(nameof(age), "Age is too high");
    }
    
    if (age < 18)
    {
        throw new InvalidOperationException("User must be 18 or older");
    }
}
```

### Rethrowing Exceptions
```csharp
try
{
    // Some operation
}
catch (Exception ex)
{
    // Log the error
    LogError(ex);
    
    // Rethrow (preserves stack trace)
    throw;
    
    // throw ex;  // WRONG! Resets stack trace
}
```

### throw vs throw ex
```csharp
try
{
    DoSomething();
}
catch (Exception ex)
{
    // throw ex;  // BAD - loses original stack trace
    throw;        // GOOD - preserves original stack trace
}
```

## 7. Creating Custom Exceptions 🔨

### Basic Custom Exception
```csharp
public class InsufficientFundsException : Exception
{
    // Default constructor
    public InsufficientFundsException() 
        : base("Insufficient funds for this transaction")
    {
    }
    
    // Constructor with message
    public InsufficientFundsException(string message) 
        : base(message)
    {
    }
    
    // Constructor with inner exception
    public InsufficientFundsException(string message, Exception inner) 
        : base(message, inner)
    {
    }
}
```

### Custom Exception with Additional Data
```csharp
public class InsufficientFundsException : Exception
{
    public decimal Balance { get; }
    public decimal Amount { get; }
    
    public InsufficientFundsException(decimal balance, decimal amount)
        : base($"Insufficient funds. Balance: {balance:C}, Attempted: {amount:C}")
    {
        Balance = balance;
        Amount = amount;
    }
    
    public InsufficientFundsException(decimal balance, decimal amount, string message)
        : base(message)
    {
        Balance = balance;
        Amount = amount;
    }
}

// Usage
throw new InsufficientFundsException(100, 200);
```

### Best Practices for Custom Exceptions
- Inherit from `Exception` (not `ApplicationException`)
- End class name with "Exception"
- Implement common constructors
- Add serialization if needed
- Keep them serializable for remoting

## 8. Exception Properties 📊

### Common Properties

| Property | Description |
|----------|-------------|
| `Message` | Error description |
| `StackTrace` | Where the exception occurred |
| `InnerException` | Nested exception |
| `Source` | Application that caused error |
| `HelpLink` | Link to help information |
| `Data` | Dictionary with custom data |

### Example
```csharp
try
{
    // Some operation
}
catch (Exception ex)
{
    Console.WriteLine($"Message: {ex.Message}");
    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
    Console.WriteLine($"Source: {ex.Source}");
    
    if (ex.InnerException != null)
    {
        Console.WriteLine($"Inner: {ex.InnerException.Message}");
    }
    
    foreach (DictionaryEntry entry in ex.Data)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}
```

## 9. Best Practices 🌟

### 1. Catch Specific Exceptions
```csharp
// BAD
try { }
catch (Exception) { }

// GOOD
try { }
catch (FileNotFoundException ex) { }
catch (IOException ex) { }
```

### 2. Don't Swallow Exceptions
```csharp
// BAD - hides errors
try
{
    // code
}
catch
{
    // Do nothing - HIDING ERROR!
}

// GOOD - at least log it
try
{
    // code
}
catch (Exception ex)
{
    Logger.LogError(ex);
    throw; // or handle appropriately
}
```

### 3. Use finally for Cleanup
```csharp
// BAD
FileStream fs = null;
try
{
    fs = File.OpenRead("file.txt");
    // use fs
    fs.Close();
}
catch
{
    // handle error
}
// If exception occurs, fs never closes!

// GOOD
FileStream fs = null;
try
{
    fs = File.OpenRead("file.txt");
    // use fs
}
catch
{
    // handle error
}
finally
{
    if (fs != null) fs.Close(); // Always closes
}
```

### 4. Use Using Statement When Possible
```csharp
// Instead of try-finally for IDisposable
using (FileStream fs = File.OpenRead("file.txt"))
{
    // use fs - automatically disposed
}
```

### 5. Throw Appropriate Exceptions
```csharp
// BAD
if (age < 0)
    throw new Exception("Age invalid");

// GOOD
if (age < 0)
    throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative");
```

### 6. Don't Use Exceptions for Flow Control
```csharp
// BAD - using exception for normal flow
try
{
    int.Parse(userInput);
}
catch
{
    // Handle invalid input
}

// GOOD - use TryParse
if (int.TryParse(userInput, out int result))
{
    // Valid number
}
else
{
    // Invalid input
}
```

### 7. Preserve Stack Trace
```csharp
// BAD - loses stack trace
catch (Exception ex)
{
    throw ex;
}

// GOOD - preserves stack trace
catch (Exception ex)
{
    throw;
}

// GOOD - wraps with inner exception
catch (Exception ex)
{
    throw new MyException("Additional context", ex);
}
```

## 10. Common Patterns 📐

### Pattern 1: Input Validation
```csharp
public void ProcessOrder(Order order)
{
    if (order == null)
        throw new ArgumentNullException(nameof(order));
    
    if (order.Items.Count == 0)
        throw new ArgumentException("Order has no items", nameof(order));
    
    if (order.Total < 0)
        throw new ArgumentOutOfRangeException(nameof(order.Total), "Total cannot be negative");
    
    // Process order...
}
```

### Pattern 2: Resource Management
```csharp
public void ReadFile(string path)
{
    if (!File.Exists(path))
        throw new FileNotFoundException($"File not found: {path}");
    
    StreamReader reader = null;
    try
    {
        reader = new StreamReader(path);
        string content = reader.ReadToEnd();
        Console.WriteLine(content);
    }
    catch (IOException ex)
    {
        Console.WriteLine($"IO Error: {ex.Message}");
        throw; // Rethrow if can't handle
    }
    finally
    {
        if (reader != null)
            reader.Dispose();
    }
}
```

### Pattern 3: Retry Logic
```csharp
public T Retry<T>(Func<T> operation, int maxRetries = 3)
{
    int retries = 0;
    while (retries < maxRetries)
    {
        try
        {
            return operation();
        }
        catch (Exception ex) when (IsTransient(ex))
        {
            retries++;
            if (retries >= maxRetries)
                throw;
            
            Thread.Sleep(1000 * retries); // Exponential backoff
        }
    }
    throw new InvalidOperationException("Should not reach here");
}

private bool IsTransient(Exception ex)
{
    return ex is TimeoutException || ex is IOException;
}
```

### Pattern 4: Exception Filters (C# 6+)
```csharp
try
{
    // Some database operation
}
catch (SqlException ex) when (ex.Number == 1205) // Deadlock
{
    // Handle deadlock specifically
    RetryOperation();
}
catch (SqlException ex) when (ex.Number == -2) // Timeout
{
    // Handle timeout
    Console.WriteLine("Operation timed out");
}
```

## 11. Performance Considerations ⚡

### Exception Performance Impact
- Throwing exceptions is expensive
- Don't use exceptions for normal control flow
- Use TryParse pattern for parsing
- Validate before operations when possible

### Example: Fast Path vs Exception Path
```csharp
// SLOW - uses exception for normal case
public int ParseNumber(string input)
{
    try
    {
        return int.Parse(input);
    }
    catch
    {
        return 0;
    }
}

// FAST - uses TryParse (no exception)
public int ParseNumber(string input)
{
    return int.TryParse(input, out int result) ? result : 0;
}
```

## 12. Common Pitfalls ⚠️

### Pitfall 1: Catching and Ignoring
```csharp
try
{
    // code
}
catch (Exception)
{
    // Empty catch - HIDES ERRORS!
}
```

### Pitfall 2: Throwing new Exception
```csharp
// BAD - loses original exception
catch (Exception ex)
{
    throw new Exception("Something went wrong"); // Original lost!
}

// GOOD - preserve original
catch (Exception ex)
{
    throw new Exception("Something went wrong", ex);
}
```

### Pitfall 3: Exception in finally
```csharp
try
{
    // code
}
finally
{
    throw new Exception(); // This will hide any exception from try!
}
```

### Pitfall 4: Catching Fatal Exceptions
```csharp
// DON'T catch these unless you can truly handle them
// - OutOfMemoryException
// - StackOverflowException
// - AccessViolationException
```

## Key Takeaways 🎯

After this module, you should understand:
- ✅ What exceptions are and why we handle them
- ✅ try-catch-finally blocks
- ✅ Different exception types
- ✅ Multiple catch blocks
- ✅ Throwing and rethrowing exceptions
- ✅ Creating custom exceptions
- ✅ Best practices for exception handling
- ✅ Common patterns and pitfalls

## Practice Questions 🤔

1. What's the difference between `throw` and `throw ex`?
2. When would you use a finally block?
3. Why should you catch specific exceptions?
4. When should you create custom exceptions?
5. What's the problem with catching `Exception`?
6. How do exception filters work?
7. Why shouldn't you use exceptions for flow control?
8. What information does an exception contain?