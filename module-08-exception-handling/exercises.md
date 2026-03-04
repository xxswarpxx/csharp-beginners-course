# Module 08: Exception Handling - Exercises

## Exercise 1: Basic Exception Handling 🛡️
**Difficulty:** ⭐☆☆☆☆

Write a program that handles division by zero and invalid input.

**Requirements:**
1. Ask user for two numbers
2. Divide first by second
3. Handle:
   - DivideByZeroException
   - FormatException
4. Display appropriate error messages

**Example Output:```
Enter numerator: 10
Enter denominator: 0
Error: Cannot divide by zero!

Enter numerator: 10
Enter denominator: abc
Error: Invalid number format!

Enter numerator: 10
Enter denominator: 2
Result: 10 / 2 = 5
```

## Exercise 2: Array Bounds Checking 📊
**Difficulty:** ⭐☆☆☆☆

Create a program that safely accesses array elements.

**Requirements:**
1. Create array of 5 integers
2. Ask user for index to access
3. Handle IndexOutOfRangeException
4. Display value or error message

**Example Output:```
Array: [10, 20, 30, 40, 50]
Enter index (0-4): 2
Value at index 2: 30

Enter index: 10
Error: Index 10 is out of range (0-4)
```

## Exercise 3: File Reader with Exception Handling 📁
**Difficulty:** ⭐⭐☆☆☆

Read a file and handle file-related exceptions.

**Requirements:**
1. Ask user for filename
2. Try to read and display file contents
3. Handle:
   - FileNotFoundException
   - IOException
   - UnauthorizedAccessException
4. Use finally to close file

**Example Output:```
Enter filename: data.txt
File contents:
Line 1: Hello
Line 2: World
File closed successfully.

Enter filename: missing.txt
Error: File 'missing.txt' not found!

Enter filename: system.dll
Error: Access to file 'system.dll' is denied!
```

## Exercise 4: Bank Account with Custom Exception 🏦
**Difficulty:** ⭐⭐⭐☆☆

Create a BankAccount class with custom exceptions.

**Requirements:**
1. Create custom exceptions:
   - InsufficientFundsException
   - InvalidTransactionException
2. BankAccount methods:
   - Deposit(amount) - throws if amount <= 0
   - Withdraw(amount) - throws if insufficient funds
3. Demonstrate exception handling

**Example Output:```
Creating account with $1000
Depositing $500: Success, balance $1500
Depositing -$100: Error: Deposit amount must be positive!

Withdrawing $2000: Error: Insufficient funds! Balance: $1500, Attempted: $2000
Withdrawing $300: Success, balance $1200

Transaction history saved.
```

## Exercise 5: Multiple Catch Blocks 🎯
**Difficulty:** ⭐⭐☆☆☆

Process different types of input and handle multiple exceptions.

**Requirements:**
1. Ask user for:
   - Integer
   - Array index
   - Divisor
2. Perform array access and division
3. Handle:
   - FormatException
   - IndexOutOfRangeException
   - DivideByZeroException
   - Any other exception

**Example Output:```
Enter a number: 10
Enter array index: 2
Enter divisor: 0

Array[2] = 30
10 / 0 = Error: Cannot divide by zero!

Enter a number: abc
Error: Invalid number format!

Enter a number: 10
Enter array index: 10
Error: Index 10 is out of range (0-4)
```

## Exercise 6: Finally Block Demonstration 🔚
**Difficulty:** ⭐⭐☆☆☆

Demonstrate that finally always executes.

**Requirements:**
1. Create method that may throw exception
2. Use try-catch-finally
3. Show that finally executes in all cases:
   - No exception
   - Handled exception
   - Unhandled exception

**Example Output:```
Case 1: No exception
  Try block executing...
  Finally block executing...
  Program continues...

Case 2: Handled exception
  Try block executing...
  Exception caught!
  Finally block executing...
  Program continues...

Case 3: Unhandled exception
  Try block executing...
  Finally block executing...
  (Program crashes after finally)
```

## Exercise 7: Calculator with Exception Handling 🧮
**Difficulty:** ⭐⭐☆☆☆

Create a robust calculator that handles all errors.

**Requirements:**
1. Menu with operations (+, -, *, /)
2. Get two numbers from user
3. Handle:
   - FormatException
   - DivideByZeroException
   - OverflowException
   - InvalidOperationException
4. Allow user to continue after errors

**Example Output:```
Calculator Menu:
1. Add
2. Subtract
3. Multiply
4. Divide
5. Exit

Choice: 4
Enter first number: 10
Enter second number: 0
Error: Cannot divide by zero!

Choice: 1
Enter first number: 9999999999
Error: Number too large!

Choice: 5
Goodbye!
```

## Exercise 8: Nested Try-Catch 🪆
**Difficulty:** ⭐⭐⭐☆☆

Demonstrate nested exception handling.

**Requirements:**
1. Outer try-catch for general errors
2. Inner try-catch for specific operations
3. Show how exceptions bubble up
4. Log exceptions at each level

**Example Output:```
Outer try started...
  Inner try started...
    Attempting division...
    Error in inner: Cannot divide by zero
  Inner catch handled the error
  Continuing inner operations...
  Inner try completed
Outer try continuing...
Outer try completed
```

