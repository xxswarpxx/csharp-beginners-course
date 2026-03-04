using System;
using System.Collections.Generic;

namespace Module05.Examples
{
    class ListExample
    {
        static void Main()
        {
            Console.WriteLine("=== LIST<T> EXAMPLES ===\n");
            Console.WriteLine("List<T> is a dynamic array that can grow/shrink.\n");

            // ===== 1. CREATING LISTS =====
            Console.WriteLine("1. CREATING LISTS");
            Console.WriteLine(new string('-', 50));

            // Empty list
            List<int> numbers = new List<int>();
            Console.WriteLine($"Empty list: Count = {numbers.Count}, Capacity = {numbers.Capacity}");

            // List with initial capacity
            List<string> names = new List<string>(10);
            Console.WriteLine($"List with capacity 10: Capacity = {names.Capacity}");

            // List initialized with values
            List<int> scores = new List<int> { 85, 92, 78, 95, 88 };
            Console.WriteLine($"List with values: [{string.Join(", ", scores)}]");
            Console.WriteLine($"Count: {scores.Count}, Capacity: {scores.Capacity}");

            // List from array
            int[] array = { 1, 2, 3, 4, 5 };
            List<int> fromArray = new List<int>(array);
            Console.WriteLine($"From array: [{string.Join(", ", fromArray)}]");

            // ===== 2. ADDING ELEMENTS =====
            Console.WriteLine("\n2. ADDING ELEMENTS");
            Console.WriteLine(new string('-', 50));

            List<string> fruits = new List<string>();

            // Add single elements
            fruits.Add("Apple");
            fruits.Add("Banana");
            fruits.Add("Cherry");
            Console.WriteLine($"After Add(): [{string.Join(", ", fruits)}]");

            // Insert at specific position
            fruits.Insert(1, "Blueberry");
            Console.WriteLine($"After Insert(1, 'Blueberry'): [{string.Join(", ", fruits)}]");

            // Add multiple elements
            fruits.AddRange(new[] { "Date", "Elderberry" });
            Console.WriteLine($"After AddRange(): [{string.Join(", ", fruits)}]");

            // Insert multiple elements
            fruits.InsertRange(3, new[] { "Fig", "Grape" });
            Console.WriteLine($"After InsertRange(): [{string.Join(", ", fruits)}]");

            // ===== 3. ACCESSING ELEMENTS =====
            Console.WriteLine("\n3. ACCESSING ELEMENTS");
            Console.WriteLine(new string('-', 50));

            List<int> numbers2 = new List<int> { 10, 20, 30, 40, 50 };

            Console.WriteLine($"List: [{string.Join(", ", numbers2)}]");
            Console.WriteLine($"First element: numbers2[0] = {numbers2[0]}");
            Console.WriteLine($"Third element: numbers2[2] = {numbers2[2]}");
            Console.WriteLine($"Last element: numbers2[^{1}] = {numbers2[^1]}"); // C# 8.0+

            // Safe access with bounds checking
            int index = 2;
            if (index >= 0 && index < numbers2.Count)
            {
                Console.WriteLine($"Safe access: numbers2[{index}] = {numbers2[index]}");
            }

            // ===== 4. REMOVING ELEMENTS =====
            Console.WriteLine("\n4. REMOVING ELEMENTS");
            Console.WriteLine(new string('-', 50));

            List<int> removeDemo = new List<int> { 1, 2, 3, 2, 4, 5, 2, 6 };
            Console.WriteLine($"Original: [{string.Join(", ", removeDemo)}]");

            // Remove first occurrence
            removeDemo.Remove(2);
            Console.WriteLine($"After Remove(2): [{string.Join(", ", removeDemo)}]");

            // Remove at index
            removeDemo.RemoveAt(2);
            Console.WriteLine($"After RemoveAt(2): [{string.Join(", ", removeDemo)}]");

            // Remove all matching a condition
            removeDemo.RemoveAll(x => x % 2 == 0);
            Console.WriteLine($"After RemoveAll(even): [{string.Join(", ", removeDemo)}]");

            // Remove range
            removeDemo.RemoveRange(0, 2);
            Console.WriteLine($"After RemoveRange(0,2): [{string.Join(", ", removeDemo)}]");

            // Clear all
            removeDemo.Clear();
            Console.WriteLine($"After Clear(): Count = {removeDemo.Count}");

            // ===== 5. SEARCHING AND CHECKING =====
            Console.WriteLine("\n5. SEARCHING AND CHECKING");
            Console.WriteLine(new string('-', 50));

            List<string> colors = new List<string> { "Red", "Green", "Blue", "Yellow", "Purple" };
            Console.WriteLine($"Colors: [{string.Join(", ", colors)}]");

            // Contains
            bool hasBlue = colors.Contains("Blue");
            Console.WriteLine($"Contains 'Blue': {hasBlue}");

            // IndexOf
            int blueIndex = colors.IndexOf("Blue");
            Console.WriteLine($"Index of 'Blue': {blueIndex}");

            // LastIndexOf
            colors.Add("Blue");
            int lastBlue = colors.LastIndexOf("Blue");
            Console.WriteLine($"Last index of 'Blue': {lastBlue}");

            // Find (returns first match)
            string startsWithG = colors.Find(c => c.StartsWith("G"));
            Console.WriteLine($"First color starting with 'G': {startsWithG ?? "None"}");

            // FindIndex
            int greenIndex = colors.FindIndex(c => c == "Green");
            Console.WriteLine($"Index of 'Green': {greenIndex}");

            // FindAll (returns all matches)
            List<string> longNames = colors.FindAll(c => c.Length > 4);
            Console.WriteLine($"Colors with length > 4: [{string.Join(", ", longNames)}]");

            // Exists
            bool hasLength5 = colors.Exists(c => c.Length == 5);
            Console.WriteLine($"Exists color with length 5: {hasLength5}");

            // TrueForAll
            bool allLong = colors.TrueForAll(c => c.Length > 2);
            Console.WriteLine($"All colors length > 2: {allLong}");

            // ===== 6. SORTING AND REVERSING =====
            Console.WriteLine("\n6. SORTING AND REVERSING");
            Console.WriteLine(new string('-', 50));

            List<int> unsorted = new List<int> { 45, 23, 67, 12, 89, 34 };
            Console.WriteLine($"Unsorted: [{string.Join(", ", unsorted)}]");

            // Sort
            unsorted.Sort();
            Console.WriteLine($"Sorted: [{string.Join(", ", unsorted)}]");

            // Reverse
            unsorted.Reverse();
            Console.WriteLine($"Reversed: [{string.Join(", ", unsorted)}]");

            // Sort with custom comparer (descending)
            unsorted.Sort((a, b) => b.CompareTo(a));
            Console.WriteLine($"Custom sort (descending): [{string.Join(", ", unsorted)}]");

            // ===== 7. CONVERTING LISTS =====
            Console.WriteLine("\n7. CONVERTING LISTS");
            Console.WriteLine(new string('-', 50));

            List<double> prices = new List<double> { 19.99, 29.99, 39.99, 49.99 };

            // ToArray
            double[] priceArray = prices.ToArray();
            Console.WriteLine($"ToArray(): [{string.Join(", ", priceArray)}]");

            // ConvertAll
            List<int> wholePrices = prices.ConvertAll(p => (int)p);
            Console.WriteLine($"ConvertAll to int: [{string.Join(", ", wholePrices)}]");

            // GetRange
            List<double> somePrices = prices.GetRange(1, 2);
            Console.WriteLine($"GetRange(1,2): [{string.Join(", ", somePrices)}]");

            // ===== 8. LIST PROPERTIES =====
            Console.WriteLine("\n8. LIST PROPERTIES");
            Console.WriteLine(new string('-', 50));

            List<int> demo = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"List: [{string.Join(", ", demo)}]");
            Console.WriteLine($"Count: {demo.Count} (number of elements)");
            Console.WriteLine($"Capacity: {demo.Capacity} (internal array size)");

