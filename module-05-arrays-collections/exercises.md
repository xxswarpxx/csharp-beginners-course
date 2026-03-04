# Module 05: Arrays and Collections - Exercises

## Exercise 1: Basic Array Operations 🔢
**Difficulty:** ⭐☆☆☆☆

Create a program that demonstrates basic array operations.

**Requirements:**
1. Create an array of 5 integers
2. Fill it with numbers from user input
3. Display all elements
4. Calculate and display:
   - Sum of all elements
   - Average of all elements
   - Largest element
   - Smallest element

**Example Output:**
```
Enter 5 numbers:
Number 1: 10
Number 2: 25
Number 3: 7
Number 4: 42
Number 5: 18

Array elements: [10, 25, 7, 42, 18]
Sum: 102
Average: 20.4
Largest: 42
Smallest: 7
```

## Exercise 2: Reverse Array 🔄
**Difficulty:** ⭐☆☆☆☆

Write a program that reverses an array without using the built-in Reverse() method.

**Requirements:**
1. Ask user for 5 numbers
2. Store in array
3. Reverse the array (first becomes last, etc.)
4. Display original and reversed arrays

**Example Output:**
```
Enter 5 numbers:
1: 10
2: 20
3: 30
4: 40
5: 50

Original: [10, 20, 30, 40, 50]
Reversed: [50, 40, 30, 20, 10]
```

## Exercise 3: Student Grades List 📊
**Difficulty:** ⭐⭐☆☆☆

Create a grade management system using List<T>.

**Requirements:**
1. Create a List to store student grades
2. Show menu:
   - Add grade
   - Remove grade
   - Show all grades
   - Show statistics (average, highest, lowest)
   - Exit
3. Validate grades (0-100)

**Example Output:```
=== Grade Manager ===
1. Add grade
2. Remove grade
3. Show all grades
4. Statistics
5. Exit

Choice: 1
Enter grade: 85
Grade added!

Choice: 1
Enter grade: 92
Grade added!

Choice: 4
--- Statistics ---
Grades: 85, 92
Count: 2
Average: 88.5
Highest: 92
Lowest: 85
```

## Exercise 4: Duplicate Finder 🔍
**Difficulty:** ⭐⭐☆☆☆

Write a program that finds duplicate numbers in an array.

**Requirements:**
1. Ask user for 10 numbers
2. Find and display any duplicates
3. Show how many times each number appears
4. Remove duplicates and show unique list

**Example Output:```
Enter 10 numbers:
1: 5
2: 3
3: 5
4: 7
5: 3
6: 8
7: 5
8: 2
9: 9
10: 3

Frequency:
5 appears 3 times
3 appears 3 times
7 appears 1 time
8 appears 1 time
2 appears 1 time
9 appears 1 time

Unique values: [5, 3, 7, 8, 2, 9]
```

## Exercise 5: Phonebook Directory 📞
**Difficulty:** ⭐⭐⭐☆☆

Create a simple phonebook using Dictionary.

**Requirements:**
1. Store names and phone numbers
2. Menu options:
   - Add contact
   - Remove contact
   - Find number by name
   - List all contacts
   - Exit
3. Validate phone number format (10 digits)

**Example Output:```
=== Phonebook ===
1. Add contact
2. Remove contact
3. Find number
4. List all
5. Exit

Choice: 1
Name: John Doe
Phone: 5551234567
Contact added!

Choice: 3
Enter name: John Doe
John Doe: 555-123-4567

Choice: 4
--- All Contacts ---
John Doe: 555-123-4567
Jane Smith: 555-987-6543
```

## Exercise 6: Matrix Multiplication 🧮
**Difficulty:** ⭐⭐⭐☆☆

Write a program that multiplies two 2x2 matrices.

**Requirements:**
1. Create two 2x2 matrices with user input
2. Display both matrices
3. Calculate their product
4. Display result matrix

**Formula:**
```
[ a b ]   [ e f ]   [ a*e + b*g   a*f + b*h ]
[ c d ] × [ g h ] = [ c*e + d*g   c*f + d*h ]
```

**Example Output:```
Matrix A:
a11: 1
a12: 2
a21: 3
a22: 4

Matrix B:
b11: 5
b12: 6
b21: 7
b22: 8

Matrix A:
[1 2]
[3 4]

Matrix B:
[5 6]
[7 8]

Product:
[19 22]
[43 50]
```