## Exercise 9: Exception Propagation 📤
**Difficulty:** ⭐⭐⭐☆☆

Show how exceptions propagate through method calls.

**Requirements:**
1. Method A calls Method B
2. Method B calls Method C
3. Method C throws exception
4. Handle at different levels
5. Show call stack

**Example Output:```
Method A started
  Method B started
    Method C started
    Method C throwing exception...
  Exception caught in Method B
  Rethrowing...
Exception caught in Method A

Stack Trace:
   at Method C()
   at Method B()
   at Method A()
```

## Exercise 10: Custom Exception with Data 🔢
**Difficulty:** ⭐⭐⭐☆☆

Create a custom exception that carries additional data.

**Requirements:**
1. Create `ValidationException` with:
   - Field name
   - Invalid value
   - Error code
2. Validate user input:
   - Name (not empty)
   - Age (18-100)
   - Email (contains @)
3. Throw ValidationException with details
4. Catch and display all information

**Example Output:```
Enter name: 
Error validating 'Name': Value cannot be empty (Error Code: VAL-001)

Enter age: 150
Error validating 'Age': Value 150 must be between 18 and 100 (Error Code: VAL-002)

Enter email: test@
Error validating 'Email': 'test@' must contain @ and . (Error Code: VAL-003)
```

## Exercise 11: Using Statement and IDisposable 🧹
**Difficulty:** ⭐⭐☆☆☆

Demonstrate proper resource cleanup with using statement.

**Requirements:**
1. Create custom class that implements IDisposable
2. Use try-catch-finally and using
3. Show both approaches
4. Ensure resources are always cleaned up

**Example Output:```
=== Using try-finally ===
Resource acquired
Working with resource...
Exception occurred!
Finally: Resource released

=== Using using statement ===
Resource acquired
Working with resource...
Exception occurred!
Resource automatically released (Dispose called)
```

## Exercise 12: Exception Filters (C# 6+) 🔍
**Difficulty:** ⭐⭐⭐☆☆

Use exception filters to handle specific conditions.

**Requirements:**
1. Create method that throws different exceptions
2. Use `when` keyword in catch
3. Handle based on exception properties
4. Demonstrate different filter conditions

**Example Output:```
Database operation attempted...
Connection string: "Server=localhost;Database=Test"
Error: Connection timeout (retrying...)
Retry 1: Attempting again...

Database operation attempted...
Connection string: null
Error: Invalid connection string - cannot retry
```

## Exercise 13: Retry Pattern 🔄
**Difficulty:** ⭐⭐⭐⭐☆

Implement a retry mechanism for transient failures.

**Requirements:**
1. Simulate unreliable operation
2. Retry up to 3 times on certain exceptions
3. Exponential backoff between retries
4. Log each attempt
5. Give up after max retries

**Example Output:```
Attempt 1: Operation failed (Timeout)
Waiting 1 second...
Attempt 2: Operation failed (Timeout)
Waiting 2 seconds...
Attempt 3: Operation failed (Timeout)
Waiting 4 seconds...
Maximum retries exceeded. Operation failed.
```

## Exercise 14: AggregateException Handling 📚
**Difficulty:** ⭐⭐⭐⭐☆

Handle multiple exceptions using AggregateException.

**Requirements:**
1. Use Parallel.For or Task.WhenAll
2. Multiple operations may fail
3. Catch AggregateException
4. Flatten and process individual exceptions
5. Display all errors

**Example Output:```
Processing multiple tasks...
Task 1 failed: Division by zero
Task 2 failed: Index out of range
Task 3 failed: File not found

Total exceptions: 3
Inner exceptions:
  1. DivideByZeroException
  2. IndexOutOfRangeException
  3. FileNotFoundException
```

## Exercise 15: Global Exception Handler 🌍
**Difficulty:** ⭐⭐⭐⭐☆

Implement a global exception handler for unhandled exceptions.

**Requirements:**
1. Set up AppDomain.UnhandledException
2. Log all unhandled exceptions
3. Display friendly message to user
4. Attempt to save application state
5. Gracefully shutdown

**Example Output:```
Application started...
Working...
Working...
Oops! Something went wrong:
Error: Null reference encountered

The application will now close.
A crash report has been saved to 'crash.log'
```

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I use try-catch blocks effectively?
- [ ] Do I understand multiple catch blocks?
- [ ] Can I use finally for cleanup?
- [ ] Do I know when to throw exceptions?
- [ ] Can I create custom exceptions?
- [ ] Do I understand exception propagation?
- [ ] Can I use the using statement?
- [ ] Do I know how to use exception filters?
- [ ] Can I implement retry logic?
- [ ] Do I understand AggregateException?
- [ ] Can I set up global exception handling?
- [ ] Do I know exception handling best practices?

## Reflection Questions 🤔

1. When should you catch an exception vs letting it propagate?
2. What's the difference between throw and throw ex?
3. Why is it bad to use exceptions for flow control?
4. How do you decide what exceptions to create?
5. What information should a custom exception include?
6. How do you test exception handling code?
7. When would you use exception filters?