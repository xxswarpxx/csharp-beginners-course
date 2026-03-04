using System;

namespace Module07.Examples
{
    // Person class demonstrating different property types
    public class Person
    {
        // ===== 1. PRIVATE FIELDS =====
        private string _name;
        private int _age;
        private double _salary;
        private string _ssn;
        private List<string> _hobbies;
        
        // ===== 2. FULL PROPERTY WITH VALIDATION =====
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty");
                
                if (value.Length < 2)
                    throw new ArgumentException("Name must be at least 2 characters");
                
                _name = value;
            }
        }
        
        // ===== 3. FULL PROPERTY WITH LOGIC =====
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0 || value > 150)
                    throw new ArgumentOutOfRangeException("Age must be between 0 and 150");
                
                _age = value;
                _ageLastUpdated = DateTime.Now;
            }
        }
        private DateTime _ageLastUpdated;
        public DateTime AgeLastUpdated => _ageLastUpdated; // Read-only property
        
        // ===== 4. AUTO-IMPLEMENTED PROPERTIES =====
        // Compiler creates backing field automatically
        public string Email { get; set; }
        public string Phone { get; set; }
        
        // ===== 5. READ-ONLY PROPERTY =====
        // No setter
        public bool IsAdult => _age >= 18;
        
        // Read-only with private set (can only be set in constructor)
        public string SocialSecurityNumber { get; private set; }
        
        // ===== 6. COMPUTED PROPERTIES =====
        // Calculated from other properties
        public string FullInfo => $"{Name}, {Age} years old, Email: {Email}";
        
        public int AgeInMonths => _age * 12;
        
        public string AgeCategory
        {
            get
            {
                if (_age < 13) return "Child";
                if (_age < 20) return "Teenager";
                if (_age < 65) return "Adult";
                return "Senior";
            }
        }
        
        // ===== 7. PROPERTY WITH SIDE EFFECTS =====
        public double Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Salary cannot be negative");
                
                _salary = value;
                OnSalaryChanged();
            }
        }
        
        private void OnSalaryChanged()
        {
            Console.WriteLine($"Salary updated to {_salary:C}");
        }
        
        // ===== 8. INDEXER PROPERTIES =====
        // Allows object to be indexed like an array
        private Dictionary<string, string> _attributes = new Dictionary<string, string>();
        
        public string this[string key]
        {
            get
            {
                return _attributes.ContainsKey(key) ? _attributes[key] : null;
            }
            set
            {
                _attributes[key] = value;
            }
        }
        
        // Indexer with integer index
        private List<string> _nicknames = new List<string>();
        
        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= _nicknames.Count)
                    throw new IndexOutOfRangeException();
                return _nicknames[index];
            }
            set
            {
                if (index < 0 || index > _nicknames.Count)
                    throw new IndexOutOfRangeException();
                
                if (index == _nicknames.Count)
                    _nicknames.Add(value);
                else
                    _nicknames[index] = value;
            }
        }
        
        // ===== 9. STATIC PROPERTY =====
        public static int TotalPeopleCreated { get; private set; }
        
        // ===== 10. LAZY LOADING PROPERTY =====
        private Lazy<List<string>> _lazyHobbies = new Lazy<List<string>>(() => 
        {
            Console.WriteLine("Loading hobbies for the first time...");
            return new List<string> { "Reading", "Gaming", "Swimming" };
        });
        
        public List<string> Hobbies => _lazyHobbies.Value;
        
        // Constructor
        public Person(string name, int age, string ssn)
        {
            Name = name;
            Age = age;
            SocialSecurityNumber = ssn;
            TotalPeopleCreated++;
        }
        
        // Method to add nickname
        public void AddNickname(string nickname)
        {
            _nicknames.Add(nickname);
        }
        
        // Display all info
        public void DisplayInfo()
        {
            Console.WriteLine($"\n=== Person Information ===");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age} ({AgeCategory})");
            Console.WriteLine($"Is Adult: {IsAdult}");
            Console.WriteLine($"Email: {Email ?? "Not set"}");
            Console.WriteLine($"Phone: {Phone ?? "Not set"}");
            Console.WriteLine($"Salary: {Salary:C}");
            Console.WriteLine($"SSN: {SocialSecurityNumber?.Substring(SocialSecurityNumber.Length - 4).PadLeft(9, '*')}");
            
            if (_attributes.Any())
            {
                Console.WriteLine("Attributes:");
                foreach (var kvp in _attributes)
                {
                    Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
                }
            }
            
            if (_nicknames.Any())
            {
                Console.WriteLine($"Nicknames: {string.Join(", ", _nicknames)}");
            }
        }
    }
    
    // Rectangle demonstrating different property styles
    public class Rectangle
    {
        // Auto-implemented properties
        public double Width { get; set; }
        public double Height { get; set; }
        
        // Computed properties
        public double Area => Width * Height;
        public double Perimeter => 2 * (Width + Height);
        
        // Read-only property with expression body
        public bool IsSquare => Width == Height;
        
        // Property with private set
        public DateTime CreatedAt { get; private set; }
        
        // Static property
        public static string ShapeType => "Rectangle";
        
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
            CreatedAt = DateTime.Now;
        }
        
        public override string ToString()
        {
            return $"Rectangle {Width:F1} x {Height:F1} = Area: {Area:F1}, Perimeter: {Perimeter:F1}";
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROPERTIES DEMO ===\n");
            
            // Create person
            Person person = new Person("Alice", 25, "123-45-6789");
            
            // Set properties
            person.Email = "alice@email.com";
            person.Phone = "555-1234";
            person.Salary = 50000;
            
            // Access properties
            Console.WriteLine($"Name: {person.Name}");
            Console.WriteLine($"Age: {person.Age} ({person.AgeCategory})");
            Console.WriteLine($"Is Adult: {person.IsAdult}");
            Console.WriteLine($"Email: {person.Email}");
            Console.WriteLine($"Full Info: {person.FullInfo}");
            
            // Try invalid values
            try
            {
                person.Age = -5; // Will throw exception
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            
            try
            {
                person.Name = "A"; // Too short
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            
            // Indexer usage
            Console.WriteLine("\n=== INDEXER PROPERTIES ===");
            person["FavoriteColor"] = "Blue";
            person["FavoriteFood"] = "Pizza";
            person["Occupation"] = "Engineer";
            
            Console.WriteLine($"Favorite Color: {person["FavoriteColor"]}");
            Console.WriteLine($"Favorite Food: {person["FavoriteFood"]}");
            
            // Integer indexer for nicknames
            person.AddNickname("Ali");
            person.AddNickname("Allie");
            person[2] = "Al"; // Add third nickname
            Console.WriteLine($"Nickname at index 1: {person[1]}");
            
            // Lazy loading
            Console.WriteLine("\n=== LAZY LOADING PROPERTIES ===");
            Console.WriteLine("Accessing hobbies for the first time:");
            var hobbies = person.Hobbies;
            Console.WriteLine($"Hobbies: {string.Join(", ", hobbies)}");
            
            Console.WriteLine("\nAccessing hobbies again (already loaded):");
            hobbies = person.Hobbies; // Won't reload
            
            // Rectangle demo
            Console.WriteLine("\n=== RECTANGLE PROPERTIES ===");
            Rectangle rect = new Rectangle(5, 5);
            Console.WriteLine(rect);
            Console.WriteLine($"Is Square: {rect.IsSquare}");
            Console.WriteLine($"Created at: {rect.CreatedAt}");
            
            Rectangle rect2 = new Rectangle(4, 6);
            Console.WriteLine(rect2);
            Console.WriteLine($"Is Square: {rect2.IsSquare}");
            
            // Static property
            Console.WriteLine($"\nShape Type: {Rectangle.ShapeType}");
            Console.WriteLine($"Total people created: {Person.TotalPeopleCreated}");
            
            // Property vs field comparison
            Console.WriteLine("\n=== PROPERTY VS FIELD ===");
            Console.WriteLine("✓ Properties can have validation");
            Console.WriteLine("✓ Properties can be read-only");
            Console.WriteLine("✓ Properties can be computed");
            Console.WriteLine("✓ Properties support change notification");
            Console.WriteLine("✓ Properties are part of interface");
            Console.WriteLine("✗ Properties slightly slower than fields");
            Console.WriteLine("✗ Properties require more code");
        }
    }
}