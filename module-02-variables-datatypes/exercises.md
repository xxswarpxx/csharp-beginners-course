# Module 02: Variables and Data Types - Exercises

## Exercise 1: Personal Information Card 🪪
**Difficulty:** ⭐☆☆☆☆

Create variables to store and display personal information:

```csharp
// TODO: Create variables for:
// - Your name (string)
// - Your age (int)
// - Your height in meters (double)
// - Whether you're a student (bool)

// Display them in a formatted card
```

**Expected Output:**
```
=== PERSONAL INFO CARD ===
Name: John Doe
Age: 25
Height: 1.75 m
Student: True
==========================
```

## Exercise 2: Temperature Converter 🌡️
**Difficulty:** ⭐☆☆☆☆

Write a program that converts Celsius to Fahrenheit and Kelvin.

```csharp
// TODO:
// 1. Ask user for temperature in Celsius
// 2. Store in appropriate variable
// 3. Convert to Fahrenheit: (C × 9/5) + 32
// 4. Convert to Kelvin: C + 273.15
// 5. Display all three temperatures
```

**Example Output:**
```
Enter temperature in Celsius: 25

Temperature Conversions:
Celsius: 25°C
Fahrenheit: 77°F
Kelvin: 298.15K
```

## Exercise 3: Rectangle Calculator 📐
**Difficulty:** ⭐⭐☆☆☆

Calculate area and perimeter of a rectangle.

```csharp
// TODO:
// 1. Ask for length and width (use double)
// 2. Calculate area = length × width
// 3. Calculate perimeter = 2 × (length + width)
// 4. Display results with 2 decimal places
```

**Example Output:**
```
Enter length: 5.5
Enter width: 3.2

Rectangle Measurements:
Length: 5.50
Width: 3.20
Area: 17.60 square units
Perimeter: 17.40 units
```

## Exercise 4: Bank Account Balance 💰
**Difficulty:** ⭐⭐☆☆☆

Simulate bank account transactions.

```csharp
// TODO:
// 1. Create decimal variable for balance (start at 1000.00m)
// 2. Ask for deposit amount and add to balance
// 3. Ask for withdrawal amount and subtract from balance
// 4. Display final balance with currency formatting
// 5. Ensure balance never goes negative
```

**Example Output:**
```
Initial Balance: $1,000.00

Enter deposit amount: 500.50
Deposited: $500.50

Enter withdrawal amount: 200.25
Withdrew: $200.25

Final Balance: $1,300.25
```

## Exercise 5: Type Conversion Practice 🔄
**Difficulty:** ⭐⭐☆☆☆

Practice different type conversions.

```csharp
// TODO:
// 1. Create an int variable with value 100
// 2. Convert it to double (implicit)
// 3. Create a double with value 99.99
// 4. Convert it to int (explicit - what happens?)
// 5. Create a string with value "123"
// 6. Convert it to int using Parse()
// 7. Create a string with value "45.67"
// 8. Convert it to double using TryParse()
// 9. Display all results
```

**Expected Output:**
```
int to double: 100 → 100.00
double to int: 99.99 → 99 (decimal lost!)
string to int: "123" → 123
string to double: "45.67" → 45.67
```

## Exercise 6: Character ASCII Values 🔤
**Difficulty:** ⭐⭐☆☆☆

Explore character encoding.

```csharp
// TODO:
// 1. Ask user for a single character
// 2. Store it as char
// 3. Convert to int to get ASCII value
// 4. Display the character and its ASCII value
// 5. Show next 3 characters in ASCII sequence
```

**Example Output:**
```
Enter a character: A

'A' ASCII value: 65
Next characters:
B (66)
C (67)
D (68)
```

## Exercise 7: Circle Calculator ⭕
**Difficulty:** ⭐⭐☆☆☆

Calculate circle properties using constants.

```csharp
// TODO:
// 1. Declare PI as constant (3.14159)
// 2. Ask user for radius
// 3. Calculate diameter = 2 × radius
// 4. Calculate circumference = 2 × PI × radius
// 5. Calculate area = PI × radius²
// 6. Display all results
```

**Example Output:**
```
Enter radius: 5

Circle with radius 5:
Diameter: 10 units
Circumference: 31.42 units
Area: 78.54 square units
```

## Exercise 8: Grade Calculator 📊
**Difficulty:** ⭐⭐☆☆☆

Calculate average grade and determine letter grade.

```csharp
// TODO:
// 1. Ask for three test scores (use double)
// 2. Calculate average
// 3. Determine letter grade:
//    A: 90-100
//    B: 80-89
//    C: 70-79
//    D: 60-69
//    F: Below 60
// 4. Display average with 1 decimal and letter grade
```

**Example Output:**
```
Enter test score 1: 85.5
Enter test score 2: 92.0
Enter test score 3: 78.5

Average Score: 85.3
Letter Grade: B
```

## Exercise 9: Time Calculator ⏰
**Difficulty:** ⭐⭐⭐☆☆

Convert seconds to hours, minutes, seconds.

```csharp
// TODO:
// 1. Ask user for number of seconds (int)
// 2. Calculate hours (3600 seconds per hour)
// 3. Calculate remaining minutes (60 seconds per minute)
// 4. Calculate remaining seconds
// 5. Display in format HH:MM:SS
```

**Example Output:**
```
Enter seconds: 3665

3665 seconds = 01:01:05
(1 hour, 1 minute, 5 seconds)
```