## Exercise 7: Word Frequency Counter 📝
**Difficulty:** ⭐⭐⭐☆☆

Count how many times each word appears in a sentence.

**Requirements:**
1. Ask user for a sentence
2. Split into words (ignore punctuation)
3. Count frequency of each word (case-insensitive)
4. Display words sorted by frequency

**Example Output:```
Enter a sentence: The cat and the dog chased the cat

Word frequency:
the: 3 times
cat: 2 times
and: 1 time
dog: 1 time
chased: 1 time
```

## Exercise 8: Shopping Cart 🛒
**Difficulty:** ⭐⭐⭐☆☆

Create a shopping cart system using List and Dictionary.

**Requirements:**
1. Dictionary of products with prices
2. List for cart items
3. Menu:
   - View products
   - Add to cart
   - Remove from cart
   - View cart
   - Checkout
4. Calculate total with tax

**Example Output:```
Available Products:
1. Laptop - $999.99
2. Mouse - $29.99
3. Keyboard - $79.99
4. Monitor - $299.99

Add to cart (product #): 2
Quantity: 2
Added 2 × Mouse

View cart:
Mouse × 2 = $59.98
Total: $59.98
Tax (8%): $4.80
Grand Total: $64.78
```

## Exercise 9: Queue Simulation - Bank Teller 🏦
**Difficulty:** ⭐⭐⭐☆☆

Simulate a bank teller queue using Queue.

**Requirements:**
1. Customers arrive with random service times
2. Tellers serve customers (FIFO)
3. Track wait times
4. Display queue status
5. Run simulation for specified time

**Example Output:```
=== Bank Queue Simulation ===
Time 0: Customer 1 arrives (service time: 5 min)
Time 0: Customer 1 starts service
Time 2: Customer 2 arrives (service time: 3 min)
Time 5: Customer 1 finished, Customer 2 starts
Time 5: Customer 3 arrives (service time: 4 min)
Time 8: Customer 2 finished, Customer 3 starts
Time 12: Customer 3 finished

Statistics:
Customers served: 3
Average wait time: 2.3 minutes
Max queue length: 2
```

## Exercise 10: Undo System with Stack ↩️
**Difficulty:** ⭐⭐⭐☆☆

Create a simple text editor with undo functionality using Stack.

**Requirements:**
1. Start with empty text
2. Commands:
   - Add text
   - Undo last change
   - Show current text
   - Show history
   - Exit
3. Each change is pushed to stack
4. Undo pops the last change

**Example Output:```
Current text: ""

Command (add/undo/show/history/exit): add Hello
Added: "Hello"

Command: add " World"
Added: "Hello World"

Command: show
Current: "Hello World"

Command: undo
Undid: " World"
Current: "Hello"

History:
1. Added: "Hello"
2. Added: " World" (current)
3. Undid: " World"
```

## Exercise 11: Jagged Array - Student Scores 📊
**Difficulty:** ⭐⭐⭐☆☆

Store student scores using a jagged array (each student has different number of scores).

**Requirements:**
1. Ask for number of students
2. For each student, ask how many scores
3. Enter all scores
4. Calculate:
   - Average per student
   - Class average
   - Highest score overall
   - Students above class average

**Example Output:```
Number of students: 3

Student 1: How many scores? 3
Enter score 1: 85
Enter score 2: 90
Enter score 3: 78

Student 2: How many scores? 2
Enter score 1: 92
Enter score 2: 88

Student 3: How many scores? 4
Enter score 1: 75
Enter score 2: 82
Enter score 3: 91
Enter score 4: 79

Results:
Student 1 average: 84.3
Student 2 average: 90.0
Student 3 average: 81.8
Class average: 84.7
Highest score: 92

Students above class average: Student 1, Student 2
```

## Exercise 12: Tic-Tac-Toe Board ❌⭕
**Difficulty:** ⭐⭐⭐⭐☆

Create a Tic-Tac-Toe game using a 2D array.

**Requirements:**
1. 3x3 board represented by 2D array
2. Players take turns (X and O)
3. Display board after each move
4. Check for win or tie
5. Validate moves (cell not already taken)

