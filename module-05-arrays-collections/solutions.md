# Module 05: Arrays and Collections - Solutions

## Solution 1: Basic Array Operations

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BASIC ARRAY OPERATIONS ===\n");

        // Create array
        int[] numbers = new int[5];

        // Get input
        Console.WriteLine("Enter 5 numbers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Number {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out numbers[i]))
            {
                Console.Write("Invalid input. Enter a number: ");
            }
        }

        // Display array
        Console.Write("\nArray elements: [");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i]);
            if (i < numbers.Length - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");

        // Calculate statistics
        int sum = 0;
        int largest = numbers[0];
        int smallest = numbers[0];

        foreach (int num in numbers)
        {
            sum += num;
            
            if (num > largest)
                largest = num;
            
            if (num < smallest)
                smallest = num;
        }

        double average = (double)sum / numbers.Length;

        // Display results
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Average: {average:F1}");
        Console.WriteLine($"Largest: {largest}");
        Console.WriteLine($"Smallest: {smallest}");

        // Bonus: Sort array
        Array.Sort(numbers);
        Console.Write("\nSorted: [");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i]);
            if (i < numbers.Length - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");

        // Bonus: Find if a number exists
        Console.Write("\nEnter a number to search: ");
        if (int.TryParse(Console.ReadLine(), out int search))
        {
            int index = Array.IndexOf(numbers, search);
            if (index >= 0)
                Console.WriteLine($"Found at index {index}");
            else
                Console.WriteLine("Not found");
        }
    }
}
```

## Solution 2: Reverse Array

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== REVERSE ARRAY ===\n");

        // Create array
        int[] numbers = new int[5];

        // Get input
        Console.WriteLine("Enter 5 numbers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"{i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out numbers[i]))
            {
                Console.Write("Invalid input. Enter a number: ");
            }
        }

        // Display original
        Console.Write("\nOriginal: [");
        PrintArray(numbers);

        // Method 1: Reverse using a new array
        int[] reversed1 = new int[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            reversed1[i] = numbers[numbers.Length - 1 - i];
        }

        Console.Write("Reversed (new array): [");
        PrintArray(reversed1);

        // Method 2: Reverse in-place
        for (int i = 0; i < numbers.Length / 2; i++)
        {
            int temp = numbers[i];
            numbers[i] = numbers[numbers.Length - 1 - i];
            numbers[numbers.Length - 1 - i] = temp;
        }

        Console.Write("Reversed (in-place): [");
        PrintArray(numbers);

        // Method 3: Using built-in method
        Array.Reverse(numbers);
        Console.Write("Using Array.Reverse(): [");
        PrintArray(numbers);
    }

    static void PrintArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i]);
            if (i < arr.Length - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");
    }
}
```

## Solution 3: Student Grades List

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static List<int> grades = new List<int>();

    static void Main()
    {
        Console.WriteLine("=== GRADE MANAGER ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    AddGrade();
                    break;
                case "2":
                    RemoveGrade();
                    break;
                case "3":
                    ShowAllGrades();
                    break;
                case "4":
                    ShowStatistics();
                    break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            
            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Grade Manager ===");
        Console.WriteLine("1. Add grade");
        Console.WriteLine("2. Remove grade");
        Console.WriteLine("3. Show all grades");
        Console.WriteLine("4. Statistics");
        Console.WriteLine("5. Exit");
    }

    static void AddGrade()
    {
        Console.Write("Enter grade (0-100): ");
        if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
        {
            grades.Add(grade);
            Console.WriteLine($"Grade {grade} added!");
            
            // Keep sorted
            grades.Sort();
        }
        else
        {
            Console.WriteLine("Invalid grade! Must be 0-100.");
        }
    }

    static void RemoveGrade()
    {
        if (grades.Count == 0)
        {
            Console.WriteLine("No grades to remove.");
            return;
        }

        Console.WriteLine("Current grades:");
        for (int i = 0; i < grades.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {grades[i]}");
        }

        Console.Write("Enter number to remove: ");
        if (int.TryParse(Console.ReadLine(), out int index) && 
            index >= 1 && index <= grades.Count)
        {
            int removed = grades[index - 1];
            grades.RemoveAt(index - 1);
            Console.WriteLine($"Removed grade {removed}");
        }
        else
        {
            Console.WriteLine("Invalid selection!");
        }
    }

    static void ShowAllGrades()
    {
        if (grades.Count == 0)
        {
            Console.WriteLine("No grades entered yet.");
            return;
        }

        Console.Write("Grades: ");
        for (int i = 0; i < grades.Count; i++)
        {
            Console.Write(grades[i]);
            if (i < grades.Count - 1)
                Console.Write(", ");
        }
        Console.WriteLine();
    }

    static void ShowStatistics()
    {
        if (grades.Count == 0)
        {
            Console.WriteLine("No grades to calculate statistics.");
            return;
        }

        int sum = 0;
        int highest = grades[0];
        int lowest = grades[0];
        
        // Grade distribution
        int aCount = 0, bCount = 0, cCount = 0, dCount = 0, fCount = 0;

        foreach (int grade in grades)
        {
            sum += grade;
            
            if (grade > highest) highest = grade;
            if (grade < lowest) lowest = grade;
            
            // Count by letter grade
            if (grade >= 90) aCount++;
            else if (grade >= 80) bCount++;
            else if (grade >= 70) cCount++;
            else if (grade >= 60) dCount++;
            else fCount++;
        }

        double average = (double)sum / grades.Count;

        Console.WriteLine("\n--- Statistics ---");
        Console.WriteLine($"Count: {grades.Count}");
        Console.WriteLine($"Average: {average:F1}");
        Console.WriteLine($"Highest: {highest}");
        Console.WriteLine($"Lowest: {lowest}");
        
        Console.WriteLine("\nDistribution:");
        Console.WriteLine($"A (90-100): {aCount} {GetBar(aCount, grades.Count)}");
        Console.WriteLine($"B (80-89):  {bCount} {GetBar(bCount, grades.Count)}");
        Console.WriteLine($"C (70-79):  {cCount} {GetBar(cCount, grades.Count)}");
        Console.WriteLine($"D (60-69):  {dCount} {GetBar(dCount, grades.Count)}");
        Console.WriteLine($"F (0-59):   {fCount} {GetBar(fCount, grades.Count)}");
    }

    static string GetBar(int count, int total, int length = 20)
    {
        int barLength = (int)((double)count / total * length);
        return new string('█', barLength) + new string('░', length - barLength);
    }
}
```

## Solution 4: Duplicate Finder

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== DUPLICATE FINDER ===\n");

        // Get input
        int[] numbers = new int[10];
        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"{i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out numbers[i]))
            {
                Console.Write("Invalid input. Enter a number: ");
            }
        }

        // Count frequencies using Dictionary
        Dictionary<int, int> frequency = new Dictionary<int, int>();
        
        foreach (int num in numbers)
        {
            if (frequency.ContainsKey(num))
                frequency[num]++;
            else
                frequency[num] = 1;
        }

        // Display frequencies
        Console.WriteLine("\nFrequency:");
        foreach (var pair in frequency)
        {
            Console.WriteLine($"{pair.Key} appears {pair.Value} time{(pair.Value != 1 ? "s" : "")}");
        }

        // Find duplicates
        Console.WriteLine("\nDuplicates found:");
        bool hasDuplicates = false;
        foreach (var pair in frequency)
        {
            if (pair.Value > 1)
            {
                Console.WriteLine($"{pair.Key} appears {pair.Value} times");
                hasDuplicates = true;
            }
        }
        
        if (!hasDuplicates)
            Console.WriteLine("No duplicates found!");

        // Get unique values
        List<int> unique = new List<int>();
        foreach (var pair in frequency)
        {
            unique.Add(pair.Key);
        }
        unique.Sort();

        Console.Write("\nUnique values: [");
        for (int i = 0; i < unique.Count; i++)
        {
            Console.Write(unique[i]);
            if (i < unique.Count - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");

        // Bonus: Using HashSet
        HashSet<int> uniqueSet = new HashSet<int>(numbers);
        Console.Write("Using HashSet: [");
        int j = 0;
        foreach (int num in uniqueSet)
        {
            Console.Write(num);
            if (j < uniqueSet.Count - 1)
                Console.Write(", ");
            j++;
        }
        Console.WriteLine("]");

        // Bonus: Most frequent number
        int maxFrequency = 0;
        int mostFrequent = 0;
        foreach (var pair in frequency)
        {
            if (pair.Value > maxFrequency)
            {
                maxFrequency = pair.Value;
                mostFrequent = pair.Key;
            }
        }
        
        Console.WriteLine($"\nMost frequent: {mostFrequent} (appears {maxFrequency} times)");
    }
}
```

