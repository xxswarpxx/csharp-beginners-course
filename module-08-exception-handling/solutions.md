# Module 08: Exception Handling - Solutions

## Solution 1: Basic Exception Handling

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BASIC EXCEPTION HANDLING ===\n");

        while (true)
        {
            try
            {
                // Get input
                Console.Write("Enter numerator (or 'quit' to exit): ");
                string input1 = Console.ReadLine();
                if (input1.ToLower() == "quit") break;

                Console.Write("Enter denominator: ");
                string input2 = Console.ReadLine();

                // Parse numbers
                double numerator = double.Parse(input1);
                double denominator = double.Parse(input2);

                // Perform division
                double result = numerator / denominator;

                // Check for division by zero (double doesn't throw, but we can check)
                if (double.IsInfinity(result) || double.IsNaN(result))
                {
                    Console.WriteLine("Error: Cannot divide by zero!\n");
                }
                else
                {
                    Console.WriteLine($"Result: {numerator} / {denominator} = {result}\n");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid number format! Please enter numeric values.\n");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Number too large or too small!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}\n");
            }
        }
    }
}
```

## Solution 2: Array Bounds Checking

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ARRAY BOUNDS CHECKING ===\n");

        int[] numbers = { 10, 20, 30, 40, 50 };
        Console.WriteLine($"Array: [{string.Join(", ", numbers)}]");

        while (true)
        {
            try
            {
                Console.Write("\nEnter index (0-4) or -1 to exit: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int index))
                {
                    Console.WriteLine("Please enter a valid number!");
                    continue;
                }

                if (index == -1) break;

                // This will throw IndexOutOfRangeException if index is invalid
                int value = numbers[index];
                Console.WriteLine($"Value at index {index}: {value}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine($"Error: Index {input} is out of range (0-{numbers.Length - 1})");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid number format!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

        // Safe way without exceptions
        Console.WriteLine("\n--- Safe Access (without exceptions) ---");
        Console.Write("Enter index: ");
        if (int.TryParse(Console.ReadLine(), out int safeIndex))
        {
            if (safeIndex >= 0 && safeIndex < numbers.Length)
            {
                Console.WriteLine($"Value: {numbers[safeIndex]}");
            }
            else
            {
                Console.WriteLine("Index out of range");
            }
        }
    }
}
```

## Solution 3: File Reader with Exception Handling

```csharp
using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== FILE READER WITH EXCEPTION HANDLING ===\n");

        while (true)
        {
            Console.Write("Enter filename (or 'quit' to exit): ");
            string filename = Console.ReadLine();

            if (filename.ToLower() == "quit") break;

            ReadFileContents(filename);
            Console.WriteLine();
        }
    }

    static void ReadFileContents(string filename)
    {
        StreamReader reader = null;
        try
        {
            // Try to open and read the file
            reader = new StreamReader(filename);
            Console.WriteLine($"\nFile contents of '{filename}':");
            Console.WriteLine(new string('-', 40));

            string line;
            int lineNumber = 1;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine($"Line {lineNumber}: {line}");
                lineNumber++;
            }

            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Total lines: {lineNumber - 1}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Error: File '{filename}' not found!");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Error: Directory path not found!");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Error: Access to file '{filename}' is denied!");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"IO Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
        finally
        {
            // Always close the file
            if (reader != null)
            {
                reader.Close();
                Console.WriteLine("File closed.");
            }
        }
    }
}
```

## Solution 4: Bank Account with Custom Exception

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BANK ACCOUNT WITH CUSTOM EXCEPTIONS ===\n");

        try
        {
            BankAccount account = new BankAccount("Alice", 1000);
            Console.WriteLine($"Created account for {account.Owner} with balance {account.Balance:C}\n");

            // Test deposits
            Console.WriteLine("Testing deposits:");
            account.Deposit(500);
            Console.WriteLine($"Balance: {account.Balance:C}");

            try
            {
                account.Deposit(-100);
            }
            catch (InvalidTransactionException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // Test withdrawals
            Console.WriteLine("\nTesting withdrawals:");
            account.Withdraw(200);
            Console.WriteLine($"Balance: {account.Balance:C}");

            try
            {
                account.Withdraw(2000);
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"  Balance: {ex.Balance:C}, Attempted: {ex.Amount:C}");
            }

            // Successful withdrawal
            account.Withdraw(300);
            Console.WriteLine($"Balance: {account.Balance:C}");

            // Show transaction history
            account.DisplayTransactions();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}

// Custom exceptions
public class InsufficientFundsException : Exception
{
    public decimal Balance { get; }
    public decimal Amount { get; }

    public InsufficientFundsException(decimal balance, decimal amount)
        : base($"Insufficient funds! Balance: {balance:C}, Attempted: {amount:C}")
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

public class InvalidTransactionException : Exception
{
    public decimal Amount { get; }
    public string TransactionType { get; }