            // Trim excess capacity
            demo.TrimExcess();
            Console.WriteLine($"After TrimExcess: Capacity = {demo.Capacity}");

            // Ensure capacity
            demo.Capacity = 20;
            Console.WriteLine($"After setting Capacity to 20: {demo.Capacity}");

            // ===== 9. ITERATING THROUGH LISTS =====
            Console.WriteLine("\n9. ITERATING THROUGH LISTS");
            Console.WriteLine(new string('-', 50));

            List<string> animals = new List<string> { "Cat", "Dog", "Elephant", "Tiger", "Lion" };

            // foreach (read-only)
            Console.WriteLine("foreach loop:");
            foreach (string animal in animals)
            {
                Console.WriteLine($"  {animal}");
            }

            // for loop (can modify)
            Console.WriteLine("\nfor loop with index:");
            for (int i = 0; i < animals.Count; i++)
            {
                Console.WriteLine($"  animals[{i}] = {animals[i]}");
            }

            // while loop
            Console.WriteLine("\nwhile loop:");
            int pos = 0;
            while (pos < animals.Count)
            {
                Console.WriteLine($"  {animals[pos]}");
                pos++;
            }

            // Using ForEach method
            Console.WriteLine("\nList.ForEach method:");
            animals.ForEach(a => Console.WriteLine($"  {a}"));

