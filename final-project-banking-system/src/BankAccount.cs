using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystem
{
    /// <summary>
    /// Abstract base class for all bank accounts
    /// </summary>
    public abstract class BankAccount
    {
        // Static counter for generating account numbers
        private static int _nextAccountId = 1000;

        // Properties
        public string AccountNumber { get; }
        public string CustomerName { get; set; }
        public decimal Balance { get; protected set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; }
        public List<Transaction> Transactions { get; }

        /// <summary>
        /// Constructor for creating a new account
        /// </summary>
        protected BankAccount(string customerName, decimal initialDeposit)
        {
            AccountNumber = GenerateAccountNumber();
            CustomerName = customerName;
            Balance = initialDeposit;
            IsActive = true;
            CreatedDate = DateTime.Now;
            Transactions = new List<Transaction>();

            // Record initial deposit transaction
            if (initialDeposit > 0)
            {
                AddTransaction("Deposit", initialDeposit, Balance, "Initial deposit");
            }
        }

        /// <summary>
        /// Generate a unique account number based on account type
        /// </summary>
        private string GenerateAccountNumber()
        {
            string prefix = GetType().Name switch
            {
                nameof(SavingsAccount) => "SAV",
                nameof(CheckingAccount) => "CHK",
                _ => "ACC"
            };
            return $"{prefix}-{DateTime.Now.Year}-{_nextAccountId++:D4}";
        }

        /// <summary>
        /// Deposit money into the account
        /// </summary>
        public virtual void Deposit(decimal amount)
        {
            ValidateAccountActive();
            ValidatePositiveAmount(amount, "deposit");

            Balance += amount;
            AddTransaction("Deposit", amount, Balance, $"Deposit of {amount:C}");
        }

        /// <summary>
        /// Abstract withdraw method - each account type implements its own rules
        /// </summary>
        public abstract void Withdraw(decimal amount);

        /// <summary>
        /// Apply interest (virtual - can be overridden by derived classes)
        /// </summary>
        public virtual void ApplyInterest()
        {
            // Base implementation does nothing
        }

        /// <summary>
        /// Get formatted transaction history
        /// </summary>
        public string GetTransactionHistory()
        {
            if (Transactions.Count == 0)
                return "No transactions found.";

            var sb = new StringBuilder();
            sb.AppendLine($"\n=== Transaction History for Account {AccountNumber} ===");
            sb.AppendLine($"Holder: {CustomerName}");
            sb.AppendLine(new string('=', 70));
            sb.AppendLine($"{"Date",-20} {"Type",-15} {"Amount",12} {"Balance",12} {"Description",-20}");
            sb.AppendLine(new string('-', 70));

            foreach (var t in Transactions)
            {
                string amountStr = t.Amount >= 0 ? $"+{t.Amount:C}" : $"{t.Amount:C}";
                sb.AppendLine($"{t.Date:yyyy-MM-dd HH:mm,-20} {t.Type,-15} {amountStr,12} {t.BalanceAfter,12:C} {t.Description,-20}");
            }

            sb.AppendLine(new string('-', 70));
            sb.AppendLine($"Current Balance: {Balance:C}");
            sb.AppendLine(new string('=', 70));

            return sb.ToString();
        }

        /// <summary>
        /// Get account summary
        /// </summary>
        public override string ToString()
        {
            string status = IsActive ? "Active" : "Closed";
            return $"{AccountNumber} | {GetType().Name} | {CustomerName} | Balance: {Balance:C} | {status}";
        }

        /// <summary>
        /// Get detailed account information
        /// </summary>
        public virtual string GetAccountDetails()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\n{'='.PadRight(50, '=')}");
            sb.AppendLine($"ACCOUNT DETAILS");
            sb.AppendLine($"{'='.PadRight(50, '=')}");
            sb.AppendLine($"Account Number: {AccountNumber}");
            sb.AppendLine($"Account Type: {GetType().Name}");
            sb.AppendLine($"Holder: {CustomerName}");
            sb.AppendLine($"Balance: {Balance:C}");
            sb.AppendLine($"Status: {(IsActive ? "Active" : "Closed")}");
            sb.AppendLine($"Opened: {CreatedDate:yyyy-MM-dd}");
            sb.AppendLine($"Last Transaction: {(Transactions.Count > 0 ? Transactions[^1].Date:CreatedDate):yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Total Transactions: {Transactions.Count}");
            sb.AppendLine($"{'='.PadRight(50, '=')}");
            return sb.ToString();
        }

        // Helper methods for validation
        protected void ValidateAccountActive()
        {
            if (!IsActive)
                throw new InvalidOperationException($"Account {AccountNumber} is closed.");
        }

        protected void ValidatePositiveAmount(decimal amount, string operation)
        {
            if (amount <= 0)
                throw new ArgumentException($"{operation} amount must be positive. Attempted: {amount:C}");
        }

        protected void AddTransaction(string type, decimal amount, decimal balanceAfter, string description = "")
        {
            Transactions.Add(new Transaction(type, amount, balanceAfter, description));
        }
    }

    /// <summary>
    /// Savings Account - has minimum balance, interest, and withdrawal limits
    /// </summary>
    public class SavingsAccount : BankAccount
    {
        // Constants
        private const decimal MINIMUM_BALANCE = 100.00m;
        private const decimal INTEREST_RATE = 0.02m; // 2% annual
        private const int MAX_WITHDRAWALS_PER_MONTH = 3;

        // Properties
        public decimal InterestRate { get; }
        private int WithdrawalsThisMonth { get; set; }
        private DateTime LastWithdrawalReset { get; set; }

        public SavingsAccount(string customerName, decimal initialDeposit) 
            : base(customerName, initialDeposit)
        {
            if (initialDeposit < MINIMUM_BALANCE)
                throw new ArgumentException($"Savings account requires minimum balance of {MINIMUM_BALANCE:C}. Attempted: {initialDeposit:C}");

            InterestRate = INTEREST_RATE;
            WithdrawalsThisMonth = 0;
            LastWithdrawalReset = DateTime.Now;
        }

        public override void Withdraw(decimal amount)
        {
            ValidateAccountActive();
            ValidatePositiveAmount(amount, "Withdrawal");

            // Reset withdrawal count if new month
            if (LastWithdrawalReset.Month != DateTime.Now.Month || 
                LastWithdrawalReset.Year != DateTime.Now.Year)
            {
                WithdrawalsThisMonth = 0;
                LastWithdrawalReset = DateTime.Now;
            }

            // Check withdrawal limit
            if (WithdrawalsThisMonth >= MAX_WITHDRAWALS_PER_MONTH)
                throw new InvalidOperationException(
                    $"Maximum withdrawals ({MAX_WITHDRAWALS_PER_MONTH}) reached for this month.");

            // Check minimum balance
            if (Balance - amount < MINIMUM_BALANCE)
                throw new InvalidOperationException(
                    $"Withdrawal would put balance below minimum required {MINIMUM_BALANCE:C}. " +
                    $"Current balance: {Balance:C}, Available for withdrawal: {Balance - MINIMUM_BALANCE:C}");

            Balance -= amount;
            WithdrawalsThisMonth++;
            AddTransaction("Withdrawal", -amount, Balance, 
                $"Savings withdrawal ({WithdrawalsThisMonth}/{MAX_WITHDRAWALS_PER_MONTH})");
        }

        public override void ApplyInterest()
        {
            ValidateAccountActive();
            
            // Calculate monthly interest
            decimal interest = Balance * (InterestRate / 12);
            Balance += interest;
            AddTransaction("Interest", interest, Balance, $"Monthly interest at {InterestRate:P}");
        }

        /// <summary>
        /// Get remaining withdrawals for current month
        /// </summary>
        public int GetRemainingWithdrawals()
        {
            if (LastWithdrawalReset.Month != DateTime.Now.Month || 
                LastWithdrawalReset.Year != DateTime.Now.Year)
            {
                return MAX_WITHDRAWALS_PER_MONTH;
            }
            return MAX_WITHDRAWALS_PER_MONTH - WithdrawalsThisMonth;
        }

        public override string GetAccountDetails()
        {
            return base.GetAccountDetails() +
                   $"Interest Rate: {InterestRate:P}\n" +
                   $"Minimum Balance: {MINIMUM_BALANCE:C}\n" +
                   $"Withdrawals this month: {WithdrawalsThisMonth}/{MAX_WITHDRAWALS_PER_MONTH}\n" +
                   $"Remaining withdrawals: {GetRemainingWithdrawals()}\n" +
                   $"{'='.PadRight(50, '=')}";
        }
    }

    /// <summary>
    /// Checking Account - no minimum balance, has monthly fee
    /// </summary>
    public class CheckingAccount : BankAccount
    {
        // Constants
        private const decimal MONTHLY_FEE = 5.00m;
        private const decimal FEE_WAIVER_BALANCE = 1000.00m;

        public decimal MonthlyFee { get; }
        private DateTime LastFeeDate { get; set; }

        public CheckingAccount(string customerName, decimal initialDeposit) 
            : base(customerName, initialDeposit)
        {
            MonthlyFee = MONTHLY_FEE;
            LastFeeDate = DateTime.Now;
        }

        public override void Withdraw(decimal amount)
        {
            ValidateAccountActive();
            ValidatePositiveAmount(amount, "Withdrawal");

            if (amount > Balance)
                throw new InvalidOperationException(
                    $"Insufficient funds. Balance: {Balance:C}, Attempted: {amount:C}");

            Balance -= amount;
            AddTransaction("Withdrawal", -amount, Balance, "Checking withdrawal");
        }

        /// <summary>
        /// Apply monthly fee if applicable
        /// </summary>
        public void ApplyMonthlyFee()
        {
            ValidateAccountActive();

            // Check if it's been at least a month
            if ((DateTime.Now - LastFeeDate).Days < 30)
                return;

            // Waive fee if balance is high enough
            if (Balance >= FEE_WAIVER_BALANCE)
            {
                AddTransaction("Fee Waived", 0, Balance, "Monthly fee waived (balance > $1000)");
                LastFeeDate = DateTime.Now;
                return;
            }

            // Apply fee if balance is sufficient
            if (Balance >= MonthlyFee)
            {
                Balance -= MonthlyFee;
                AddTransaction("Fee", -MonthlyFee, Balance, "Monthly maintenance fee");
                LastFeeDate = DateTime.Now;
            }
            else
            {
                // Insufficient balance for fee - this would be handled by bank policy
                throw new InvalidOperationException(
                    $"Insufficient balance to pay monthly fee of {MonthlyFee:C}. Balance: {Balance:C}");
            }
        }

        public override string GetAccountDetails()
        {
            string feeStatus = Balance >= FEE_WAIVER_BALANCE ? "Waived (balance > $1000)" : $"${MonthlyFee}";
            return base.GetAccountDetails() +
                   $"Monthly Fee: {feeStatus}\n" +
                   $"Last Fee Applied: {LastFeeDate:yyyy-MM-dd}\n" +
                   $"Next Fee Due: {LastFeeDate.AddMonths(1):yyyy-MM-dd}\n" +
                   $"{'='.PadRight(50, '=')}";
        }
    }
}