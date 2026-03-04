# Building the Banking System: Step-by-Step Guide 📝

This guide will walk you through building the banking system one step at a time. Follow these steps in order, and test each step before moving to the next.

## Phase 1: Foundation - Transaction and BankAccount Classes

### Step 1.1: Create the Transaction Class

Create `Transaction.cs`:

```csharp
using System;

namespace BankingSystem
{
    public class Transaction
    {
        // Properties
        public string TransactionId { get; private set; }
        public DateTime Date { get; private set; }
        public string Type { get; private set; } // Deposit, Withdrawal, Interest, Fee
        public decimal Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public string Description { get; private set; }

        // Constructor
        public Transaction(string type, decimal amount, decimal balanceAfter, string description = "")
        {
            TransactionId = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Date = DateTime.Now;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Description = description;
        }

        // Method to display transaction
        public override string ToString()
        {
            string sign = Amount >= 0 ? "+" : "";
            return $"{Date:yyyy-MM-dd HH:mm} | {Type,-10} | {sign}{Amount,10:C} | {BalanceAfter,10:C} | {Description}";
        }
    }
}
```

**Test your code:**
```csharp
// Add temporary test code at the end of the file or in Program.cs
Transaction t = new Transaction("Deposit", 500m, 500m, "Initial deposit");
Console.WriteLine(t);
```

### Step 1.2: Create the Abstract BankAccount Class

Create `BankAccount.cs`:

```csharp
using System;
using System.Collections.Generic;

namespace BankingSystem
{
    public abstract class BankAccount
    {
        // Constants
        private static int _nextAccountId = 1000;

        // Properties
        public string AccountNumber { get; private set; }
        public string CustomerName { get; set; }
        public decimal Balance { get; protected set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; private set; }
        public List<Transaction> Transactions { get; private set; }

        // Constructor
        public BankAccount(string customerName, decimal initialDeposit)
        {
            AccountNumber = GenerateAccountNumber();
            CustomerName = customerName;
            Balance = initialDeposit;
            IsActive = true;
            CreatedDate = DateTime.Now;
            Transactions = new List<Transaction>();

            // Record the initial deposit transaction
            AddTransaction("Deposit", initialDeposit, Balance, "Initial deposit");
        }

        // Virtual method - can be overridden by derived classes
        public virtual void Deposit(decimal amount)
        {
            if (!IsActive)
                throw new InvalidOperationException("Account is closed.");

            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            if (amount > 10000)
                throw new ArgumentException("Maximum deposit amount is $10,000.");

            Balance += amount;
            AddTransaction("Deposit", amount, Balance, "Deposit");
        }

        // Abstract method - must be implemented by derived classes
        public abstract void Withdraw(decimal amount);

        // Virtual method for interest
        public virtual void ApplyInterest()
        {
            // Base class does nothing
        }

        // Helper method to add transactions
        protected void AddTransaction(string type, decimal amount, decimal balanceAfter, string description = "")
        {
            Transactions.Add(new Transaction(type, amount, balanceAfter, description));
        }

        // Generate a unique account number
        private string GenerateAccountNumber()
        {
            string prefix = GetType().Name == "SavingsAccount" ? "SAV" : "CHK";
            return $"{prefix}-{DateTime.Now.Year}-{_nextAccountId++:D4}";
        }

        // Get transaction history
        public string GetTransactionHistory()
        {
            string result = $"\nTransaction History for Account {AccountNumber}\n";
            result += new string('-', 70) + "\n";
            result += "Date                Type        Amount      Balance     Description\n";
            result += new string('-', 70) + "\n";

            foreach (var transaction in Transactions)
            {
                result += transaction.ToString() + "\n";
            }

            result += new string('-', 70) + "\n";
            result += $"Current Balance: {Balance:C}";

            return result;
        }

        // Get account summary
        public override string ToString()
        {
            return $"Account: {AccountNumber} | Type: {GetType().Name} | Holder: {CustomerName} | Balance: {Balance:C} | Status: {(IsActive ? "Active" : "Closed")}";
        }
    }
}
```

