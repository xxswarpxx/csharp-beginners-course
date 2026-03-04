using System;
using System.Collections.Generic;
using System.Linq;

namespace Module05.Examples
{
    class DictionariesExample
    {
        static void Main()
        {
            Console.WriteLine("=== DICTIONARY<TKEY, TVALUE> EXAMPLES ===\n");
            Console.WriteLine("Dictionary stores key-value pairs for fast lookup by key.\n");

            // ===== 1. CREATING DICTIONARIES =====
            Console.WriteLine("1. CREATING DICTIONARIES");
            Console.WriteLine(new string('-', 60));

            // Empty dictionary
            Dictionary<string, int> ages = new Dictionary<string, int>();
            Console.WriteLine($"Empty dictionary: Count = {ages.Count}");

            // Dictionary with initial capacity
            Dictionary<string, string> phonebook = new Dictionary<string, string>(50);
            Console.WriteLine($"Dictionary with capacity 50");

            // Dictionary with initial values
            Dictionary<string, double> prices = new Dictionary<string, double>
            {
                {"apple", 0.99},
                {"banana", 0.59},
                {"cherry", 2.99},
                {"date", 1.49}
            };
            Console.WriteLine($"Dictionary with values: Count = {prices.Count}");

            // Dictionary with custom equality comparer (case-insensitive)
            Dictionary<string, int> caseInsensitive = new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase
            );
            caseInsensitive["apple"] = 5;
            Console.WriteLine($"Case-insensitive: apple = {caseInsensitive["APPLE"]}"); // Works!

            // ===== 2. ADDING AND UPDATING ELEMENTS =====
            Console.WriteLine("\n2. ADDING AND UPDATING ELEMENTS");
            Console.WriteLine(new string('-', 60));

            Dictionary<string, int> scores = new Dictionary<string, int>();

            // Method 1: Add method (throws if key exists)
            scores.Add("Alice", 95);
            scores.Add("Bob", 87);
            scores.Add("Charlie", 92);
            Console.WriteLine("After Add():");
            PrintDictionary(scores);

            // Method 2: Indexer (adds or updates)
            scores["David"] = 88;  // Adds new
            scores["Alice"] = 97;   // Updates existing
            Console.WriteLine("\nAfter indexer operations:");
            PrintDictionary(scores);

            // TryAdd (doesn't throw if exists)
            bool added = scores.TryAdd("Alice", 100);
            Console.WriteLine($"\nTryAdd existing key 'Alice': {added} (value unchanged)");

            added = scores.TryAdd("Eve", 91);
            Console.WriteLine($"TryAdd new key 'Eve': {added}");

            // ===== 3. ACCESSING VALUES =====
            Console.WriteLine("\n3. ACCESSING VALUES");
            Console.WriteLine(new string('-', 60));

            // Direct access (throws if key doesn't exist)
            try
            {
                int aliceScore = scores["Alice"];
                Console.WriteLine($"scores[\"Alice\"] = {aliceScore}");
                
                // This would throw KeyNotFoundException
                // int invalid = scores["Invalid"];
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("KeyNotFoundException would be thrown for invalid key");
            }

            // Safe access with TryGetValue
            if (scores.TryGetValue("Bob", out int bobScore))
            {
                Console.WriteLine($"Bob's score: {bobScore}");
            }

            if (scores.TryGetValue("Invalid", out int invalidScore))
            {
                Console.WriteLine($"Invalid score: {invalidScore}");
            }
            else
            {
                Console.WriteLine("Key 'Invalid' not found");
            }

            // Get with default value using GetValueOrDefault (extension method)
            int eveScore = scores.GetValueOrDefault("Eve", -1);
            Console.WriteLine($"Eve's score (default -1): {eveScore}");

            int missingScore = scores.GetValueOrDefault("Missing", -1);
            Console.WriteLine($"Missing score: {missingScore}");

            // ===== 4. CHECKING EXISTENCE =====
            Console.WriteLine("\n4. CHECKING EXISTENCE");
            Console.WriteLine(new string('-', 60));

            // ContainsKey (fast, O(1))
            bool hasAlice = scores.ContainsKey("Alice");
            bool hasFrank = scores.ContainsKey("Frank");
            Console.WriteLine($"ContainsKey 'Alice': {hasAlice}");
            Console.WriteLine($"ContainsKey 'Frank': {hasFrank}");

            // ContainsValue (slow, O(n) - iterates all values)
            bool hasScore95 = scores.ContainsValue(95);
            bool hasScore100 = scores.ContainsValue(100);
            Console.WriteLine($"ContainsValue 95: {hasScore95}");
            Console.WriteLine($"ContainsValue 100: {hasScore100}");

