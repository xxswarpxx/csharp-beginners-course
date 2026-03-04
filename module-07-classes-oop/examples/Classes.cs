using System;

namespace Module07.Examples
{
    // Basic class definition
    public class Person
    {
        // Fields (data)
        private string _name;
        private int _age;
        
        // Properties (controlled access to fields)
        public string Name
        {
            get { return _name; }
            set 
            { 
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
                else
                    Console.WriteLine("Name cannot be empty!");
            }
        }
        
        public int Age
        {
            get { return _age; }
            set
            {
                if (value >= 0 && value <= 150)
                    _age = value;
                else
                    Console.WriteLine("Age must be between 0 and 150!");
            }
        }
        
        // Auto-implemented property (C# creates backing field automatically)
        public string Email { get; set; }
        
        // Read-only property (no setter)
        public bool IsAdult => _age >= 18;
        
        // Constructor
        public Person(string name, int age)
        {
            Name = name;  // Using property (with validation)
            Age = age;    // Using property (with validation)
            Email = "unknown@email.com";
            Console.WriteLine($"Person object created: {name}");
        }
        
        // Method (behavior)
        public void Introduce()
        {
            Console.WriteLine($"Hi, I'm {_name} and I'm {_age} years old.");
            Console.WriteLine($"My email is {Email}");
            Console.WriteLine($"Adult: {IsAdult}");
        }
        
        // Method with parameters
        public void HaveBirthday()
        {
            Age++;  // Using property, validation will be applied
            Console.WriteLine($"Happy Birthday! Now {_name} is {_age}!");
        }
        
        // Override ToString method
        public override string ToString()
        {
            return $"Person: {_name}, Age: {_age}, Email: {Email}";
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CLASSES DEMO ===\n");
            
            // Creating objects (instances of the class)
            Console.WriteLine("Creating person1...");
            Person person1 = new Person("Alice", 25);
            person1.Email = "alice@email.com";
            
            Console.WriteLine("\nCreating person2...");
            Person person2 = new Person("Bob", 30);
            person2.Email = "bob@email.com";
            
            // Calling methods
            Console.WriteLine("\n--- Person 1 ---");
            person1.Introduce();
            
            Console.WriteLine("\n--- Person 2 ---");
            person2.Introduce();
            
            // Modifying properties
            Console.WriteLine("\n--- Modifying Properties ---");
            person1.HaveBirthday();
            person1.Name = ""; // Invalid, will show error
            person1.Age = 200; // Invalid, will show error
            
            // Display using ToString
            Console.WriteLine($"\n{person1}");
            Console.WriteLine(person2);
            
            // Object references
            Console.WriteLine("\n--- Object References ---");
            Person person3 = person1; // Both reference the same object
            person3.Name = "Alicia";
            
            Console.WriteLine($"person1 name: {person1.Name}"); // Changed!
            Console.WriteLine($"person3 name: {person3.Name}");
            
            // Check if same object
            Console.WriteLine($"Same object? {ReferenceEquals(person1, person3)}");
            
            // Creating array of objects
            Console.WriteLine("\n--- Array of Persons ---");
            Person[] people = new Person[3];
            people[0] = new Person("Charlie", 22);
            people[1] = new Person("Diana", 28);
            people[2] = new Person("Eve", 35);
            
            foreach (Person p in people)
            {
                p.Introduce();
                Console.WriteLine();
            }
            
            // Null reference
            Console.WriteLine("--- Null Reference ---");
            Person nullPerson = null;
            if (nullPerson == null)
            {
                Console.WriteLine("nullPerson is null");
            }
            
            // Safe navigation operator (?.)
            string name = nullPerson?.Name ?? "Unknown";
            Console.WriteLine($"Name via safe navigation: {name}");
        }
    }
}