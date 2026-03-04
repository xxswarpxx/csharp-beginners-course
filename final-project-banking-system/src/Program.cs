using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingSystem
{
    class Program
    {
        private static Bank _bank;
        private static Customer _currentCustomer;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Simple Banking System";

            InitializeBank();
            MainMenu();
        }

        static void InitializeBank()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("    SIMPLE BANKING SYSTEM v1.0");
            Console.WriteLine("=====================================\n");

            Console.Write("Enter bank name: ");
            string bankName = Console.ReadLine();
            
            _bank = new Bank(string.IsNullOrWhiteSpace(bankName) ? "MyBank" : bankName);
            
            Console.WriteLine($"\n✓ Bank '{_bank.Name}' initialized successfully!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=====================================");
                Console.WriteLine($"    {_bank.Name.ToUpper()}");
                Console.WriteLine($"=====================================");
                Console.WriteLine();
                Console.WriteLine("MAIN MENU:");
                Console.WriteLine("1. Create New Customer");
                Console.WriteLine("2. Open New Account");
                Console.WriteLine("3. Deposit Money");
                Console.WriteLine("4. Withdraw Money");
                Console.WriteLine("5. Transfer Money");
                Console.WriteLine("6. View Account Details");
                Console.WriteLine("7. View Transaction History");
                Console.WriteLine("8. Apply Interest (Savings Accounts)");
                Console.WriteLine("9. View All Accounts");
                Console.WriteLine("10. Bank Reports");
                Console.WriteLine("11. Exit");
                Console.WriteLine();
                Console.Write("Enter your choice (1-11): ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateNewCustomer();
                            break;
                        case "2":
                            OpenNewAccount();
                            break;
                        case "3":
                            DepositMoney();
                            break;
                        case "4":
                            WithdrawMoney();
                            break;
                        case "5":
                            TransferMoney();
                            break;
                        case "6":
                            ViewAccountDetails();
                            break;
                        case "7":
                            ViewTransactionHistory();
                            break;
                        case "8":
                            ApplyInterest();
                            break;
                        case "9":
                            ViewAllAccounts();
                            break;
                        case "10":
                            ShowBankReports();
                            break;
                        case "11":
                            Console.WriteLine("\nThank you for banking with us. Goodbye!");
                            return;
                        default:
                            Console.WriteLine("\nInvalid choice! Press any key to try again...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nError: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void CreateNewCustomer()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("        CREATE NEW CUSTOMER");
            Console.WriteLine("=====================================\n");

            try
            {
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

                Customer customer = _bank.CreateCustomer(firstName, lastName, email, phone, address);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Customer created successfully!");
                Console.ResetColor();
                Console.WriteLine($"Customer ID: {customer.CustomerId}");
                Console.WriteLine($"Name: {customer.FullName}");
                Console.WriteLine($"Email: {customer.Email}");
                Console.WriteLine($"Phone: {customer.Phone}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError creating customer: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void OpenNewAccount()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("          OPEN NEW ACCOUNT");
            Console.WriteLine("=====================================\n");

            // Find customer
            Customer customer = FindCustomer();
            if (customer == null) return;

            Console.WriteLine($"\nCustomer: {customer.FullName}");
            Console.WriteLine($"Customer ID: {customer.CustomerId}");
            Console.WriteLine();

            // Select account type
            Console.WriteLine("Account Types:");
            Console.WriteLine("1. Savings Account (Minimum balance: $100)");
            Console.WriteLine("2. Checking Account");
            Console.Write("Select account type (1-2): ");
            
            string typeChoice = Console.ReadLine();
            string accountType = typeChoice == "1" ? "savings" : typeChoice == "2" ? "checking" : null;

            if (accountType == null)
            {
                Console.WriteLine("\nInvalid account type selection!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            // Get initial deposit
            decimal minDeposit = accountType == "savings" ? 100m : 0m;
            Console.Write($"\nInitial deposit (minimum ${minDeposit}): $");
            
            if (!decimal.TryParse(Console.ReadLine(), out decimal deposit) || deposit < minDeposit)
            {
                Console.WriteLine($"\nInvalid deposit amount! Minimum is ${minDeposit}");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            // Create account
            BankAccount account = _bank.CreateAccount(customer, accountType, deposit);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ Account created successfully!");
            Console.ResetColor();
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Account Type: {accountType}");
            Console.WriteLine($"Initial Balance: {account.Balance:C}");
            Console.WriteLine($"Opened: {account.CreatedDate:yyyy-MM-dd HH:mm}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void DepositMoney()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("          DEPOSIT MONEY");
            Console.WriteLine("=====================================\n");

            BankAccount account = FindAccount();
            if (account == null) return;

            Console.WriteLine($"\nAccount: {account.AccountNumber}");
            Console.WriteLine($"Holder: {account.CustomerName}");
            Console.WriteLine($"Current Balance: {account.Balance:C}");
            Console.WriteLine($"Account Type: {account.GetType().Name}");

            Console.Write($"\nEnter deposit amount: $");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            _bank.Deposit(account.AccountNumber, amount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ Deposit successful!");
            Console.ResetColor();
            Console.WriteLine($"New Balance: {account.Balance:C}");
            Console.WriteLine($"Transaction ID: {account.Transactions.Last().TransactionId}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void WithdrawMoney()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("          WITHDRAW MONEY");
            Console.WriteLine("=====================================\n");

            BankAccount account = FindAccount();
            if (account == null) return;

            Console.WriteLine($"\nAccount: {account.AccountNumber}");
            Console.WriteLine($"Holder: {account.CustomerName}");
            Console.WriteLine($"Current Balance: {account.Balance:C}");
            Console.WriteLine($"Account Type: {account.GetType().Name}");

            if (account is SavingsAccount savings)
            {
                Console.WriteLine($"Remaining withdrawals this month: {savings.GetRemainingWithdrawals()}");
            }

            Console.Write($"\nEnter withdrawal amount: $");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            _bank.Withdraw(account.AccountNumber, amount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ Withdrawal successful!");
            Console.ResetColor();
            Console.WriteLine($"New Balance: {account.Balance:C}");
            Console.WriteLine($"Transaction ID: {account.Transactions.Last().TransactionId}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void TransferMoney()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("          TRANSFER MONEY");
            Console.WriteLine("=====================================\n");

            Console.WriteLine("FROM ACCOUNT:");
            BankAccount fromAccount = FindAccount();
            if (fromAccount == null) return;

            Console.WriteLine($"\nFROM: {fromAccount.AccountNumber} - {fromAccount.CustomerName}");
            Console.WriteLine($"Balance: {fromAccount.Balance:C}");
            Console.WriteLine();

            Console.WriteLine("TO ACCOUNT:");
            BankAccount toAccount = FindAccount();
            if (toAccount == null) return;

            Console.WriteLine($"\nTO: {toAccount.AccountNumber} - {toAccount.CustomerName}");
            Console.WriteLine($"Balance: {toAccount.Balance:C}");
            Console.WriteLine();

            Console.Write("Enter transfer amount: $");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            _bank.Transfer(fromAccount.AccountNumber, toAccount.AccountNumber, amount);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ Transfer successful!");
            Console.ResetColor();
            Console.WriteLine($"New {fromAccount.AccountNumber} Balance: {fromAccount.Balance:C}");
            Console.WriteLine($"New {toAccount.AccountNumber} Balance: {toAccount.Balance:C}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ViewAccountDetails()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("        ACCOUNT DETAILS");
            Console.WriteLine("=====================================\n");

            BankAccount account = FindAccount();
            if (account == null) return;

            Console.WriteLine(account.GetAccountDetails());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ViewTransactionHistory()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("      TRANSACTION HISTORY");
            Console.WriteLine("=====================================\n");

            BankAccount account = FindAccount();
            if (account == null) return;

            Console.WriteLine(account.GetTransactionHistory());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ApplyInterest()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("      APPLY INTEREST");
            Console.WriteLine("=====================================\n");

            _bank.ApplyInterestToAllAccounts();
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ Interest applied to all savings accounts!");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ViewAllAccounts()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("         ALL ACCOUNTS");
            Console.WriteLine("=====================================\n");

            if (_bank.AllAccounts.Count == 0)
            {
                Console.WriteLine("No accounts in the system.");
            }
            else
            {
                var activeAccounts = _bank.AllAccounts.Values.Where(a => a.IsActive).OrderBy(a => a.AccountNumber);
                var closedAccounts = _bank.AllAccounts.Values.Where(a => !a.IsActive).OrderBy(a => a.AccountNumber);

                Console.WriteLine($"ACTIVE ACCOUNTS ({activeAccounts.Count()}):");
                Console.WriteLine(new string('-', 50));
                foreach (var account in activeAccounts)
                {
                    Console.WriteLine($"  {account}");
                }

                if (closedAccounts.Any())
                {
                    Console.WriteLine($"\nCLOSED ACCOUNTS ({closedAccounts.Count()}):");
                    Console.WriteLine(new string('-', 50));
                    foreach (var account in closedAccounts)
                    {
                        Console.WriteLine($"  {account}");
                    }
                }

                Console.WriteLine($"\nTotal Accounts: {_bank.AllAccounts.Count}");
                Console.WriteLine($"Active: {activeAccounts.Count()}, Closed: {closedAccounts.Count()}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void ShowBankReports()
        {
            Console.Clear();
            Console.WriteLine(_bank.GenerateBankReport());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Helper methods
        static Customer FindCustomer()
        {
            Console.Write("Enter Customer ID or Email: ");
            string searchTerm = Console.ReadLine();

            Customer customer = _bank.FindCustomer(searchTerm) ?? _bank.FindCustomerByEmail(searchTerm);

            if (customer == null)
            {
                Console.WriteLine("\nCustomer not found!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return null;
            }

            return customer;
        }

        static BankAccount FindAccount()
        {
            Console.Write("Enter Account Number: ");
            string accountNumber = Console.ReadLine();

            BankAccount account = _bank.FindAccount(accountNumber);

            if (account == null)
            {
                Console.WriteLine($"\nAccount {accountNumber} not found!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return null;
            }

            return account;
        }
    }
}