**Test your code:**
```csharp
// Create a test account (can't instantiate abstract class directly, but we'll test through derived classes later)
Console.WriteLine("BankAccount base class created successfully!");
```

## Phase 2: Implement Account Types

### Step 2.1: Create CheckingAccount

Create `CheckingAccount.cs`:

```csharp
using System;

namespace BankingSystem
{
    public class CheckingAccount : BankAccount
    {
        // Constants
        private const decimal MONTHLY_FEE = 5.00m;

        // Additional properties for checking account
        public decimal MonthlyFee { get; private set; }
        private DateTime lastFeeDate;

        // Constructor
        public CheckingAccount(string customerName, decimal initialDeposit) 
            : base(customerName, initialDeposit)
        {
            MonthlyFee = MONTHLY_FEE;
            lastFeeDate = DateTime.Now;
        }

        // Implement the abstract Withdraw method
        public override void Withdraw(decimal amount)
        {
            if (!IsActive)
                throw new InvalidOperationException("Account is closed.");

            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.");

            if (amount > Balance)
                throw new InvalidOperationException($"Insufficient funds. Current balance: {Balance:C}");

            Balance -= amount;
            AddTransaction("Withdrawal", -amount, Balance, "Checking withdrawal");
        }

        // Apply monthly fee if needed
        public void ApplyMonthlyFee()
        {
            if ((DateTime.Now - lastFeeDate).Days >= 30)
            {
                if (Balance >= MonthlyFee)
                {
                    Balance -= MonthlyFee;
                    AddTransaction("Fee", -MonthlyFee, Balance, "Monthly maintenance fee");
                    lastFeeDate = DateTime.Now;
                }
                else
                {
                    throw new InvalidOperationException("Insufficient funds to pay monthly fee.");
                }
            }
        }
    }
}
```

### Step 2.2: Create SavingsAccount

Create `SavingsAccount.cs`:

```csharp
using System;

namespace BankingSystem
{
    public class SavingsAccount : BankAccount
    {
        // Constants
        private const decimal MINIMUM_BALANCE = 100.00m;
        private const decimal INTEREST_RATE = 0.02m; // 2%
        private const int MAX_WITHDRAWALS_PER_MONTH = 3;

        // Properties
        public decimal InterestRate { get; private set; }
        private int withdrawalsThisMonth;
        private DateTime lastWithdrawalReset;

        // Constructor
        public SavingsAccount(string customerName, decimal initialDeposit) 
            : base(customerName, initialDeposit)
        {
            if (initialDeposit < MINIMUM_BALANCE)
                throw new ArgumentException($"Savings account requires minimum balance of {MINIMUM_BALANCE:C}");

            InterestRate = INTEREST_RATE;
            withdrawalsThisMonth = 0;
            lastWithdrawalReset = DateTime.Now;
        }

        // Implement the abstract Withdraw method
        public override void Withdraw(decimal amount)
        {
            if (!IsActive)
                throw new InvalidOperationException("Account is closed.");

            // Reset withdrawal count if new month
            if (DateTime.Now.Month != lastWithdrawalReset.Month || 
                DateTime.Now.Year != lastWithdrawalReset.Year)
            {
                withdrawalsThisMonth = 0;
                lastWithdrawalReset = DateTime.Now;
            }

            // Check withdrawal limit
            if (withdrawalsThisMonth >= MAX_WITHDRAWALS_PER_MONTH)
                throw new InvalidOperationException($"Maximum withdrawals ({MAX_WITHDRAWALS_PER_MONTH}) reached for this month.");

            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.");

            // Check if withdrawal would maintain minimum balance
            if (Balance - amount < MINIMUM_BALANCE)
                throw new InvalidOperationException($"Withdrawal would put balance below minimum required {MINIMUM_BALANCE:C}");

            Balance -= amount;
            withdrawalsThisMonth++;
            AddTransaction("Withdrawal", -amount, Balance, $"Savings withdrawal ({withdrawalsThisMonth}/{MAX_WITHDRAWALS_PER_MONTH})");
        }

        // Override Deposit to add savings-specific logic
        public override void Deposit(decimal amount)
        {
            base.Deposit(amount); // Call base class implementation
            // Add savings-specific message in transaction description
            if (Transactions.Count > 0)
            {
                var lastTx = Transactions[Transactions.Count - 1];
                if (lastTx.Type == "Deposit")
                {
                    // Could modify description, but we'll keep it simple
                }
            }
        }

        // Override ApplyInterest for savings account
        public override void ApplyInterest()
        {
            decimal interest = Balance * (InterestRate / 12); // Monthly interest
            Balance += interest;
            AddTransaction("Interest", interest, Balance, $"Monthly interest at {InterestRate:P}");
        }

        // Get remaining withdrawals
        public int GetRemainingWithdrawals()
        {
            if (DateTime.Now.Month != lastWithdrawalReset.Month ||
                DateTime.Now.Year != lastWithdrawalReset.Year)
            {
                return MAX_WITHDRAWALS_PER_MONTH;
            }
            return MAX_WITHDRAWALS_PER_MONTH - withdrawalsThisMonth;
        }
    }
}
```