## Solution 5: Phonebook Directory

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, string> phonebook = new Dictionary<string, string>();

    static void Main()
    {
        Console.WriteLine("=== PHONEBOOK DIRECTORY ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddContact();
                    break;
                case "2":
                    RemoveContact();
                    break;
                case "3":
                    FindNumber();
                    break;
                case "4":
                    ListAllContacts();
                    break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            
            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Phonebook ===");
        Console.WriteLine("1. Add contact");
        Console.WriteLine("2. Remove contact");
        Console.WriteLine("3. Find number");
        Console.WriteLine("4. List all");
        Console.WriteLine("5. Exit");
    }

    static void AddContact()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine().Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty!");
            return;
        }

        if (phonebook.ContainsKey(name))
        {
            Console.Write("Contact already exists. Overwrite? (y/n): ");
            if (Console.ReadLine().ToLower() != "y")
                return;
        }

        Console.Write("Phone (10 digits): ");
        string phone = Console.ReadLine().Trim();

        // Validate phone number
        if (!IsValidPhone(phone))
        {
            Console.WriteLine("Invalid phone number! Must be 10 digits.");
            return;
        }

        // Format phone number
        phone = FormatPhoneNumber(phone);

        phonebook[name] = phone;
        Console.WriteLine("Contact added!");
    }

    static void RemoveContact()
    {
        Console.Write("Enter name to remove: ");
        string name = Console.ReadLine().Trim();

        if (phonebook.Remove(name))
        {
            Console.WriteLine($"Removed {name}");
        }
        else
        {
            Console.WriteLine("Contact not found!");
        }
    }

    static void FindNumber()
    {
        Console.Write("Enter name: ");
        string name = Console.ReadLine().Trim();

        if (phonebook.TryGetValue(name, out string phone))
        {
            Console.WriteLine($"{name}: {phone}");
        }
        else
        {
            Console.WriteLine("Contact not found!");
        }
    }

    static void ListAllContacts()
    {
        if (phonebook.Count == 0)
        {
            Console.WriteLine("Phonebook is empty.");
            return;
        }

        Console.WriteLine("\n--- All Contacts ---");
        
        // Sort by name
        var sorted = new List<string>(phonebook.Keys);
        sorted.Sort();

        foreach (string name in sorted)
        {
            Console.WriteLine($"{name,-20} {phonebook[name]}");
        }
        
        Console.WriteLine($"\nTotal contacts: {phonebook.Count}");
    }

    static bool IsValidPhone(string phone)
    {
        // Remove any non-digit characters
        string digits = new string(phone.Where(char.IsDigit).ToArray());
        return digits.Length == 10;
    }

    static string FormatPhoneNumber(string phone)
    {
        string digits = new string(phone.Where(char.IsDigit).ToArray());
        return $"{digits.Substring(0,3)}-{digits.Substring(3,3)}-{digits.Substring(6,4)}";
    }
}
```

## Solution 6: Matrix Multiplication

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MATRIX MULTIPLICATION ===\n");

        // Create matrices
        int[,] matrixA = new int[2, 2];
        int[,] matrixB = new int[2, 2];

        // Get Matrix A
        Console.WriteLine("Matrix A:");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"a{i + 1}{j + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out matrixA[i, j]))
                {
                    Console.Write("Invalid input. Enter a number: ");
                }
            }
        }

        // Get Matrix B
        Console.WriteLine("\nMatrix B:");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"b{i + 1}{j + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out matrixB[i, j]))
                {
                    Console.Write("Invalid input. Enter a number: ");
                }
            }
        }

        // Display matrices
        Console.WriteLine("\nMatrix A:");
        DisplayMatrix(matrixA);
        
        Console.WriteLine("\nMatrix B:");
        DisplayMatrix(matrixB);

        // Calculate product
        int[,] product = MultiplyMatrices(matrixA, matrixB);

        // Display product
        Console.WriteLine("\nProduct A × B:");
        DisplayMatrix(product);

        // Verify calculation
        Console.WriteLine("\nVerification:");
        Console.WriteLine($"[{matrixA[0,0]}×{matrixB[0,0]} + {matrixA[0,1]}×{matrixB[1,0]} = {product[0,0]}]");
        Console.WriteLine($"[{matrixA[0,0]}×{matrixB[0,1]} + {matrixA[0,1]}×{matrixB[1,1]} = {product[0,1]}]");
        Console.WriteLine($"[{matrixA[1,0]}×{matrixB[0,0]} + {matrixA[1,1]}×{matrixB[1,0]} = {product[1,0]}]");
        Console.WriteLine($"[{matrixA[1,0]}×{matrixB[0,1]} + {matrixA[1,1]}×{matrixB[1,1]} = {product[1,1]}]");

        // Bonus: Determinant
        int detA = Determinant(matrixA);
        int detB = Determinant(matrixB);
        int detProduct = Determinant(product);
        
        Console.WriteLine($"\nDeterminant A: {detA}");
        Console.WriteLine($"Determinant B: {detB}");
        Console.WriteLine($"Determinant Product: {detProduct}");
        Console.WriteLine($"det(A) × det(B) = {detA * detB} ✓");
    }

    static void DisplayMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            Console.Write("[");
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],4}");
                if (j < matrix.GetLength(1) - 1)
                    Console.Write(" ");
            }
            Console.WriteLine(" ]");
        }
    }

    static int[,] MultiplyMatrices(int[,] a, int[,] b)
    {
        int[,] result = new int[2, 2];
        
        result[0, 0] = a[0, 0] * b[0, 0] + a[0, 1] * b[1, 0];
        result[0, 1] = a[0, 0] * b[0, 1] + a[0, 1] * b[1, 1];
        result[1, 0] = a[1, 0] * b[0, 0] + a[1, 1] * b[1, 0];
        result[1, 1] = a[1, 0] * b[0, 1] + a[1, 1] * b[1, 1];
        
        return result;
    }

    static int Determinant(int[,] matrix)
    {
        return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
    }
}
```

