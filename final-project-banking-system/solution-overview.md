# Banking System - Solution Overview

## Architecture Design

The banking system is built using Object-Oriented Programming principles with a clean separation of concerns.

### Class Diagram

```
┌─────────────────┐       ┌─────────────────┐
│    Customer     │       │   BankAccount   │◄───────────┐
├─────────────────┤       ├─────────────────┤            │
│ - CustomerId    │       │ - AccountNumber │            │
│ - FirstName     │       │ - CustomerName  │            │
│ - LastName      │◄──────│ - Balance       │            │
│ - Email         │       │ - IsActive      │            │
│ - Phone         │       │ - CreatedDate   │            │
│ - Address       │       │ + Deposit()     │            │
│ + AddAccount()  │       │ + Withdraw()    │            │
│ + GetDetails()  │       │ + GetHistory()  │            │
└─────────────────┘       └────────┬────────┘            │
                                   │                      │
                          ┌────────┴────────┐            │
                          │                 │            │
                    ┌─────▼─────┐     ┌─────▼─────┐      │
                    │ Checking  │     │  Savings  │      │
                    │  Account  │     │  Account  │      │
                    ├───────────┤     ├───────────┤      │
                    │ - Fee     │     │ - Interest│      │
                    │ + Override│     │ - Limit   │      │
                    │   Withdraw│     │   Withdraw│      │
                    └───────────┘     └───────────┘      │
                                                          │
┌─────────────────┐                 ┌─────────────────┐   │
│   Transaction   │                 │      Bank       │   │
├─────────────────┤                 ├─────────────────┤   │
│ - TransactionId │                 │ - Name          │   │
│ - Date          │                 │ - Customers     │◄──┘
│ - Type          │                 │ - Accounts      │
│ - Amount        │                 │ + CreateCustomer│
│ - BalanceAfter  │                 │ + CreateAccount │
│ - Description   │                 │ + FindAccount() │
└─────────────────┘                 │ + GenerateReport│
                                    └─────────────────┘
```

## Key Design Decisions

### 1. Abstract Base Class for BankAccount
```csharp
public abstract class BankAccount
{
    // Common properties for all accounts
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; }
    
    // Abstract method - each account type implements differently
    public abstract void Withdraw(decimal amount);
    
    // Virtual method - can be overridden
    public virtual void ApplyInterest() { }
}
```

**Why?** This enforces that all account types implement withdrawal logic while sharing common functionality.

### 2. Transaction History as List
```csharp
public List<Transaction> Transactions { get; private set; }
```

**Why?** Using List<T> allows easy addition of transactions and provides built-in iteration capabilities.

### 3. Dictionary for Fast Account Lookup
```csharp
public Dictionary<string, BankAccount> AllAccounts { get; }
```

**Why?** O(1) lookup time when finding accounts by number.

### 4. Encapsulation with Private Setters
```csharp
public decimal Balance { get; private set; }
```

**Why?** Prevents external code from directly modifying balance, ensuring all changes go through proper methods.

### 5. Custom Exceptions
```csharp
public class InsufficientFundsException : Exception { }
public class InvalidTransactionException : Exception { }
```

**Why?** Provides specific error types for different failure scenarios.

## Implementation Guide

### Step 1: Create the Transaction Class
Start with the most basic building block - transactions record every operation.

### Step 2: Create BankAccount Base Class
Define common properties and methods that all accounts share.

### Step 3: Implement Account Types
Create SavingsAccount and CheckingAccount with their specific rules.

### Step 4: Create Customer Class
Customers own accounts and have personal information.

### Step 5: Create Bank Class
The Bank manages customers, accounts, and coordinates operations.

### Step 6: Build the User Interface
Create the console menu system to interact with users.

### Step 7: Add Validation and Error Handling
Ensure all operations are safe and provide clear error messages.

## Testing Strategy

### Unit Tests to Consider
```csharp
// Test account creation
void TestAccountCreation()
{
    var savings = new SavingsAccount("John", 500);
    Assert.Equal(500, savings.Balance);
    Assert.Throws<ArgumentException>(() => new SavingsAccount("John", 50));
}

// Test withdrawals
void TestWithdrawals()
{
    var account = new CheckingAccount("John", 500);
    account.Withdraw(200);
    Assert.Equal(300, account.Balance);
    Assert.Throws<InvalidOperationException>(() => account.Withdraw(400));
}

// Test transfers
void TestTransfer()
{
    var from = new CheckingAccount("John", 500);
    var to = new SavingsAccount("Jane", 100);
    bank.Transfer(from.AccountNumber, to.AccountNumber, 200);
    Assert.Equal(300, from.Balance);
    Assert.Equal(300, to.Balance);
}
```

### Edge Cases to Test
- Negative deposits
- Overdrawing accounts
- Invalid account numbers
- Null inputs
- Empty strings
- Special characters in names
- Maximum balance limits
- Concurrent transactions

## Performance Considerations

1. **Dictionary Lookups**: O(1) for finding accounts
2. **List Operations**: O(n) for searching, but n is small
3. **Transaction History**: Stored in memory, consider pagination for large histories
4. **String Operations**: Use StringBuilder for building large strings

## Security Considerations

1. **No sensitive data exposure**: Account numbers are generated, not SSN
2. **Input validation**: All user input is validated
3. **Transaction limits**: Prevent abuse with daily limits
4. **Audit trail**: All transactions are recorded

## Extension Points

The system is designed to be easily extended:

1. **New Account Types**: Just inherit from BankAccount
2. **Additional Features**: Add methods to Bank class
3. **Persistence**: Add Save/Load methods to Bank
4. **Web Interface**: Reuse business logic classes
5. **Multiple Currencies**: Add Currency property to Account

## Common Pitfalls to Avoid

1. **Direct balance modification**: Always use methods
2. **Missing validation**: Validate all inputs
3. **Poor error messages**: Be specific about what went wrong
4. **Not handling edge cases**: Test boundary conditions
5. **Tight coupling**: Use interfaces for loose coupling
6. **Magic numbers**: Use constants
7. **Code duplication**: Use base class for common code

## Success Criteria

Your implementation is successful if:

✅ All core features work without bugs  
✅ Code is well-organized with proper separation of concerns  
✅ OOP principles are correctly applied  
✅ Error handling prevents crashes  
✅ User interface is clear and intuitive  
✅ Transactions are accurately recorded  
✅ Different account types behave differently  
✅ Balance is always correct  

## Sample Test Data

```csharp
// Create customers
Customer alice = bank.CreateCustomer("Alice", "Johnson", "alice@email.com", "5551234567", "123 Main St");
Customer bob = bank.CreateCustomer("Bob", "Smith", "bob@email.com", "5559876543", "456 Oak Ave");

// Create accounts
BankAccount aliceSavings = bank.CreateAccount(alice, "savings", 1000);
BankAccount aliceChecking = bank.CreateAccount(alice, "checking", 500);
BankAccount bobSavings = bank.CreateAccount(bob, "savings", 2000);

// Perform transactions
bank.Deposit(aliceChecking.AccountNumber, 300);
bank.Withdraw(aliceSavings.AccountNumber, 200);
bank.Transfer(aliceChecking.AccountNumber, bobSavings.AccountNumber, 150);

// Apply interest
bank.ApplyInterestToAllAccounts();

// Generate reports
Console.WriteLine(bank.GenerateBankReport());
```