    public InvalidTransactionException(string transactionType, decimal amount, string message)
        : base(message)
    {
        TransactionType = transactionType;
        Amount = amount;
    }
}

// Bank account class
public class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }
    private List<Transaction> _transactions;

    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        Balance = 0;
        _transactions = new List<Transaction>();

        if (initialBalance > 0)
        {
            Deposit(initialBalance);
        }
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new InvalidTransactionException("Deposit", amount,
                $"Deposit amount must be positive. Attempted: {amount:C}");
        }

        Balance += amount;
        _transactions.Add(new Transaction(DateTime.Now, "Deposit", amount, Balance));
        Console.WriteLine($"Deposited {amount:C}. New balance: {Balance:C}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new InvalidTransactionException("Withdrawal", amount,
                $"Withdrawal amount must be positive. Attempted: {amount:C}");
        }

        if (amount > Balance)
        {
            throw new InsufficientFundsException(Balance, amount);
        }

        Balance -= amount;
        _transactions.Add(new Transaction(DateTime.Now, "Withdrawal", -amount, Balance));
        Console.WriteLine($"Withdrew {amount:C}. New balance: {Balance:C}");
    }

    public void DisplayTransactions()
    {
        Console.WriteLine("\nTransaction History:");
        Console.WriteLine(new string('-', 50));
        foreach (var t in _transactions)
        {
            Console.WriteLine($"{t.Date:yyyy-MM-dd HH:mm} - {t.Type,-10}: {t.Amount,10:C} (Balance: {t.BalanceAfter,10:C})");
        }
    }

    private class Transaction
    {
        public DateTime Date { get; }
        public string Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }

        public Transaction(DateTime date, string type, decimal amount, decimal balanceAfter)
        {
            Date = date;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
        }
    }
}
```

## Solution 5: Multiple Catch Blocks

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MULTIPLE CATCH BLOCKS ===\n");

        int[] numbers = { 10, 20, 30, 40, 50 };

        while (true)
        {
            try
            {
                Console.Write("\nEnter a number (or 'quit'): ");
                string input1 = Console.ReadLine();
                if (input1.ToLower() == "quit") break;

                Console.Write("Enter array index (0-4): ");
                string input2 = Console.ReadLine();

                Console.Write("Enter divisor: ");
                string input3 = Console.ReadLine();

                // Parse inputs
                int number = int.Parse(input1);
                int index = int.Parse(input2);
                int divisor = int.Parse(input3);

                // Perform operations
                int arrayValue = numbers[index];
                int divisionResult = number / divisor;

                Console.WriteLine($"\nResults:");
                Console.WriteLine($"Array[{index}] = {arrayValue}");
                Console.WriteLine($"{number} / {divisor} = {divisionResult}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format Error: {ex.Message}");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Index Error: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Math Error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Overflow Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.GetType().Name} - {ex.Message}");
            }
        }

        // Demonstrate catch order importance
        Console.WriteLine("\n=== CATCH ORDER DEMO ===");
        Console.WriteLine("Specific exceptions must come before general ones");
        Console.WriteLine("Correct order:");
        Console.WriteLine("  catch (DivideByZeroException)  // Specific first");
        Console.WriteLine("  catch (Exception)              // General last");
    }
}
```

## Solution 6: Finally Block Demonstration

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== FINALLY BLOCK DEMONSTRATION ===\n");

        // Case 1: No exception
        Console.WriteLine("Case 1: No exception");
        DemonstrateFinally(false, false);
        Console.WriteLine();

        // Case 2: Handled exception
        Console.WriteLine("Case 2: Handled exception");
        DemonstrateFinally(true, true);
        Console.WriteLine();

        // Case 3: Unhandled exception
        Console.WriteLine("Case 3: Unhandled exception");
        try
        {
            DemonstrateFinally(true, false);
        }
        catch
        {
            Console.WriteLine("Exception caught in Main (program continues)");
        }

        // Case 4: Exception in finally
        Console.WriteLine("\nCase 4: Exception in finally (BAD PRACTICE!)");
        DemonstrateFinallyWithExceptionInFinally();
    }

    static void DemonstrateFinally(bool throwException, bool catchException)
    {
        Console.WriteLine("  Entering method");

        try
        {
            Console.WriteLine("    Inside try block - starting work");

            if (throwException)
            {
                Console.WriteLine("    Throwing exception...");
                throw new InvalidOperationException("Something went wrong!");
            }

            Console.WriteLine("    Work completed successfully");
        }
        catch (Exception ex) when (catchException)
        {
            Console.WriteLine($"    Catch block: Caught exception - {ex.Message}");
            // Handle but don't rethrow
        }
        finally
        {
            Console.WriteLine("    FINALLY block - This ALWAYS executes!");
            Console.WriteLine("    Cleaning up resources...");
        }

        Console.WriteLine("  Exiting method (after try-catch-finally)");
    }

    static void DemonstrateFinallyWithExceptionInFinally()
    {
        try
        {
            Console.WriteLine("    Inside try block");
            Console.WriteLine("    No exception here");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"    Catch: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("    Finally block executing...");
            Console.WriteLine("    Throwing exception in finally!");
            throw new Exception("Exception from finally"); // BAD PRACTICE!
        }
    }
}
```

## Solution 7: Calculator with Exception Handling

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ROBUST CALCULATOR ===\n");

        while (true)
        {
            try
            {
                DisplayMenu();
                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                if (choice == "5") break;

                if (!IsValidChoice(choice))
                {
                    Console.WriteLine("Invalid choice! Please enter 1-5.\n");
                    continue;
                }

                Console.Write("Enter first number: ");
                double num1 = ReadNumber();

                Console.Write("Enter second number: ");
                double num2 = ReadNumber();

                double result = PerformOperation(choice, num1, num2);
                Console.WriteLine($"Result: {GetOperationSymbol(choice)} {num1} {GetOperationSymbol(choice)} {num2} = {result}\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid number format!\n");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Number too large or too small!\n");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}\n");
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Calculator Menu:");
        Console.WriteLine("1. Add");
        Console.WriteLine("2. Subtract");
        Console.WriteLine("3. Multiply");
        Console.WriteLine("4. Divide");
        Console.WriteLine("5. Exit");
    }

    static bool IsValidChoice(string choice)
    {
        return choice == "1" || choice == "2" || choice == "3" || choice == "4" || choice == "5";
    }

    static double ReadNumber()
    {
        string input = Console.ReadLine();
        return double.Parse(input); // May throw FormatException or OverflowException
    }

    static string GetOperationSymbol(string choice)
    {
        return choice switch
        {
            "1" => "+",
            "2" => "-",
            "3" => "*",
            "4" => "/",
            _ => "?"
        };
    }

    static double PerformOperation(string choice, double a, double b)
    {
        return choice switch
        {
            "1" => a + b,
            "2" => a - b,
            "3" => a * b,
            "4" when b != 0 => a / b,
            "4" => throw new DivideByZeroException(),
            _ => throw new InvalidOperationException("Invalid operation")
        };
    }
}
```

