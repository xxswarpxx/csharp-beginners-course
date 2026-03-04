using System;

namespace Module08.Examples
{
    class CustomExceptionsExample
    {
        static void Main()
        {
            Console.WriteLine("=== CUSTOM EXCEPTIONS ===\n");

            // ===== 1. BASIC CUSTOM EXCEPTION =====
            Console.WriteLine("1. BASIC CUSTOM EXCEPTION");
            Console.WriteLine(new string('-', 50));

            try
            {
                ValidateAge(15); // Under 18
            }
            catch (AgeRestrictionException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"  Required Age: {ex.RequiredAge}");
                Console.WriteLine($"  Actual Age: {ex.ActualAge}");
            }

            // ===== 2. CUSTOM EXCEPTION WITH ADDITIONAL DATA =====
            Console.WriteLine("\n2. CUSTOM EXCEPTION WITH ADDITIONAL DATA");
            Console.WriteLine(new string('-', 50));

            try
            {
                ProcessPayment(50, 100); // Insufficient funds
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"  Account: {ex.AccountNumber}");
                Console.WriteLine($"  Balance: {ex.Balance:C}");
                Console.WriteLine($"  Attempted: {ex.Amount:C}");
                Console.WriteLine($"  Short by: {ex.Amount - ex.Balance:C}");
            }

            // ===== 3. EXCEPTION WITH INNER EXCEPTION =====
            Console.WriteLine("\n3. EXCEPTION WITH INNER EXCEPTION");
            Console.WriteLine(new string('-', 50));