            // ===== 5. REMOVING ELEMENTS =====
            Console.WriteLine("\n5. REMOVING ELEMENTS");
            Console.WriteLine(new string('-', 60));

            Dictionary<string, int> removeDemo = new Dictionary<string, int>
            {
                {"One", 1},
                {"Two", 2},
                {"Three", 3},
                {"Four", 4},
                {"Five", 5}
            };
            Console.WriteLine("Original:");
            PrintDictionary(removeDemo);

            // Remove by key
            bool removed = removeDemo.Remove("Three");
            Console.WriteLine($"\nRemove 'Three': {removed}");
            PrintDictionary(removeDemo);

            // Remove with value check (returns true if key existed and was removed)
            removed = removeDemo.Remove("Six");  // Key doesn't exist
            Console.WriteLine($"Remove non-existent 'Six': {removed}");

            // Clear all
            removeDemo.Clear();
            Console.WriteLine($"\nAfter Clear(): Count = {removeDemo.Count}");

            // ===== 6. ITERATING THROUGH DICTIONARY =====
            Console.WriteLine("\n6. ITERATING THROUGH DICTIONARY");
            Console.WriteLine(new string('-', 60));

            Dictionary<string, string> capitals = new Dictionary<string, string>
            {
                {"USA", "Washington, D.C."},
                {"UK", "London"},
                {"France", "Paris"},
                {"Japan", "Tokyo"},
                {"Brazil", "Brasília"}
            };

            // Iterate through key-value pairs
            Console.WriteLine("KeyValuePair iteration:");
            foreach (KeyValuePair<string, string> pair in capitals)
            {
                Console.WriteLine($"  {pair.Key,-10} : {pair.Value}");
            }

            // Iterate through keys only
            Console.WriteLine("\nKeys only:");
            foreach (string country in capitals.Keys)
            {
                Console.WriteLine($"  {country}");
            }

            // Iterate through values only
            Console.WriteLine("\nValues only:");
            foreach (string city in capitals.Values)
            {
                Console.WriteLine($"  {city}");
            }

            // Using LINQ with dictionaries
            var longNames = capitals.Where(p => p.Key.Length > 3);
            Console.WriteLine("\nCountries with name length > 3:");
            foreach (var pair in longNames)
            {
                Console.WriteLine($"  {pair.Key}: {pair.Value}");
            }

            // ===== 7. DICTIONARY WITH COMPLEX TYPES =====
            Console.WriteLine("\n7. DICTIONARY WITH COMPLEX TYPES");
            Console.WriteLine(new string('-', 60));

            // Dictionary with custom objects as values
            Dictionary<int, Student> students = new Dictionary<int, Student>();
            
            students[101] = new Student("Alice", 20, "Computer Science");
            students[102] = new Student("Bob", 22, "Mathematics");
            students[103] = new Student("Charlie", 21, "Physics");

            Console.WriteLine("Student dictionary:");
            foreach (var pair in students)
            {
                Console.WriteLine($"  ID {pair.Key}: {pair.Value}");
            }

            // Dictionary with custom key (needs proper GetHashCode/Equals)
            Dictionary<StudentId, Student> studentById = new Dictionary<StudentId, Student>();
            studentById[new StudentId(2024001)] = new Student("David", 23, "Engineering");
            studentById[new StudentId(2024002)] = new Student("Eve", 20, "Biology");

            // ===== 8. COMMON OPERATIONS =====
            Console.WriteLine("\n8. COMMON OPERATIONS");
            Console.WriteLine(new string('-', 60));

            Dictionary<string, int> inventory = new Dictionary<string, int>
            {
                {"apples", 50},
                {"bananas", 30},
                {"oranges", 40},
                {"grapes", 25}
            };

            Console.WriteLine("Inventory:");
            PrintDictionary(inventory);

            // Update quantity
            string fruit = "apples";
            if (inventory.ContainsKey(fruit))
            {
                inventory[fruit] += 20;
                Console.WriteLine($"\nAdded 20 {fruit}: new count = {inventory[fruit]}");
            }

            // Safe increment
            string item = "pears";
            if (inventory.TryGetValue(item, out int count))
            {
                inventory[item] = count + 10;
            }
            else
            {
                inventory[item] = 10;
                Console.WriteLine($"Added new item '{item}' with count 10");
            }

            // Count items with condition
            int lowStock = inventory.Count(p => p.Value < 30);
            Console.WriteLine($"\nLow stock items (<30): {lowStock}");

            // Sum of all values
            int totalItems = inventory.Sum(p => p.Value);
            Console.WriteLine($"Total items: {totalItems}");

            // Find key with max value
            var maxItem = inventory.OrderByDescending(p => p.Value).First();
            Console.WriteLine($"Most abundant: {maxItem.Key} ({maxItem.Value})");