## Solution 7: Word Frequency Counter

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== WORD FREQUENCY COUNTER ===\n");

        // Get sentence
        Console.Write("Enter a sentence: ");
        string sentence = Console.ReadLine();

        // Split into words
        string[] words = SplitIntoWords(sentence);

        // Count frequency
        Dictionary<string, int> frequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (string word in words)
        {
            if (string.IsNullOrWhiteSpace(word))
                continue;

            if (frequency.ContainsKey(word))
                frequency[word]++;
            else
                frequency[word] = 1;
        }

        // Display results
        Console.WriteLine("\nWord frequency:");

        // Sort by frequency (descending) then by word
        var sorted = frequency.OrderByDescending(p => p.Value)
                             .ThenBy(p => p.Key);

        foreach (var pair in sorted)
        {
            string times = pair.Value == 1 ? "time" : "times";
            Console.WriteLine($"{pair.Key}: {pair.Value} {times}");
        }

        Console.WriteLine($"\nTotal unique words: {frequency.Count}");
        Console.WriteLine($"Total words: {words.Length}");

        // Bonus: Most common word
        var mostCommon = frequency.OrderByDescending(p => p.Value).First();
        Console.WriteLine($"\nMost common word: '{mostCommon.Key}' ({mostCommon.Value} times)");

        // Bonus: Words with length > 5
        var longWords = frequency.Where(p => p.Key.Length > 5)
                                 .OrderBy(p => p.Key);
        
        if (longWords.Any())
        {
            Console.WriteLine("\nWords longer than 5 letters:");
            foreach (var pair in longWords)
            {
                Console.WriteLine($"  {pair.Key} ({pair.Value})");
            }
        }

        // Bonus: Character frequency
        Console.WriteLine("\nCharacter frequency (excluding spaces):");
        Dictionary<char, int> charFreq = new Dictionary<char, int>();
        
        foreach (char c in sentence.ToLower())
        {
            if (char.IsLetter(c))
            {
                if (charFreq.ContainsKey(c))
                    charFreq[c]++;
                else
                    charFreq[c] = 1;
            }
        }

        foreach (var pair in charFreq.OrderBy(p => p.Key))
        {
            Console.WriteLine($"  '{pair.Key}': {pair.Value}");
        }
    }

    static string[] SplitIntoWords(string text)
    {
        // Remove punctuation and split
        char[] punctuation = text.Where(char.IsPunctuation).Distinct().ToArray();
        
        // Split by spaces and punctuation
        string[] words = text.Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '-', '_' }, 
                                    StringSplitOptions.RemoveEmptyEntries);
        
        // Clean each word (remove remaining punctuation)
        for (int i = 0; i < words.Length; i++)
        {
            words[i] = new string(words[i].Where(c => !char.IsPunctuation(c)).ToArray()).ToLower();
        }

        return words;
    }
}
```

## Solution 8: Shopping Cart

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, decimal> products = new Dictionary<string, decimal>
    {
        {"Laptop", 999.99m},
        {"Mouse", 29.99m},
        {"Keyboard", 79.99m},
        {"Monitor", 299.99m},
        {"Headphones", 89.99m},
        {"USB Drive", 19.99m}
    };

    static List<(string Product, int Quantity, decimal Price)> cart = new List<(string, int, decimal)>();
    const decimal TAX_RATE = 0.08m; // 8%

    static void Main()
    {
        Console.WriteLine("=== SHOPPING CART SYSTEM ===\n");

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewProducts();
                    break;
                case "2":
                    AddToCart();
                    break;
                case "3":
                    RemoveFromCart();
                    break;
                case "4":
                    ViewCart();
                    break;
                case "5":
                    Checkout();
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            
            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Shopping Cart ===");
        Console.WriteLine("1. View products");
        Console.WriteLine("2. Add to cart");
        Console.WriteLine("3. Remove from cart");
        Console.WriteLine("4. View cart");
        Console.WriteLine("5. Checkout");
    }

    static void ViewProducts()
    {
        Console.WriteLine("\nAvailable Products:");
        Console.WriteLine(new string('-', 40));
        
        int index = 1;
        foreach (var product in products)
        {
            Console.WriteLine($"{index}. {product.Key,-15} {product.Value,10:C2}");
            index++;
        }
    }

    static void AddToCart()
    {
        ViewProducts();
        
        Console.Write("\nEnter product number: ");
        if (!int.TryParse(Console.ReadLine(), out int productNum) || 
            productNum < 1 || productNum > products.Count)
        {
            Console.WriteLine("Invalid product number!");
            return;
        }

        string productName = products.ElementAt(productNum - 1).Key;
        decimal price = products[productName];

        Console.Write("Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 1)
        {
            Console.WriteLine("Invalid quantity!");
            return;
        }

        // Check if product already in cart
        int existingIndex = cart.FindIndex(item => item.Product == productName);
        if (existingIndex >= 0)
        {
            // Update quantity
            var item = cart[existingIndex];
            cart[existingIndex] = (item.Product, item.Quantity + quantity, item.Price);
            Console.WriteLine($"Updated {productName} quantity to {item.Quantity + quantity}");
        }
        else
        {
            // Add new item
            cart.Add((productName, quantity, price));
            Console.WriteLine($"Added {quantity} × {productName} to cart");
        }
    }

    static void RemoveFromCart()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        ViewCart();

        Console.Write("\nEnter item number to remove: ");
        if (!int.TryParse(Console.ReadLine(), out int itemNum) || 
            itemNum < 1 || itemNum > cart.Count)
        {
            Console.WriteLine("Invalid item number!");
            return;
        }

        var item = cart[itemNum - 1];
        cart.RemoveAt(itemNum - 1);
        Console.WriteLine($"Removed {item.Product} from cart");
    }

    static void ViewCart()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        Console.WriteLine("\n--- Shopping Cart ---");
        decimal subtotal = 0;
        
        for (int i = 0; i < cart.Count; i++)
        {
            var item = cart[i];
            decimal itemTotal = item.Quantity * item.Price;
            subtotal += itemTotal;
            
            Console.WriteLine($"{i + 1}. {item.Product} × {item.Quantity} = {itemTotal:C2} (${item.Price} each)");
        }

        decimal tax = subtotal * TAX_RATE;
        decimal total = subtotal + tax;

        Console.WriteLine(new string('-', 40));
        Console.WriteLine($"Subtotal: {subtotal,20:C2}");
        Console.WriteLine($"Tax ({TAX_RATE:P0}): {tax,21:C2}");
        Console.WriteLine(new string('=', 40));
        Console.WriteLine($"TOTAL: {total,23:C2}");
    }

    static void Checkout()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is empty. Nothing to checkout.");
            return;
        }

        Console.WriteLine("\n=== CHECKOUT ===");
        ViewCart();

        Console.Write("\nConfirm purchase? (y/n): ");
        if (Console.ReadLine().ToLower() == "y")
        {
            Console.WriteLine("\nThank you for your purchase!");
            cart.Clear();
        }
        else
        {
            Console.WriteLine("Checkout cancelled.");
        }
    }
}
```