## Solution 8: Nested Try-Catch

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== NESTED TRY-CATCH ===\n");

        // Demonstrate nested try-catch
        NestedTryCatchDemo();

        Console.WriteLine("\n=== Exception Propagation Demo ===");
        ExceptionPropagationDemo();
    }

    static void NestedTryCatchDemo()
    {
        Console.WriteLine("Outer try started");

        try
        {
            Console.WriteLine("  Outer try: Doing some work...");

            // Inner try-catch
            try
            {
                Console.WriteLine("    Inner try: Attempting risky operation...");
                
                Console.Write("    Enter a number: ");
                string input = Console.ReadLine();
                int number = int.Parse(input);

                Console.WriteLine($"    You entered: {number}");
                Console.WriteLine("    Inner try completed successfully");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"    Inner catch: Format error - {ex.Message}");
                Console.WriteLine("    Inner catch: Handling the error locally");
                // Handle and continue
            }
            catch (Exception ex)
            {
                Console.WriteLine($"    Inner catch: Unexpected error - {ex.Message}");
                throw; // Rethrow to outer
            }
            finally
            {
                Console.WriteLine("    Inner finally: Cleaning up inner resources");
            }

            Console.WriteLine("  Outer try: Continuing after inner block");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Outer catch: Caught exception - {ex.Message}");
        }
        finally
        {
            Console.WriteLine("  Outer finally: Cleaning up outer resources");
        }

        Console.WriteLine("Outer try completed");
    }

    static void ExceptionPropagationDemo()
    {
        try
        {
            Level1();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Main caught: {ex.Message}");
            Console.WriteLine("Stack Trace:");
            Console.WriteLine(ex.StackTrace);
        }
    }

    static void Level1()
    {
        Console.WriteLine("  Level1 started");
        try
        {
            Level2();
        }
        catch (Exception)
        {
            Console.WriteLine("  Level1 caught exception, rethrowing...");
            throw;
        }
        finally
        {
            Console.WriteLine("  Level1 finally");
        }
    }

    static void Level2()
    {
        Console.WriteLine("    Level2 started");
        try
        {
            Level3();
        }
        catch (Exception)
        {
            Console.WriteLine("    Level2 caught exception, rethrowing...");
            throw;
        }
        finally
        {
            Console.WriteLine("    Level2 finally");
        }
    }

    static void Level3()
    {
        Console.WriteLine("      Level3 started");
        Console.WriteLine("      Throwing exception...");
        throw new InvalidOperationException("Something went wrong in Level3");
    }
}
```

## Solution 9: Exception Propagation

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EXCEPTION PROPAGATION ===\n");

        // Demonstrate exception propagation
        try
        {
            MethodA();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nException caught in Main:");
            Console.WriteLine($"  Type: {ex.GetType().Name}");
            Console.WriteLine($"  Message: {ex.Message}");
            Console.WriteLine($"\nStack Trace:");
            Console.WriteLine(ex.StackTrace);
        }

        Console.WriteLine("\n=== Propagation with Rethrow ===");
        DemonstrateRethrow();
    }

    static void MethodA()
    {
        Console.WriteLine("Method A started");
        try
        {
            MethodB();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Method A caught: {ex.Message}");
            Console.WriteLine("Method A rethrowing...");
            throw; // Preserves stack trace
        }
        finally
        {
            Console.WriteLine("Method A finally");
        }
    }

    static void MethodB()
    {
        Console.WriteLine("  Method B started");
        try
        {
            MethodC();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Method B caught: {ex.Message}");
            Console.WriteLine("  Method B rethrowing...");
            throw;
        }
        finally
        {
            Console.WriteLine("  Method B finally");
        }
    }

    static void MethodC()
    {
        Console.WriteLine("    Method C started");
        Console.WriteLine("    Method C throwing exception...");
        throw new InvalidOperationException("Error in Method C");
    }

    static void DemonstrateRethrow()
    {
        Console.WriteLine("\nthrow vs throw ex comparison:");

        // throw (preserves stack trace)
        try
        {
            try
            {
                ThrowWithPreserve();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nUsing 'throw' (preserves stack trace):");
                Console.WriteLine($"Stack trace starts at original method:");
                Console.WriteLine(ex.StackTrace);
            }

            // throw ex (resets stack trace)
            try
            {
                ThrowWithReset();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nUsing 'throw ex' (resets stack trace):");
                Console.WriteLine($"Stack trace starts at catch block:");
                Console.WriteLine(ex.StackTrace);
            }
        }
        catch { }
    }

    static void ThrowWithPreserve()
    {
        try
        {
            throw new Exception("Original exception");
        }
        catch
        {
            Console.WriteLine("  Inner catch in ThrowWithPreserve");
            throw; // Preserves original stack trace
        }
    }

    static void ThrowWithReset()
    {
        try
        {
            throw new Exception("Original exception");
        }
        catch (Exception ex)
        {
            Console.WriteLine("  Inner catch in ThrowWithReset");
            throw ex; // Resets stack trace to this point
        }
    }
}
```

## Solution 10: Custom Exception with Data

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== CUSTOM EXCEPTION WITH DATA ===\n");

        while (true)
        {
            try
            {
                Console.WriteLine("Enter user information (or 'quit' to exit):");

                Console.Write("Name: ");
                string name = Console.ReadLine();
                if (name.ToLower() == "quit") break;

                Console.Write("Age: ");
                string ageInput = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                // Validate input
                ValidateUserInput(name, ageInput, email);

                // If we get here, all validation passed
                int age = int.Parse(ageInput);
                Console.WriteLine($"\nUser created successfully:");
                Console.WriteLine($"  Name: {name}");
                Console.WriteLine($"  Age: {age}");
                Console.WriteLine($"  Email: {email}\n");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"\nValidation Error:");
                Console.WriteLine($"  Field: {ex.FieldName}");
                Console.WriteLine($"  Value: {ex.InvalidValue}");
                Console.WriteLine($"  Message: {ex.Message}");
                Console.WriteLine($"  Error Code: {ex.ErrorCode}\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid age format!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}\n");
            }
        }
    }

    static void ValidateUserInput(string name, string ageInput, string email)
    {
        // Validate name
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("Name", name, "Name cannot be empty", "VAL-001");
        }

        // Validate age
        if (!int.TryParse(ageInput, out int age))
        {
            throw new ValidationException("Age", ageInput, "Age must be a number", "VAL-002");
        }

        if (age < 18 || age > 100)
        {
            throw new ValidationException("Age", age, $"Age {age} must be between 18 and 100", "VAL-003");
        }

        // Validate email
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException("Email", email, "Email cannot be empty", "VAL-004");
        }

        if (!email.Contains("@") || !email.Contains("."))
        {
            throw new ValidationException("Email", email, "Email must contain @ and .", "VAL-005");
        }

        int atIndex = email.IndexOf('@');
        int dotIndex = email.LastIndexOf('.');
        
        if (atIndex < 1 || dotIndex <= atIndex + 1 || dotIndex == email.Length - 1)
        {
            throw new ValidationException("Email", email, "Invalid email format", "VAL-006");
        }
    }
}

