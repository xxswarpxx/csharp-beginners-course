using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BankingSystem
{
    /// <summary>
    /// Main bank class that manages customers and accounts
    /// </summary>
    public class Bank
    {
        // Properties
        public string Name { get; }
        public Dictionary<string, Customer> Customers { get; }
        public Dictionary<string, BankAccount> AllAccounts { get; }

        // Events
        public event EventHandler<TransactionEventArgs> TransactionProcessed;

        /// <summary>
        /// Create a new bank
        /// </summary>
        public Bank(string name)
        {
            Name = name;
            Customers = new Dictionary<string, Customer>();
            AllAccounts = new Dictionary<string, BankAccount>();
        }

        /// <summary>
        /// Create a new customer
        /// </summary>
        public Customer CreateCustomer(string firstName, string lastName, string email, string phone, string address)
        {
            var customer = new Customer(firstName, lastName, email, phone, address);
            Customers[customer.CustomerId] = customer;
            return customer;
        }

        /// <summary>
        /// Find customer by ID
        /// </summary>
        public Customer FindCustomer(string customerId)
        {
            return Customers.TryGetValue(customerId, out Customer customer) ? customer : null;
        }

        /// <summary>
        /// Find customer by email
        /// </summary>
        public Customer FindCustomerByEmail(string email)
        {
            return Customers.Values.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Create a new account for a customer
        /// </summary>
        public BankAccount CreateAccount(Customer customer, string accountType, decimal initialDeposit)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            BankAccount account = accountType.ToLower() switch
            {
                "savings" => new SavingsAccount(customer.FullName, initialDeposit),
                "checking" => new CheckingAccount(customer.FullName, initialDeposit),
                _ => throw new ArgumentException($"Invalid account type: {accountType}")
            };

            customer.AddAccount(account);
            AllAccounts[account.AccountNumber] = account;

            OnTransactionProcessed(new TransactionEventArgs
            {
                AccountNumber = account.AccountNumber,
                TransactionType = "Account Opened",
                Amount = initialDeposit,
                Message = $"New {accountType} account opened for {customer.FullName}"
            });

            return account;
        }

        /// <summary>
        /// Find account by number
        /// </summary>
        public BankAccount FindAccount(string accountNumber)
        {
            return AllAccounts.TryGetValue(accountNumber, out BankAccount account) ? account : null;
        }

        /// <summary>
        /// Deposit money into an account
        /// </summary>
        public void Deposit(string accountNumber, decimal amount)
        {
            var account = GetActiveAccount(accountNumber);
            account.Deposit(amount);

            OnTransactionProcessed(new TransactionEventArgs
            {
                AccountNumber = accountNumber,
                TransactionType = "Deposit",
                Amount = amount,
                Message = $"Deposited {amount:C} to account {accountNumber}"
            });
        }

        /// <summary>
        /// Withdraw money from an account
        /// </summary>
        public void Withdraw(string accountNumber, decimal amount)
        {
            var account = GetActiveAccount(accountNumber);
            account.Withdraw(amount);

            OnTransactionProcessed(new TransactionEventArgs
            {
                AccountNumber = accountNumber,
                TransactionType = "Withdrawal",
                Amount = -amount,
                Message = $"Withdrew {amount:C} from account {accountNumber}"
            });
        }

        /// <summary>
        /// Transfer money between accounts
        /// </summary>
        public void Transfer(string fromAccountNumber, string toAccountNumber, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be positive");

            var fromAccount = GetActiveAccount(fromAccountNumber);
            var toAccount = GetActiveAccount(toAccountNumber);

            if (fromAccount == toAccount)
                throw new InvalidOperationException("Cannot transfer to the same account");

            // Withdraw from source
            fromAccount.Withdraw(amount);

            try
            {
                // Deposit to destination
                toAccount.Deposit(amount);
            }
            catch
            {
                // Rollback if deposit fails
                fromAccount.Deposit(amount);
                throw;
            }

            OnTransactionProcessed(new TransactionEventArgs
            {
                AccountNumber = fromAccountNumber,
                TransactionType = "Transfer Out",
                Amount = -amount,
                Message = $"Transferred {amount:C} to account {toAccountNumber}"
            });

            OnTransactionProcessed(new TransactionEventArgs
            {
                AccountNumber = toAccountNumber,
                TransactionType = "Transfer In",
                Amount = amount,
                Message = $"Received {amount:C} from account {fromAccountNumber}"
            });
        }

        /// <summary>
        /// Apply interest to all savings accounts
        /// </summary>
        public void ApplyInterestToAllAccounts()
        {
            foreach (var account in AllAccounts.Values)
            {
                if (account is SavingsAccount savings && savings.IsActive)
                {
                    savings.ApplyInterest();
                }
            }
        }

        /// <summary>
        /// Apply monthly fees to checking accounts
        /// </summary>
        public void ApplyMonthlyFees()
        {
            foreach (var account in AllAccounts.Values)
            {
                if (account is CheckingAccount checking && checking.IsActive)
                {
                    checking.ApplyMonthlyFee();
                }
            }
        }

        /// <summary>
        /// Close an account
        /// </summary>
        public void CloseAccount(string accountNumber)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found");

            if (!account.IsActive)
                throw new InvalidOperationException("Account is already closed");

            if (account.Balance != 0)
                throw new InvalidOperationException($"Cannot close account with non-zero balance: {account.Balance:C}");

            account.IsActive = false;

            OnTransactionProcessed(new TransactionEventArgs
            {
                AccountNumber = accountNumber,
                TransactionType = "Account Closed",
                Amount = 0,
                Message = $"Account {accountNumber} closed"
            });
        }

        /// <summary>
        /// Generate bank report
        /// </summary>
        public string GenerateBankReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\n{'='.PadRight(70, '=')}");
            sb.AppendLine($"{Name.ToUpper()} - BANK REPORT");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"{'='.PadRight(70, '=')}");

            // Summary statistics
            var activeAccounts = AllAccounts.Values.Where(a => a.IsActive).ToList();
            decimal totalDeposits = activeAccounts.Sum(a => a.Balance);
            decimal avgBalance = activeAccounts.Any() ? activeAccounts.Average(a => a.Balance) : 0;

            sb.AppendLine($"\nSUMMARY STATISTICS");
            sb.AppendLine(new string('-', 40));
            sb.AppendLine($"Total Customers: {Customers.Count}");
            sb.AppendLine($"Total Accounts: {AllAccounts.Count}");
            sb.AppendLine($"Active Accounts: {activeAccounts.Count}");
            sb.AppendLine($"Total Deposits: {totalDeposits:C}");
            sb.AppendLine($"Average Balance: {avgBalance:C}");

            // Account type breakdown
            int savingsCount = activeAccounts.Count(a => a is SavingsAccount);
            int checkingCount = activeAccounts.Count(a => a is CheckingAccount);
            decimal savingsTotal = activeAccounts.Where(a => a is SavingsAccount).Sum(a => a.Balance);
            decimal checkingTotal = activeAccounts.Where(a => a is CheckingAccount).Sum(a => a.Balance);

            sb.AppendLine($"\nACCOUNT BREAKDOWN");
            sb.AppendLine(new string('-', 40));
            sb.AppendLine($"Savings Accounts: {savingsCount} (Total: {savingsTotal:C})");
            sb.AppendLine($"Checking Accounts: {checkingCount} (Total: {checkingTotal:C})");

            // Recent activity
            var allTransactions = AllAccounts.Values
                .SelectMany(a => a.Transactions)
                .OrderByDescending(t => t.Date)
                .Take(10);

            sb.AppendLine($"\nRECENT TRANSACTIONS (Last 10)");
            sb.AppendLine(new string('-', 40));
            foreach (var t in allTransactions)
            {
                sb.AppendLine($"  {t.ToShortString()}");
            }

            sb.AppendLine($"\n{'='.PadRight(70, '=')}");
            return sb.ToString();
        }

        /// <summary>
        /// Get account statement
        /// </summary>
        public string GetAccountStatement(string accountNumber)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found");

            return account.GetTransactionHistory();
        }

        // Helper method to get active account
        private BankAccount GetActiveAccount(string accountNumber)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new KeyNotFoundException($"Account {accountNumber} not found");

            if (!account.IsActive)
                throw new InvalidOperationException($"Account {accountNumber} is closed");

            return account;
        }

        // Event invoker
        protected virtual void OnTransactionProcessed(TransactionEventArgs e)
        {
            TransactionProcessed?.Invoke(this, e);
        }
    }

    /// <summary>
    /// Event arguments for transaction events
    /// </summary>
    public class TransactionEventArgs : EventArgs
    {
        public string AccountNumber { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; } = DateTime.Now;
    }
}