### Step 2.3: Test Your Account Classes

Create a temporary test file or add to `Program.cs`:

```csharp
// Test Savings Account
try
{
    Console.WriteLine("=== Testing Savings Account ===\n");
    
    // Create savings account
    SavingsAccount savings = new SavingsAccount("John Doe", 500m);
    Console.WriteLine(savings);
    
    // Test deposit
    savings.Deposit(200m);
    Console.WriteLine($"After deposit: {savings.Balance:C}");
    
    // Test withdrawals
    savings.Withdraw(50m);
    Console.WriteLine($"After withdrawal: {savings.Balance:C}");
    Console.WriteLine($"Remaining withdrawals this month: {savings.GetRemainingWithdrawals()}");
    
    savings.Withdraw(30m);
    Console.WriteLine($"After second withdrawal: {savings.Balance:C}");
    Console.WriteLine($"Remaining withdrawals: {savings.GetRemainingWithdrawals()}");
    
    // Test interest
    savings.ApplyInterest();
    Console.WriteLine($"After interest: {savings.Balance:C}");
    
    // Show transaction history
    Console.WriteLine(savings.GetTransactionHistory());
    
    Console.WriteLine("\n=== Testing Checking Account ===\n");
    
    // Create checking account
    CheckingAccount checking = new CheckingAccount("Jane Smith", 1000m);
    Console.WriteLine(checking);
    
    checking.Withdraw(200m);
    Console.WriteLine($"After withdrawal: {checking.Balance:C}");
    
    checking.Deposit(300m);
    Console.WriteLine($"After deposit: {checking.Balance:C}");
    
    Console.WriteLine(checking.GetTransactionHistory());
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

## Phase 3: Add Customer and Bank Classes

### Step 3.1: Create Customer Class

Create `Customer.cs`:

```csharp
using System;
using System.Collections.Generic;

namespace BankingSystem
{
    public class Customer
    {
        // Static counter for customer IDs
        private static int _nextCustomerId = 1000;

