# Final Project: Banking System - Requirements

## Project Overview

Build a console-based banking system that demonstrates all the concepts learned throughout the course: classes, inheritance, polymorphism, exception handling, collections, and more.

## Core Requirements

### 1. Account Management
- Create different types of bank accounts (Checking, Savings)
- Each account must have:
  - Unique account number (auto-generated)
  - Account holder name
  - Current balance
  - Creation date
  - List of transactions
  - Status (active/closed)

### 2. Transaction Operations
- Deposit money into accounts
- Withdraw money from accounts
- Transfer money between accounts
- View transaction history
- Each transaction should record:
  - Transaction ID
  - Date and time
  - Type (Deposit, Withdrawal, Transfer, Fee, Interest)
  - Amount
  - Balance after transaction
  - Description

### 3. Account Types

#### Savings Account
- Minimum balance requirement: $100
- Interest rate: 2% annually
- Limited withdrawals: 3 per month
- Monthly interest calculation
- Cannot go below minimum balance

#### Checking Account
- No minimum balance
- Monthly maintenance fee: $5 (waived if balance > $1000)
- Unlimited transactions
- Overdraft protection (optional)

### 4. Banking System Features
- Create new customers
- Open accounts for customers
- Process deposits and withdrawals
- Transfer between accounts
- Calculate and apply interest
- Generate account statements
- Search transactions
- View all accounts summary

### 5. Validation Rules

#### Account Creation
- Name cannot be empty
- Initial deposit must be positive
- Savings account requires minimum $100 initial deposit
- Email must be valid (contains @ and .)
- Phone number must have 10 digits

#### Transactions
- Deposit amount must be positive
- Withdrawal amount must be positive
- Cannot withdraw more than balance
- Cannot withdraw from closed accounts
- Savings account respects withdrawal limits

### 6. Error Handling
- Handle invalid user input
- Prevent negative balances
- Validate account existence
- Handle insufficient funds
- Graceful error messages
- No program crashes

### 7. User Interface
- Clear menu system
- Easy navigation
- Formatted output
- Transaction receipts
- Account statements

## Menu Structure

```
=====================================
    WELCOME TO SIMPLE BANKING SYSTEM
=====================================

Main Menu:
1. Create New Customer
2. Open New Account
3. Deposit Money
4. Withdraw Money
5. Transfer Money
6. View Account Details
7. View Transaction History
8. Apply Interest (Savings Accounts)
9. View All Accounts
10. Exit

Enter your choice (1-10):
```

## Sample Outputs

### Account Creation
```
--- OPEN NEW ACCOUNT ---
Select Account Type:
1. Checking Account
2. Savings Account
Choice: 2

Customer ID: CUST-001
Initial Deposit: $500

✓ Savings account created successfully!
Account Number: SAV-2024-0001
Current Balance: $500.00
```

### Transaction
```
--- DEPOSIT MONEY ---
Enter Account Number: SAV-2024-0001
Account: John Doe (SAV-2024-0001)
Current Balance: $500.00

Enter amount to deposit: $200
✓ Deposit successful!
New Balance: $700.00
```

### Account Statement
```
=== ACCOUNT STATEMENT ===
Account: SAV-2024-0001 (Savings)
Holder: John Doe
Created: 2024-01-15
Status: Active

Date                Description                 Amount     Balance
───────────────────────────────────────────────────────────────
2024-01-15 10:30    Initial Deposit           +500.00     500.00
2024-01-20 14:15    Deposit                    +200.00     700.00
2024-01-25 09:30    Withdrawal                 -50.00     650.00
2024-02-01 00:00    Interest                    +1.08     651.08

Current Balance: $651.08
```

## Evaluation Criteria

| Criteria | Weight | Description |
|----------|--------|-------------|
| Functionality | 30% | All features work correctly |
| Code Organization | 20% | Proper class structure, separation of concerns |
| OOP Principles | 20% | Correct use of inheritance, encapsulation, polymorphism |
| Error Handling | 15% | Valid input, graceful error messages |
| User Interface | 10% | Clear, easy to navigate |
| Documentation | 5% | Code comments, readability |

## Bonus Features (Optional)
- Multiple currencies
- Bill payments
- Scheduled transfers
- Email notifications
- Export statements to CSV
- Admin dashboard
- Interest calculator with different rates
- Transaction categories
- Spending analysis
- Budget tracking