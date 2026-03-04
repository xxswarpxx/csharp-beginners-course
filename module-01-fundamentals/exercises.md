# Module 01: Fundamentals - Exercises

## Instructions 📋
- Try to solve each exercise on your own first
- If stuck for more than 20 minutes, check solutions.md
- Test your code with different inputs
- Don't worry if your solution is different - if it works, it's valid!

## Exercise 1: Personalized Greeting 🌟
**Difficulty:** ⭐☆☆☆☆

Write a program that:
1. Asks the user for their name
2. Asks the user for their favorite color
3. Prints a greeting like: "Hello [name]! Your favorite color is [color]."

**Example Output:**
```
What is your name? Maria
What is your favorite color? Blue
Hello Maria! Your favorite color is Blue.
```

## Exercise 2: Simple Calculator Display 🧮
**Difficulty:** ⭐☆☆☆☆

Write a program that:
1. Asks the user for two numbers
2. Displays them in a calculation format

**Example Output:**
```
Enter first number: 5
Enter second number: 3
5 + 3 = 8
```
*Note: The numbers you get from Console.ReadLine() are strings. For now, just display them - we'll learn to calculate in Module 02!*

## Exercise 3: Story Template 📖
**Difficulty:** ⭐⭐☆☆☆

Write a program that creates a simple story by asking for:
- A name
- An age
- A city
- A profession

Then output: "Once upon a time, there was a [age]-year-old [profession] named [name] who lived in [city]."

**Example Output:**
```
Enter a name: Alex
Enter an age: 25
Enter a city: New York
Enter a profession: doctor

Once upon a time, there was a 25-year-old doctor named Alex who lived in New York.
```

## Exercise 4: Restaurant Order System 🍔
**Difficulty:** ⭐⭐☆☆☆

Create a simple order system that:
1. Asks for the customer's name
2. Asks for their main dish (burger, pizza, salad)
3. Asks for their drink (soda, water, juice)
4. Displays the complete order with a thank you message

**Example Output:**
```
Customer name: Sarah
Main dish: pizza
Drink: soda

Thank you Sarah! You ordered pizza with soda. Your order will be ready soon.
```

## Exercise 5: ASCII Art Generator 🎨
**Difficulty:** ⭐⭐⭐☆☆

Write a program that creates simple ASCII art. Ask the user for:
- A symbol (like *, #, @)
- A size (small, medium, large)

Based on size:
- Small: print the symbol 3 times in a row
- Medium: print the symbol 5 times in a row
- Large: print the symbol 7 times in a row

**Example Output:**
```
Enter a symbol: *
Enter size (small/medium/large): medium
*****
```

*Hint: You'll need to use if/else statements for this exercise*

## Exercise 6: Personal Information Card 🪪
**Difficulty:** ⭐☆☆☆☆

Create a program that collects and displays information in a formatted "business card" style:

**Example Output:**
```
========================
    PERSONAL CARD
========================
Name: John Smith
Age: 30
Email: john@email.com
Phone: 555-0123
========================
```

## Exercise 7: Mad Libs Game 🎭
**Difficulty:** ⭐⭐☆☆☆

Ask the user for:
- An adjective (describing word)
- A noun (thing)
- A past tense verb
- An adverb (ends in -ly)

Then insert them into this story:
"The [adjective] [noun] [past tense verb] [adverb] down the street."

**Example Output:**
```
Enter an adjective: funny
Enter a noun: cat
Enter a past tense verb: jumped
Enter an adverb: quickly

The funny cat jumped quickly down the street.
```

## Exercise 8: Temperature Converter Display 🌡️
**Difficulty:** ⭐☆☆☆☆

Ask the user for a temperature in Celsius and display what it would be in Fahrenheit.

**Example Output:**
```
Enter temperature in Celsius: 25
25°C is 77°F
```
*Formula: F = (C × 9/5) + 32 (You can do the calculation!)*

## Exercise 9: Character Counter 🔢
**Difficulty:** ⭐⭐☆☆☆

Ask the user for a word or phrase, then display:
- How many characters it has (including spaces)
- The first character
- The last character

**Example Output:**
```
Enter a word or phrase: Hello World
Length: 11 characters
First character: H
Last character: d
```

*Hint: Use .Length property and string indexing with [0] and [^1]*

## Exercise 10: Mini Biography System 📝
**Difficulty:** ⭐⭐⭐☆☆

Create a program that builds a mini-biography. Ask for:
- Full name
- Birth year
- Current year
- Hobby
- Dream job

Then display:
```
=== BIOGRAPHY ===
Name: [full name]
Age: [calculate from years]
Hobby: [hobby]
Dream: To become a [dream job]

[Name] enjoys [hobby] and dreams of becoming a [dream job].
At age [calculated age], they're working hard to achieve their goals!
```

**Challenge:** Calculate the age automatically from the birth year and current year.

## Bonus Challenge: Formatted Receipt 🧾
**Difficulty:** ⭐⭐⭐⭐☆

Create a program that generates a receipt. Ask for:
- Store name
- Item 1 name and price
- Item 2 name and price
- Payment method (cash/card)

Display a formatted receipt:
```
==================================
          [STORE NAME]
==================================
Item 1.................$XX.XX
Item 2.................$XX.XX
----------------------------------
Subtotal...............$XX.XX
Tax (10%)..............$X.XX
==================================
Total..................$XX.XX
Payment: [METHOD]
Thank you for shopping!
==================================
```

*Note: Use string formatting to align the dots and prices*

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I get user input using Console.ReadLine()?
- [ ] Can I display output using Console.WriteLine()?
- [ ] Can I combine strings using + operator?
- [ ] Can I use string interpolation ($"...")?
- [ ] Do I understand the difference between Write() and WriteLine()?
- [ ] Can I debug simple errors like missing semicolons?
- [ ] Can I convert strings to numbers when needed?
- [ ] Can I use basic if/else statements?

## Reflection Questions 🤔

After finishing the exercises, answer these:
1. Which exercise was the most challenging and why?
2. What concept from this module do you need to practice more?
3. Did you find any alternative solutions to the exercises?
4. What's one thing you learned that wasn't directly taught?

---

**Remember**: The goal is understanding, not speed. Take your time and enjoy the learning process! 