        // Properties
        public string CustomerId { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime RegisteredDate { get; private set; }
        public List<BankAccount> Accounts { get; private set; }

        // Constructor
        public Customer(string firstName, string lastName, string email, string phone, string address)
        {
            CustomerId = $"CUST-{_nextCustomerId++:D4}";
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            RegisteredDate = DateTime.Now;
            Accounts = new List<BankAccount>();
        }

        // Add account to customer
        public void AddAccount(BankAccount account)
        {
            Accounts.Add(account);
        }

        // Get customer summary
        public override string ToString()
        {
            return $"Customer: {FullName} | ID: {CustomerId} | Email: {Email} | Phone: {Phone}";
        }

        // Get detailed customer info
        public string GetDetails()
        {
            string result = $"\n{'='.PadRight(50, '=')}\n";
            result += $"CUSTOMER DETAILS\n";
            result += $"{'='.PadRight(50, '=')}\n";
            result += $"Customer ID: {CustomerId}\n";
            result += $"Name: {FullName}\n";
            result += $"Email: {Email}\n";
            result += $"Phone: {Phone}\n";
            result += $"Address: {Address}\n";
            result += $"Registered: {RegisteredDate:yyyy-MM-dd}\n";
            result += $"Number of Accounts: {Accounts.Count}\n";

            if (Accounts.Count > 0)
            {
                result += $"\nAccounts:\n";
                foreach (var account in Accounts)
                {
                    result += $"  - {account}\n";
                }
            }

            result += $"{'='.PadRight(50, '=')}";
            return result;
        }
    }
}
```

### Step 3.2: Create Bank Class

Create `Bank.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingSystem
{
    public class Bank
    {
        // Properties
        public string Name { get; private set; }
        public Dictionary<string, BankAccount> AllAccounts { get; private set; }
        public List<Customer> Customers { get; private set; }

        // Constructor
        public Bank(string name)
        {
            Name = name;
            AllAccounts = new Dictionary<string, BankAccount>();
            Customers = new List<Customer>();
        }

        // Create new customer
        public Customer CreateCustomer(string firstName, string lastName, string email, string phone, string address)
        {
            // Validate email
            if (!email.Contains("@") || !email.Contains("."))
                throw new ArgumentException("Invalid email address.");

            // Validate phone (simple validation)
            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 10)
                throw new ArgumentException("Phone number must have at least 10 digits.");

            Customer customer = new Customer(firstName, lastName, email, phone, address);
            Customers.Add(customer);
            return customer;
        }

        // Create new account for customer
        public BankAccount CreateAccount(Customer customer, string accountType, decimal initialDeposit)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            BankAccount account;

            // Create account based on type
            if (accountType.ToLower() == "savings")
            {
                account = new SavingsAccount(customer.FullName, initialDeposit);
            }
            else if (accountType.ToLower() == "checking")
            {
                account = new CheckingAccount(customer.FullName, initialDeposit);
            }
            else
            {
                throw new ArgumentException("Invalid account type. Use 'savings' or 'checking'.");
            }

            // Add to collections
            customer.AddAccount(account);
            AllAccounts.Add(account.AccountNumber, account);

            return account;
        }

        // Find account by number
        public BankAccount FindAccount(string accountNumber)
        {
            if (AllAccounts.ContainsKey(accountNumber))
                return AllAccounts[accountNumber];
            
            return null;
        }

        // Process deposit
        public void Deposit(string accountNumber, decimal amount)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found.");