## Solution 9: Queue Simulation - Bank Teller

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static Random random = new Random();

    static void Main()
    {
        Console.WriteLine("=== BANK QUEUE SIMULATION ===\n");

        Console.Write("Simulation time (minutes): ");
        if (!int.TryParse(Console.ReadLine(), out int simulationTime) || simulationTime < 1)
        {
            Console.WriteLine("Invalid time!");
            return;
        }

        Console.Write("Number of tellers: ");
        if (!int.TryParse(Console.ReadLine(), out int tellerCount) || tellerCount < 1)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        RunSimulation(simulationTime, tellerCount);
    }

    static void RunSimulation(int totalTime, int tellerCount)
    {
        Queue<Customer> queue = new Queue<Customer>();
        List<Teller> tellers = new List<Teller>();
        
        // Initialize tellers
        for (int i = 0; i < tellerCount; i++)
        {
            tellers.Add(new Teller { Id = i + 1, IsBusy = false });
        }

        int customerId = 1;
        int nextArrival = random.Next(1, 4); // Next customer arrives in 1-3 minutes
        int totalServed = 0;
        int totalWaitTime = 0;
        int maxQueueLength = 0;
        List<int> waitTimes = new List<int>();

        Console.WriteLine("\n--- Simulation Started ---\n");

        // Simulation loop
        for (int time = 0; time <= totalTime; time++)
        {
            // Check for new customer arrival
            if (time == nextArrival)
            {
                int serviceTime = random.Next(2, 8); // Service time 2-7 minutes
                Customer customer = new Customer
                {
                    Id = customerId++,
                    ArrivalTime = time,
                    ServiceTime = serviceTime
                };

                queue.Enqueue(customer);
                Console.WriteLine($"Time {time}: Customer {customer.Id} arrives (service time: {serviceTime} min)");
                
                // Schedule next arrival
                nextArrival = time + random.Next(1, 4);
                
                // Update max queue length
                maxQueueLength = Math.Max(maxQueueLength, queue.Count);
            }

            // Assign customers to available tellers
            foreach (var teller in tellers)
            {
                if (!teller.IsBusy && queue.Count > 0)
                {
                    Customer customer = queue.Dequeue();
                    teller.IsBusy = true;
                    teller.CurrentCustomer = customer;
                    teller.TimeRemaining = customer.ServiceTime;
                    
                    int waitTime = time - customer.ArrivalTime;
                    waitTimes.Add(waitTime);
                    totalWaitTime += waitTime;
                    
                    Console.WriteLine($"Time {time}: Customer {customer.Id} starts service with Teller {teller.Id} (waited {waitTime} min)");
                }
            }

            // Process tellers (decrement remaining time)
            foreach (var teller in tellers)
            {
                if (teller.IsBusy)
                {
                    teller.TimeRemaining--;
                    
                    if (teller.TimeRemaining <= 0)
                    {
                        // Customer finished
                        Console.WriteLine($"Time {time}: Customer {teller.CurrentCustomer.Id} finished with Teller {teller.Id}");
                        teller.IsBusy = false;
                        teller.CurrentCustomer = null;
                        totalServed++;
                    }
                }
            }
        }

        // Display statistics
        Console.WriteLine("\n--- Simulation Statistics ---");
        Console.WriteLine($"Total time: {totalTime} minutes");
        Console.WriteLine($"Customers served: {totalServed}");
        Console.WriteLine($"Customers in queue at end: {queue.Count}");
        Console.WriteLine($"Maximum queue length: {maxQueueLength}");
        
        if (waitTimes.Count > 0)
        {
            double avgWait = (double)totalWaitTime / waitTimes.Count;
            Console.WriteLine($"Average wait time: {avgWait:F1} minutes");
            Console.WriteLine($"Minimum wait time: {waitTimes.Min()} minutes");
            Console.WriteLine($"Maximum wait time: {waitTimes.Max()} minutes");
        }
    }

    class Customer
    {
        public int Id { get; set; }
        public int ArrivalTime { get; set; }
        public int ServiceTime { get; set; }
    }

    class Teller
    {
        public int Id { get; set; }
        public bool IsBusy { get; set; }
        public Customer CurrentCustomer { get; set; }
        public int TimeRemaining { get; set; }
    }
}
```

## Solution 10: Undo System with Stack

```csharp
using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static Stack<string> undoStack = new Stack<string>();
    static Stack<string> redoStack = new Stack<string>();
    static StringBuilder currentText = new StringBuilder();

    static void Main()
    {
        Console.WriteLine("=== TEXT EDITOR WITH UNDO ===\n");

        while (true)
        {
            DisplayStatus();
            DisplayMenu();
            
            Console.Write("Command: ");
            string command = Console.ReadLine().ToLower();

            switch (command)
            {
                case "add":
                    AddText();
                    break;
                case "undo":
                    Undo();
                    break;
                case "redo":
                    Redo();
                    break;
                case "show":
                    ShowText();
                    break;
                case "history":
                    ShowHistory();
                    break;
                case "clear":
                    Clear();
                    break;
                case "exit":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Unknown command!");
                    break;
            }
            
            Console.WriteLine();
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("  add     - Add text");
        Console.WriteLine("  undo    - Undo last change");
        Console.WriteLine("  redo    - Redo last undone change");
        Console.WriteLine("  show    - Show current text");
        Console.WriteLine("  history - Show change history");
        Console.WriteLine("  clear   - Clear all text");
        Console.WriteLine("  exit    - Exit program");
    }

    static void DisplayStatus()
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Current text ({currentText.Length} chars): \"{currentText}\"");
        Console.WriteLine(new string('=', 50));
    }

    static void AddText()
    {
        Console.Write("Enter text to add: ");
        string textToAdd = Console.ReadLine();

        if (string.IsNullOrEmpty(textToAdd))
        {
            Console.WriteLine("No text entered.");
            return;
        }

        // Save current state to undo stack
        undoStack.Push(currentText.ToString());
        
        // Clear redo stack (new action breaks redo chain)
        redoStack.Clear();

        // Add new text
        currentText.Append(textToAdd);
        
        Console.WriteLine($"Added: \"{textToAdd}\"");
    }

    static void Undo()
    {
        if (undoStack.Count == 0)
        {
            Console.WriteLine("Nothing to undo!");
            return;
        }

        // Save current state to redo stack
        redoStack.Push(currentText.ToString());

        // Restore previous state
        string previousState = undoStack.Pop();
        currentText.Clear();
        currentText.Append(previousState);

        Console.WriteLine("Undo performed");
    }

    static void Redo()
    {
        if (redoStack.Count == 0)
        {
            Console.WriteLine("Nothing to redo!");
            return;
        }

        // Save current state to undo stack
        undoStack.Push(currentText.ToString());

        // Restore redone state
        string redoneState = redoStack.Pop();
        currentText.Clear();
        currentText.Append(redoneState);

        Console.WriteLine("Redo performed");
    }

    static void ShowText()
    {
        Console.WriteLine($"\nCurrent text: \"{currentText}\"");
    }

    static void ShowHistory()
    {
        Console.WriteLine("\n--- Undo History ---");
        if (undoStack.Count == 0)
        {
            Console.WriteLine("No undo history");
        }
        else
        {
            int i = 1;
            foreach (string state in undoStack)
            {
                Console.WriteLine($"{i++}. \"{state}\"");
            }
        }

        Console.WriteLine("\n--- Redo History ---");
        if (redoStack.Count == 0)
        {
            Console.WriteLine("No redo history");
        }
        else
        {
            int i = 1;
            foreach (string state in redoStack)
            {
                Console.WriteLine($"{i++}. \"{state}\"");
            }
        }
    }

    static void Clear()
    {
        if (currentText.Length > 0)
        {
            undoStack.Push(currentText.ToString());
            currentText.Clear();
            redoStack.Clear();
            Console.WriteLine("Text cleared");
        }
        else
        {
            Console.WriteLine("Text is already empty");
        }
    }
}
```

## Solution 11: Jagged Array - Student Scores

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== JAGGED ARRAY - STUDENT SCORES ===\n");

        // Get number of students
        Console.Write("Number of students: ");
        if (!int.TryParse(Console.ReadLine(), out int studentCount) || studentCount <= 0)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        // Create jagged array
        int[][] studentScores = new int[studentCount][];
        string[] studentNames = new string[studentCount];

        // Input scores for each student
        for (int i = 0; i < studentCount; i++)
        {
            Console.WriteLine($"\n--- Student {i + 1} ---");
            
            Console.Write("Student name: ");
            studentNames[i] = Console.ReadLine();

            Console.Write($"How many scores for {studentNames[i]}? ");
            if (!int.TryParse(Console.ReadLine(), out int scoreCount) || scoreCount <= 0)
            {
                Console.WriteLine("Invalid number! Using 3 scores.");
                scoreCount = 3;
            }

            studentScores[i] = new int[scoreCount];

            for (int j = 0; j < scoreCount; j++)
            {
                Console.Write($"Score {j + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out studentScores[i][j]) || 
                       studentScores[i][j] < 0 || studentScores[i][j] > 100)
                {
                    Console.Write("Invalid score (0-100). Enter again: ");
                }
            }
        }

        // Calculate statistics
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("RESULTS");
        Console.WriteLine(new string('=', 50));

        double[] studentAverages = new double[studentCount];
        double classSum = 0;
        int totalScores = 0;
        int highestScore = int.MinValue;
        string highestScorer = "";
        int highestScoreIndex = -1;

        // Calculate per student
        for (int i = 0; i < studentCount; i++)
        {
            int sum = 0;
            foreach (int score in studentScores[i])
            {
                sum += score;
                totalScores++;
                
                if (score > highestScore)
                {
                    highestScore = score;
                    highestScorer = studentNames[i];
                    highestScoreIndex = i;
                }
            }

            studentAverages[i] = (double)sum / studentScores[i].Length;
            classSum += studentAverages[i];

            Console.WriteLine($"\n{studentNames[i]}:");
            Console.Write($"  Scores: ");
            for (int j = 0; j < studentScores[i].Length; j++)
            {
                Console.Write(studentScores[i][j]);
                if (j < studentScores[i].Length - 1)
                    Console.Write(", ");
            }
            Console.WriteLine($"\n  Average: {studentAverages[i]:F1}");
        }

        // Class statistics
        double classAverage = classSum / studentCount;
        Console.WriteLine($"\nClass Statistics:");
        Console.WriteLine($"Class average: {classAverage:F1}");
        Console.WriteLine($"Total scores entered: {totalScores}");
        Console.WriteLine($"Highest score: {highestScore} by {highestScorer}");

        // Students above class average
        Console.WriteLine("\nStudents above class average:");
        bool found = false;
        for (int i = 0; i < studentCount; i++)
        {
            if (studentAverages[i] > classAverage)
            {
                Console.WriteLine($"  {studentNames[i]} ({studentAverages[i]:F1})");
                found = true;
            }
        }
        if (!found) Console.WriteLine("  None");

        // Bonus: Grade distribution
        Console.WriteLine("\nGrade Distribution:");
        int[] gradeCounts = new int[5]; // A,B,C,D,F
        
        for (int i = 0; i < studentCount; i++)
        {
            foreach (int score in studentScores[i])
            {
                if (score >= 90) gradeCounts[0]++;
                else if (score >= 80) gradeCounts[1]++;
                else if (score >= 70) gradeCounts[2]++;
                else if (score >= 60) gradeCounts[3]++;
                else gradeCounts[4]++;
            }
        }

        Console.WriteLine($"A (90-100): {gradeCounts[0]}");
        Console.WriteLine($"B (80-89):  {gradeCounts[1]}");
        Console.WriteLine($"C (70-79):  {gradeCounts[2]}");
        Console.WriteLine($"D (60-69):  {gradeCounts[3]}");
        Console.WriteLine($"F (0-59):   {gradeCounts[4]}");

        // Bonus: Median score
        Console.WriteLine("\nMedian Scores by Student:");
        for (int i = 0; i < studentCount; i++)
        {
            int[] sortedScores = (int[])studentScores[i].Clone();
            Array.Sort(sortedScores);
            
            double median;
            if (sortedScores.Length % 2 == 0)
            {
                median = (sortedScores[sortedScores.Length / 2 - 1] + 
                         sortedScores[sortedScores.Length / 2]) / 2.0;
            }
            else
            {
                median = sortedScores[sortedScores.Length / 2];
            }
            
            Console.WriteLine($"  {studentNames[i]}: {median:F1}");
        }
    }
}
```


