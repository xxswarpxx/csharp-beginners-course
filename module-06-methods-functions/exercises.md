# Module 06: Methods and Functions - Exercises

## Exercise 1: Basic Calculator 🧮
**Difficulty:** ⭐☆☆☆☆

Create a set of methods that perform basic arithmetic operations.

**Requirements:**
1. Create methods for: Add, Subtract, Multiply, Divide
2. Each method takes two doubles and returns a double
3. Handle division by zero (return double.NaN)
4. Create a menu to test all methods

**Example Output:```
=== Calculator ===
1. Add
2. Subtract
3. Multiply
4. Divide
5. Exit

Choice: 1
Enter first number: 10
Enter second number: 5
Result: 10 + 5 = 15

Choice: 4
Enter first number: 10
Enter second number: 0
Error: Cannot divide by zero!
```

## Exercise 2: Greeting Methods 👋
**Difficulty:** ⭐☆☆☆☆

Create overloaded greeting methods.

**Requirements:**
1. Method Greet() that prints "Hello!"
2. Method Greet(string name) that prints "Hello, [name]!"
3. Method Greet(string name, string greeting) that prints "[greeting], [name]!"
4. Method Greet(string name, int times) that prints greeting multiple times

**Example Output:```
Greet(): Hello!
Greet("Alice"): Hello, Alice!
Greet("Bob", "Hi"): Hi, Bob!
Greet("Charlie", 3):
Hello, Charlie!
Hello, Charlie!
Hello, Charlie!
```

## Exercise 3: Temperature Converter 🌡️
**Difficulty:** ⭐⭐☆☆☆

Create methods to convert between Celsius, Fahrenheit, and Kelvin.

**Requirements:**
1. CelsiusToFahrenheit(celsius) → fahrenheit
2. FahrenheitToCelsius(fahrenheit) → celsius
3. CelsiusToKelvin(celsius) → kelvin
4. KelvinToCelsius(kelvin) → celsius
5. FahrenheitToKelvin(fahrenheit) → kelvin
6. KelvinToFahrenheit(kelvin) → fahrenheit

**Formulas:**
- F = C × 9/5 + 32
- K = C + 273.15
- C = (F - 32) × 5/9
- K = (F - 32) × 5/9 + 273.15

**Example Output:```
Temperature Converter
=====================
1. Celsius to Fahrenheit
2. Fahrenheit to Celsius
3. Celsius to Kelvin
4. Kelvin to Celsius
5. Fahrenheit to Kelvin
6. Kelvin to Fahrenheit

Choice: 1
Enter Celsius: 25
25°C = 77°F

Choice: 5
Enter Fahrenheit: 98.6
98.6°F = 310.15K
```

## Exercise 4: Array Utilities 📊
**Difficulty:** ⭐⭐☆☆☆

Create utility methods for array operations.

**Requirements:**
1. FindMax(int[] numbers) → returns largest number
2. FindMin(int[] numbers) → returns smallest number
3. CalculateAverage(int[] numbers) → returns average
4. ReverseArray(int[] numbers) → returns new reversed array
5. Contains(int[] numbers, int value) → returns bool
6. CountOccurrences(int[] numbers, int value) → returns count

**Example Output:```
Array: [5, 2, 8, 1, 9, 3, 7]

Maximum: 9
Minimum: 1
Average: 5.0
Reversed: [7, 3, 9, 1, 8, 2, 5]
Contains 8? True
Contains 10? False
Occurrences of 3: 1
```

## Exercise 5: Password Validator 🔐
**Difficulty:** ⭐⭐⭐☆☆

Create methods to validate password strength.

**Requirements:**
1. IsLongEnough(password, minLength) → bool
2. HasUppercase(password) → bool
3. HasLowercase(password) → bool
4. HasDigit(password) → bool
5. HasSpecialChar(password) → bool
6. GetPasswordStrength(password) → returns "Weak", "Medium", "Strong", "Very Strong"
7. GeneratePassword(length) → returns random password meeting criteria

**Password strength rules:**
- Weak: 1-2 criteria met
- Medium: 3 criteria met
- Strong: 4 criteria met
- Very Strong: 5+ criteria met

**Example Output:```
Password Validator
==================
Enter password: Pass123
Length: 6 ✓
Uppercase: ✓
Lowercase: ✓
Digit: ✓
Special: ✗
Strength: Strong

Generated password (12 chars): K#7mP9$qR2@L
```

## Exercise 6: Recursive Functions 🔄
**Difficulty:** ⭐⭐⭐☆☆

Implement recursive versions of common functions.

