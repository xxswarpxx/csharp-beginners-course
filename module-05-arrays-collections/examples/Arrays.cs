using System;

namespace Module05.Examples
{
    class ArraysExample
    {
        static void Main()
        {
            Console.WriteLine("=== ARRAYS IN C# ===\n");

            // ===== 1. DECLARING AND INITIALIZING ARRAYS =====
            Console.WriteLine("1. DECLARING AND INITIALIZING ARRAYS");
            Console.WriteLine(new string('-', 50));

            // Method 1: Declare then initialize
            int[] numbers1 = new int[5];  // Creates array of 5 zeros
            Console.WriteLine("Method 1: new int[5] → " + string.Join(", ", numbers1));

            // Method 2: Declare with initial values
            int[] numbers2 = new int[] { 10, 20, 30, 40, 50 };
            Console.WriteLine("Method 2: new int[] {10,20,30,40,50} → " + string.Join(", ", numbers2));

            // Method 3: Shorthand syntax
            int[] numbers3 = { 1, 2, 3, 4, 5 };
            Console.WriteLine("Method 3: {1,2,3,4,5} → " + string.Join(", ", numbers3));

            // Different types
            string[] names = new string[3] { "Alice", "Bob", "Charlie" };
            double[] prices = { 19.99, 29.99, 39.99 };
            bool[] flags = new bool[4];  // All false by default

            Console.WriteLine($"\nNames: {string.Join(", ", names)}");
            Console.WriteLine($"Prices: {string.Join(", ", prices)}");
            Console.WriteLine($"Booleans: {string.Join(", ", flags)}");

            // ===== 2. ACCESSING ARRAY ELEMENTS =====
            Console.WriteLine("\n2. ACCESSING ARRAY ELEMENTS");
            Console.WriteLine(new string('-', 50));

            int[] scores = { 85, 92, 78, 95, 88 };

            Console.WriteLine($"Array: [{string.Join(", ", scores)}]");
            Console.WriteLine($"First element (index 0): {scores[0]}");
            Console.WriteLine($"Third element (index 2): {scores[2]}");
            Console.WriteLine($"Last element (index {scores.Length - 1}): {scores[scores.Length - 1]}");

            // Modify elements
            scores[1] = 96;  // Change 92 to 96
            scores[0] = scores[0] + 5;  // Increase first by 5
            Console.WriteLine($"\nAfter modifications: [{string.Join(", ", scores)}]");

            // ===== 3. ARRAY PROPERTIES AND METHODS =====
            Console.WriteLine("\n3. ARRAY PROPERTIES AND METHODS");
            Console.WriteLine(new string('-', 50));

            int[] demo = { 45, 23, 67, 12, 89, 34 };

            Console.WriteLine($"Array: [{string.Join(", ", demo)}]");
            Console.WriteLine($"Length: {demo.Length}");
            Console.WriteLine($"First element: {demo[0]}");
            Console.WriteLine($"Last element: {demo[^1]} (using ^1 operator)");

            // Sort
            Array.Sort(demo);
            Console.WriteLine($"\nSorted: [{string.Join(", ", demo)}]");

            // Reverse
            Array.Reverse(demo);
            Console.WriteLine($"Reversed: [{string.Join(", ", demo)}]");

            // IndexOf
            int index = Array.IndexOf(demo, 45);
            Console.WriteLine($"Index of 45: {index}");

            // Contains (using IndexOf)
            bool hasValue = Array.IndexOf(demo, 99) >= 0;
            Console.WriteLine($"Contains 99: {hasValue}");

            // Copy
            int[] copy = new int[3];
            Array.Copy(demo, 1, copy, 0, 3);
            Console.WriteLine($"Copy (3 elements from index 1): [{string.Join(", ", copy)}]");

            // Clear
            Array.Clear(demo, 0, 3);
            Console.WriteLine($"After clearing first 3: [{string.Join(", ", demo)}]");

            // ===== 4. ITERATING THROUGH ARRAYS =====
            Console.WriteLine("\n4. ITERATING THROUGH ARRAYS");
            Console.WriteLine(new string('-', 50));

            string[] fruits = { "Apple", "Banana", "Cherry", "Date", "Elderberry" };

            // Method 1: for loop (with index)
            Console.WriteLine("for loop:");
            for (int i = 0; i < fruits.Length; i++)
            {
                Console.WriteLine($"  fruits[{i}] = {fruits[i]}");
            }

            // Method 2: foreach loop (read-only)
            Console.WriteLine("\nforeach loop:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"  {fruit}");
            }

            // Method 3: while loop
            Console.WriteLine("\nwhile loop:");
            int j = 0;
            while (j < fruits.Length)
            {
                Console.WriteLine($"  {fruits[j]}");
                j++;
            }

            // Method 4: backwards
            Console.WriteLine("\nBackwards:");
            for (int i = fruits.Length - 1; i >= 0; i--)
            {
                Console.WriteLine($"  fruits[{i}] = {fruits[i]}");
            }

            // ===== 5. COMMON ARRAY OPERATIONS =====
            Console.WriteLine("\n5. COMMON ARRAY OPERATIONS");
            Console.WriteLine(new string('-', 50));

            int[] data = { 45, 23, 67, 12, 89, 34 };

            // Sum
            int sum = 0;
            foreach (int num in data)
            {
                sum += num;
            }
            Console.WriteLine($"Sum: {sum}");

            // Average
            double average = (double)sum / data.Length;
            Console.WriteLine($"Average: {average:F2}");

            // Maximum
            int max = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                if (data[i] > max)
                    max = data[i];
            }
            Console.WriteLine($"Maximum: {max}");