            // ===== 10. MODIFYING DURING ITERATION =====
            Console.WriteLine("\n10. MODIFYING DURING ITERATION");
            Console.WriteLine(new string('-', 50));

            List<int> modifyDemo = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine($"Original: [{string.Join(", ", modifyDemo)}]");

            // Safe removal using for loop (iterate backwards)
            Console.WriteLine("Removing even numbers (safe method):");
            for (int i = modifyDemo.Count - 1; i >= 0; i--)
            {
                if (modifyDemo[i] % 2 == 0)
                {
                    modifyDemo.RemoveAt(i);
                }
            }
            Console.WriteLine($"Result: [{string.Join(", ", modifyDemo)}]");

            // Adding during iteration
            List<int> addDemo = new List<int> { 1, 2, 3 };
            Console.WriteLine($"\nOriginal for addition: [{string.Join(", ", addDemo)}]");
            
            int originalCount = addDemo.Count;
            for (int i = 0; i < originalCount; i++)
            {
                addDemo.Add(addDemo[i] * 10);
            }
            Console.WriteLine($"After adding doubles: [{string.Join(", ", addDemo)}]");

            // ===== 11. PRACTICAL EXAMPLES =====
            Console.WriteLine("\n11. PRACTICAL EXAMPLES");
            Console.WriteLine(new string('-', 50));

            // Example 1: Filter even numbers
            List<int> allNums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            List<int> evens = allNums.FindAll(n => n % 2 == 0);
            Console.WriteLine($"Evens: [{string.Join(", ", evens)}]");

            // Example 2: Transform strings
            List<string> words = new List<string> { "hello", "world", "csharp", "programming" };
            List<string> upperWords = words.ConvertAll(w => w.ToUpper());
            Console.WriteLine($"Uppercase: [{string.Join(", ", upperWords)}]");

            // Example 3: Student grades
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 76, 89 };
            double average = grades.Count > 0 ? grades.Average() : 0;
            int highest = grades.Count > 0 ? grades.Max() : 0;
            int lowest = grades.Count > 0 ? grades.Min() : 0;
            
            Console.WriteLine($"\nGrades: [{string.Join(", ", grades)}]");
            Console.WriteLine($"Average: {average:F1}");
            Console.WriteLine($"Highest: {highest}");
            Console.WriteLine($"Lowest: {lowest}");

            // Example 4: Remove duplicates
            List<int> withDuplicates = new List<int> { 1, 2, 2, 3, 3, 3, 4, 4, 5 };
            List<int> noDuplicates = new List<int>();
            
            foreach (int num in withDuplicates)
            {
                if (!noDuplicates.Contains(num))
                    noDuplicates.Add(num);
            }
            
            Console.WriteLine($"\nWith duplicates: [{string.Join(", ", withDuplicates)}]");
            Console.WriteLine($"Without duplicates: [{string.Join(", ", noDuplicates)}]");

            // Example 5: Shopping cart total
            List<CartItem> cart = new List<CartItem>
            {
                new CartItem("Laptop", 999.99m, 1),
                new CartItem("Mouse", 29.99m, 2),
                new CartItem("Keyboard", 79.99m, 1)
            };

            decimal total = 0;
            foreach (var item in cart)
            {
                decimal itemTotal = item.Price * item.Quantity;
                total += itemTotal;
                Console.WriteLine($"{item.Name} × {item.Quantity} = {itemTotal:C}");
            }
            Console.WriteLine($"Total: {total:C}");
        }
    }

    class CartItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public CartItem(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }
}