**Requirements:**
1. Factorial(n) - recursive
2. Fibonacci(n) - recursive
3. SumOfDigits(n) - recursive (sum of all digits)
4. Power(base, exponent) - recursive
5. CountDigits(n) - recursive

**Example Output:```
Recursive Functions
===================
Factorial(5) = 120
Fibonacci(10) = 55
SumOfDigits(1234) = 10 (1+2+3+4)
Power(2, 8) = 256
CountDigits(98765) = 5
```

## Exercise 7: String Manipulation 📝
**Difficulty:** ⭐⭐☆☆☆

Create methods for string manipulation.

**Requirements:**
1. ReverseString(string s) → returns reversed string
2. CountVowels(string s) → returns number of vowels
3. CountConsonants(string s) → returns number of consonants
4. ToPascalCase(string s) → converts "hello world" to "HelloWorld"
5. IsPalindrome(string s) → checks if string is palindrome
6. RemoveDuplicates(string s) → removes duplicate characters

**Example Output:```
String: "Hello World"
Reverse: "dlroW olleH"
Vowels: 3
Consonants: 7
PascalCase: "HelloWorld"
Is "racecar" palindrome? True
RemoveDuplicates("programming"): "progamin"
```

## Exercise 8: Bank Account System 🏦
**Difficulty:** ⭐⭐⭐☆☆

Create a simple bank account system using methods.

**Requirements:**
1. CreateAccount(owner, initialBalance) → returns account object
2. Deposit(account, amount) → updates balance
3. Withdraw(account, amount) → returns success/failure
4. Transfer(fromAccount, toAccount, amount) → returns success/failure
5. GetBalance(account) → returns balance
6. GetTransactionHistory(account) → returns string

**Example Output:```
Bank Account System
===================
Creating account for Alice with $1000
Creating account for Bob with $500

Deposit $200 to Alice: Success
Withdraw $100 from Bob: Success
Transfer $300 from Alice to Bob: Success

Alice's balance: $900
Bob's balance: $700

Alice's transaction history:
+ $1000 (Initial deposit)
+ $200 (Deposit)
- $300 (Transfer to Bob)

Bob's transaction history:
+ $500 (Initial deposit)
- $100 (Withdrawal)
+ $300 (Transfer from Alice)
```

## Exercise 9: Validation Methods ✅
**Difficulty:** ⭐⭐☆☆☆

Create methods to validate different types of input.

**Requirements:**
1. IsValidEmail(email) → checks email format
2. IsValidPhone(phone) → checks 10 digits
3. IsValidDate(year, month, day) → checks valid date
4. IsValidAge(age) → checks between 0-150
5. IsValidPostalCode(code) → checks format (5 digits or 5+4)
6. IsValidCreditCard(number) → checks Luhn algorithm

**Example Output:```
Validation Tester
=================
Email "test@example.com": Valid
Email "invalid.email": Invalid

Phone "555-123-4567": Valid
Phone "12345": Invalid

Date 2024-13-45: Invalid
Age 200: Invalid
Postal Code "12345-6789": Valid
Credit Card "4532015112830366": Valid
```

## Exercise 10: Math Utility Library 📐
**Difficulty:** ⭐⭐⭐☆☆

Create a math utility library with various methods.

**Requirements:**
1. IsPrime(n) → checks if number is prime
2. GetPrimes(limit) → returns list of primes up to limit
3. GCD(a, b) → greatest common divisor
4. LCM(a, b) → least common multiple
5. IsPerfectNumber(n) → sum of divisors equals number
6. GetFactors(n) → returns all factors
7. Distance(x1, y1, x2, y2) → distance between points
8. QuadraticFormula(a, b, c) → returns roots

**Example Output:```
Math Utility Library
====================
Is 17 prime? True
Primes up to 20: 2,3,5,7,11,13,17,19
GCD(48, 18) = 6
LCM(12, 18) = 36
Is 28 perfect? True (1+2+4+7+14=28)
Factors of 24: 1,2,3,4,6,8,12,24
Distance between (1,2) and (4,6): 5.0
Quadratic x²-5x+6=0: x=2, x=3
```

## Exercise 11: Method Chaining 🔗
**Difficulty:** ⭐⭐⭐⭐☆

Create a StringProcessor class that supports method chaining.

**Requirements:**
1. Trim() → removes spaces
2. ToUpper() → converts to uppercase
3. ToLower() → converts to lowercase
4. Reverse() → reverses string
5. RemoveVowels() → removes vowels
6. RemoveConsonants() → removes consonants
7. Prepend(string) → adds at beginning
8. Append(string) → adds at end
9. Each method returns the processor for chaining