## Solution 12: Tic-Tac-Toe Board

```csharp
using System;

class Program
{
    static char[,] board = new char[3, 3];
    static char currentPlayer = 'X';

    static void Main()
    {
        Console.WriteLine("=== TIC-TAC-TOE ===\n");

        InitializeBoard();
        bool gameRunning = true;
        int moves = 0;

        while (gameRunning && moves < 9)
        {
            DisplayBoard();
            Console.WriteLine($"\nPlayer {currentPlayer}'s turn");

            // Get player move
            int row, col;
            bool validMove = false;

            do
            {
                Console.Write("Enter row (1-3): ");
                if (!int.TryParse(Console.ReadLine(), out row) || row < 1 || row > 3)
                {
                    Console.WriteLine("Invalid row! Use 1-3.");
                    continue;
                }

                Console.Write("Enter column (1-3): ");
                if (!int.TryParse(Console.ReadLine(), out col) || col < 1 || col > 3)
                {
                    Console.WriteLine("Invalid column! Use 1-3.");
                    continue;
                }

                // Convert to 0-based index
                row--;
                col--;

                if (board[row, col] != ' ')
                {
                    Console.WriteLine("That cell is already taken!");
                }
                else
                {
                    validMove = true;
                }

            } while (!validMove);

            // Make move
            board[row, col] = currentPlayer;
            moves++;

            // Check for win
            if (CheckWin())
            {
                DisplayBoard();
                Console.WriteLine($"\n🎉 Player {currentPlayer} wins! 🎉");
                gameRunning = false;
            }
            else if (moves == 9)
            {
                DisplayBoard();
                Console.WriteLine("\nIt's a tie!");
            }
            else
            {
                // Switch player
                currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
            }
        }

        // Play again?
        Console.Write("\nPlay again? (y/n): ");
        if (Console.ReadLine().ToLower() == "y")
        {
            Console.Clear();
            Main();
        }
    }

    static void InitializeBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = ' ';
            }
        }
    }

    static void DisplayBoard()
    {
        Console.WriteLine("\n    1   2   3");
        Console.WriteLine("  ┌───┬───┬───┐");
        
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"{i + 1} ");
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"│ {board[i, j]} ");
            }
            Console.WriteLine("│");
            
            if (i < 2)
            {
                Console.WriteLine("  ├───┼───┼───┤");
            }
        }
        Console.WriteLine("  └───┴───┴───┘");
    }

    static bool CheckWin()
    {
        // Check rows
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] != ' ' && 
                board[i, 0] == board[i, 1] && 
                board[i, 1] == board[i, 2])
            {
                return true;
            }
        }

        // Check columns
        for (int j = 0; j < 3; j++)
        {
            if (board[0, j] != ' ' && 
                board[0, j] == board[1, j] && 
                board[1, j] == board[2, j])
            {
                return true;
            }
        }

        // Check diagonals
        if (board[0, 0] != ' ' && 
            board[0, 0] == board[1, 1] && 
            board[1, 1] == board[2, 2])
        {
            return true;
        }

        if (board[0, 2] != ' ' && 
            board[0, 2] == board[1, 1] && 
            board[1, 1] == board[2, 0])
        {
            return true;
        }

        return false;
    }
}
```

