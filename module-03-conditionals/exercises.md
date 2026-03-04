# Module 03: Conditionals - Exercises

## Exercise 1: Even or Odd? 🔢
**Difficulty:** ⭐☆☆☆☆

Write a program that asks the user for a number and tells them if it's even or odd.

**Requirements:**
- Ask for an integer
- Check if it's even (divisible by 2)
- Display "even" or "odd"

**Example Output:**
```
Enter a number: 7
7 is odd.

Enter a number: 42
42 is even.
```

## Exercise 2: Age Classifier 👶🧑👴
**Difficulty:** ⭐☆☆☆☆

Write a program that asks for age and classifies the person:

**Categories:**
- 0-12: Child
- 13-19: Teenager
- 20-64: Adult
- 65+: Senior

**Example Output:**
```
Enter your age: 25
You are an Adult.

Enter your age: 13
You are a Teenager.
```

## Exercise 3: Grade Calculator 📊
**Difficulty:** ⭐⭐☆☆☆

Write a program that asks for a numerical grade (0-100) and returns the letter grade:

**Scale:**
- 90-100: A
- 80-89: B
- 70-79: C
- 60-69: D
- Below 60: F

**Bonus:** Add + or - modifiers (e.g., 87 is B+, 83 is B, 80 is B-)

**Example Output:**
```
Enter your grade: 85
Your grade: B

Enter your grade: 92
Your grade: A
```

## Exercise 4: Leap Year Calculator 📅
**Difficulty:** ⭐⭐☆☆☆

Write a program that determines if a given year is a leap year.

**Leap Year Rules:**
- Divisible by 4 → leap year
- Except if divisible by 100 → not leap year
- Except if divisible by 400 → leap year

**Example Output:**
```
Enter year: 2024
2024 is a leap year!

Enter year: 2100
2100 is not a leap year.
```

## Exercise 5: Simple Calculator 🧮
**Difficulty:** ⭐⭐☆☆☆

Write a simple calculator that:
1. Asks for two numbers
2. Asks for operation (+, -, *, /)
3. Performs the calculation
4. Handles division by zero

**Example Output:**
```
Enter first number: 10
Enter second number: 5
Enter operation (+, -, *, /): +
10 + 5 = 15

Enter first number: 10
Enter second number: 0
Enter operation: /
Error: Cannot divide by zero!
```

## Exercise 6: Triangle Type 🔺
**Difficulty:** ⭐⭐⭐☆☆

Write a program that asks for three side lengths and determines the triangle type:

- **Equilateral:** All sides equal
- **Isosceles:** Two sides equal
- **Scalene:** All sides different
- **Invalid:** Doesn't satisfy triangle inequality (sum of any two sides > third)

**Example Output:**
```
Enter side 1: 5
Enter side 2: 5
Enter side 3: 5
Equilateral triangle

Enter side 1: 3
Enter side 2: 4
Enter side 3: 5
Scalene triangle

Enter side 1: 1
Enter side 2: 2
Enter side 3: 10
Invalid triangle
```

## Exercise 7: Rock, Paper, Scissors ✂️📄🪨
**Difficulty:** ⭐⭐⭐☆☆

Write a rock-paper-scissors game:
1. Player 1 enters choice
2. Player 2 enters choice
3. Determine winner

**Rules:**
- Rock beats Scissors
- Scissors beats Paper
- Paper beats Rock
- Same choice = Tie

**Example Output:**
```
Player 1 (rock/paper/scissors): rock
Player 2 (rock/paper/scissors): scissors
Player 1 wins! Rock crushes scissors.

Player 1: paper
Player 2: paper
It's a tie!
```

## Exercise 8: Ticket Price Calculator 🎟️
**Difficulty:** ⭐⭐☆☆☆

Calculate movie ticket price based on:

- Age:
  - Under 5: Free
  - 5-12: $5
  - 13-59: $10
  - 60+: $7

- Day of week:
  - Tuesday: 20% off
  - Thursday: 15% off

- 3D movie: +$3

**Example Output:**
```
Age: 25
Day (Monday-Sunday): Tuesday
3D? (yes/no): no

Regular price: $10
Tuesday discount: -$2.00
Final price: $8.00
```

## Exercise 9: Username and Password System 🔐
**Difficulty:** ⭐⭐⭐☆☆

Create a simple login system:

**Rules:**
- Username must be at least 5 characters
- Password must be at least 8 characters
- Password must contain at least one number
- Password must contain at least one uppercase letter

**Example Output:**
```
Create username: john
Username too short (min 5 characters)

Create username: john_doe
Create password: pass
Password too short (min 8 characters)

Create password: Password123
✓ Account created successfully!
```

## Exercise 10: Tax Calculator 💰
**Difficulty:** ⭐⭐⭐☆☆

Calculate income tax based on tax brackets:

**Tax Brackets (simplified):**
- 0 - $10,000: 0%
- $10,001 - $40,000: 10%
- $40,001 - $80,000: 20%
- $80,001+: 30%

**Example Output:**
```
Enter your annual income: $45000

Tax calculation:
First $10,000: $0
Next $30,000: $3,000 (10%)
Last $5,000: $1,000 (20%)
Total tax: $4,000
Net income: $41,000
```