**Example Output:```
StringProcessor
===============
Start with: "  Hello World  "

Chain: processor.Trim().ToUpper().Reverse().Prepend("***").Append("***")
Result: "***DLROW OLLEH***"

Chain: processor.ToLower().RemoveVowels().Reverse()
Result: "hll wrld".RemoveVowels() → "hll wrld".Reverse() → "dlrw llh"
```

## Exercise 12: Recursive Maze Solver 🧩
**Difficulty:** ⭐⭐⭐⭐⭐

Create a recursive method to solve a maze.

**Requirements:**
1. Maze represented as 2D char array
2. '#' = wall, ' ' = path, 'S' = start, 'E' = exit
3. SolveMaze(maze, x, y) → recursive method
4. Mark path with '.'
5. Return true if path found

**Example Output:```
Maze:
##########
#S       #
# #####  #
# #   #  #
# # # #  #
#   # #  #
### # #  #
#   #   E#
# ####### 
#        #

Solution:
##########
#S...... #
#.#####. #
#.#   #. #
#.# # #. #
#.  # #. #
### # #. #
#   #  .E#
# ####### 
#        #
Path found!
```

## Exercise 13: Function Composition 🔄
**Difficulty:** ⭐⭐⭐⭐☆

Create methods that compose functions.

**Requirements:**
1. Compose(f, g) → returns function that does f(g(x))
2. AndThen(f, g) → returns function that does g(f(x))
3. Repeat(f, n) → returns function that applies f n times
4. Condition(predicate, f, g) → applies f if predicate true, else g

**Example Output:```
Function Composition
====================
double(x) = x * 2
square(x) = x * x

compose(square, double)(3) = square(double(3)) = square(6) = 36
andThen(square, double)(3) = double(square(3)) = double(9) = 18

increment(x) = x + 1
repeat(increment, 5)(10) = 15

condition(isEven, double, increment)(4) = double(4) = 8
condition(isEven, double, increment)(5) = increment(5) = 6
```

## Exercise 14: Event Handler System 📢
**Difficulty:** ⭐⭐⭐⭐☆

Create a simple event system using methods as callbacks.

**Requirements:**
1. RegisterHandler(eventName, callback)
2. UnregisterHandler(eventName, callback)
3. TriggerEvent(eventName, data)
4. Multiple handlers per event
5. Handlers can be added/removed

**Example Output:```
Event System
============
Registering handlers:
- "click" → LogClick
- "click" → PlaySound
- "keypress" → LogKey

Triggering "click" with data "button1":
LogClick: Button button1 clicked
PlaySound: Playing click sound

Triggering "keypress" with data "A":
LogKey: Key A pressed

Unregistering PlaySound from "click"

Triggering "click" again:
LogClick: Button button1 clicked
(no sound)
```

## Exercise 15: Memoization Cache 💾
**Difficulty:** ⭐⭐⭐⭐⭐

Create a method that caches results of expensive function calls.

**Requirements:**
1. Memoize<T>(Func<T> expensiveFunction) → returns cached function
2. Cache results based on input parameters
3. Clear cache option
4. Track cache hits/misses
5. Time limit for cache entries

**Example Output:```
Memoization Demo
================
Expensive Fibonacci calculation:

First call Fibonacci(40) - calculating...
Result: 102334155 (time: 2.3s)

Second call Fibonacci(40) - from cache!
Result: 102334155 (time: 0.001s)

Cache stats:
Hits: 1, Misses: 1
Cache size: 1 entry

Fibonacci(41) - calculating...
Result: 165580141 (time: 3.7s)
Cache size: 2 entries
```

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I define and call methods with different parameters?
- [ ] Do I understand pass by value vs reference?
- [ ] Can I use out and ref parameters correctly?
- [ ] Do I know how to overload methods?
- [ ] Can I write recursive methods?
- [ ] Do I understand static vs instance methods?
- [ ] Can I validate parameters properly?
- [ ] Do I use guard clauses effectively?
- [ ] Can I create extension methods?
- [ ] Do I understand method scope and lifetime?
- [ ] Can I design methods with single responsibility?
- [ ] Do I know when to use different parameter types?

## Reflection Questions 🤔

1. How do you decide when to create a new method?
2. What's the most complex method you've written?
3. How do you debug recursive methods?
4. When would you use ref parameters vs returning a value?
5. How do you test methods effectively?
6. What's your strategy for naming methods?
7. How do you handle errors in methods?