            account.Deposit(amount);
        }

        // Process withdrawal
        public void Withdraw(string accountNumber, decimal amount)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found.");

            account.Withdraw(amount);
        }

        // Get account balance
        public decimal GetBalance(string accountNumber)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found.");

            return account.Balance;
        }

        // Get transaction history
        public string GetTransactionHistory(string accountNumber)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found.");

            return account.GetTransactionHistory();
        }

        // Apply interest to all savings accounts
        public void ApplyInterestToAllAccounts()
        {
            foreach (var account in AllAccounts.Values)
            {
                account.ApplyInterest();
            }
        }

        // Generate bank report
        public string GenerateBankReport()
        {
            string result = $"\n{'='.PadRight(60, '=')}\n";
            result += $"{Name.ToUpper()} - BANK REPORT\n";
            result += $"{'='.PadRight(60, '=')}\n";
            result += $"Report Generated: {DateTime.Now:yyyy-MM-dd HH:mm}\n";
            result += $"{'='.PadRight(60, '=')}\n\n";

            // Summary statistics
            result += "SUMMARY STATISTICS\n";
            result += $"{'-'.PadRight(40, '-')}\n";
            result += $"Total Customers: {Customers.Count}\n";
            result += $"Total Accounts: {AllAccounts.Count}\n";
            result += $"Total Deposits: {AllAccounts.Values.Sum(a => a.Balance):C}\n";
            result += $"Average Balance: {AllAccounts.Values.Average(a => a.Balance):C}\n\n";

            // Accounts by type
            var savingsCount = AllAccounts.Values.Count(a => a is SavingsAccount);
            var checkingCount = AllAccounts.Values.Count(a => a is CheckingAccount);
            result += $"Savings Accounts: {savingsCount}\n";
            result += $"Checking Accounts: {checkingCount}\n\n";

            // List all accounts
            result += "ALL ACCOUNTS\n";
            result += $"{'-'.PadRight(60, '-')}\n";
            foreach (var account in AllAccounts.Values.OrderBy(a => a.AccountNumber))
            {
                result += $"  {account}\n";
            }

            result += $"{'='.PadRight(60, '=')}";
            return result;
        }

        // Find customer by ID
        public Customer FindCustomer(string customerId)
        {
            return Customers.FirstOrDefault(c => c.CustomerId == customerId);
        }

        // Find customer by email
        public Customer FindCustomerByEmail(string email)
        {
            return Customers.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
    }
}
```

### Step 3.3: Test Bank and Customer Classes

```csharp
// Test Bank and Customer functionality
try
{
    // Create bank
    Bank bank = new Bank("My First Bank");
    Console.WriteLine($"Bank '{bank.Name}' created successfully!\n");

    // Create customers
    Customer customer1 = bank.CreateCustomer(
        "John", "Doe", 
        "john.doe@email.com", 
        "555-123-4567", 
        "123 Main St, Anytown, USA"
    );
    Console.WriteLine(customer1);

    Customer customer2 = bank.CreateCustomer(
        "Jane", "Smith", 
        "jane.smith@email.com", 
        "555-987-6543", 
        "456 Oak Ave, Somewhere, USA"
    );
    Console.WriteLine(customer2);

    // Create accounts
    Console.WriteLine("\n--- Creating Accounts ---");
    
    BankAccount savings = bank.CreateAccount(customer1, "savings", 1000m);
    Console.WriteLine($"Created: {savings}");

    BankAccount checking = bank.CreateAccount(customer1, "checking", 500m);
    Console.WriteLine($"Created: {checking}");

    BankAccount savings2 = bank.CreateAccount(customer2, "savings", 2500m);
    Console.WriteLine($"Created: {savings2}");

    // Perform transactions
    Console.WriteLine("\n--- Processing Transactions ---");
    
    bank.Deposit(savings.AccountNumber, 500m);
    Console.WriteLine($"Deposited $500 to {savings.AccountNumber}");

    bank.Withdraw(checking.AccountNumber, 100m);
    Console.WriteLine($"Withdrew $100 from {checking.AccountNumber}");

    bank.Deposit(savings2.AccountNumber, 1000m);
    Console.WriteLine($"Deposited $1000 to {savings2.AccountNumber}");

    // Apply interest
    Console.WriteLine("\n--- Applying Interest ---");
    bank.ApplyInterestToAllAccounts();
    Console.WriteLine("Interest applied to all savings accounts");

    // Show customer details
    Console.WriteLine("\n" + customer1.GetDetails());
    Console.WriteLine("\n" + customer2.GetDetails());

    // Show bank report
    Console.WriteLine(bank.GenerateBankReport());

    // Show transaction history for one account
    Console.WriteLine(bank.GetTransactionHistory(savings.AccountNumber));
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

## Phase 4: Build the User Interface

### Step 4.1: Create the Main Program

Create `Program.cs` with the complete UI:

```csharp
using System;
using System.Collections.Generic;

namespace BankingSystem
{
    class Program
    {
        private static Bank bank;
        private static Customer currentCustomer;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InitializeBank();
            MainMenu();
        }

        static void InitializeBank()
        {
            Console.WriteLine("Initializing Banking System...");
            bank = new Bank("CodeCademy Bank");
            Console.WriteLine("Welcome to CodeCademy Bank!\n");
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("    WELCOME TO SIMPLE BANKING SYSTEM");
                Console.WriteLine("=====================================");
                Console.WriteLine();
                Console.WriteLine("Main Menu:");
                Console.WriteLine("1. Create New Account");
                Console.WriteLine("2. Login to Existing Account");
                Console.WriteLine("3. Bank Reports");
                Console.WriteLine("4. Exit");
                Console.WriteLine();
                Console.Write("Enter your choice (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateNewAccount();
                        break;
                    case "2":
                        Login();
                        break;
                    case "3":
                        ShowBankReports();
                        break;
                    case "4":
                        Console.WriteLine("\nThank you for banking with us. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CreateNewAccount()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("        CREATE NEW ACCOUNT");
            Console.WriteLine("=====================================\n");

            try
            {
                // Get customer information
                Console.Write("First Name: ");
                string firstName = Console.ReadLine();

                Console.Write("Last Name: ");
                string lastName = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Phone: ");
                string phone = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                // Create customer
                Customer customer = bank.CreateCustomer(firstName, lastName, email, phone, address);

                // Select account type
                Console.WriteLine("\nSelect Account Type:");
                Console.WriteLine("1. Checking Account");
                Console.WriteLine("2. Savings Account");
                Console.Write("Enter choice (1-2): ");
                string accountChoice = Console.ReadLine();

                string accountType = accountChoice == "1" ? "checking" : "savings";

                // Get initial deposit
                Console.Write($"\nInitial Deposit (minimum ${(accountType == "savings" ? "100" : "0")}): $");
                if (!decimal.TryParse(Console.ReadLine(), out decimal initialDeposit) || initialDeposit <= 0)
                {
                    Console.WriteLine("Invalid deposit amount. Press any key to continue...");
                    Console.ReadKey();
                    return;
                }

                // Create account
                BankAccount account = bank.CreateAccount(customer, accountType, initialDeposit);

                Console.WriteLine("\n✓ Account created successfully!");
                Console.WriteLine($"Account Number: {account.AccountNumber}");
                Console.WriteLine($"Account Type: {accountType}");
                Console.WriteLine($"Initial Balance: {account.Balance:C}");
                Console.WriteLine($"Customer ID: {customer.CustomerId}");

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError creating account: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static void Login()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("              LOGIN");
            Console.WriteLine("=====================================\n");

            Console.Write("Enter Customer ID or Email: ");
            string loginId = Console.ReadLine();

            // Try to find customer by ID or email
            currentCustomer = bank.FindCustomer(loginId) ?? bank.FindCustomerByEmail(loginId);

            if (currentCustomer == null)
            {
                Console.WriteLine("\nCustomer not found. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nWelcome back, {currentCustomer.FullName}!");
            Console.WriteLine($"Customer ID: {currentCustomer.CustomerId}");
            Console.WriteLine($"Number of accounts: {currentCustomer.Accounts.Count}");

            Console.WriteLine("\nPress any key to access your accounts...");
            Console.ReadKey();

            CustomerMenu();
        }

        static void CustomerMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=====================================");
                Console.WriteLine($"    WELCOME, {currentCustomer.FullName}");
                Console.WriteLine($"=====================================");
                Console.WriteLine();
                Console.WriteLine("1. View Accounts");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. View Transaction History");
                Console.WriteLine("6. View Customer Details");
                Console.WriteLine("7. Create New Account");
                Console.WriteLine("8. Logout");
                Console.WriteLine();
                Console.Write("Enter your choice (1-8): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewAccounts();
                        break;
                    case "2":
                        DepositMoney();
                        break;
                    case "3":
                        WithdrawMoney();
                        break;
                    case "4":
                        CheckBalance();
                        break;
                    case "5":
                        ViewTransactionHistory();
                        break;
                    case "6":
                        ViewCustomerDetails();
                        break;
                    case "7":
                        CreateAdditionalAccount();
                        break;
                    case "8":
                        currentCustomer = null;
                        Console.WriteLine("\nLogged out successfully. Press any key to continue...");
                        Console.ReadKey();
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ViewAccounts()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("           YOUR ACCOUNTS");
            Console.WriteLine("=====================================\n");

            if (currentCustomer.Accounts.Count == 0)
            {
                Console.WriteLine("You have no accounts yet.");
            }
            else
            {
                foreach (var account in currentCustomer.Accounts)
                {
                    Console.WriteLine(account);
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static BankAccount SelectAccount()
        {
            if (currentCustomer.Accounts.Count == 0)
            {
                Console.WriteLine("You have no accounts.");
                return null;
            }

            if (currentCustomer.Accounts.Count == 1)
            {
                return currentCustomer.Accounts[0];
            }

            Console.WriteLine("\nSelect Account:");
            for (int i = 0; i < currentCustomer.Accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {currentCustomer.Accounts[i]}");
            }

            Console.Write($"Enter choice (1-{currentCustomer.Accounts.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= currentCustomer.Accounts.Count)
            {
                return currentCustomer.Accounts[choice - 1];
            }

            Console.WriteLine("Invalid selection.");
            return null;
        }

        static void DepositMoney()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("           DEPOSIT MONEY");
            Console.WriteLine("=====================================\n");

            var account = SelectAccount();
            if (account == null)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nAccount: {account.AccountNumber}");
            Console.WriteLine($"Current Balance: {account.Balance:C}");

            Console.Write("\nEnter deposit amount: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                try
                {
                    account.Deposit(amount);
                    Console.WriteLine($"\n✓ Deposit successful!");
                    Console.WriteLine($"New Balance: {account.Balance:C}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid amount.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void WithdrawMoney()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("           WITHDRAW MONEY");
            Console.WriteLine("=====================================\n");

            var account = SelectAccount();
            if (account == null)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nAccount: {account.AccountNumber}");
            Console.WriteLine($"Account Type: {account.GetType().Name}");
            Console.WriteLine($"Current Balance: {account.Balance:C}");

            if (account is SavingsAccount savings)
            {
                Console.WriteLine($"Remaining withdrawals this month: {savings.GetRemainingWithdrawals()}");
            }

            Console.Write("\nEnter withdrawal amount: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                try
                {
                    account.Withdraw(amount);
                    Console.WriteLine($"\n✓ Withdrawal successful!");
                    Console.WriteLine($"New Balance: {account.Balance:C}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid amount.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void CheckBalance()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("           CHECK BALANCE");
            Console.WriteLine("=====================================\n");

            var account = SelectAccount();
            if (account == null)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nAccount: {account.AccountNumber}");
            Console.WriteLine($"Account Type: {account.GetType().Name}");
            Console.WriteLine($"Current Balance: {account.Balance:C}");

            if (account is SavingsAccount savings)
            {
                Console.WriteLine($"Remaining withdrawals this month: {savings.GetRemainingWithdrawals()}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ViewTransactionHistory()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("       TRANSACTION HISTORY");
            Console.WriteLine("=====================================\n");

            var account = SelectAccount();
            if (account == null)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine(account.GetTransactionHistory());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ViewCustomerDetails()
        {
            Console.Clear();
            Console.WriteLine(currentCustomer.GetDetails());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void CreateAdditionalAccount()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("        CREATE ADDITIONAL ACCOUNT");
            Console.WriteLine("=====================================\n");

            try
            {
                // Select account type
                Console.WriteLine("Select Account Type:");
                Console.WriteLine("1. Checking Account");
                Console.WriteLine("2. Savings Account");
                Console.Write("Enter choice (1-2): ");
                string accountChoice = Console.ReadLine();

                string accountType = accountChoice == "1" ? "checking" : "savings";

                // Get initial deposit
                Console.Write($"\nInitial Deposit (minimum ${(accountType == "savings" ? "100" : "0")}): $");
                if (!decimal.TryParse(Console.ReadLine(), out decimal initialDeposit) || initialDeposit <= 0)
                {
                    Console.WriteLine("Invalid deposit amount. Press any key to continue...");
                    Console.ReadKey();
                    return;
                }

                // Create account
                BankAccount account = bank.CreateAccount(currentCustomer, accountType, initialDeposit);

                Console.WriteLine("\n✓ Account created successfully!");
                Console.WriteLine($"Account Number: {account.AccountNumber}");
                Console.WriteLine($"Account Type: {accountType}");
                Console.WriteLine($"Initial Balance: {account.Balance:C}");

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError creating account: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static void ShowBankReports()
        {
            Console.Clear();
            Console.WriteLine(bank.GenerateBankReport());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
```

## Phase 5: Testing and Final Polish

### Step 5.1: Test All Features

Create a test plan and verify each feature:

1. **Account Creation**
   - Create checking account with $500
   - Create savings account with $1000
   - Try creating savings with $50 (should fail)

2. **Deposits**
   - Deposit $200 to checking
   - Deposit $50 to savings
   - Try depositing negative amount (should fail)

3. **Withdrawals**
   - Withdraw $100 from checking
   - Withdraw $50 from savings (check remaining withdrawals)
   - Try overdrawing (should fail)

4. **Interest**
   - Apply interest to savings
   - Verify interest calculation

5. **Transaction History**
   - View history for each account
   - Verify all transactions appear

6. **Multiple Accounts**
   - Create second account for same customer
   - Switch between accounts

7. **Error Handling**
   - Try invalid account numbers
   - Try invalid amounts
   - Try withdrawing more than balance

### Step 5.2: Add Final Polish

```csharp
// Add this helper class for better console UI
public static class ConsoleHelper
{
    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=".PadRight(50, '='));
        Console.WriteLine(title.ToUpper().PadLeft(25 + title.Length / 2));
        Console.WriteLine("=".PadRight(50, '='));
        Console.ResetColor();
        Console.WriteLine();
    }
}
```

## Project Completion Checklist ✅

- [ ] Transaction class works correctly
- [ ] BankAccount abstract class is properly defined
- [ ] CheckingAccount implements all required methods
- [ ] SavingsAccount implements all required methods with limits
- [ ] Customer class manages customer info and accounts
- [ ] Bank class manages all accounts and customers
- [ ] Main menu system works
- [ ] Account creation works for both types
- [ ] Deposits work with validation
- [ ] Withdrawals work with account-specific rules
- [ ] Balance inquiry works
- [ ] Transaction history displays correctly
- [ ] Interest calculation works for savings
- [ ] Error handling catches and displays errors gracefully
- [ ] Input validation prevents invalid entries
- [ ] All edge cases are handled
- [ ] Code is well-commented
- [ ] Program runs without crashes

## Common Issues and Solutions

### Issue: Account numbers not unique
**Solution:** Ensure the static counter increments properly
```csharp
private static int _nextAccountId = 1000;
// In constructor:
AccountNumber = $"{prefix}-{DateTime.Now.Year}-{_nextAccountId++:D4}";
```

### Issue: Withdrawal count not resetting monthly
**Solution:** Check month/year change in Withdraw method
```csharp
if (DateTime.Now.Month != lastWithdrawalReset.Month || 
    DateTime.Now.Year != lastWithdrawalReset.Year)
{
    withdrawalsThisMonth = 0;
    lastWithdrawalReset = DateTime.Now;
}
```

### Issue: Decimal precision in financial calculations
**Solution:** Always use decimal for money, never double/float
```csharp
decimal balance = 0m; // 'm' suffix indicates decimal literal
```

### Issue: Console closing too fast
**Solution:** Add ReadKey() at appropriate places
```csharp
Console.WriteLine("Press any key to continue...");
Console.ReadKey();
```

## Congratulations! 🎉

You've successfully built a complete banking system! This project demonstrates:

- Object-Oriented Programming principles
- Inheritance and polymorphism
- Collections and data management
- Input validation and error handling
- User interface design
- Real-world business logic

**What to do next:**
1. Add more features (transfers, bill pay, etc.)
2. Add data persistence (save to files)
3. Create a web version with ASP.NET Core
4. Add unit tests
5. Share your project on GitHub

Remember: This is just the beginning. Every expert developer started exactly where you are now. Keep coding, keep learning, and most importantly, keep having fun! 🚀