// Custom exception with additional data
public class ValidationException : Exception
{
    public string FieldName { get; }
    public object InvalidValue { get; }
    public string ErrorCode { get; }

    public ValidationException(string fieldName, object invalidValue, string message, string errorCode)
        : base(message)
    {
        FieldName = fieldName;
        InvalidValue = invalidValue;
        ErrorCode = errorCode;

        // Add data to the Data dictionary
        Data["FieldName"] = fieldName;
        Data["InvalidValue"] = invalidValue;
        Data["ErrorCode"] = errorCode;
        Data["Timestamp"] = DateTime.Now;
    }

    public ValidationException(string fieldName, object invalidValue, string message, string errorCode, Exception inner)
        : base(message, inner)
    {
        FieldName = fieldName;
        InvalidValue = invalidValue;
        ErrorCode = errorCode;
    }

    public override string ToString()
    {
        return $"{base.ToString()}\nField: {FieldName}, Value: {InvalidValue}, Code: {ErrorCode}";
    }
}
```


## Solution 11: Using Statement and IDisposable


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== USING STATEMENT AND IDISPOSABLE ===\n");

        // Method 1: Traditional try-finally
        Console.WriteLine("1. Using try-finally:");
        TryFinallyDemo();

        Console.WriteLine("\n2. Using using statement:");
        UsingStatementDemo();

        Console.WriteLine("\n3. Using statement with exception:");
        UsingStatementWithExceptionDemo();

        Console.WriteLine("\n4. Multiple resources with using:");
        MultipleResourcesDemo();
    }

    static void TryFinallyDemo()
    {
        Resource resource = null;
        try
        {
            resource = new Resource("Database Connection");
            resource.Work();
            
            // Simulate exception
            if (DateTime.Now.Second % 2 == 0)
            {
                throw new InvalidOperationException("Simulated error");
            }
            
            resource.Work();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Caught: {ex.Message}");
        }
        finally
        {
            if (resource != null)
            {
                resource.Dispose();
            }
        }
    }

    static void UsingStatementDemo()
    {
        // Resource is automatically disposed at the end of the using block
        using (Resource resource = new Resource("File Handle"))
        {
            resource.Work();
            resource.Work();
        } // Dispose called automatically here

        Console.WriteLine("  Resource automatically disposed");
    }

    static void UsingStatementWithExceptionDemo()
    {
        try
        {
            using (Resource resource = new Resource("Network Connection"))
            {
                resource.Work();
                throw new InvalidOperationException("Network error");
                resource.Work(); // This won't execute
            } // Dispose still called here!
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Caught: {ex.Message}");
        }
    }

    static void MultipleResourcesDemo()
    {
        // Using multiple resources with nested using statements
        using (Resource r1 = new Resource("Resource 1"))
        {
            using (Resource r2 = new Resource("Resource 2"))
            {
                using (Resource r3 = new Resource("Resource 3"))
                {
                    Console.WriteLine("  Working with multiple resources");
                    r1.Work();
                    r2.Work();
                    r3.Work();
                } // r3 disposed
            } // r2 disposed
        } // r1 disposed

        // C# 8.0+ using declarations (cleaner)
        Console.WriteLine("\n  C# 8.0+ using declarations:");
        using Resource res1 = new Resource("Resource A");
        using Resource res2 = new Resource("Resource B");
        
        res1.Work();
        res2.Work();
        
        // Automatically disposed at end of scope
    }
}

// Custom resource that implements IDisposable
public class Resource : IDisposable
{
    private string _name;
    private bool _disposed = false;

    public Resource(string name)
    {
        _name = name;
        Console.WriteLine($"  Resource '{_name}' acquired");
    }

    public void Work()
    {
        CheckDisposed();
        Console.WriteLine($"  Working with '{_name}'...");
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            Console.WriteLine($"  Resource '{_name}' disposed");
            _disposed = true;
            
            // Free unmanaged resources here
            // Suppress finalization
            GC.SuppressFinalize(this);
        }
    }

    private void CheckDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(_name, "Cannot use disposed resource");
        }
    }

    // Finalizer (for safety, in case Dispose wasn't called)
    ~Resource()
    {
        Console.WriteLine($"  Finalizer called for '{_name}'");
        Dispose();
    }
}
```


