# Module 07: Classes and Object-Oriented Programming - Theory

## 1. What is Object-Oriented Programming? 🏗️

Object-Oriented Programming (OOP) is a programming paradigm that organizes code around **objects** rather than functions and logic. An object is a self-contained entity that contains both **data** (attributes) and **behavior** (methods).

### Real-World Analogy
Think of a car:
- **Attributes**: color, model, speed, fuel level
- **Behavior**: accelerate(), brake(), turn(), refuel()

In OOP, we create a **class** (the blueprint) and then create **objects** (actual cars) from that blueprint.

### Why OOP Matters
- **Modularity**: Objects are independent and can be developed separately
- **Reusability**: Classes can be reused across projects
- **Maintainability**: Easier to update and fix code
- **Security**: Hide internal details (encapsulation)
- **Modeling**: Closer to how we think about real-world things

## 2. Classes vs Objects 📋

### Class (The Blueprint)
```csharp
// Class definition - like a blueprint
public class Car
{
    // Attributes (fields/properties)
    public string Color;
    public string Model;
    public int Speed;
    
    // Behaviors (methods)
    public void Accelerate()
    {
        Speed += 10;
        Console.WriteLine($"Speed is now {Speed}");
    }
}
```

### Object (The Instance)
```csharp
// Creating objects from the class
Car myCar = new Car();        // myCar is an object (instance)
Car yourCar = new Car();      // yourCar is another object

// Setting attributes
myCar.Color = "Red";
myCar.Model = "Toyota";

yourCar.Color = "Blue";
yourCar.Model = "Honda";

// Calling methods
myCar.Accelerate();  // Different objects, different state
yourCar.Accelerate();
```

### Multiple Instances
```
Car Class (Blueprint)
┌─────────────────────┐
│ - Color             │
│ - Model             │
│ - Speed             │
│ + Accelerate()      │
└─────────────────────┘
          │
    ┌─────┴─────┐
    │           │
    ▼           ▼
┌─────────┐ ┌─────────┐
│ myCar   │ │yourCar  │
│ Red     │ │ Blue    │
│ Toyota  │ │ Honda   │
│ 0       │ │ 0       │
└─────────┘ └─────────┘
```

## 3. Class Members 📦

### Fields
Variables that belong to the class:
```csharp
public class Person
{
    // Fields (usually private)
    private string _name;
    private int _age;
    private double _salary;
    
    // Public fields (not recommended - use properties instead)
    public string PublicField;  // Avoid this!
}
```

### Properties
Controlled access to fields:
```csharp
public class Person
{
    private string _name;
    private int _age;
    
    // Full property with validation
    public string Name
    {
        get { return _name; }
        set 
        { 
            if (!string.IsNullOrWhiteSpace(value))
                _name = value;
        }
    }
    
    // Auto-implemented property (C# creates backing field)
    public int Age { get; set; }
    
    // Read-only property
    public bool IsAdult { get { return Age >= 18; } }
    
    // Expression-bodied property
    public string Greeting => $"Hello, I'm {Name}";
}
```

### Methods
Behaviors of the class:
```csharp
public class Calculator
{
    // Instance method
    public int Add(int a, int b)
    {
        return a + b;
    }
    
    // Static method
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    
    // Void method
    public void DisplayResult(int result)
    {
        Console.WriteLine($"Result: {result}");
    }
}
```

### Constructors
Special methods that run when creating an object:
```csharp
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    // Default constructor
    public Person()
    {
        Name = "Unknown";
        Age = 0;
    }
    
    // Parameterized constructor
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    
    // Copy constructor
    public Person(Person other)
    {
        Name = other.Name;
        Age = other.Age;
    }
    
    // Static constructor (runs once for the type)
    static Person()
    {
        Console.WriteLine("Person class initialized");
    }
}

// Usage
Person p1 = new Person();                    // Default
Person p2 = new Person("Alice", 25);         // Parameterized
Person p3 = new Person(p2);                   // Copy
```