            try
            {
                ProcessOrder(null);
            }
            catch (OrderProcessingException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"  Order ID: {ex.OrderId}");
                Console.WriteLine($"  Stage: {ex.ProcessingStage}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"  Inner Error: {ex.InnerException.GetType().Name}");
                    Console.WriteLine($"  Inner Message: {ex.InnerException.Message}");
                }
            }

            // ===== 4. EXCEPTION WITH SERIALIZATION =====
            Console.WriteLine("\n4. EXCEPTION WITH SERIALIZATION SUPPORT");
            Console.WriteLine(new string('-', 50));

            try
            {
                ValidateProduct("", -5); // Invalid product
            }
            catch (ProductValidationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"  Product Name: '{ex.ProductName}'");
                Console.WriteLine($"  Price: {ex.Price:C}");
                Console.WriteLine($"  Validation Errors: {string.Join(", ", ex.ValidationErrors)}");
            }

            // ===== 5. HIERARCHY OF CUSTOM EXCEPTIONS =====
            Console.WriteLine("\n5. HIERARCHY OF CUSTOM EXCEPTIONS");
            Console.WriteLine(new string('-', 50));

            try
            {
                // Try different scenarios
                Console.WriteLine("Scenario 1: Database connection error");
                SimulateDatabaseError("connection");
            }
            catch (DatabaseConnectionException ex)
            {
                Console.WriteLine($"  Caught specific connection error: {ex.Message}");
                Console.WriteLine($"  Server: {ex.ServerName}");
            }
            catch (DatabaseException ex)
            {
                Console.WriteLine($"  Caught general database error: {ex.Message}");
            }

            try
            {
                Console.WriteLine("\nScenario 2: Database query error");
                SimulateDatabaseError("query");
            }
            catch (DatabaseQueryException ex)
            {
                Console.WriteLine($"  Caught specific query error: {ex.Message}");
                Console.WriteLine($"  Query: {ex.Query}");
            }
            catch (DatabaseException ex)
            {
                Console.WriteLine($"  Caught general database error: {ex.Message}");
            }

            // ===== 6. EXCEPTION WITH ERROR CODES =====
            Console.WriteLine("\n6. EXCEPTION WITH ERROR CODES");
            Console.WriteLine(new string('-', 50));

            try
            {
                ValidateInput("", "invalid-email", -1);
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"Error Code: {ex.ErrorCode}");
                Console.WriteLine($"Field: {ex.FieldName}");
                Console.WriteLine($"Value: {ex.InvalidValue}");
                Console.WriteLine($"Message: {ex.Message}");
            }

            // ===== 7. CATCHING SPECIFIC CUSTOM EXCEPTIONS =====
            Console.WriteLine("\n7. CATCHING SPECIFIC CUSTOM EXCEPTIONS");
            Console.WriteLine(new string('-', 50));

            try
            {
                throw new BusinessLogicException("Transaction failed", "TRANS-001", 500);
            }
            catch (BusinessLogicException ex) when (ex.ErrorCode == "TRANS-001")
            {
                Console.WriteLine($"Handled transaction error: {ex.Message}");
                Console.WriteLine($"  Severity: {ex.Severity}");
            }
            catch (BusinessLogicException ex)
            {
                Console.WriteLine($"General business error: {ex.Message}");
            }

            // ===== 8. BEST PRACTICES SUMMARY =====
            Console.WriteLine("\n8. CUSTOM EXCEPTION BEST PRACTICES");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("✓ Name ends with 'Exception'");
            Console.WriteLine("✓ Inherits from Exception (not ApplicationException)");
            Console.WriteLine("✓ Implements common constructors");
            Console.WriteLine("✓ Adds relevant custom properties");
            Console.WriteLine("✓ Overrides Message property if needed");
            Console.WriteLine("✓ Implements serialization for remoting");
            Console.WriteLine("✓ Keeps exceptions serializable");
            Console.WriteLine("✓ Provides context about the error");
        }

        // Helper methods that throw custom exceptions
        static void ValidateAge(int age)
        {
            if (age < 18)
            {
                throw new AgeRestrictionException(
                    "User must be 18 or older",
                    requiredAge: 18,
                    actualAge: age
                );
            }
        }

        static void ProcessPayment(decimal balance, decimal amount)
        {
            if (amount > balance)
            {
                throw new InsufficientFundsException(
                    accountNumber: "ACC-12345",
                    balance: balance,
                    amount: amount
                );
            }
        }

        static void ProcessOrder(Order order)
        {
            try
            {
                if (order == null)
                {
                    throw new ArgumentNullException(nameof(order), "Order cannot be null");
                }

                // Process order...
            }
            catch (Exception ex)
            {
                throw new OrderProcessingException(
                    "Failed to process order",
                    order?.Id ?? "Unknown",
                    "Validation",
                    ex
                );
            }
        }

        static void ValidateProduct(string name, decimal price)
        {
            var errors = new System.Collections.Generic.List<string>();

            if (string.IsNullOrWhiteSpace(name))
                errors.Add("Product name is required");

            if (price < 0)
                errors.Add("Price cannot be negative");
            else if (price > 10000)
                errors.Add("Price exceeds maximum");

            if (errors.Count > 0)
            {
                throw new ProductValidationException(
                    "Product validation failed",
                    name,
                    price,
                    errors
                );
            }
        }

        static void SimulateDatabaseError(string errorType)
        {
            switch (errorType)
            {
                case "connection":
                    throw new DatabaseConnectionException(
                        "Cannot connect to database server",
                        "db.example.com",
                        new TimeoutException("Connection timeout")
                    );
                case "query":
                    throw new DatabaseQueryException(
                        "Error executing query",
                        "SELECT * FROM Users",
                        new InvalidOperationException("Syntax error")
                    );
                default:
                    throw new DatabaseException("General database error");
            }
        }

        static void ValidateInput(string name, string email, int age)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException("Name", name, "Name is required", 1001);
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                throw new ValidationException("Email", email, "Invalid email format", 1002);
            }

            if (age < 0 || age > 150)
            {
                throw new ValidationException("Age", age, "Age must be between 0 and 150", 1003);
            }
        }
    }

    // ===== 1. BASIC CUSTOM EXCEPTION =====
    public class AgeRestrictionException : Exception
    {
        public int RequiredAge { get; }
        public int ActualAge { get; }

        public AgeRestrictionException() : base("Age restriction violation") { }

        public AgeRestrictionException(string message) : base(message) { }

        public AgeRestrictionException(string message, int requiredAge, int actualAge) 
            : base(message)
        {
            RequiredAge = requiredAge;
            ActualAge = actualAge;
        }

        public AgeRestrictionException(string message, Exception inner) 
            : base(message, inner) { }
    }

    // ===== 2. CUSTOM EXCEPTION WITH ADDITIONAL DATA =====
    public class InsufficientFundsException : Exception
    {
        public string AccountNumber { get; }
        public decimal Balance { get; }
        public decimal Amount { get; }

        public InsufficientFundsException(string accountNumber, decimal balance, decimal amount)
            : base($"Insufficient funds in account {accountNumber}. Balance: {balance:C}, Attempted: {amount:C}")
        {
            AccountNumber = accountNumber;
            Balance = balance;
            Amount = amount;
        }

        public InsufficientFundsException(string message, string accountNumber, decimal balance, decimal amount) 
            : base(message)
        {
            AccountNumber = accountNumber;
            Balance = balance;
            Amount = amount;
        }
    }

    // ===== 3. EXCEPTION WITH INNER EXCEPTION =====
    public class OrderProcessingException : Exception
    {
        public string OrderId { get; }
        public string ProcessingStage { get; }

        public OrderProcessingException(string message, string orderId, string stage) 
            : base(message)
        {
            OrderId = orderId;
            ProcessingStage = stage;
        }

        public OrderProcessingException(string message, string orderId, string stage, Exception inner) 
            : base(message, inner)
        {
            OrderId = orderId;
            ProcessingStage = stage;
        }
    }

    // ===== 4. EXCEPTION WITH COLLECTION DATA =====
    public class ProductValidationException : Exception
    {
        public string ProductName { get; }
        public decimal Price { get; }
        public IEnumerable<string> ValidationErrors { get; }

        public ProductValidationException(string message, string productName, decimal price, IEnumerable<string> errors) 
            : base(message)
        {
            ProductName = productName;
            Price = price;
            ValidationErrors = errors;
        }
    }

    // ===== 5. EXCEPTION HIERARCHY =====
    public class DatabaseException : Exception
    {
        public DateTime Timestamp { get; }

        public DatabaseException() : base("Database error occurred") 
        {
            Timestamp = DateTime.Now;
        }

        public DatabaseException(string message) : base(message)
        {
            Timestamp = DateTime.Now;
        }

        public DatabaseException(string message, Exception inner) : base(message, inner)
        {
            Timestamp = DateTime.Now;
        }
    }

    public class DatabaseConnectionException : DatabaseException
    {
        public string ServerName { get; }

        public DatabaseConnectionException(string message, string serverName) : base(message)
        {
            ServerName = serverName;
        }

        public DatabaseConnectionException(string message, string serverName, Exception inner) 
            : base(message, inner)
        {
            ServerName = serverName;
        }
    }

    public class DatabaseQueryException : DatabaseException
    {
        public string Query { get; }

        public DatabaseQueryException(string message, string query) : base(message)
        {
            Query = query;
        }

        public DatabaseQueryException(string message, string query, Exception inner) 
            : base(message, inner)
        {
            Query = query;
        }
    }

    // ===== 6. EXCEPTION WITH ERROR CODE =====
    public class ValidationException : Exception
    {
        public int ErrorCode { get; }
        public string FieldName { get; }
        public object InvalidValue { get; }

        public ValidationException(string field, object value, string message, int errorCode) 
            : base(message)
        {
            FieldName = field;
            InvalidValue = value;
            ErrorCode = errorCode;
            
            // Add to data dictionary
            Data["Field"] = field;
            Data["ErrorCode"] = errorCode;
            Data["InvalidValue"] = value;
        }
    }

    // ===== 7. EXCEPTION WITH SEVERITY =====
    public class BusinessLogicException : Exception
    {
        public string ErrorCode { get; }
        public int Severity { get; }

        public BusinessLogicException(string message, string errorCode, int severity) : base(message)
        {
            ErrorCode = errorCode;
            Severity = severity;
        }

        public BusinessLogicException(string message, string errorCode, int severity, Exception inner) 
            : base(message, inner)
        {
            ErrorCode = errorCode;
            Severity = severity;
        }

        public override string ToString()
        {
            return $"[{ErrorCode}] (Severity: {Severity}) {base.ToString()}";
        }
    }

    // ===== 8. FULLY SERIALIZABLE EXCEPTION =====
    [Serializable]
    public class FullySerializableException : Exception
    {
        public string AdditionalInfo { get; }
        public int ErrorLevel { get; }

        public FullySerializableException() { }

        public FullySerializableException(string message) : base(message) { }

        public FullySerializableException(string message, string additionalInfo, int errorLevel) 
            : base(message)
        {
            AdditionalInfo = additionalInfo;
            ErrorLevel = errorLevel;
        }

        public FullySerializableException(string message, Exception inner) : base(message, inner) { }

        // Constructor for serialization
        protected FullySerializableException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context) : base(info, context)
        {
            AdditionalInfo = info.GetString("AdditionalInfo");
            ErrorLevel = info.GetInt32("ErrorLevel");
        }

        // Method for serialization
        public override void GetObjectData(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("AdditionalInfo", AdditionalInfo);
            info.AddValue("ErrorLevel", ErrorLevel);
        }
    }

    // Simple Order class for demo
    public class Order
    {
        public string Id { get; set; }
        public decimal Amount { get; set; }
    }
}