# Final Project: Simple Banking System 🏦

## Project Overview

Congratulations! You've completed all 8 modules of the C# fundamentals course. Now it's time to put everything you've learned into practice by building a real-world application: a **Simple Banking System**.

This project will combine all the concepts you've learned:
- Variables and data types
- Control structures (if/else, switch)
- Loops
- Arrays and collections
- Methods
- Classes and Object-Oriented Programming
- Exception handling

## Project Goals 🎯

Build a console-based banking system that allows:
1. Creating new bank accounts
2. Depositing money
3. Withdrawing money
4. Checking account balance
5. Viewing transaction history
6. Multiple account types (Checking, Savings)
7. Interest calculation for savings accounts
8. Basic validation and error handling

## Learning Objectives 📚

By completing this project, you will:
- Apply OOP principles in a real scenario
- Design and implement multiple interacting classes
- Handle user input and validation
- Manage collections of objects
- Implement business logic
- Practice error handling
- Create a user-friendly console interface

## Project Requirements 📋

### Core Features (Must Have)

1. **Account Management**
   - Create new accounts with unique account numbers
   - Store account holder information (name, address, phone)
   - Different account types (Checking, Savings)
   - Minimum balance requirements

2. **Transactions**
   - Deposit money into accounts
   - Withdraw money from accounts
   - Prevent overdrafts (can't withdraw more than balance)
   - Record all transactions with date/time

3. **Balance Inquiry**
   - View current balance
   - View account details
   - View transaction history

4. **Interest System** (for Savings accounts)
   - Calculate monthly interest
   - Interest rate: 2% for Savings accounts
   - Automatically add interest when checking balance

### Additional Features (Nice to Have)

5. **Transfer between accounts**
6. **Monthly statements**
7. **Search transactions by date**
8. **Multiple currencies**
9. **Admin functions** (view all accounts)

## Technical Specifications 🔧

### Required Classes

```
BankAccount (abstract base class)
├── CheckingAccount
└── SavingsAccount

Transaction
Customer
Bank
Program (UI)
```

### Class Details

#### BankAccount (abstract)
- Properties:
  - AccountNumber (string, read-only, auto-generated)
  - CustomerName (string)
  - Balance (decimal, protected set)
  - Transactions (List<Transaction>)
  - IsActive (bool)
  - CreatedDate (DateTime)
- Methods:
  - Deposit(decimal amount) - virtual
  - Withdraw(decimal amount) - abstract
  - GetBalance() - returns current balance
  - GetTransactionHistory() - returns formatted history
  - ApplyInterest() - virtual (empty in base)

#### CheckingAccount
- Inherits from BankAccount
- No interest
- May have monthly fee
- Override Withdraw() to implement checking rules

#### SavingsAccount
- Inherits from BankAccount
- Has interest rate (2%)
- Minimum balance requirement ($100)
- Limited withdrawals per month (3)
- Override Withdraw() to implement savings rules
- Override ApplyInterest() to calculate interest

#### Transaction
- Properties:
  - TransactionId (string)
  - Date (DateTime)
  - Type (string: "Deposit", "Withdrawal", "Interest", "Fee")
  - Amount (decimal)
  - Description (string)
  - BalanceAfter (decimal)

#### Customer
- Properties:
  - CustomerId (string)
  - FirstName (string)
  - LastName (string)
  - Email (string)
  - Phone (string)
  - Address (string)
  - Accounts (List<BankAccount>)

#### Bank
- Properties:
  - Name (string)
  - Customers (List<Customer>)
  - AllAccounts (Dictionary<string, BankAccount>)
- Methods:
  - CreateAccount(Customer customer, string accountType)
  - FindAccount(string accountNumber)
  - ProcessTransaction(string accountNumber, Transaction transaction)
  - GenerateReport()

#### Program (UI)
- Main menu system
- User input handling
- Display formatting
- Navigation between features

## User Interface Flow 🖥️

```
=====================================
    WELCOME TO SIMPLE BANKING SYSTEM
=====================================

Main Menu:
1. Create New Account
2. Deposit Money
3. Withdraw Money
4. Check Balance
5. View Transaction History
6. View Account Details
7. Exit

Enter your choice (1-7): 
```

### Sample Screens

#### Create Account Screen:
```
--- CREATE NEW ACCOUNT ---

Select Account Type:
1. Checking Account
2. Savings Account

Enter choice: 2

Customer Information:
First Name: John
Last Name: Doe
Email: john.doe@email.com
Phone: 555-0123
Address: 123 Main St, City

Initial Deposit: $500

✓ Savings account created successfully!
Your account number is: SAV-2024-0001
```

#### Deposit Screen:
```
--- DEPOSIT MONEY ---

Enter account number: SAV-2024-0001
Account holder: John Doe
Current balance: $500.00

Enter deposit amount: $200

✓ Deposit successful!
New balance: $700.00

Press any key to continue...
```

#### Withdrawal Screen:
```
--- WITHDRAW MONEY ---

Enter account number: SAV-2024-0001
Account holder: John Doe
Account type: Savings
Current balance: $700.00
Available for withdrawal: $700.00
Remaining withdrawals this month: 2/3

Enter withdrawal amount: $50.00

✓ Withdrawal successful!
New balance: $650.00
Remaining withdrawals: 1/3

Press any key to continue...
```

#### Transaction History:
```
--- TRANSACTION HISTORY ---
Account: SAV-2024-0001 (John Doe)

Date                Type        Amount      Balance     Description
------------------------------------------------------------------------
2024-01-15 10:30    Deposit     +$500.00    $500.00     Initial deposit
2024-01-15 14:20    Withdrawal  -$50.00     $450.00     ATM withdrawal
2024-01-16 09:15    Deposit     +$200.00    $650.00     Check deposit
2024-02-01 00:00    Interest    +$1.08      $651.08     Monthly interest

Current Balance: $651.08
```

## Validation Rules ✅

### Account Creation
- Name cannot be empty
- Email must contain '@' and '.'
- Phone must be at least 10 digits
- Initial deposit must be > $0
- Savings account requires minimum $100 initial deposit

### Deposits
- Amount must be positive
- Maximum deposit: $10,000 per transaction
- Cannot deposit to closed accounts

### Withdrawals
- Amount must be positive
- Cannot exceed current balance
- Savings account: 
  - Minimum balance of $100 must remain
  - Maximum 3 withdrawals per month
- Cannot withdraw from closed accounts

### General
- Account numbers must exist
- All inputs must be validated
- Clear error messages for invalid inputs

## Error Handling 🐛

Handle these exceptions gracefully:
- Invalid account number
- Insufficient funds
- Invalid input (non-numeric)
- Maximum withdrawal limit exceeded
- Account closed or inactive
- Network/file errors (if saving data)

Example error messages:
```
ERROR: Account number 'ABC-123' not found.
Please check the account number and try again.

ERROR: Insufficient funds.
Current balance: $50.00, Withdrawal amount: $100.00

ERROR: Savings account withdrawal limit reached.
You have used all 3 withdrawals this month.
```

## Bonus Challenges 🌟

### Challenge 1: Data Persistence
Save account and transaction data to files so information persists between program runs.

### Challenge 2: Transfer Between Accounts
Add option to transfer money between accounts:
- From checking to savings
- Between different customers
- Transaction records for both accounts

### Challenge 3: Interest Calculator
Enhance interest calculation:
- Daily compound interest
- Different rates for different balance tiers
- Interest payment schedule

### Challenge 4: Admin Dashboard
Create an admin menu with:
- View all accounts
- Total bank deposits
- Average account balance
- Most active accounts
- Daily transaction summary

### Challenge 5: Bill Payments
Add bill payment feature:
- Add payees
- Schedule payments
- Recurring payments
- Payment history

## Project Deliverables 📦

Your submission should include:

1. **All source code files** (.cs)
   - BankAccount.cs
   - CheckingAccount.cs
   - SavingsAccount.cs
   - Transaction.cs
   - Customer.cs
   - Bank.cs
   - Program.cs

2. **Documentation**
   - Class diagram (UML)
   - Instructions to run the program
   - List of features implemented

3. **Sample Data**
   - Test accounts with transaction history
   - Screenshots of running program

## Evaluation Criteria 📊

Your project will be evaluated on:

| Criteria | Weight | Description |
|----------|--------|-------------|
| Functionality | 30% | All core features work correctly |
| Code Organization | 20% | Proper class structure, methods, naming |
| OOP Principles | 20% | Correct use of inheritance, encapsulation |
| Error Handling | 15% | Valid input, graceful error messages |
| User Interface | 10% | Clear, easy to navigate |
| Documentation | 5% | Code comments, instructions |

## Getting Started 🚀

### Step 1: Plan
- Draw a class diagram
- List all methods you'll need
- Plan the user interface flow

### Step 2: Create Base Classes
- Start with BankAccount (abstract)
- Add Transaction class
- Test basic functionality

### Step 3: Implement Derived Classes
- Create CheckingAccount
- Create SavingsAccount
- Test specific behaviors

### Step 4: Add Bank and Customer
- Manage collections of accounts
- Implement search functions
- Link customers to accounts

### Step 5: Build the UI
- Create menu system
- Implement each menu option
- Add input validation

### Step 6: Test Thoroughly
- Test all features
- Try to break it (invalid inputs)
- Fix any bugs

### Step 7: Polish
- Improve messages
- Add colors
- Format output nicely
- Add bonus features

## Hints and Tips 💡

1. **Start Simple**
   - Get one feature working at a time
   - First, just create accounts and deposit
   - Then add withdrawal, then history, etc.

2. **Use Lists for Collections**
   ```csharp
   List<Transaction> Transactions { get; set; }
   Dictionary<string, BankAccount> Accounts { get; set; }
   ```

3. **Generate Account Numbers**
   ```csharp
   string accountNumber = $"{type}-{DateTime.Now.Year}-{nextId:D4}";
   ```

4. **Format Currency**
   ```csharp
   Console.WriteLine($"Balance: {balance:C}"); // $1,234.56
   ```

5. **Date Formatting**
   ```csharp
   Console.WriteLine(transaction.Date.ToString("yyyy-MM-dd HH:mm"));
   ```

6. **Input Validation Helper**
   ```csharp
   decimal GetPositiveDecimal(string prompt)
   {
       while (true)
       {
           Console.Write(prompt);
           if (decimal.TryParse(Console.ReadLine(), out decimal result) && result > 0)
               return result;
           Console.WriteLine("Invalid input. Please enter a positive number.");
       }
   }
   ```

## Common Pitfalls to Avoid ⚠️

1. **Don't put all code in Program.cs**
   - Use separate classes for different responsibilities

2. **Don't ignore validation**
   - Always validate user input
   - Never assume users will enter correct data

3. **Don't use magic numbers**
   ```csharp
   // Bad
   if (balance < 100) { }
   
   // Good
   const decimal MINIMUM_BALANCE = 100m;
   if (balance < MINIMUM_BALANCE) { }
   ```

4. **Don't forget to handle edge cases**
   - What if user enters negative numbers?
   - What if account doesn't exist?
   - What if file operations fail?

## Final Thoughts 🌟

This project is your opportunity to demonstrate everything you've learned. Don't worry if it seems overwhelming at first - break it down into small, manageable pieces and tackle them one at a time.

The skills you'll gain from completing this project are exactly what employers look for:
- Breaking down complex problems
- Designing clean, organized code
- Building real, functional applications
- Handling errors and edge cases

**Remember**: Every professional developer started exactly where you are now. The only difference is they kept going when things got difficult.

**You've got this!** 🚀

---

Good luck with your banking system! If you get stuck, review the module examples and remember the problem-solving strategies you've learned throughout the course.