            // Minimum
            int min = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                if (data[i] < min)
                    min = data[i];
            }
            Console.WriteLine($"Minimum: {min}");

            // ===== 6. MULTIDIMENSIONAL ARRAYS =====
            Console.WriteLine("\n6. MULTIDIMENSIONAL ARRAYS");
            Console.WriteLine(new string('-', 50));

            // 2D array (matrix)
            int[,] matrix = new int[3, 4];  // 3 rows, 4 columns

            // Fill with values
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int k = 0; k < matrix.GetLength(1); k++)
                {
                    matrix[i, k] = i * 4 + k + 1;
                }
            }

            // Display matrix
            Console.WriteLine("3x4 Matrix:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int k = 0; k < matrix.GetLength(1); k++)
                {
                    Console.Write($"{matrix[i, k],4}");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"\nDimensions: {matrix.Rank}D");
            Console.WriteLine($"Rows: {matrix.GetLength(0)}");
            Console.WriteLine($"Columns: {matrix.GetLength(1)}");

            // Initialize with values
            int[,] grid = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            Console.WriteLine("\n3x3 Grid:");
            for (int i = 0; i < 3; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    Console.Write($"{grid[i, k],4}");
                }
                Console.WriteLine();
            }

            // ===== 7. JAGGED ARRAYS =====
            Console.WriteLine("\n7. JAGGED ARRAYS (Array of Arrays)");
            Console.WriteLine(new string('-', 50));

            // Declare jagged array
            int[][] jagged = new int[3][];

            // Initialize each row with different lengths
            jagged[0] = new int[] { 1, 2 };
            jagged[1] = new int[] { 3, 4, 5 };
            jagged[2] = new int[] { 6, 7, 8, 9 };

            // Display jagged array
            Console.WriteLine("Jagged array:");
            for (int i = 0; i < jagged.Length; i++)
            {
                Console.Write($"Row {i}: ");
                for (int k = 0; k < jagged[i].Length; k++)
                {
                    Console.Write(jagged[i][k] + " ");
                }
                Console.WriteLine();
            }

            // Accessing elements
            Console.WriteLine($"\nElement [1][2]: {jagged[1][2]}");

            // ===== 8. ARRAY BOUNDARIES AND ERRORS =====
            Console.WriteLine("\n8. ARRAY BOUNDARIES (What to avoid)");
            Console.WriteLine(new string('-', 50));

            int[] test = { 1, 2, 3 };

            Console.WriteLine("Safe access with bounds checking:");
            int index2 = 2;
            if (index2 >= 0 && index2 < test.Length)
            {
                Console.WriteLine($"test[{index2}] = {test[index2]}");
            }

            Console.WriteLine("\nThis would cause an IndexOutOfRangeException:");
            Console.WriteLine("// int x = test[5]; // ERROR! Index out of range");

            // ===== 9. ARRAY OF OBJECTS =====
            Console.WriteLine("\n9. ARRAY OF OBJECTS");
            Console.WriteLine(new string('-', 50));

            Person[] people = new Person[3];
            people[0] = new Person("Alice", 25);
            people[1] = new Person("Bob", 30);
            people[2] = new Person("Charlie", 28);

            foreach (Person p in people)
            {
                Console.WriteLine($"{p.Name} is {p.Age} years old");
            }

            // ===== 10. PRACTICAL EXAMPLES =====
            Console.WriteLine("\n10. PRACTICAL EXAMPLES");
            Console.WriteLine(new string('-', 50));

            // Example 1: Find all even numbers
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.Write("Even numbers: ");
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                    Console.Write(num + " ");
            }
            Console.WriteLine();

            // Example 2: Reverse array in-place
            int[] toReverse = { 1, 2, 3, 4, 5 };
            Console.Write($"Original: {string.Join(", ", toReverse)}");
            
            for (int i = 0; i < toReverse.Length / 2; i++)
            {
                int temp = toReverse[i];
                toReverse[i] = toReverse[toReverse.Length - 1 - i];
                toReverse[toReverse.Length - 1 - i] = temp;
            }
            Console.WriteLine($" → Reversed: {string.Join(", ", toReverse)}");

            // Example 3: Shift elements
            int[] toShift = { 1, 2, 3, 4, 5 };
            int last = toShift[toShift.Length - 1];
            for (int i = toShift.Length - 1; i > 0; i--)
            {
                toShift[i] = toShift[i - 1];
            }
            toShift[0] = last;
            Console.WriteLine($"Shifted right: {string.Join(", ", toShift)}");

            // Example 4: Frequency counter
            int[] votes = { 1, 2, 1, 3, 2, 1, 3, 1, 2, 3, 3, 1 };
            int[] counts = new int[4]; // indices 0-3

            foreach (int vote in votes)
            {
                if (vote >= 0 && vote < counts.Length)
                    counts[vote]++;
            }

            Console.WriteLine("\nVote counts:");
            for (int i = 1; i < counts.Length; i++)
            {
                Console.WriteLine($"Option {i}: {counts[i]} votes");
            }
        }
    }

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
