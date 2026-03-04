using System;

namespace BankingSystem
{
    /// <summary>
    /// Represents a single transaction on an account
    /// </summary>
    public class Transaction
    {
        // Properties
        public string TransactionId { get; }
        public DateTime Date { get; }
        public string Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public string Description { get; }

        /// <summary>
        /// Create a new transaction
        /// </summary>
        public Transaction(string type, decimal amount, decimal balanceAfter, string description = "")
        {
            TransactionId = GenerateTransactionId();
            Date = DateTime.Now;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Description = string.IsNullOrWhiteSpace(description) ? type : description;
        }

        /// <summary>
        /// Generate a unique transaction ID
        /// </summary>
        private static string GenerateTransactionId()
        {
            return $"TXN-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }

        /// <summary>
        /// Get formatted transaction info
        /// </summary>
        public override string ToString()
        {
            string sign = Amount >= 0 ? "+" : "";
            return $"{Date:yyyy-MM-dd HH:mm:ss} | {Type,-10} | {sign}{Amount,12:C} | {BalanceAfter,12:C} | {Description}";
        }

        /// <summary>
        /// Get short transaction summary
        /// </summary>
        public string ToShortString()
        {
            string sign = Amount >= 0 ? "+" : "";
            return $"{Date:MM-dd HH:mm} {Type}: {sign}{Amount:C} (Balance: {BalanceAfter:C})";
        }
    }

    /// <summary>
    /// Transaction type constants
    /// </summary>
    public static class TransactionTypes
    {
        public const string Deposit = "Deposit";
        public const string Withdrawal = "Withdrawal";
        public const string Transfer = "Transfer";
        public const string TransferIn = "Transfer In";
        public const string TransferOut = "Transfer Out";
        public const string Fee = "Fee";
        public const string Interest = "Interest";
        public const string Adjustment = "Adjustment";
    }
}