## Solution 13: Library Management System

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, Book> library = new Dictionary<string, Book>();
    static List<Book> availableBooks = new List<Book>();
    static Queue<BookRequest> requestQueue = new Queue<BookRequest>();
    static Stack<Book> recentReturns = new Stack<Book>();
    static int nextRequestId = 1;

    static void Main()
    {
        Console.WriteLine("=== LIBRARY MANAGEMENT SYSTEM ===\n");

        // Add some sample books
        AddSampleBooks();

        while (true)
        {
            DisplayMenu();
            
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddBook();
                    break;
                case "2":
                    BorrowBook();
                    break;
                case "3":
                    ReturnBook();
                    break;
                case "4":
                    ListAvailableBooks();
                    break;
                case "5":
                    ShowRequestQueue();
                    break;
                case "6":
                    ShowRecentReturns();
                    break;
                case "7":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            
            Console.WriteLine();
        }
    }

    static void AddSampleBooks()
    {
        Book book1 = new Book("978-1234567890", "C# Programming", "John Doe", 2023);
        Book book2 = new Book("978-0987654321", "Python Basics", "Jane Smith", 2022);
        Book book3 = new Book("978-1122334455", "Data Structures", "Bob Johnson", 2021);
        
        library[book1.ISBN] = book1;
        library[book2.ISBN] = book2;
        library[book3.ISBN] = book3;
        
        availableBooks.Add(book1);
        availableBooks.Add(book2);
        availableBooks.Add(book3);
    }

    static void DisplayMenu()
    {
        Console.WriteLine("=== Library System ===");
        Console.WriteLine("1. Add book");
        Console.WriteLine("2. Borrow book");
        Console.WriteLine("3. Return book");
        Console.WriteLine("4. List available books");
        Console.WriteLine("5. Show request queue");
        Console.WriteLine("6. Show recent returns");
        Console.WriteLine("7. Exit");
    }

    static void AddBook()
    {
        Console.WriteLine("\n--- Add New Book ---");
        
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine();

        if (library.ContainsKey(isbn))
        {
            Console.WriteLine("Book with this ISBN already exists!");
            return;
        }

        Console.Write("Title: ");
        string title = Console.ReadLine();

        Console.Write("Author: ");
        string author = Console.ReadLine();

        Console.Write("Year: ");
        if (!int.TryParse(Console.ReadLine(), out int year) || year < 1000 || year > DateTime.Now.Year)
        {
            Console.WriteLine("Invalid year!");
            return;
        }

        Book book = new Book(isbn, title, author, year);
        library[isbn] = book;
        availableBooks.Add(book);

        Console.WriteLine($"Book '{title}' added successfully!");
    }

    static void BorrowBook()
    {
        Console.WriteLine("\n--- Borrow Book ---");
        
        if (availableBooks.Count == 0)
        {
            Console.WriteLine("No books available at the moment.");
            return;
        }

        ListAvailableBooks();

        Console.Write("\nEnter ISBN to borrow: ");
        string isbn = Console.ReadLine();

        if (!library.ContainsKey(isbn))
        {
            Console.WriteLine("Book not found!");
            return;
        }

        Book book = library[isbn];

        if (!availableBooks.Contains(book))
        {
            Console.WriteLine("Book is not available!");
            
            // Add to request queue
            Console.Write("Add to request queue? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                Console.Write("Your name: ");
                string name = Console.ReadLine();
                
                BookRequest request = new BookRequest
                {
                    RequestId = nextRequestId++,
                    Book = book,
                    RequesterName = name,
                    RequestTime = DateTime.Now
                };
                
                requestQueue.Enqueue(request);
                Console.WriteLine($"Added to queue. Position: {requestQueue.Count}");
            }
            return;
        }

        // Borrow the book
        availableBooks.Remove(book);
        Console.WriteLine($"Book '{book.Title}' borrowed successfully!");
    }

    static void ReturnBook()
    {
        Console.WriteLine("\n--- Return Book ---");
        
        Console.Write("Enter ISBN to return: ");
        string isbn = Console.ReadLine();

        if (!library.ContainsKey(isbn))
        {
            Console.WriteLine("Book not found in library!");
            return;
        }

        Book book = library[isbn];

        if (availableBooks.Contains(book))
        {
            Console.WriteLine("This book is already available!");
            return;
        }

        // Return the book
        availableBooks.Add(book);
        recentReturns.Push(book);
        
        Console.WriteLine($"Book '{book.Title}' returned successfully!");

        // Check if anyone is waiting for this book
        if (requestQueue.Count > 0)
        {
            var nextRequest = requestQueue.Peek();
            if (nextRequest.Book.ISBN == isbn)
            {
                var request = requestQueue.Dequeue();
                Console.WriteLine($"\n📢 Notification: {request.RequesterName}, your requested book '{book.Title}' is now available!");
            }
        }
    }

    static void ListAvailableBooks()
    {
        if (availableBooks.Count == 0)
        {
            Console.WriteLine("\nNo books available.");
            return;
        }

        Console.WriteLine("\n--- Available Books ---");
        foreach (var book in availableBooks.OrderBy(b => b.Title))
        {
            Console.WriteLine($"{book.Title} by {book.Author} ({book.Year})");
            Console.WriteLine($"  ISBN: {book.ISBN}");
        }
        Console.WriteLine($"\nTotal available: {availableBooks.Count}");
    }

    static void ShowRequestQueue()
    {
        if (requestQueue.Count == 0)
        {
            Console.WriteLine("\nNo pending requests.");
            return;
        }

        Console.WriteLine("\n--- Request Queue ---");
        int position = 1;
        foreach (var request in requestQueue)
        {
            Console.WriteLine($"{position}. {request.RequesterName} wants '{request.Book.Title}'");
            Console.WriteLine($"   Requested: {request.RequestTime:yyyy-MM-dd HH:mm}");
            position++;
        }
    }

    static void ShowRecentReturns()
    {
        if (recentReturns.Count == 0)
        {
            Console.WriteLine("\nNo recent returns.");
            return;
        }

        Console.WriteLine("\n--- Recent Returns ---");
        foreach (var book in recentReturns)
        {
            Console.WriteLine($"• {book.Title} by {book.Author}");
        }
    }
}

