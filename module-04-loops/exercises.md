# Module 04: Loops - Exercises

## Exercise 1: Counting Program 🔢
**Difficulty:** ⭐☆☆☆☆

Write programs that count in different ways using loops:

**Part A:** Count from 1 to 10
**Part B:** Count from 10 to 1 (countdown)
**Part C:** Count even numbers from 2 to 20
**Part D:** Count odd numbers from 1 to 19

**Example Output:**
```
Part A: 1 2 3 4 5 6 7 8 9 10
Part B: 10 9 8 7 6 5 4 3 2 1
Part C: 2 4 6 8 10 12 14 16 18 20
Part D: 1 3 5 7 9 11 13 15 17 19
```

## Exercise 2: Sum Calculator ➕
**Difficulty:** ⭐☆☆☆☆

Write a program that calculates the sum of numbers in a given range.

**Requirements:**
- Ask user for start and end numbers
- Calculate sum of all numbers in between (inclusive)
- Display the result

**Example Output:**
```
Enter start: 1
Enter end: 10
Sum of numbers from 1 to 10 is: 55

Enter start: 5
Enter end: 8
Sum of numbers from 5 to 8 is: 26 (5+6+7+8)
```

## Exercise 3: Multiplication Table 📊
**Difficulty:** ⭐⭐☆☆☆

Generate a multiplication table for a given number.

**Requirements:**
- Ask user for a number
- Display multiplication table from 1 to 10
- Format nicely with alignment

**Example Output:**
```
Enter a number: 7

Multiplication Table for 7:
7 × 1 = 7
7 × 2 = 14
7 × 3 = 21
7 × 4 = 28
7 × 5 = 35
7 × 6 = 42
7 × 7 = 49
7 × 8 = 56
7 × 9 = 63
7 × 10 = 70
```

## Exercise 4: Factorial Calculator !️⃣
**Difficulty:** ⭐⭐☆☆☆

Calculate the factorial of a number (n!).

**Factorial Formula:** n! = n × (n-1) × (n-2) × ... × 1
**Example:** 5! = 5 × 4 × 3 × 2 × 1 = 120

**Requirements:**
- Ask user for a positive integer
- Calculate factorial using a loop
- Handle 0! = 1 (special case)
- Validate input (no negative numbers)

**Example Output:**
```
Enter a positive integer: 5
5! = 120

Enter a positive integer: 0
0! = 1
```

## Exercise 5: Number Guessing Game 🎲
**Difficulty:** ⭐⭐☆☆☆

Create a number guessing game where the computer picks a random number.

**Requirements:**
- Generate random number between 1-100
- Let user guess until correct
- Give hints (too high/too low)
- Count number of attempts
- Allow user to quit early

**Example Output:**
```
I'm thinking of a number between 1-100.
Guess (or 0 to quit): 50
Too high!
Guess: 25
Too low!
Guess: 37
Too low!
Guess: 43
Too high!
Guess: 40
Correct! You got it in 5 attempts.
```

## Exercise 6: Pattern Printer 🎨
**Difficulty:** ⭐⭐☆☆☆

Print various patterns using nested loops.

**Pattern A - Right Triangle:**
```
*
**
***
****
*****
```

**Pattern B - Inverted Triangle:**
```
*****
****
***
**
*
```

**Pattern C - Pyramid:**
```
    *
   ***
  *****
 *******
*********
```

**Pattern D - Diamond:**
```
    *
   ***
  *****
 *******
*********
 *******
  *****
   ***
    *
```

## Exercise 7: Prime Number Finder 🔍
**Difficulty:** ⭐⭐⭐☆☆

Find all prime numbers up to a given limit.

**Requirements:**
- Ask user for a limit (max number)
- Find all prime numbers up to that limit
- Display them with count
- Optimize by checking only up to square root

**Example Output:**
```
Enter limit: 30
Prime numbers up to 30:
2, 3, 5, 7, 11, 13, 17, 19, 23, 29
Total primes found: 10
```

## Exercise 8: Fibonacci Sequence 🌀
**Difficulty:** ⭐⭐☆☆☆

Generate the Fibonacci sequence up to n terms.

**Fibonacci Formula:** 
- F(0) = 0
- F(1) = 1
- F(n) = F(n-1) + F(n-2)

**Requirements:**
- Ask user for number of terms
- Generate and display the sequence
- Handle small inputs gracefully

**Example Output:**
```
How many Fibonacci terms? 10
Fibonacci sequence (10 terms):
0, 1, 1, 2, 3, 5, 8, 13, 21, 34
```

## Exercise 9: Palindrome Checker 🔄
**Difficulty:** ⭐⭐⭐☆☆

Check if a word or phrase is a palindrome (reads same forwards and backwards).

**Requirements:**
- Ask user for a word or phrase
- Ignore spaces, punctuation, and case
- Use loops to compare characters
- Display result with visual feedback

**Example Output:**
```
Enter a word/phrase: racecar
✓ "racecar" IS a palindrome!
Reversed: racecar

Enter a word/phrase: hello
✗ "hello" is NOT a palindrome.
Reversed: olleh

Enter a phrase: A man a plan a canal Panama
✓ IS a palindrome! (ignoring spaces and case)
```

## Exercise 10: ATM Withdrawal Simulation 🏧
**Difficulty:** ⭐⭐⭐☆☆

Simulate an ATM withdrawal with bill denominations.

**Requirements:**
- Start with $1000 in machine
- Ask user for withdrawal amount
- Dispense using largest bills first ($50, $20, $10, $5)
- Check if machine has enough money
- Allow multiple transactions until user quits

