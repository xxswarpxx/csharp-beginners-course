using System;

namespace Module07.Examples
{
    // BankAccount class demonstrating different constructors
    public class BankAccount
    {
        // Static field (shared across all instances)
        private static int _nextAccountNumber = 1000;
        
        // Instance fields
        private string _accountNumber;
        private string _owner;
        private decimal _balance;
        private DateTime _createdDate;
        
        // Properties
        public string AccountNumber => _accountNumber;
        public string Owner => _owner;
        public decimal Balance => _balance;
        public DateTime CreatedDate => _createdDate;
        
        // ===== 1. DEFAULT CONSTRUCTOR =====
        // Parameterless constructor
        public BankAccount()
        {
            _accountNumber = GenerateAccountNumber();
            _owner = "Unknown";
            _balance = 0;
            _createdDate = DateTime.Now;
            Console.WriteLine($"Default constructor: Account {_accountNumber} created for Unknown");
        }
        
        // ===== 2. PARAMETERIZED CONSTRUCTOR =====
        // Constructor with parameters
        public BankAccount(string owner) : this() // Calls default constructor first
        {
            _owner = owner;
            Console.WriteLine($"Parameterized constructor (1 param): Account owner set to {owner}");
        }
        
        // Another parameterized constructor (overloading)
        public BankAccount(string owner, decimal initialDeposit) : this(owner)
        {
            if (initialDeposit > 0)
            {
                _balance = initialDeposit;
                Console.WriteLine($"Parameterized constructor (2 params): Initial deposit of {initialDeposit:C}");
            }
        }
        
        // ===== 3. COPY CONSTRUCTOR =====
        // Creates a new object by copying another
        public BankAccount(BankAccount existingAccount)
        {
            _accountNumber = GenerateAccountNumber(); // New number!
            _owner = existingAccount._owner + " (Copy)";
            _balance = existingAccount._balance;
            _createdDate = DateTime.Now;
            Console.WriteLine($"Copy constructor: Created copy of {existingAccount._owner}'s account");
        }
        
        // ===== 4. STATIC CONSTRUCTOR =====
        // Runs once before any instance is created
        static BankAccount()
        {
            Console.WriteLine("Static constructor: BankAccount class initialized");
            // Initialize static fields, read configuration, etc.
            _nextAccountNumber = 1000; // Could read from file/database
        }
        
        // ===== 5. PRIVATE CONSTRUCTOR =====
        // Used for factory methods or singleton pattern
        private BankAccount(string specialType)
        {
            _accountNumber = "SPECIAL-001";
            _owner = "System Account";
            _balance = 1000000;
            _createdDate = DateTime.Now;
            Console.WriteLine("Private constructor: Special system account created");
        }
        
        // Factory method using private constructor
        public static BankAccount CreateSystemAccount()
        {
            return new BankAccount("system");
        }
        
        // Helper method to generate unique account numbers
        private static string GenerateAccountNumber()
        {
            return $"ACC{_nextAccountNumber++}";
        }
        
        // Methods
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($"Deposited {amount:C}. New balance: {_balance:C}");
            }
        }
        
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= amount;
                Console.WriteLine($"Withdrew {amount:C}. New balance: {_balance:C}");
                return true;
            }
            return false;
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"\nAccount: {_accountNumber}");
            Console.WriteLine($"Owner: {_owner}");
            Console.WriteLine($"Balance: {_balance:C}");
            Console.WriteLine($"Created: {_createdDate:yyyy-MM-dd HH:mm}");
        }
    }
    
    // Product class demonstrating constructor chaining
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; }
        
        // Base constructor
        public Product() : this("Unknown", 0, 0, "Uncategorized")
        {
            Console.WriteLine("Product() called");
        }
        
        // Chained constructors
        public Product(string name) : this(name, 0, 0, "Uncategorized")
        {
            Console.WriteLine("Product(string) called");
        }
        
        public Product(string name, decimal price) : this(name, price, 0, "Uncategorized")
        {
            Console.WriteLine("Product(string, decimal) called");
        }
        
        public Product(string name, decimal price, int stock) : this(name, price, stock, "Uncategorized")
        {
            Console.WriteLine("Product(string, decimal, int) called");
        }
        
        // Master constructor (all parameters)
        public Product(string name, decimal price, int stock, string category)
        {
            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
            Console.WriteLine($"Product(string, decimal, int, string) called for {name}");
        }
        
        public override string ToString()
        {
            return $"{Name} - {Price:C} ({Stock} in stock) - Category: {Category}";
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CONSTRUCTORS DEMO ===\n");
            
            // 1. Default constructor
            Console.WriteLine("1. Using default constructor:");
            BankAccount acc1 = new BankAccount();
            acc1.DisplayInfo();
            
            // 2. Parameterized constructor (1 parameter)
            Console.WriteLine("\n2. Using parameterized constructor (1 param):");
            BankAccount acc2 = new BankAccount("Alice");
            acc2.Deposit(500);
            acc2.DisplayInfo();
            
            // 3. Parameterized constructor (2 parameters)
            Console.WriteLine("\n3. Using parameterized constructor (2 params):");
            BankAccount acc3 = new BankAccount("Bob", 1000);
            acc3.DisplayInfo();
            
            // 4. Copy constructor
            Console.WriteLine("\n4. Using copy constructor:");
            BankAccount acc4 = new BankAccount(acc3);
            acc4.DisplayInfo();
            
            // 5. Factory method (using private constructor)
            Console.WriteLine("\n5. Using factory method:");
            BankAccount system = BankAccount.CreateSystemAccount();
            system.DisplayInfo();
            
            // Constructor chaining demo
            Console.WriteLine("\n=== CONSTRUCTOR CHAINING DEMO ===");
            
            Console.WriteLine("\nCreating product with no parameters:");
            Product p1 = new Product();
            Console.WriteLine(p1);
            
            Console.WriteLine("\nCreating product with name only:");
            Product p2 = new Product("Laptop");
            Console.WriteLine(p2);
            
            Console.WriteLine("\nCreating product with name and price:");
            Product p3 = new Product("Mouse", 29.99m);
            Console.WriteLine(p3);
            
            Console.WriteLine("\nCreating product with all parameters:");
            Product p4 = new Product("Keyboard", 79.99m, 50, "Electronics");
            Console.WriteLine(p4);
            
            // Object initializers (alternative to constructors)
            Console.WriteLine("\n=== OBJECT INITIALIZERS ===");
            Product p5 = new Product
            {
                Name = "Monitor",
                Price = 299.99m,
                Stock = 10,
                Category = "Electronics"
            };
            Console.WriteLine(p5);
            
            // Anonymous types
            Console.WriteLine("\n=== ANONYMOUS TYPES ===");
            var student = new { Id = 101, Name = "John", Grade = 85.5 };
            Console.WriteLine($"Student: {student.Name}, Grade: {student.Grade}");
            
            // With collections
            var students = new[]
            {
                new { Id = 1, Name = "Alice" },
                new { Id = 2, Name = "Bob" },
                new { Id = 3, Name = "Charlie" }
            };
            
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.Id}, Name: {s.Name}");
            }
        }
    }
}