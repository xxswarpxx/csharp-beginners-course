using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystem
{
    /// <summary>
    /// Represents a bank customer
    /// </summary>
    public class Customer
    {
        // Static counter for customer IDs
        private static int _nextCustomerId = 1000;

        // Properties
        public string CustomerId { get; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime RegisteredDate { get; }
        public List<BankAccount> Accounts { get; }

        /// <summary>
        /// Create a new customer
        /// </summary>
        public Customer(string firstName, string lastName, string email, string phone, string address)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required");

            ValidateEmail(email);
            ValidatePhone(phone);

            CustomerId = $"CUST-{_nextCustomerId++:D4}";
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = FormatPhone(phone);
            Address = address ?? "Not provided";
            RegisteredDate = DateTime.Now;
            Accounts = new List<BankAccount>();
        }

        /// <summary>
        /// Add an account to this customer
        /// </summary>
        public void AddAccount(BankAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            Accounts.Add(account);
        }

        /// <summary>
        /// Remove an account from this customer
        /// </summary>
        public bool RemoveAccount(string accountNumber)
        {
            var account = Accounts.Find(a => a.AccountNumber == accountNumber);
            if (account != null)
            {
                account.IsActive = false;
                return Accounts.Remove(account);
            }
            return false;
        }

        /// <summary>
        /// Find an account by number
        /// </summary>
        public BankAccount FindAccount(string accountNumber)
        {
            return Accounts.Find(a => a.AccountNumber == accountNumber);
        }

        /// <summary>
        /// Get total balance across all accounts
        /// </summary>
        public decimal GetTotalBalance()
        {
            decimal total = 0;
            foreach (var account in Accounts)
            {
                if (account.IsActive)
                    total += account.Balance;
            }
            return total;
        }

        /// <summary>
        /// Get customer summary
        /// </summary>
        public override string ToString()
        {
            return $"{CustomerId} | {FullName} | {Email} | Accounts: {Accounts.Count}";
        }

        /// <summary>
        /// Get detailed customer information
        /// </summary>
        public string GetDetails()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\n{'='.PadRight(60, '=')}");
            sb.AppendLine($"CUSTOMER DETAILS");
            sb.AppendLine($"{'='.PadRight(60, '=')}");
            sb.AppendLine($"Customer ID: {CustomerId}");
            sb.AppendLine($"Name: {FullName}");
            sb.AppendLine($"Email: {Email}");
            sb.AppendLine($"Phone: {Phone}");
            sb.AppendLine($"Address: {Address}");
            sb.AppendLine($"Registered: {RegisteredDate:yyyy-MM-dd}");
            sb.AppendLine($"Total Balance: {GetTotalBalance():C}");
            sb.AppendLine($"\nAccounts ({Accounts.Count}):");
            sb.AppendLine(new string('-', 60));

            if (Accounts.Count == 0)
            {
                sb.AppendLine("  No accounts");
            }
            else
            {
                foreach (var account in Accounts)
                {
                    sb.AppendLine($"  {account}");
                }
            }

            sb.AppendLine($"{'='.PadRight(60, '=')}");
            return sb.ToString();
        }

        // Validation methods
        private void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required");

            if (!email.Contains("@") || !email.Contains("."))
                throw new ArgumentException("Invalid email format");
        }

        private void ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone number is required");

            // Remove non-digits and check length
            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 10)
                throw new ArgumentException("Phone number must have at least 10 digits");
        }

        private string FormatPhone(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            
            if (digits.Length == 10)
                return $"({digits.Substring(0,3)}) {digits.Substring(3,3)}-{digits.Substring(6,4)}";
            else if (digits.Length > 10)
                return $"+{digits.Substring(0, digits.Length-10)} ({digits.Substring(digits.Length-10,3)}) {digits.Substring(digits.Length-7,3)}-{digits.Substring(digits.Length-4)}";
            
            return phone; // Return original if can't format
        }
    }
}