**Example Output:```
Welcome to ATM
Current balance: $1000

Withdrawal amount (or 0 to quit): 280
Dispensing:
  $50 bills: 5
  $20 bills: 1
  $10 bills: 1
  $5 bills: 0
Total dispensed: $280
Remaining in machine: $720

Withdrawal amount: 0
Thank you for using ATM!
```

## Exercise 11: Grade Statistics 📊
**Difficulty:** ⭐⭐⭐☆☆

Calculate statistics for a list of grades.

**Requirements:**
- Keep asking for grades until user enters -1
- Calculate average, highest, lowest
- Count how many passed (≥60) and failed
- Display grade distribution (A, B, C, D, F)

**Example Output:```
Enter grades (-1 to finish):
Grade 1: 85
Grade 2: 92
Grade 3: 67
Grade 4: 78
Grade 5: 45
Grade 6: 88
Grade 7: -1

=== Grade Statistics ===
Number of grades: 6
Average: 75.8
Highest: 92
Lowest: 45
Passed: 4, Failed: 2

Distribution:
A (90-100): 1
B (80-89): 2
C (70-79): 1
D (60-69): 0
F (0-59): 2
```

## Exercise 12: Digital Root Calculator 🔢
**Difficulty:** ⭐⭐☆☆☆

Calculate the digital root of a number (repeated sum of digits until single digit).

**Example:** Digital root of 9875 = 9+8+7+5=29, 2+9=11, 1+1=2

**Requirements:**
- Ask user for a positive integer
- Calculate digital root using nested loops
- Show each step of calculation
- Handle large numbers

**Example Output:```
Enter a number: 9875
Step 1: 9+8+7+5 = 29
Step 2: 2+9 = 11
Step 3: 1+1 = 2
Digital root: 2
```

## Exercise 13: Matrix Operations 🧮
**Difficulty:** ⭐⭐⭐⭐☆

Perform operations on a 3x3 matrix.

**Requirements:**
- Create a 3x3 matrix with user input
- Calculate:
  - Sum of all elements
  - Sum of each row
  - Sum of each column
  - Main diagonal sum
  - Anti-diagonal sum
- Display matrix in grid format

**Example Output:```
Enter values for 3x3 matrix:
Row 1, col 1: 1
Row 1, col 2: 2
Row 1, col 3: 3
Row 2, col 1: 4
Row 2, col 2: 5
Row 2, col 3: 6
Row 3, col 1: 7
Row 3, col 2: 8
Row 3, col 3: 9

Matrix:
[1 2 3]
[4 5 6]
[7 8 9]

Sum all: 45
Row sums: 6, 15, 24
Column sums: 12, 15, 18
Main diagonal (1+5+9): 15
Anti-diagonal (3+5+7): 15
```

## Exercise 14: Password Generator 🔐
**Difficulty:** ⭐⭐⭐☆☆

Generate random passwords based on user criteria.

**Requirements:**
- Ask for password length
- Ask what to include (uppercase, lowercase, numbers, special)
- Generate password using loops and random
- Ensure at least one of each selected type
- Allow generating multiple passwords

**Example Output:```
Password Generator
------------------
Length: 12
Include uppercase? (y/n): y
Include lowercase? (y/n): y
Include numbers? (y/n): y
Include special? (y/n): y

Generated passwords:
1: K#7mP9$qR2@L
2: X!5nB8&vF3*M
3: Q@2tR6%wE9#S

Generate more? (y/n): n
```

## Exercise 15: ASCII Art Generator 🎨
**Difficulty:** ⭐⭐⭐⭐☆

Create an ASCII art generator that can draw various shapes.

**Requirements:**
- Menu with options:
  1. Rectangle (width x height)
  2. Hollow Rectangle
  3. Right Triangle
  4. Pyramid
  5. Diamond
  6. Checkerboard
- User specifies size
- Use nested loops to draw
- Allow different characters

**Example Output:```
ASCII Art Generator
===================
Choose shape:
1. Rectangle
2. Hollow Rectangle
3. Right Triangle
4. Pyramid
5. Diamond
6. Checkerboard

Choice: 2
Width: 8
Height: 4
Character: *

********
*      *
*      *
********

Choice: 6
Size: 4
Character: #

# # # # 
 # # # #
# # # # 
 # # # #
```

## Bonus Challenge: Maze Generator 🧩
**Difficulty:** ⭐⭐⭐⭐⭐

Generate a random maze using algorithms.

**Requirements:**
- Ask for maze size (width and height, must be odd)
- Generate a random maze using recursive backtracking
- Display with walls (#) and paths (space)
- Mark start (S) and end (E)
- Ensure path from start to end exists

**Example Output:```
Maze Generator
==============
Width (odd): 21
Height (odd): 11

#####################
#S      #   #     E#
### ### # # # ### #
#   #   # # # #   #
# ### ##### # # ###
# # #       # #   #
# # ####### # ### #
# #       # #     #
# ####### # #######
#         #       #
#####################
```

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I write for loops with different step values?
- [ ] Can I use while loops for unknown iterations?
- [ ] Do I understand when to use do-while?
- [ ] Can I use foreach with collections?
- [ ] Do I understand break and continue?
- [ ] Can I create nested loops for patterns?
- [ ] Can I avoid infinite loops?
- [ ] Do I understand off-by-one errors?
- [ ] Can I validate input using loops?
- [ ] Can I accumulate values in loops?
- [ ] Can I search through data using loops?
- [ ] Do I know when to use each loop type?

## Reflection Questions 🤔

1. Which loop type do you find most useful and why?
2. What's the most challenging pattern you created?
3. How do you debug infinite loops?
4. When would you choose while over for?
5. How do nested loops affect performance?
6. What strategies do you use to avoid off-by-one errors?
