using System;
using System.Collections.Generic;

namespace Module04.Examples
{
    class ForeachLoopExample
    {
        static void Main()
        {
            Console.WriteLine("=== FOREACH LOOP EXAMPLES ===\n");

            // ===== 1. FOREACH WITH ARRAYS =====
            Console.WriteLine("1. FOREACH WITH ARRAYS");
            Console.WriteLine(new string('-', 40));

            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine("Array elements:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            // ===== 2. FOREACH WITH LISTS =====
            Console.WriteLine("\n2. FOREACH WITH LISTS");
            Console.WriteLine(new string('-', 40));

            List<string> names = new List<string> { "Alice", "Bob", "Charlie", "Diana" };
            Console.WriteLine("Names in list:");
            foreach (string name in names)
            {
                Console.WriteLine($"  Hello, {name}!");
            }

            // ===== 3. FOREACH WITH STRINGS =====
            Console.WriteLine("\n3. FOREACH WITH STRINGS");
            Console.WriteLine(new string('-', 40));

            string word = "Hello";
            Console.WriteLine($"Characters in '{word}':");
            foreach (char c in word)
            {
                Console.WriteLine($"  '{c}' (ASCII: {(int)c})");
            }

            // ===== 4. FOREACH WITH DICTIONARY =====
            Console.WriteLine("\n4. FOREACH WITH DICTIONARY");
            Console.WriteLine(new string('-', 40));

            Dictionary<string, int> ages = new Dictionary<string, int>
            {
                {"Alice", 25},
                {"Bob", 30},
                {"Charlie", 28}
            };

            Console.WriteLine("Dictionary entries:");
            foreach (KeyValuePair<string, int> pair in ages)
            {
                Console.WriteLine($"  {pair.Key} is {pair.Value} years old");
            }

            // ===== 5. FOREACH WITH MULTIDIMENSIONAL ARRAY =====
            Console.WriteLine("\n5. FOREACH WITH 2D ARRAY");
            Console.WriteLine(new string('-', 40));

            int[,] matrix = { {1, 2, 3}, {4, 5, 6}, {7, 8, 9} };
            Console.WriteLine("Matrix elements in order:");
            foreach (int num in matrix)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            // ===== 6. FOREACH WITH CUSTOM COLLECTION =====
            Console.WriteLine("\n6. FOREACH WITH CUSTOM COLLECTION");
            Console.WriteLine(new string('-', 40));

            List<Person> people = new List<Person>
            {
                new Person("John", 25),
                new Person("Jane", 30),
                new Person("Jim", 35)
            };

            foreach (Person person in people)
            {
                Console.WriteLine($"  {person.Name}, {person.Age} years old");
            }

            // ===== 7. FOREACH WITH LINQ =====
            Console.WriteLine("\n7. FOREACH WITH LINQ");
            Console.WriteLine(new string('-', 40));

            int[] scores = { 85, 92, 78, 95, 88, 76 };
            
            // Filter with LINQ, then foreach
            var highScores = scores.Where(s => s >= 90);
            Console.WriteLine("Scores >= 90:");
            foreach (int score in highScores)
            {
                Console.Write(score + " ");
            }
            Console.WriteLine();

            // ===== 8. FOREACH LIMITATIONS =====
            Console.WriteLine("\n8. FOREACH LIMITATIONS");
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("Cannot modify collection during iteration:");
            List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
            
            // This would throw an exception!
            // foreach (int num in nums)
            // {
            //     if (num % 2 == 0)
            //         nums.Remove(num); // InvalidOperationException!
            // }

            Console.WriteLine("Use for loop instead when modifying:");
            for (int i = nums.Count - 1; i >= 0; i--)
            {
                if (nums[i] % 2 == 0)
                    nums.RemoveAt(i);
            }
            
            Console.Write("After removing evens: ");
            foreach (int num in nums)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            // ===== 9. FOREACH PERFORMANCE =====
            Console.WriteLine("\n9. FOREACH PERFORMANCE");
            Console.WriteLine(new string('-', 40));

            int[] largeArray = new int[1000000];
            for (int i = 0; i < largeArray.Length; i++)
                largeArray[i] = i;

            // Measure foreach
            var watch = System.Diagnostics.Stopwatch.StartNew();
            long sum1 = 0;
            foreach (int num in largeArray)
            {
                sum1 += num;
            }
            watch.Stop();
            Console.WriteLine($"foreach sum: {watch.ElapsedMilliseconds}ms");

            // Measure for loop
            watch.Restart();
            long sum2 = 0;
            for (int i = 0; i < largeArray.Length; i++)
            {
                sum2 += largeArray[i];
            }
            watch.Stop();
            Console.WriteLine($"for loop sum: {watch.ElapsedMilliseconds}ms (similar performance)");

            // ===== 10. PRACTICAL EXAMPLES =====
            Console.WriteLine("\n10. PRACTICAL EXAMPLES");
            Console.WriteLine(new string('-', 40));

            // Example 1: Find maximum
            int[] values = { 45, 23, 67, 12, 89, 34 };
            int max = int.MinValue;
            foreach (int val in values)
            {
                if (val > max)
                    max = val;
            }
            Console.WriteLine($"Maximum value: {max}");

            // Example 2: Calculate average
            double sum = 0;
            foreach (int val in values)
            {
                sum += val;
            }
            double average = sum / values.Length;
            Console.WriteLine($"Average: {average:F2}");

            // Example 3: Count occurrences
            char[] letters = { 'a', 'b', 'a', 'c', 'a', 'b', 'd' };
            char searchFor = 'a';
            int count = 0;
            foreach (char c in letters)
            {
                if (c == searchFor)
                    count++;
            }
            Console.WriteLine($"'{searchFor}' appears {count} times");

            // Example 4: Process nested collections
            List<List<int>> nestedLists = new List<List<int>>
            {
                new List<int> {1, 2, 3},
                new List<int> {4, 5, 6},
                new List<int> {7, 8, 9}
            };

            Console.WriteLine("\nNested lists:");
            foreach (List<int> innerList in nestedLists)
            {
                foreach (int num in innerList)
                {
                    Console.Write(num + " ");
                }
                Console.WriteLine();
            }

            // ===== 11. WHEN TO USE FOREACH =====
            Console.WriteLine("\n11. WHEN TO USE FOREACH");
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("✓ Use foreach when:");
            Console.WriteLine("  • You need to read all elements");
            Console.WriteLine("  • You don't need the index");
            Console.WriteLine("  • Working with collections (IEnumerable)");
            Console.WriteLine("  • Read-only operations");
            
            Console.WriteLine("\n✗ Don't use foreach when:");
            Console.WriteLine("  • You need to modify the collection");
            Console.WriteLine("  • You need the index for calculations");
            Console.WriteLine("  • You need to iterate in reverse");
            Console.WriteLine("  • You need to skip elements based on position");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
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