class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string isbn, string title, string author, int year)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
        Year = year;
    }
}

class BookRequest
{
    public int RequestId { get; set; }
    public Book Book { get; set; }
    public string RequesterName { get; set; }
    public DateTime RequestTime { get; set; }
}
```


## Solution 14: Lottery Number Generator


```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Random random = new Random();
    const int NUMBERS_PER_TICKET = 6;
    const int MIN_NUMBER = 1;
    const int MAX_NUMBER = 49;

    static void Main()
    {
        Console.WriteLine("=== LOTTERY NUMBER GENERATOR ===\n");

        // Generate winning numbers
        HashSet<int> winningNumbers = GenerateUniqueNumbers();
        
        while (true)
        {
            Console.WriteLine("\n" + new string('=', 40));
            
            // Generate player's ticket
            HashSet<int> playerNumbers = GenerateUniqueNumbers();
            
            // Display numbers
            DisplayTicket("Your lucky numbers", playerNumbers);
            DisplayTicket("Winning numbers", winningNumbers);

            // Check matches
            int matches = playerNumbers.Intersect(winningNumbers).Count();
            
            Console.WriteLine($"\nMatches: {matches}");
            
            // Prize message
            if (matches == NUMBERS_PER_TICKET)
            {
                Console.WriteLine("🎉 JACKPOT! You won the grand prize! 🎉");
            }
            else if (matches >= 5)
            {
                Console.WriteLine("🏆 Second prize winner!");
            }
            else if (matches >= 4)
            {
                Console.WriteLine("💰 Third prize winner!");
            }
            else if (matches >= 3)
            {
                Console.WriteLine("🍀 Small prize winner!");
            }
            else
            {
                Console.WriteLine("Better luck next time!");
            }

            // Statistics
            Console.WriteLine("\n--- Statistics ---");
            Console.WriteLine($"Odd numbers: {playerNumbers.Count(n => n % 2 == 1)}");
            Console.WriteLine($"Even numbers: {playerNumbers.Count(n => n % 2 == 0)}");
            Console.WriteLine($"Sum: {playerNumbers.Sum()}");
            Console.WriteLine($"Average: {playerNumbers.Average():F1}");

            // Play again?
            Console.Write("\nGenerate another ticket? (y/n): ");
            if (Console.ReadLine().ToLower() != "y")
                break;
        }

        Console.WriteLine("\nGood luck!");
    }

    static HashSet<int> GenerateUniqueNumbers()
    {
        HashSet<int> numbers = new HashSet<int>();
        
        while (numbers.Count < NUMBERS_PER_TICKET)
        {
            numbers.Add(random.Next(MIN_NUMBER, MAX_NUMBER + 1));
        }
        
        return numbers;
    }

    static void DisplayTicket(string title, HashSet<int> numbers)
    {
        Console.Write($"{title}: ");
        
        // Sort for display
        var sorted = numbers.OrderBy(n => n).ToList();
        
        for (int i = 0; i < sorted.Count; i++)
        {
            Console.Write(sorted[i].ToString("D2"));
            if (i < sorted.Count - 1)
                Console.Write(", ");
        }
        Console.WriteLine();
    }
}
```


## Solution 15: Palindrome Checker with Stack and Queue

```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PALINDROME CHECKER (Stack & Queue) ===\n");

        while (true)
        {
            Console.Write("Enter a word (or 'quit' to exit): ");
            string input = Console.ReadLine();

            if (input.ToLower() == "quit")
                break;

            CheckPalindrome(input);
            Console.WriteLine();
        }
    }

    static void CheckPalindrome(string word)
    {
        // Clean the word (remove spaces and punctuation, convert to lowercase)
        string cleaned = CleanWord(word);
        
        if (string.IsNullOrEmpty(cleaned))
        {
            Console.WriteLine("No valid characters to check!");
            return;
        }

        Console.WriteLine($"\nOriginal: \"{word}\"");
        Console.WriteLine($"Cleaned: \"{cleaned}\"");
        Console.WriteLine($"Length: {cleaned.Length} characters\n");

        // Create stack and queue
        Stack<char> stack = new Stack<char>();
        Queue<char> queue = new Queue<char>();

        // Fill both collections
        foreach (char c in cleaned)
        {
            stack.Push(c);  // Adds to top (LIFO)
            queue.Enqueue(c); // Adds to end (FIFO)
        }

        Console.WriteLine("Stack (LIFO): " + string.Join(" ", stack));
        Console.WriteLine("Queue (FIFO): " + string.Join(" ", queue));
        Console.WriteLine();

        // Compare
        bool isPalindrome = true;
        int comparisons = 0;

        while (stack.Count > 0 && queue.Count > 0)
        {
            char fromStack = stack.Pop();
            char fromQueue = queue.Dequeue();
            
            comparisons++;
            
            if (fromStack == fromQueue)
            {
                Console.WriteLine($"Comparison {comparisons}: '{fromStack}' = '{fromQueue}' ✓");
            }
            else
            {
                Console.WriteLine($"Comparison {comparisons}: '{fromStack}' ≠ '{fromQueue}' ✗");
                isPalindrome = false;
                break;
            }
        }

        // Result
        Console.WriteLine($"\n{word.ToUpper()} is {(isPalindrome ? "" : "NOT ")}a palindrome!");
        
        if (isPalindrome && cleaned.Length > 1)
        {
            Console.WriteLine($"It reads the same forwards and backwards!");
            
            // Show mirrored pairs
            Console.WriteLine("\nMirrored pairs:");
            for (int i = 0; i < cleaned.Length / 2; i++)
            {
                Console.WriteLine($"  {cleaned[i]} = {cleaned[cleaned.Length - 1 - i]}");
            }
        }
    }

    static string CleanWord(string word)
    {
        string cleaned = "";
        foreach (char c in word.ToLower())
        {
            if (char.IsLetter(c))
            {
                cleaned += c;
            }
        }
        return cleaned;
    }
}
```



## Bonus Challenge: Maze Solver


```csharp
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== MAZE SOLVER ===\n");

        // Create a maze
        char[,] maze = {
            {'#','#','#','#','#','#','#','#','#','#'},
            {'#','S',' ',' ',' ',' ','#',' ',' ','#'},
            {'#',' ','#','#','#','#','#',' ','#','#'},
            {'#',' ','#',' ',' ',' ',' ',' ','#','#'},
            {'#',' ','#',' ','#','#',' ',' ','#','#'},
            {'#',' ',' ',' ','#','#',' ',' ',' ',' '},
            {'#','#','#',' ','#','#',' ','#','#','#'},
            {'#',' ',' ',' ','#',' ',' ','#','E','#'},
            {'#',' ','#','#','#','#','#','#','#','#'},
            {'#',' ',' ',' ',' ',' ',' ',' ',' ','#'}
        };

        Console.WriteLine("Original Maze:");
        DisplayMaze(maze);

        // Find start position
        (int startRow, int startCol) = FindStart(maze);
        Console.WriteLine($"\nStart found at: ({startRow}, {startCol})");

        // Solve maze using Stack (DFS)
        bool solved = SolveMazeDFS(maze, startRow, startCol);

        if (solved)
        {
            Console.WriteLine("\nMaze Solved! Path marked with '.'");
            DisplayMaze(maze);
        }
        else
        {
            Console.WriteLine("\nNo solution found!");
        }
    }

    static void DisplayMaze(char[,] maze)
    {
        for (int i = 0; i < maze.GetLength(0); i++)
        {
            for (int j = 0; j < maze.GetLength(1); j++)
            {
                Console.Write(maze[i, j]);
            }
            Console.WriteLine();
        }
    }

    static (int, int) FindStart(char[,] maze)
    {
        for (int i = 0; i < maze.GetLength(0); i++)
        {
            for (int j = 0; j < maze.GetLength(1); j++)
            {
                if (maze[i, j] == 'S')
                    return (i, j);
            }
        }
        return (-1, -1);
    }

    static bool SolveMazeDFS(char[,] maze, int startRow, int startCol)
    {
        Stack<(int row, int col)> stack = new Stack<(int, int)>();
        bool[,] visited = new bool[maze.GetLength(0), maze.GetLength(1)];
        
        stack.Push((startRow, startCol));
        
        // Directions: up, right, down, left
        int[] dRow = { -1, 0, 1, 0 };
        int[] dCol = { 0, 1, 0, -1 };

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            int row = current.row;
            int col = current.col;

            // Skip if out of bounds or wall or visited
            if (row < 0 || row >= maze.GetLength(0) || 
                col < 0 || col >= maze.GetLength(1) ||
                maze[row, col] == '#' || visited[row, col])
            {
                continue;
            }

            // Check if we found the exit
            if (maze[row, col] == 'E')
            {
                return true;
            }

            // Mark as visited and path
            visited[row, col] = true;
            if (maze[row, col] != 'S')
            {
                maze[row, col] = '.';
            }

            // Push neighbors (in reverse order for DFS)
            for (int i = 3; i >= 0; i--)
            {
                int newRow = row + dRow[i];
                int newCol = col + dCol[i];
                
                if (newRow >= 0 && newRow < maze.GetLength(0) &&
                    newCol >= 0 && newCol < maze.GetLength(1) &&
                    !visited[newRow, newCol] && maze[newRow, newCol] != '#')
                {
                    stack.Push((newRow, newCol));
                }
            }
        }

        return false;
    }
}
```

## Key Learning Points from Module 5

### 1. Arrays
- Fixed size, fast access by index
- Single-dimensional: `int[] arr = new int[5]`
- Multi-dimensional: `int[,] matrix = new int[3,3]`
- Jagged arrays: `int[][] jagged = new int[3][]`

### 2. Lists
- Dynamic size, grow/shrink as needed
- `List<T>` with methods: Add, Remove, Insert, Contains
- Access by index like arrays
- Perfect for unknown number of items

### 3. Dictionaries
- Key-value pairs for fast lookup
- `Dictionary<TKey, TValue>` with unique keys
- Methods: Add, Remove, ContainsKey, TryGetValue
- Great for phonebooks, caches, counts

### 4. Sets
- `HashSet<T>` for unique values
- Fast Contains() operation
- Set operations: Union, Intersect, Except
- Perfect for lottery numbers, unique items

### 5. Queues
- FIFO (First-In-First-Out)
- `Queue<T>` with Enqueue, Dequeue, Peek
- Perfect for processing in order
- Used in simulations, task scheduling

### 6. Stacks
- LIFO (Last-In-First-Out)
- `Stack<T>` with Push, Pop, Peek
- Perfect for undo operations, parsing
- Used in maze solving, expression evaluation

### 7. Choosing the Right Collection

| Need | Collection |
|------|------------|
| Fixed size, fast access | Array |
| Dynamic list with index | `List<T>` |
| Lookup by key | `Dictionary<TKey, TValue>` |
| Unique values | `HashSet<T>` |
| Process in order | `Queue<T>` |
| Last-in-first-out | `Stack<T>` |

### 8. Best Practices
- Always check bounds before accessing
- Use `TryGetValue` for dictionary access
- Consider performance for large collections
- Use `foreach` for read-only iteration
- Use `for` loop when modifying
- Clear collections when done

### 9. Common Pitfalls
- `IndexOutOfRangeException`
- `KeyNotFoundException`
- Modifying collection during `foreach`
- Forgetting to check `ContainsKey`
- Not handling null values