## Solution 12: Exception Filters (C# 6+)


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EXCEPTION FILTERS (C# 6+) ===\n");

        // Demo 1: Filter by exception type and properties
        Console.WriteLine("1. Filtering by exception properties:");
        DemonstrateExceptionFilters();

        // Demo 2: Filter with when clause
        Console.WriteLine("\n2. Filter with when clause:");
        DemonstrateWhenClause();

        // Demo 3: Logging with filters
        Console.WriteLine("\n3. Logging with filters:");
        DemonstrateLoggingWithFilters();

        // Demo 4: Multiple filters
        Console.WriteLine("\n4. Multiple filters:");
        DemonstrateMultipleFilters();
    }

    static void DemonstrateExceptionFilters()
    {
        for (int i = 1; i <= 5; i++)
        {
            try
            {
                Console.WriteLine($"\nAttempt {i}:");
                PerformDatabaseOperation(i);
            }
            catch (DatabaseException ex) when (ex.IsTransient)
            {
                Console.WriteLine($"  Transient error (retryable): {ex.Message}");
                // Could retry here
            }
            catch (DatabaseException ex) when (ex.ErrorCode == 1205) // Deadlock
            {
                Console.WriteLine($"  Deadlock detected: {ex.Message}");
                // Handle deadlock specifically
            }
            catch (DatabaseException ex) when (ex.ErrorCode == -2) // Timeout
            {
                Console.WriteLine($"  Timeout error: {ex.Message}");
                // Handle timeout
            }
            catch (DatabaseException ex)
            {
                Console.WriteLine($"  Non-transient database error: {ex.Message}");
            }
        }
    }

    static void DemonstrateWhenClause()
    {
        string[] inputs = { "123", "abc", "456", "0", "999" };

        foreach (string input in inputs)
        {
            try
            {
                Console.WriteLine($"\nProcessing '{input}':");
                ProcessInput(input);
            }
            catch (ArgumentException ex) when (ex.ParamName == "number" && ex.Message.Contains("zero"))
            {
                Console.WriteLine($"  Zero is not allowed");
            }
            catch (ArgumentException ex) when (ex.ParamName == "number")
            {
                Console.WriteLine($"  Number error: {ex.Message}");
            }
            catch (FormatException ex) when (input.Length > 3)
            {
                Console.WriteLine($"  Format error (long input): {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"  Format error: {ex.Message}");
            }
        }
    }

    static void DemonstrateLoggingWithFilters()
    {
        // Filters can have side effects (like logging)
        for (int i = 0; i < 3; i++)
        {
            try
            {
                Console.WriteLine($"\nOperation {i + 1}:");
                PerformRiskyOperation(i);
            }
            catch (Exception ex) when (LogException(ex))
            {
                // This catch will never execute because LogException returns false
                Console.WriteLine("This won't be printed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Caught: {ex.Message}");
            }
        }
    }

    static void DemonstrateMultipleFilters()
    {
        HttpRequest[] requests = {
            new HttpRequest { Url = "https://api.example.com", Timeout = 30, RetryCount = 0 },
            new HttpRequest { Url = "https://api.example.com", Timeout = 5, RetryCount = 0 },
            new HttpRequest { Url = "invalid-url", Timeout = 30, RetryCount = 2 }
        };

        foreach (var request in requests)
        {
            try
            {
                Console.WriteLine($"\nRequest to {request.Url}:");
                MakeHttpRequest(request);
            }
            catch (HttpException ex) when (ex.StatusCode >= 500 && ex.StatusCode < 600)
            {
                Console.WriteLine($"  Server error {ex.StatusCode}: {ex.Message}");
                if (request.RetryCount < 3)
                {
                    Console.WriteLine($"  Retrying... (attempt {request.RetryCount + 1})");
                }
            }
            catch (HttpException ex) when (ex.StatusCode == 404)
            {
                Console.WriteLine($"  Resource not found: {ex.Message}");
            }
            catch (HttpException ex) when (ex.StatusCode == 408 || ex.Message.Contains("timeout"))
            {
                Console.WriteLine($"  Timeout: {ex.Message}");
            }
            catch (HttpException ex) when (ex.StatusCode >= 400)
            {
                Console.WriteLine($"  Client error {ex.StatusCode}: {ex.Message}");
            }
        }
    }

    static void PerformDatabaseOperation(int attempt)
    {
        Random rand = new Random();
        int errorCode = rand.Next(1, 5);

        switch (errorCode)
        {
            case 1:
                throw new DatabaseException("Connection timeout", -2, true);
            case 2:
                throw new DatabaseException("Deadlock detected", 1205, false);
            case 3:
                throw new DatabaseException("Constraint violation", 2627, false);
            case 4:
                throw new DatabaseException("Network error", 10054, true);
        }
    }

    static void ProcessInput(string input)
    {
        if (input == "0")
        {
            throw new ArgumentException("Value cannot be zero", "number");
        }

        if (input == "999")
        {
            throw new ArgumentOutOfRangeException("number", "Number too large");
        }

        int number = int.Parse(input);
        Console.WriteLine($"  Parsed number: {number}");
    }

    static void PerformRiskyOperation(int operation)
    {
        try
        {
            if (operation == 0)
                throw new InvalidOperationException("Invalid operation");
            else if (operation == 1)
                throw new AccessViolationException("Access violation");
            else
                Console.WriteLine("  Operation successful");
        }
        catch (Exception) when (LogExceptionForFilter())
        {
            // This catch will never execute because filter returns false
        }
    }

    static bool LogException(Exception ex)
    {
        Console.WriteLine($"  [LOG] Exception: {ex.GetType().Name} - {ex.Message}");
        return false; // Filter returns false, so this catch won't execute
    }

    static bool LogExceptionForFilter()
    {
        Console.WriteLine($"  [FILTER] Logging exception...");
        return false;
    }

    static void MakeHttpRequest(HttpRequest request)
    {
        Random rand = new Random();
        int statusCode = rand.Next(200, 600);

        if (statusCode >= 400)
        {
            throw new HttpException($"HTTP error {statusCode}", statusCode);
        }

        if (request.Timeout < 10)
        {
            throw new HttpException("Request timeout", 408);
        }

        if (!Uri.IsWellFormedUriString(request.Url, UriKind.Absolute))
        {
            throw new HttpException("Invalid URL", 400);
        }

        Console.WriteLine("  Request successful");
    }
}

// Custom exceptions
public class DatabaseException : Exception
{
    public int ErrorCode { get; }
    public bool IsTransient { get; }

    public DatabaseException(string message, int errorCode, bool isTransient) : base(message)
    {
        ErrorCode = errorCode;
        IsTransient = isTransient;
    }
}

public class HttpException : Exception
{
    public int StatusCode { get; }