**Example Output:```
   1   2   3
1  - | - | -
  ---+---+---
2  - | - | -
  ---+---+---
3  - | - | -

Player X, enter row and column (1-3): 1 1

   1   2   3
1  X | - | -
  ---+---+---
2  - | - | -
  ---+---+---
3  - | - | -

Player O, enter row and column: 2 2

   1   2   3
1  X | - | -
  ---+---+---
2  - | O | -
  ---+---+---
3  - | - | -

... (game continues)

Player X wins!
```

## Exercise 13: Library Management System 📚
**Difficulty:** ⭐⭐⭐⭐☆

Create a library system using multiple collections.

**Requirements:**
1. Dictionary of books (ISBN -> Book object)
2. List of available books
3. Queue for book requests
4. Stack of recently returned books
5. Features:
   - Add book
   - Borrow book (remove from available, add to requests)
   - Return book (add to return stack)
   - List available books
   - Show request queue
   - Show recent returns

**Example Output:```
=== Library System ===
1. Add book
2. Borrow book
3. Return book
4. List available
5. Show requests
6. Show recent returns
7. Exit

Choice: 1
ISBN: 978-1234567890
Title: C# Programming
Author: John Doe
Book added!

Choice: 2
Enter ISBN: 978-1234567890
Book borrowed: C# Programming
Added to request queue.

Choice: 6
Recent returns:
1. Python Basics (returned 2 min ago)
2. Data Structures (returned 5 min ago)
```

## Exercise 14: Lottery Number Generator 🎰
**Difficulty:** ⭐⭐☆☆☆

Generate lottery numbers using HashSet to ensure uniqueness.

**Requirements:**
1. Generate 6 unique random numbers between 1-49
2. Store in HashSet (automatically ensures uniqueness)
3. Allow user to generate multiple tickets
4. Sort numbers for display
5. Check if user's numbers match winning numbers

**Example Output:```
Lottery Generator
================
Your lucky numbers: 7, 12, 23, 35, 41, 48

Winning numbers: 7, 12, 23, 35, 41, 48
Congratulations! You won the jackpot!

Generate another ticket? (y/n): y
Your numbers: 3, 15, 22, 31, 44, 49
Winning numbers: 7, 12, 23, 35, 41, 48
Matches: 0 - Better luck next time!
```

## Exercise 15: Palindrome Checker with Stack and Queue 🔄
**Difficulty:** ⭐⭐⭐☆☆

Check if a word is a palindrome using both Stack and Queue.

**Requirements:**
1. Ask user for a word
2. Push each character to a Stack (LIFO)
3. Enqueue each character to a Queue (FIFO)
4. Compare by popping from stack and dequeuing from queue
5. If all match, it's a palindrome

**Example Output:```
Enter a word: racecar
Checking using Stack and Queue...

Stack (LIFO): r a c e c a r
Queue (FIFO): r a c e c a r

Comparing...
Pop: r, Dequeue: r ✓
Pop: a, Dequeue: a ✓
Pop: c, Dequeue: c ✓
Pop: e, Dequeue: e ✓
Pop: c, Dequeue: c ✓
Pop: a, Dequeue: a ✓
Pop: r, Dequeue: r ✓

"racecar" IS a palindrome!

Enter a word: hello
...
"hello" is NOT a palindrome.
```

## Bonus Challenge: Maze Solver 🧩
**Difficulty:** ⭐⭐⭐⭐⭐

Create a maze solver using Stack for depth-first search.

**Requirements:**
1. Create a 10x10 maze (2D array)
2. Place start (S) and end (E)
3. Use Stack to implement DFS algorithm
4. Mark path with dots (.)
5. Display maze and solution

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
```

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I create and manipulate arrays?
- [ ] Can I use multidimensional arrays?
- [ ] Can I use List<T> for dynamic collections?
- [ ] Can I use Dictionary<TKey,TValue> for key-value pairs?
- [ ] Can I use HashSet<T> for unique values?
- [ ] Can I use Queue<T> for FIFO operations?
- [ ] Can I use Stack<T> for LIFO operations?
- [ ] Do I understand when to use each collection type?
- [ ] Can I iterate through collections safely?
- [ ] Can I modify collections while iterating?
- [ ] Do I understand performance implications?
- [ ] Can I choose the right collection for a task?

## Reflection Questions 🤔

1. Which collection type did you find most useful and why?
2. When would you choose an array over a List?
3. How does Dictionary achieve fast lookup?
4. What real-world scenarios map well to Queue and Stack?
5. How do you ensure thread safety with collections?
6. What's the time complexity of your favorite collection operations?