## Exercise 11: Season Finder 🌸☀️🍂❄️
**Difficulty:** ⭐⭐☆☆☆

Write a program that asks for month (1-12) and day, and tells the season:

**Seasons:**
- Spring: March 20 - June 20
- Summer: June 21 - September 22
- Fall: September 23 - December 20
- Winter: December 21 - March 19

**Example Output:**
```
Enter month (1-12): 12
Enter day: 25
December 25 is in Winter

Enter month: 7
Enter day: 4
July 4 is in Summer
```

## Exercise 12: Number Guessing Game 🎲
**Difficulty:** ⭐⭐⭐☆☆

Create a number guessing game:
1. Generate random number between 1-100
2. User enters guess
3. Tell if too high, too low, or correct
4. Give hints (even/odd, multiple of 5, etc.)
5. Track number of attempts

**Example Output:**
```
I'm thinking of a number between 1-100.
Guess: 50
Too high!
Hint: It's an even number.

Guess: 30
Too low!
Hint: It's a multiple of 5.

Guess: 40
Correct! You got it in 3 attempts.
```

## Exercise 13: Bank Transaction System 🏦
**Difficulty:** ⭐⭐⭐⭐☆

Create a simple bank transaction system:

**Features:**
- Check balance
- Deposit money
- Withdraw money (can't go negative)
- Transfer between accounts
- Daily withdrawal limit ($500)
- Minimum balance requirement for savings ($100)

**Example Output:```
=== BANK MENU ===
1. Check balance
2. Deposit
3. Withdraw
4. Transfer
5. Exit

Choice: 3
Current balance: $1000
Withdrawal amount: $600
Error: Daily withdrawal limit ($500) exceeded!

Choice: 2
Deposit amount: $200
✓ Deposited $200. New balance: $1200
```

## Exercise 14: Zodiac Sign Finder ♈♉♊
**Difficulty:** ⭐⭐⭐☆☆

Write a program that asks for birthday (month and day) and returns zodiac sign:

**Zodiac Signs:**
- Aries: Mar 21 - Apr 19
- Taurus: Apr 20 - May 20
- Gemini: May 21 - Jun 20
- Cancer: Jun 21 - Jul 22
- Leo: Jul 23 - Aug 22
- Virgo: Aug 23 - Sep 22
- Libra: Sep 23 - Oct 22
- Scorpio: Oct 23 - Nov 21
- Sagittarius: Nov 22 - Dec 21
- Capricorn: Dec 22 - Jan 19
- Aquarius: Jan 20 - Feb 18
- Pisces: Feb 19 - Mar 20

**Example Output:```
Enter birth month (1-12): 4
Enter birth day: 15
April 15 is Aries
```

## Exercise 15: Password Strength Checker 💪
**Difficulty:** ⭐⭐⭐⭐☆

Create a password strength checker:

**Criteria:**
- Length ≥ 8: +1 point
- Contains uppercase: +1 point
- Contains lowercase: +1 point
- Contains number: +1 point
- Contains special character (!@#$%^&*): +1 point
- No common patterns (123, password, etc.): +1 point

**Strength Levels:**
- 0-2: Weak
- 3-4: Medium
- 5-6: Strong

**Example Output:```
Enter password: pass
Strength: Weak (score: 1/6)
- Length: ❌
- Uppercase: ❌
- Lowercase: ✓
- Numbers: ❌
- Special: ❌
- No patterns: ❌

Enter password: Password123!
Strength: Strong (score: 5/6)
- Length: ✓
- Uppercase: ✓
- Lowercase: ✓
- Numbers: ✓
- Special: ✓
- No patterns: ❌ (contains "password")
```

## Bonus Challenge: Adventure Game 🎮
**Difficulty:** ⭐⭐⭐⭐⭐

Create a text-based adventure game with multiple choices:

**Story:** You're in a mysterious house with three doors.

**Game Flow:```
You wake up in a dark room. There are three doors: red, blue, and green.
Which door do you choose? (red/blue/green): red

You enter a room with a sleeping dragon!
What do you do? (fight/run/talk): talk

The dragon wakes up! He's friendly and offers you treasure.
You found the treasure! You win!
Play again? (yes/no):
```

**Requirements:**
- At least 3 branching paths
- Different endings
- Option to play again
- Input validation

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I use if/else statements correctly?
- [ ] Do I understand comparison operators (==, !=, <, >, etc.)?
- [ ] Can I combine conditions with && and ||?
- [ ] Do I know when to use switch instead of if-else?
- [ ] Can I use the ternary operator appropriately?
- [ ] Do I understand short-circuit evaluation?
- [ ] Can I validate user input effectively?
- [ ] Do I avoid common pitfalls (like = vs ==)?
- [ ] Can I handle edge cases in my conditions?
- [ ] Do I write readable conditional logic?

## Reflection Questions 🤔

1. What's the most complex conditional logic you wrote?
2. When would you choose switch over if-else?
3. How do you make complex conditions readable?
4. What edge cases did you discover while testing?
5. How would you explain conditionals to a non-programmer?
