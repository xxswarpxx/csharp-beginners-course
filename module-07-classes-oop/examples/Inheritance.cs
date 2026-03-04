using System;

namespace Module07.Examples
{
    // ===== BASE CLASS (PARENT) =====
    public class Animal
    {
        // Properties (inherited by derived classes)
        public string Name { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        
        // Constructor
        public Animal(string name, int age, double weight)
        {
            Name = name;
            Age = age;
            Weight = weight;
            Console.WriteLine($"Animal constructor: {name}");
        }
        
        // Virtual method (can be overridden)
        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} makes a generic animal sound");
        }
        
        // Virtual method with implementation
        public virtual void Move()
        {
            Console.WriteLine($"{Name} is moving");
        }
        
        // Non-virtual method (cannot be overridden)
        public void Eat()
        {
            Console.WriteLine($"{Name} is eating");
        }
        
        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping");
        }
        
        // Virtual method with parameters
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Animal: {Name}, Age: {Age}, Weight: {Weight}kg");
        }
    }
    
    // ===== DERIVED CLASS 1 (CHILD) =====
    public class Dog : Animal
    {
        // Additional property specific to Dog
        public string Breed { get; set; }
        
        // Constructor chaining with base
        public Dog(string name, int age, double weight, string breed) 
            : base(name, age, weight)  // Call base class constructor
        {
            Breed = breed;
            Console.WriteLine($"Dog constructor: {name} is a {breed}");
        }
        
        // Override virtual method
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks: Woof! Woof!");
        }
        
        // Override Move with dog-specific behavior
        public override void Move()
        {
            Console.WriteLine($"{Name} runs on four legs");
        }
        
        // New method specific to Dog
        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball!");
        }
        
        // Override DisplayInfo
        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Call base class version
            Console.WriteLine($"Breed: {Breed}");
            Console.WriteLine($"Sound: Barks");
        }
    }
    
    // ===== DERIVED CLASS 2 (CHILD) =====
    public class Cat : Animal
    {
        public bool IsIndoor { get; set; }
        
        public Cat(string name, int age, double weight, bool isIndoor) 
            : base(name, age, weight)
        {
            IsIndoor = isIndoor;
            Console.WriteLine($"Cat constructor: {name} is {(isIndoor ? "indoor" : "outdoor")} cat");
        }
        
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} meows: Meow! Meow!");
        }
        
        public override void Move()
        {
            Console.WriteLine($"{Name} quietly stalks");
        }
        
        public void Purr()
        {
            Console.WriteLine($"{Name} is purring...");
        }
        
        public void Scratch()
        {
            Console.WriteLine($"{Name} scratches the furniture!");
        }
        
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Indoor Cat: {IsIndoor}");
            Console.WriteLine($"Sound: Meows");
        }
    }
    
    // ===== DERIVED CLASS 3 (MULTI-LEVEL INHERITANCE) =====
    public class Puppy : Dog
    {
        public bool IsTeething { get; set; }
        
        public Puppy(string name, int age, double weight, string breed, bool isTeething) 
            : base(name, age, weight, breed)
        {
            IsTeething = isTeething;
            Console.WriteLine($"Puppy constructor: {name} is a baby!");
        }
        
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} makes tiny puppy yips!");
        }
        
        public void Chew()
        {
            if (IsTeething)
                Console.WriteLine($"{Name} is chewing everything to help with teething!");
            else
                Console.WriteLine($"{Name} is chewing a bone");
        }
    }
    
    // ===== SEALED CLASS (cannot be inherited) =====
    public sealed class GoldenRetriever : Dog
    {
        public bool IsGoodWithKids { get; set; }
        
        public GoldenRetriever(string name, int age, double weight, bool goodWithKids) 
            : base(name, age, weight, "Golden Retriever")
        {
            IsGoodWithKids = goodWithKids;
        }
        
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} gives a friendly woof!");
        }
        
        // Cannot be inherited further - sealed class
    }
    
    // This would cause error: cannot derive from sealed class
    // public class MiniGolden : GoldenRetriever { } // ERROR!
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INHERITANCE DEMO ===\n");
            
            // 1. Create instances
            Console.WriteLine("--- Creating Dog ---");
            Dog dog = new Dog("Rex", 3, 25.5, "German Shepherd");
            
            Console.WriteLine("\n--- Creating Cat ---");
            Cat cat = new Cat("Whiskers", 2, 4.5, true);
            
            Console.WriteLine("\n--- Creating Puppy ---");
            Puppy puppy = new Puppy("Max", 0, 5.2, "Labrador", true);
            
            // 2. Calling methods (demonstrating inheritance)
            Console.WriteLine("\n=== DOG METHODS ===");
            dog.DisplayInfo();
            dog.MakeSound();
            dog.Move();
            dog.Eat();      // Inherited from Animal
            dog.Sleep();    // Inherited from Animal
            dog.Fetch();    // Dog-specific
            
            Console.WriteLine("\n=== CAT METHODS ===");
            cat.DisplayInfo();
            cat.MakeSound();
            cat.Move();
            cat.Purr();     // Cat-specific
            cat.Scratch();  // Cat-specific
            
            Console.WriteLine("\n=== PUPPY METHODS ===");
            puppy.DisplayInfo();
            puppy.MakeSound();
            puppy.Move();
            puppy.Fetch();  // Inherited from Dog
            puppy.Chew();   // Puppy-specific
            
            // 3. Polymorphism (treating derived as base)
            Console.WriteLine("\n=== POLYMORPHISM ===");
            
            Animal[] animals = new Animal[4];
            animals[0] = new Dog("Buddy", 4, 20.0, "Beagle");
            animals[1] = new Cat("Luna", 1, 3.5, false);
            animals[2] = new Puppy("Rocky", 0, 4.0, "Poodle", true);
            animals[3] = new GoldenRetriever("Max", 5, 30.0, true);
            
            foreach (Animal animal in animals)
            {
                Console.WriteLine($"\n--- {animal.Name} ({animal.GetType().Name}) ---");
                animal.DisplayInfo();
                animal.MakeSound();  // Calls the correct overridden version
                animal.Move();       // Calls the correct overridden version
            }
            
            // 4. Type checking and casting
            Console.WriteLine("\n=== TYPE CHECKING ===");
            
            foreach (Animal animal in animals)
            {
                // Check type
                if (animal is Dog)
                {
                    Dog d = (Dog)animal;  // Explicit cast
                    Console.WriteLine($"{animal.Name} is a dog of breed {d.Breed}");
                    
                    // Safe casting with 'as'
                    Dog dog2 = animal as Dog;
                    if (dog2 != null)
                    {
                        dog2.Fetch();
                    }
                }
                else if (animal is Cat c) // Pattern matching
                {
                    Console.WriteLine($"{animal.Name} is a cat. Indoor: {c.IsIndoor}");
                    c.Purr();
                }
            }
            
            // 5. Using 'as' for safe casting
            Console.WriteLine("\n=== SAFE CASTING ===");
            Animal someAnimal = new Dog("Rover", 2, 15.0, "Mixed");
            
            Dog dog3 = someAnimal as Dog;
            if (dog3 != null)
            {
                Console.WriteLine($"Successfully cast to Dog: {dog3.Name}");
                dog3.Fetch();
            }
            
            Cat cat2 = someAnimal as Cat;
            if (cat2 == null)
            {
                Console.WriteLine("Cannot cast Animal to Cat - not a cat");
            }
            
            // 6. Base class reference limitations
            Console.WriteLine("\n=== BASE CLASS REFERENCE ===");
            Animal animalRef = new Dog("Charlie", 1, 10.0, "Dachshund");
            
            // Can call base class methods
            animalRef.Eat();
            animalRef.MakeSound();  // Calls Dog's version (polymorphism)
            
            // Cannot call Dog-specific methods without casting
            // animalRef.Fetch(); // ERROR!
            
            if (animalRef is Dog d2)
            {
                d2.Fetch(); // OK after casting
            }
            
            // 7. Constructor chain
            Console.WriteLine("\n=== CONSTRUCTOR CHAIN ===");
            GoldenRetriever golden = new GoldenRetriever("Cooper", 2, 28.0, true);
            golden.DisplayInfo();
            golden.MakeSound();
        }
    }
}