            // ===== 9. DICTIONARY OF LISTS =====
            Console.WriteLine("\n9. DICTIONARY OF LISTS");
            Console.WriteLine(new string('-', 60));

            Dictionary<string, List<int>> courseGrades = new Dictionary<string, List<int>>
            {
                {"Math", new List<int> {85, 92, 78, 95}},
                {"Physics", new List<int> {88, 76, 91, 84}},
                {"Chemistry", new List<int> {79, 82, 87, 90}}
            };

            // Add grades
            courseGrades["Math"].Add(88);
            courseGrades["Biology"] = new List<int> { 92, 86, 79 };

            // Calculate averages
            Console.WriteLine("Course averages:");
            foreach (var course in courseGrades)
            {
                double avg = course.Value.Average();
                Console.WriteLine($"  {course.Key,-10}: {avg:F1} (from {course.Value.Count} grades)");
            }

            // ===== 10. COUNTING WITH DICTIONARY =====
            Console.WriteLine("\n10. COUNTING WITH DICTIONARY");
            Console.WriteLine(new string('-', 60));

            string text = "the quick brown fox jumps over the lazy dog";
            Console.WriteLine($"Text: '{text}'");

            // Count word frequency
            string[] words = text.Split(' ');
            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (string word in words)
            {
                if (wordCount.ContainsKey(word))
                    wordCount[word]++;
                else
                    wordCount[word] = 1;
            }

            Console.WriteLine("\nWord frequencies:");
            foreach (var pair in wordCount.OrderByDescending(p => p.Value))
            {
                Console.WriteLine($"  {pair.Key,-5}: {pair.Value}");
            }

            // Count character frequency
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char c in text)
            {
                if (c == ' ') continue;
                
                if (charCount.ContainsKey(c))
                    charCount[c]++;
                else
                    charCount[c] = 1;
            }

            Console.WriteLine("\nCharacter frequencies:");
            foreach (var pair in charCount.OrderBy(p => p.Key))
            {
                Console.WriteLine($"  '{pair.Key}': {pair.Value}");
            }

            // ===== 11. PERFORMANCE CONSIDERATIONS =====
            Console.WriteLine("\n11. PERFORMANCE CONSIDERATIONS");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine("✓ Dictionary lookups are O(1) - very fast");
            Console.WriteLine("✓ Use TryGetValue instead of ContainsKey + indexer");
            Console.WriteLine("✓ Choose appropriate capacity to avoid resizing");
            Console.WriteLine("✓ Use custom equality comparer when needed");
            Console.WriteLine("✗ ContainsValue is O(n) - avoid on large dictionaries");
            Console.WriteLine("✗ Keys must be unique and immutable");
            Console.WriteLine("✗ Dictionary is not thread-safe");

            // ===== 12. COMMON PITFALLS =====
            Console.WriteLine("\n12. COMMON PITFALLS (What to avoid)");
            Console.WriteLine(new string('-', 60));

            Dictionary<string, int> demo = new Dictionary<string, int>();

            // Pitfall 1: Not checking before access
            Console.WriteLine("Pitfall 1: Accessing non-existent key");
            Console.WriteLine("  BAD: int x = demo[\"missing\"]; // Throws exception");
            Console.WriteLine("  GOOD: if (demo.TryGetValue(\"missing\", out int x)) { ... }");

            // Pitfall 2: Adding duplicate key
            Console.WriteLine("\nPitfall 2: Adding duplicate key");
            demo["test"] = 1;
            Console.WriteLine("  BAD: demo.Add(\"test\", 2); // Throws exception");
            Console.WriteLine("  GOOD: demo[\"test\"] = 2; // Updates");
            Console.WriteLine("  GOOD: demo.TryAdd(\"test\", 2); // Returns false");

            // Pitfall 3: Modifying during iteration
            Console.WriteLine("\nPitfall 3: Modifying during iteration");
            Console.WriteLine("  BAD: foreach (var k in demo.Keys) { demo.Remove(k); }");
            Console.WriteLine("  GOOD: foreach (var k in demo.Keys.ToList()) { demo.Remove(k); }");
        }

        static void PrintDictionary<K, V>(Dictionary<K, V> dict)
        {
            foreach (var pair in dict)
            {
                Console.WriteLine($"  {pair.Key}: {pair.Value}");
            }
        }
    }

    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }

        public Student(string name, int age, string major)
        {
            Name = name;
            Age = age;
            Major = major;
        }

        public override string ToString()
        {
            return $"{Name}, {Age}, {Major}";
        }
    }

    class StudentId
    {
        public int Id { get; set; }

        public StudentId(int id)
        {
            Id = id;
        }

        public override bool Equals(object obj)
        {
            return obj is StudentId other && Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}