## Exercise 10: Currency Converter 💱
**Difficulty:** ⭐⭐⭐☆☆

Convert between different currencies.

```csharp
// TODO:
// 1. Create constants for exchange rates:
//    USD to EUR: 0.85
//    USD to GBP: 0.73
//    USD to JPY: 110.25
// 2. Ask user for amount in USD
// 3. Convert to all three currencies
// 4. Display with proper formatting
```

**Example Output:**
```
Enter amount in USD: 100.00

Currency Conversions:
EUR: €85.00
GBP: £73.00
JPY: ¥11,025.00
```

## Exercise 11: BMI Calculator 🏋️
**Difficulty:** ⭐⭐⭐☆☆

Calculate Body Mass Index.

```csharp
// TODO:
// 1. Ask for weight in kg (double)
// 2. Ask for height in meters (double)
// 3. Calculate BMI = weight / (height × height)
// 4. Display BMI with 1 decimal
// 5. Show category:
//    Below 18.5: Underweight
//    18.5-24.9: Normal weight
//    25-29.9: Overweight
//    30+: Obese
```

**Example Output:**
```
Enter weight (kg): 70.5
Enter height (m): 1.75

Your BMI: 23.0
Category: Normal weight
```

## Exercise 12: Shopping Cart 🛒
**Difficulty:** ⭐⭐⭐☆☆

Calculate total with tax and discount.

```csharp
// TODO:
// 1. Ask for three item prices
// 2. Calculate subtotal
// 3. Apply 10% discount if subtotal > $100
// 4. Calculate tax (8%)
// 5. Display:
//    - Subtotal
//    - Discount (if applicable)
//    - Tax
//    - Final total
```

**Example Output:**
```
Item 1 price: 45.99
Item 2 price: 32.50
Item 3 price: 28.75

Subtotal: $107.24
Discount (10%): -$10.72
After discount: $96.52
Tax (8%): $7.72
Final Total: $104.24
```

## Exercise 13: Data Type Sizes 📊
**Difficulty:** ⭐⭐⭐☆☆

Research and display the sizes and ranges of different data types.

```csharp
// TODO: Create a program that displays:
// - Size in bytes for each type (use sizeof() or known values)
// - Minimum value
// - Maximum value
// Format as a nice table
```

**Expected Output:**
```
=== C# DATA TYPES ===
Type      Size    Min                     Max
----------------------------------------------
byte      1       0                       255
int       4       -2,147,483,648          2,147,483,647
double    8       -1.8E+308                1.8E+308
decimal   16      -79,228,162,514,264...   79,228,162,514,264...
```

## Exercise 14: Variable Swap 🔄
**Difficulty:** ⭐⭐☆☆☆

Swap the values of two variables.

```csharp
// TODO:
// 1. Create two int variables: a = 5, b = 10
// 2. Display: "Before swap: a = 5, b = 10"
// 3. Swap their values without using a third variable
// 4. Display: "After swap: a = 10, b = 5"
```

**Bonus:** Do it with strings: swap "Hello" and "World"

## Exercise 15: Compound Interest Calculator 📈
**Difficulty:** ⭐⭐⭐⭐☆

Calculate compound interest.

```csharp
// TODO:
// 1. Ask for:
//    - Principal amount (decimal)
//    - Interest rate (double)
//    - Number of years (int)
//    - Compounds per year (int)
// 2. Formula: A = P(1 + r/n)^(nt)
// 3. Display result with currency formatting
```

**Example Output:**
```
Principal: $1000.00
Rate: 5%
Years: 10
Compounds per year: 12

Final amount: $1,647.01
Interest earned: $647.01
```

## Bonus Challenge: Scientific Calculator 🧮
**Difficulty:** ⭐⭐⭐⭐☆

Create a program that demonstrates precision differences.

```csharp
// TODO: Show the difference between float, double, and decimal
// 1. Calculate 1/3 using each type
// 2. Calculate 0.1 + 0.2 using each type
// 3. Multiply 0.1 by 10 ten times using each type
// 4. Display results and explain differences
```

**Expected Output:**
```
=== PRECISION COMPARISON ===

1/3:
float:  0.33333334
double: 0.3333333333333333
decimal:0.3333333333333333333333333333

0.1 + 0.2:
float:  0.30000001  ❌ Not exact
double: 0.3         ❌ Not exact (but close)
decimal:0.3         ✓ Exact!

Multiplying 0.1 × 10 ten times:
float:  9.999999... ❌ Accumulated error
double: 9.999999... ❌ Less error
decimal:10.0        ✓ Perfect!
```

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I declare and initialize variables of different types?
- [ ] Do I understand when to use int vs double vs decimal?
- [ ] Can I convert between types (implicit, explicit, methods)?
- [ ] Do I understand the precision limitations of float/double?
- [ ] Can I use const for fixed values?
- [ ] Do I know the difference between value types and reference types?
- [ ] Can I handle user input and convert strings to numbers?
- [ ] Do I understand arithmetic operations with different types?
- [ ] Can I format numbers (currency, decimal places, etc.)?
- [ ] Do I know how to avoid common pitfalls (division, overflow)?

## Reflection Questions 🤔

1. Why does C# need so many different numeric types?
2. When would you choose float over double? Double over decimal?
3. What happens to the fractional part when converting double to int?
4. Why is 0.1 + 0.2 not exactly 0.3 in binary floating-point?
5. How would you explain variables to a non-programmer?