    public HttpException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class HttpRequest
{
    public string Url { get; set; }
    public int Timeout { get; set; }
    public int RetryCount { get; set; }
}
```


## Solution 13: Retry Pattern


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RETRY PATTERN ===\n");

        // Demo 1: Basic retry
        Console.WriteLine("1. Basic retry (transient failure):");
        var retryHandler = new RetryHandler(maxRetries: 3, initialDelayMs: 1000);
        
        try
        {
            int result = retryHandler.Execute(UnreliableOperation);
            Console.WriteLine($"  Operation succeeded with result: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  All retries failed: {ex.Message}");
        }

        // Demo 2: Retry with different operation
        Console.WriteLine("\n2. Retry with always failing operation:");
        try
        {
            string result = retryHandler.Execute(AlwaysFailingOperation);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Final error: {ex.Message}");
        }

        // Demo 3: Custom retry condition
        Console.WriteLine("\n3. Custom retry condition (only on certain exceptions):");
        var customRetry = new RetryHandler(
            maxRetries: 3, 
            initialDelayMs: 500,
            shouldRetry: ex => ex is TimeoutException || ex is TemporaryFailureException
        );

        try
        {
            customRetry.Execute(OperationWithDifferentExceptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Final: {ex.Message}");
        }

        // Demo 4: Exponential backoff
        Console.WriteLine("\n4. Exponential backoff demo:");
        var backoffRetry = new RetryHandler(
            maxRetries: 5,
            initialDelayMs: 100,
            useExponentialBackoff: true
        );

        try
        {
            backoffRetry.Execute(UnreliableOperation);
        }
        catch { }
    }

    static int UnreliableOperation()
    {
        Random rand = new Random();
        int value = rand.Next(1, 10);

        if (value <= 7) // 70% chance of failure
        {
            Console.WriteLine($"  [Operation] Failed (value: {value})");
            throw new TimeoutException("Operation timed out");
        }

        Console.WriteLine($"  [Operation] Succeeded with value: {value}");
        return value * 10;
    }

    static string AlwaysFailingOperation()
    {
        Console.WriteLine("  [Operation] Failed with database error");
        throw new DatabaseException("Connection lost", 10054, true);
    }

    static int OperationWithDifferentExceptions()
    {
        Random rand = new Random();
        int choice = rand.Next(1, 5);

        switch (choice)
        {
            case 1:
                Console.WriteLine("  [Operation] Timeout (retryable)");
                throw new TimeoutException("Timeout");
            case 2:
                Console.WriteLine("  [Operation] Temporary failure (retryable)");
                throw new TemporaryFailureException("Temporary issue");
            case 3:
                Console.WriteLine("  [Operation] Invalid data (non-retryable)");
                throw new InvalidDataException("Invalid data");
            default:
                Console.WriteLine("  [Operation] Success!");
                return 42;
        }
    }
}

// Retry handler class
public class RetryHandler
{
    private readonly int _maxRetries;
    private readonly int _initialDelayMs;
    private readonly bool _useExponentialBackoff;
    private readonly Func<Exception, bool> _shouldRetry;

    public RetryHandler(int maxRetries, int initialDelayMs, bool useExponentialBackoff = false)
        : this(maxRetries, initialDelayMs, useExponentialBackoff, ex => true)
    {
    }

    public RetryHandler(int maxRetries, int initialDelayMs, bool useExponentialBackoff, Func<Exception, bool> shouldRetry)
    {
        _maxRetries = maxRetries;
        _initialDelayMs = initialDelayMs;
        _useExponentialBackoff = useExponentialBackoff;
        _shouldRetry = shouldRetry;
    }

    public T Execute<T>(Func<T> operation)
    {
        int retryCount = 0;
        List<Exception> exceptions = new List<Exception>();

        while (retryCount < _maxRetries)
        {
            try
            {
                return operation();
            }
            catch (Exception ex) when (_shouldRetry(ex))
            {
                retryCount++;
                exceptions.Add(ex);

                if (retryCount >= _maxRetries)
                {
                    Console.WriteLine($"  Max retries ({_maxRetries}) exceeded");
                    throw new AggregateException($"Operation failed after {retryCount} attempts", exceptions);
                }

                int delayMs = CalculateDelay(retryCount);
                Console.WriteLine($"  Attempt {retryCount} failed. Retrying in {delayMs}ms...");
                Thread.Sleep(delayMs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Non-retryable exception: {ex.Message}");
                throw;
            }
        }

        throw new InvalidOperationException("Should not reach here");
    }

    private int CalculateDelay(int retryCount)
    {
        if (!_useExponentialBackoff)
        {
            return _initialDelayMs;
        }

        // Exponential backoff: 2^(retryCount-1) * initialDelay
        return (int)(_initialDelayMs * Math.Pow(2, retryCount - 1));
    }
}

// Custom exceptions for demo
public class TemporaryFailureException : Exception
{
    public TemporaryFailureException(string message) : base(message) { }
}

public class DatabaseException : Exception
{
    public int ErrorCode { get; }
    public bool IsTransient { get; }

    public DatabaseException(string message, int errorCode, bool isTransient) : base(message)
    {
        ErrorCode = errorCode;
        IsTransient = isTransient;
    }
}
```


## Solution 14: AggregateException Handling


```csharp
using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== AGGREGATEEXCEPTION HANDLING ===\n");

        // Demo 1: Multiple tasks with exceptions
        Console.WriteLine("1. Multiple tasks with exceptions:");
        HandleMultipleTaskExceptions();

        // Demo 2: Flatten nested AggregateExceptions
        Console.WriteLine("\n2. Flatten nested AggregateExceptions:");
        HandleNestedAggregateExceptions();

        // Demo 3: Handle specific inner exceptions
        Console.WriteLine("\n3. Handle specific inner exceptions:");
        HandleSpecificExceptions();

        // Demo 4: Parallel.For with exceptions
        Console.WriteLine("\n4. Parallel.For with exceptions:");
        HandleParallelForExceptions();
    }

    static void HandleMultipleTaskExceptions()
    {
        try
        {
            Task[] tasks = new Task[3];

            tasks[0] = Task.Run(() =>
            {
                throw new InvalidOperationException("Task 1 failed");
            });

            tasks[1] = Task.Run(() =>
            {
                throw new AccessViolationException("Task 2 failed");
            });

            tasks[2] = Task.Run(() =>
            {
                throw new ArgumentException("Task 3 failed");
            });

            Task.WaitAll(tasks); // Throws AggregateException
        }
        catch (AggregateException agEx)
        {
            Console.WriteLine($"AggregateException caught with {agEx.InnerExceptions.Count} inner exceptions:");

            foreach (var innerEx in agEx.InnerExceptions)
            {
                Console.WriteLine($"  - {innerEx.GetType().Name}: {innerEx.Message}");
            }

            // Handle each type differently
            agEx.Handle(ex =>
            {
                if (ex is InvalidOperationException)
                {
                    Console.WriteLine($"  Handling InvalidOperationException: {ex.Message}");
                    return true; // Mark as handled
                }
                if (ex is ArgumentException)
                {
                    Console.WriteLine($"  Handling ArgumentException: {ex.Message}");
                    return true; // Mark as handled
                }
                // Don't handle AccessViolationException
                return false;
            });
        }
    }

    static void HandleNestedAggregateExceptions()
    {
        try
        {
            Task outerTask = Task.Run(() =>
            {
                Task innerTask = Task.Run(() =>
                {
                    throw new InvalidDataException("Inner task failed");
                });

                Task.WaitAll(innerTask); // This will throw AggregateException
            });

            outerTask.Wait();
        }
        catch (AggregateException agEx)
        {
            Console.WriteLine("Before flattening:");
            Console.WriteLine($"  Outer exception type: {agEx.GetType().Name}");
            Console.WriteLine($"  Number of inner exceptions: {agEx.InnerExceptions.Count}");

            // Flatten nested AggregateExceptions
            var flattened = agEx.Flatten();
            
            Console.WriteLine("\nAfter flattening:");
            Console.WriteLine($"  Flattened exception type: {flattened.GetType().Name}");
            Console.WriteLine($"  Number of inner exceptions: {flattened.InnerExceptions.Count}");

            foreach (var ex in flattened.InnerExceptions)
            {
                Console.WriteLine($"  - {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    static void HandleSpecificExceptions()
    {
        try
        {
            Parallel.Invoke(
                () => throw new DivideByZeroException("Division by zero"),
                () => throw new IndexOutOfRangeException("Index out of range"),
                () => throw new FileNotFoundException("File not found"),
                () => throw new UnauthorizedAccessException("Access denied")
            );
        }
        catch (AggregateException agEx)
        {
            Console.WriteLine("Handling specific exceptions:");

            foreach (var ex in agEx.InnerExceptions)
            {
                switch (ex)
                {
                    case DivideByZeroException dbz:
                        Console.WriteLine($"  Math error: {dbz.Message}");
                        break;
                    case IndexOutOfRangeException ior:
                        Console.WriteLine($"  Array error: {ior.Message}");
                        break;
                    case FileNotFoundException fnf:
                        Console.WriteLine($"  File error: {fnf.Message}");
                        break;
                    default:
                        Console.WriteLine($"  Other error: {ex.GetType().Name} - {ex.Message}");
                        break;
                }
            }

            // Alternative: using Handle method
            bool allHandled = agEx.Handle(ex =>
            {
                if (ex is UnauthorizedAccessException)
                {
                    Console.WriteLine($"  Special handling for {ex.Message}");
                    return true;
                }
                return false; // Don't handle others
            });

            if (!allHandled)
            {
                Console.WriteLine("  Some exceptions were not handled");
            }
        }
    }

    static void HandleParallelForExceptions()
    {
        try
        {
            var options = new ParallelOptions { MaxDegreeOfParallelism = 4 };
            
            Parallel.For(0, 10, options, i =>
            {
                Console.WriteLine($"  Processing item {i}");

                if (i % 3 == 0)
                {
                    throw new InvalidOperationException($"Error processing item {i}");
                }

                if (i % 4 == 0)
                {
                    throw new TimeoutException($"Timeout on item {i}");
                }

                Thread.Sleep(100); // Simulate work
            });
        }
        catch (AggregateException agEx)
        {
            Console.WriteLine($"\nParallel.For caught {agEx.InnerExceptions.Count} exceptions:");

            // Group by exception type
            var grouped = agEx.InnerExceptions
                .GroupBy(ex => ex.GetType().Name)
                .Select(g => new { Type = g.Key, Count = g.Count() });

            foreach (var group in grouped)
            {
                Console.WriteLine($"  {group.Type}: {group.Count} occurrence(s)");
            }

            // Find all exceptions from specific indices
            var invalidOpExceptions = agEx.InnerExceptions
                .OfType<InvalidOperationException>()
                .ToList();

            Console.WriteLine($"\nInvalidOperationException count: {invalidOpExceptions.Count}");
        }
    }
}

// Extension methods for AggregateException
public static class AggregateExceptionExtensions
{
    public static IEnumerable<T> GetExceptions<T>(this AggregateException agEx) where T : Exception
    {
        return agEx.InnerExceptions.OfType<T>();
    }

    public static bool HasExceptionType<T>(this AggregateException agEx) where T : Exception
    {
        return agEx.InnerExceptions.Any(ex => ex is T);
    }

    public static void LogAllExceptions(this AggregateException agEx)
    {
        Console.WriteLine($"AggregateException with {agEx.InnerExceptions.Count} inner exceptions:");
        foreach (var ex in agEx.Flatten().InnerExceptions)
        {
            Console.WriteLine($"  [{ex.GetType().Name}] {ex.Message}");
        }
    }
}
```

## Solution 15: Global Exception Handler


```csharp
using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GLOBAL EXCEPTION HANDLER ===\n");

        // Set up global exception handlers
        SetupGlobalExceptionHandlers();

        Console.WriteLine("Application started. Press any key to trigger different exceptions...");
        Console.ReadKey();

        // Demonstrate different exceptions
        DemonstrateExceptions();

        Console.WriteLine("\nApplication continuing... (press any key to exit)");
        Console.ReadKey();
    }

    static void SetupGlobalExceptionHandlers()
    {
        // Handle UI thread exceptions (Windows Forms/WPF)
        Application.ThreadException += (sender, args) =>
        {
            HandleException("Thread Exception", args.Exception);
        };

        // Handle non-UI thread exceptions
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            var exception = args.ExceptionObject as Exception;
            HandleException("Unhandled Domain Exception", exception, args.IsTerminating);

            // In a real app, you might want to log and then exit gracefully
            if (args.IsTerminating)
            {
                Console.WriteLine("Application will now terminate.");
                Environment.Exit(1);
            }
        };

        // Handle task scheduler exceptions
        TaskScheduler.UnobservedTaskException += (sender, args) =>
        {
            HandleException("Unobserved Task Exception", args.Exception);
            args.SetObserved(); // Mark as handled to prevent crash
        };

        Console.WriteLine("Global exception handlers registered");
    }

    static void HandleException(string source, Exception ex, bool isTerminating = false)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string errorMessage = $@"
[{timestamp}] {source}
Type: {ex.GetType().Name}
Message: {ex.Message}
Stack Trace: {ex.StackTrace}
";

        if (ex.InnerException != null)
        {
            errorMessage += $"Inner Exception: {ex.InnerException.Message}\n";
        }

        // Log to console (in color)
        Console.ForegroundColor = isTerminating ? ConsoleColor.Red : ConsoleColor.Yellow;
        Console.WriteLine(errorMessage);
        Console.ResetColor();

        // Log to file
        LogToFile(errorMessage);

        // Could also:
        // - Send email to admin
        // - Write to Windows Event Log
        // - Show user-friendly dialog
        // - Save application state
    }

    static void LogToFile(string message)
    {
        string logPath = "crash.log";
        try
        {
            File.AppendAllText(logPath, message + new string('-', 80) + "\n");
        }
        catch
        {
            // Can't log to file, but we already logged to console
        }
    }

    static void DemonstrateExceptions()
    {
        Console.WriteLine("\nDemonstrating various exceptions...");

        // Exception 1: NullReferenceException (handled by domain handler)
        Console.WriteLine("\n1. NullReferenceException (will be caught by domain handler):");
        Task.Run(() =>
        {
            throw new NullReferenceException("Object reference not set");
        });

        Thread.Sleep(500);

        // Exception 2: FormatException (handled by thread handler simulation)
        Console.WriteLine("\n2. FormatException (simulating thread exception):");
        var args = new ThreadExceptionEventArgs(new FormatException("Invalid number format"));
        Application.OnThreadException(args);

        // Exception 3: Unobserved Task Exception
        Console.WriteLine("\n3. Unobserved Task Exception:");
        CreateUnobservedTaskException();

        // Force GC to trigger unobserved task exception
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Thread.Sleep(500);

        Console.WriteLine("\nAll exceptions demonstrated.");
    }

    static void CreateUnobservedTaskException()
    {
        var task = Task.Run(() =>
        {
            throw new InvalidOperationException("Task operation failed");
        });

        // Don't observe the task - let it become unobserved
        task.ContinueWith(t => { }); // This doesn't observe the exception
    }
}

// Helper classes to simulate application events
public static class Application
{
    public static event ThreadExceptionEventHandler ThreadException;

    public static void OnThreadException(ThreadExceptionEventArgs args)
    {
        ThreadException?.Invoke(null, args);
    }
}
```


## Bonus: Exception Handling Best Practices Summary


```csharp
using System;

class ExceptionBestPractices
{
    public static void DemonstrateBestPractices()
    {
        Console.WriteLine("=== EXCEPTION HANDLING BEST PRACTICES ===\n");

        // 1. Use specific exceptions
        Console.WriteLine("1. ✓ Catch specific exceptions:");
        Console.WriteLine("   catch (FileNotFoundException ex) // Good");
        Console.WriteLine("   catch (Exception ex) // Avoid when possible");

        // 2. Don't swallow exceptions
        Console.WriteLine("\n2. ✓ Don't swallow exceptions:");
        Console.WriteLine("   try { } catch { } // BAD - hides errors");
        Console.WriteLine("   try { } catch (Exception ex) { Log(ex); throw; } // GOOD");

        // 3. Use finally for cleanup
        Console.WriteLine("\n3. ✓ Use finally for cleanup:");
        Console.WriteLine("   finally { file?.Close(); }");

        // 4. Use using statement
        Console.WriteLine("\n4. ✓ Use using statement:");
        Console.WriteLine("   using (var file = File.OpenRead(...)) { }");

        // 5. Don't use exceptions for flow control
        Console.WriteLine("\n5. ✓ Don't use exceptions for flow control:");
        Console.WriteLine("   // BAD");
        Console.WriteLine("   try { int.Parse(input); } catch { }");
        Console.WriteLine("   // GOOD");
        Console.WriteLine("   if (int.TryParse(input, out int result)) { }");

        // 6. Preserve stack trace
        Console.WriteLine("\n6. ✓ Preserve stack trace:");
        Console.WriteLine("   throw; // GOOD - preserves stack trace");
        Console.WriteLine("   throw ex; // BAD - resets stack trace");

        // 7. Add contextual information
        Console.WriteLine("\n7. ✓ Add contextual information:");
        Console.WriteLine("   throw new InvalidOperationException(\"Failed to process order\", inner);");

        // 8. Create custom exceptions for domain-specific errors
        Console.WriteLine("\n8. ✓ Create custom exceptions:");
        Console.WriteLine("   public class InsufficientFundsException : Exception { }");

        // 9. Log exceptions
        Console.WriteLine("\n9. ✓ Log exceptions:");
        Console.WriteLine("   Logger.LogError(ex);");

        // 10. Fail fast when appropriate
        Console.WriteLine("\n10. ✓ Fail fast when appropriate:");
        Console.WriteLine("    if (criticalConfig == null)");
        Console.WriteLine("        throw new InvalidOperationException(\"Missing configuration\");");
    }
}
```

## Key Learning Points from Module 8

### 1. Exception Basics
- Exceptions represent runtime errors
- Use try-catch to handle exceptions
- Use finally for cleanup code
- Exceptions bubble up the call stack

### 2. Exception Types
- System exceptions (DivideByZero, NullReference, etc.)
- Application exceptions (custom exceptions)
- AggregateException for multiple errors

### 3. Best Practices
- Catch specific exceptions
- Don't swallow exceptions
- Use finally for cleanup
- Preserve stack trace with throw
- Create custom exceptions for domain errors
- Use using statement for IDisposable
- Don't use exceptions for flow control

### 4. Advanced Patterns
- Exception filters with when
- Retry pattern for transient failures
- Global exception handlers
- AggregateException handling
- Flatten nested exceptions

### 5. Common Pitfalls
- Catching and ignoring exceptions
- Throwing new exception without inner
- Exception in finally block
- Using exceptions for flow control
- Not disposing resources
- Catching fatal exceptions

### 6. Performance Considerations
- Exceptions are expensive
- Use TryParse pattern
- Validate before operations
- Don't throw in normal flow
- Use exception filters for efficiency