### Destructors (Finalizers)
Clean up resources (rarely needed in C#):
```csharp
public class ResourceHolder
{
    ~ResourceHolder()
    {
        // Clean up unmanaged resources
        Console.WriteLine("Destructor called");
    }
}
```

## 4. Access Modifiers 🔒

Control who can access class members:

| Modifier | Description | Accessibility |
|----------|-------------|---------------|
| `public` | No restrictions | Any code |
| `private` | Only within same class | Same class |
| `protected` | Within class and derived classes | Inheritance chain |
| `internal` | Within same assembly | Same project |
| `protected internal` | Same assembly OR derived classes | Union |
| `private protected` | Same class OR derived classes in same assembly | Intersection |

```csharp
public class Demo
{
    public int PublicField;           // Anyone can access
    private int PrivateField;          // Only this class
    protected int ProtectedField;       // This class and derived
    internal int InternalField;         // Same project
    protected internal int ProIntField; // Protected or internal
    private protected int PrivProField; // Private protected
}
```

## 5. Encapsulation 📦

**Encapsulation** means hiding internal details and providing controlled access.

### Why Encapsulation?
- Protect data from invalid values
- Hide implementation details
- Reduce complexity
- Increase maintainability

### Example Without Encapsulation (Bad)
```csharp
public class BankAccount
{
    public decimal Balance;  // Direct access - dangerous!
}

// Anyone can do this:
BankAccount account = new BankAccount();
account.Balance = -1000;  // Negative balance! 😱
```

### Example With Encapsulation (Good)
```csharp
public class BankAccount
{
    private decimal _balance;  // Private field
    
    public decimal Balance
    {
        get { return _balance; }
        private set { _balance = value; }  // Private setter
    }
    
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            _balance += amount;
        }
    }
    
    public bool Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= _balance)
        {
            _balance -= amount;
            return true;
        }
        return false;
    }
}

// Safe usage:
account.Deposit(1000);     // OK
account.Withdraw(500);     // OK
// account.Balance = -1000; // ERROR! Can't set directly
```

## 6. Inheritance 👨‍👦

Inheritance allows a class to inherit members from another class.

### Base and Derived Classes
```csharp
// Base class (parent)
public class Animal
{
    public string Name { get; set; }
    
    public void Eat()
    {
        Console.WriteLine($"{Name} is eating");
    }
    
    public virtual void MakeSound()  // virtual - can be overridden
    {
        Console.WriteLine("Some sound");
    }
}

// Derived class (child)
public class Dog : Animal  // Dog inherits from Animal
{
    public void Bark()
    {
        Console.WriteLine($"{Name} is barking");
    }
    
    public override void MakeSound()  // override - replaces base version
    {
        Console.WriteLine("Woof! Woof!");
    }
}

// Usage
Dog dog = new Dog();
dog.Name = "Rex";
dog.Eat();      // Inherited from Animal
dog.Bark();     // From Dog
dog.MakeSound(); // Overridden version
```

### Inheritance Hierarchy
```
        Animal
           │
     ┌─────┴─────┐
     │           │
    Mammal      Bird
     │           │
┌────┴────┐     ┌┴┐
Dog      Cat   Parrot
```

### The `base` Keyword
Access base class members:
```csharp
public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }
    
    public Vehicle(string brand)
    {
        Brand = brand;
    }
    
    public virtual void Move()
    {
        Console.WriteLine($"{Brand} is moving");
    }
}

public class Car : Vehicle
{
    public int Doors { get; set; }
    
    public Car(string brand, int doors) : base(brand)  // Call base constructor
    {
        Doors = doors;
    }
    
    public override void Move()
    {
        base.Move();  // Call base method
        Console.WriteLine($"{Brand} car with {Doors} doors is driving");
    }
}
```

## 7. Polymorphism 🔄

**Polymorphism** means "many forms" - the ability to treat objects of different types in a uniform way.

### Method Overriding
```csharp
public class Shape
{
    public virtual double Area()
    {
        return 0;
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }
    
    public Circle(double radius)
    {
        Radius = radius;
    }
    
    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
    
    public override double Area()
    {
        return Width * Height;
    }
}

// Polymorphic usage
Shape[] shapes = new Shape[]
{
    new Circle(5),
    new Rectangle(4, 6),
    new Circle(3)
};

foreach (Shape shape in shapes)
{
    Console.WriteLine($"Area: {shape.Area():F2}");
}
// Each shape calculates its own area correctly!
```

### Method Overloading (Compile-time Polymorphism)
```csharp
public class Calculator
{
    public int Add(int a, int b) => a + b;
    public double Add(double a, double b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;
}
```

## 8. Abstract Classes and Methods 🎭

Abstract classes cannot be instantiated - they serve as base classes.

```csharp
public abstract class Shape
{
    public string Color { get; set; }
    
    // Abstract method - no implementation, must be overridden
    public abstract double GetArea();
    
    // Regular method - can have implementation
    public void Display()
    {
        Console.WriteLine($"This is a {Color} shape");
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }
    
    public override double GetArea()  // Must override
    {
        return Math.PI * Radius * Radius;
    }
}

// Shape s = new Shape(); // ERROR! Cannot instantiate abstract class
Circle c = new Circle();   // OK
```

## 9. Interfaces 📄

An interface defines a contract that classes must follow.

```csharp
public interface IComparable
{
    int CompareTo(object obj);
}

public interface IDrawable
{
    void Draw();
}

// A class can implement multiple interfaces
public class Circle : Shape, IDrawable, IComparable
{
    public double Radius { get; set; }
    
    public void Draw()
    {
        Console.WriteLine("Drawing a circle");
    }
    
    public int CompareTo(object obj)
    {
        Circle other = obj as Circle;
        if (other == null) return 1;
        return Radius.CompareTo(other.Radius);
    }
}
```

### Interface vs Abstract Class

| Feature | Abstract Class | Interface |
|---------|---------------|-----------|
| Instantiation | Cannot instantiate | Cannot instantiate |
| Fields | Can have fields | No fields |
| Implementation | Can have implemented methods | No implementation (before C# 8) |
| Multiple inheritance | Single inheritance | Multiple implementation |
| Access modifiers | Can have | All public |
| When to use | Base class with common code | Contract definition |

## 10. Static Classes and Members ⚡

Static members belong to the class itself, not to instances.

```csharp
public static class MathHelper
{
    public static double PI = 3.14159;
    
    public static int Add(int a, int b)
    {
        return a + b;
    }
    
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
}

// Usage - no object needed!
int sum = MathHelper.Add(5, 3);
double pi = MathHelper.PI;
```

### Static Constructor
```csharp
public class Database
{
    public static string ConnectionString { get; private set; }
    
    // Static constructor - runs once before first use
    static Database()
    {
        ConnectionString = LoadConnectionString();
        Console.WriteLine("Database initialized");
    }
    
    private static string LoadConnectionString()
    {
        // Load from config file
        return "Server=localhost;Database=MyDB";
    }
}
```

### Static vs Instance Members

| Feature | Static | Instance |
|---------|--------|----------|
| Belongs to | Class | Object |
| Access | ClassName.Member | object.Member |
| Memory | One copy per class | One copy per object |
| this reference | No | Yes |
| When to use | Utilities, constants, factories | Object-specific data |

## 11. Object Initializers and Named Types 🏷️

### Object Initializers
```csharp
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

// Create and initialize in one step
Person p = new Person
{
    Name = "Alice",
    Age = 25,
    City = "New York"
};
```

### Anonymous Types
```csharp
// Create objects without defining a class
var person = new { Name = "Bob", Age = 30, City = "London" };
Console.WriteLine($"{person.Name} from {person.City}");

// Useful for LINQ queries
var result = from s in students
             select new { s.Name, s.Grade };
```

## 12. Records (C# 9+) 📝

Records are reference types with value-like behavior, perfect for immutable data.

```csharp
// Record definition
public record Person(string Name, int Age);

// Or with properties
public record Employee
{
    public string Name { get; init; }
    public int Id { get; init; }
}

// Usage
Person p1 = new("Alice", 25);
Person p2 = p1 with { Age = 26 };  // Create modified copy

// Value-based equality
Person p3 = new("Alice", 25);
Console.WriteLine(p1 == p3);  // True (compares values, not references)
```

## 13. Best Practices 🌟

### 1. Single Responsibility Principle
```csharp
// BAD - too many responsibilities
public class User
{
    public void Validate() { }
    public void SaveToDatabase() { }
    public void SendEmail() { }
}

// GOOD - separate classes
public class User { }
public class UserValidator { }
public class UserRepository { }
public class EmailService { }
```

### 2. Encapsulate Fields
```csharp
// BAD
public class Person
{
    public int Age;  // Direct field access
}

// GOOD
public class Person
{
    private int _age;
    public int Age 
    { 
        get => _age;
        set 
        {
            if (value >= 0 && value <= 150)
                _age = value;
        }
    }
}
```

### 3. Use Constructor Injection
```csharp
// BAD - creating dependencies inside
public class OrderService
{
    private EmailService _email = new EmailService();
}

// GOOD - inject dependencies
public class OrderService
{
    private readonly IEmailService _email;
    
    public OrderService(IEmailService email)
    {
        _email = email;
    }
}
```

### 4. Favor Composition over Inheritance
```csharp
// BAD - deep inheritance
public class Animal { }
public class Mammal : Animal { }
public class Dog : Mammal { }
public class Poodle : Dog { }

// GOOD - composition
public class Engine { }
public class Car
{
    private Engine _engine = new Engine();  // Car HAS-A Engine
}
```

## Key Takeaways 🎯

After this module, you should understand:
- ✅ What classes and objects are
- ✅ How to define classes with fields, properties, methods
- ✅ Access modifiers and encapsulation
- ✅ Constructors and object initialization
- ✅ Inheritance and polymorphism
- ✅ Abstract classes and interfaces
- ✅ Static members
- ✅ Best practices for OOP design

## Practice Questions 🤔

1. What's the difference between a class and an object?
2. Why use properties instead of public fields?
3. When would you use an abstract class vs an interface?
4. What's polymorphism and why is it useful?
5. How does inheritance promote code reuse?
6. What's the purpose of encapsulation?
7. When would you use static members?
8. What's the difference between method overloading and overriding?