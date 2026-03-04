# Module 07: Classes and OOP - Solutions

## Solution 1: Basic Class - Person

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== PERSON CLASS DEMO ===\n");

        // Create Person objects
        Person person1 = new Person("Alice", 25);
        Person person2 = new Person("Bob", 30);
        Person person3 = new Person("Charlie", 22);

        // Call Introduce method
        Console.WriteLine("Person 1: " + person1.Introduce());
        Console.WriteLine("Person 2: " + person2.Introduce());
        Console.WriteLine("Person 3: " + person3.Introduce());

        // Demonstrate property access
        Console.WriteLine($"\n{person1.Name} is {person1.Age} years old");

        // Modify properties
        person2.Age = 31;
        Console.WriteLine($"{person2.Name} had a birthday! Now {person2.Age}");
    }
}

public class Person
{
    // Properties with auto-implemented getters/setters
    public string Name { get; set; }
    public int Age { get; set; }

    // Constructor
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // Method
    public string Introduce()
    {
        return $"Hi, I'm {Name} and I'm {Age} years old";
    }

    // Override ToString for better display
    public override string ToString()
    {
        return $"Person: {Name}, Age: {Age}";
    }
}
```

## Solution 2: Bank Account Class

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BANK ACCOUNT DEMO ===\n");

        // Create account
        BankAccount aliceAccount = new BankAccount("Alice", 1000m);
        Console.WriteLine($"Creating account for {aliceAccount.Owner} with ${aliceAccount.Balance}\n");

        // Test deposits
        Console.WriteLine($"Deposit $500: {(aliceAccount.Deposit(500) ? "Success" : "Failed")}");
        Console.WriteLine($"Balance: ${aliceAccount.Balance}");

        // Test withdrawals
        Console.WriteLine($"\nWithdraw $200: {(aliceAccount.Withdraw(200) ? "Success" : "Failed")}");
        Console.WriteLine($"Balance: ${aliceAccount.Balance}");

        Console.WriteLine($"\nWithdraw $2000: {(aliceAccount.Withdraw(2000) ? "Success" : "Failed")}");
        Console.WriteLine($"Balance: ${aliceAccount.Balance}");

        // Invalid operations
        Console.WriteLine($"\nDeposit -$50: {(aliceAccount.Deposit(-50) ? "Success" : "Failed")}");

        // Create another account
        BankAccount bobAccount = new BankAccount("Bob", 500m);
        
        // Show transaction history
        Console.WriteLine($"\n{aliceAccount.GetTransactionHistory()}");

        // Show static counter
        Console.WriteLine($"\nTotal accounts created: {BankAccount.TotalAccounts}");
    }
}

public class BankAccount
{
    // Static field to track total accounts
    public static int TotalAccounts { get; private set; }

    // Private fields
    private decimal _balance;
    private List<Transaction> _transactions;

    // Public properties
    public string Owner { get; }
    public string AccountNumber { get; }
    
    // Read-only property
    public decimal Balance => _balance;

    // Constructor
    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        AccountNumber = GenerateAccountNumber();
        _balance = 0; // Start at 0, then deposit initial amount
        _transactions = new List<Transaction>();

        if (initialBalance > 0)
        {
            Deposit(initialBalance);
        }

        TotalAccounts++;
    }

    // Deposit method
    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive");
            return false;
        }

        _balance += amount;
        _transactions.Add(new Transaction(DateTime.Now, "Deposit", amount, _balance));
        return true;
    }

    // Withdraw method
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive");
            return false;
        }

        if (amount > _balance)
        {
            Console.WriteLine("Insufficient funds");
            return false;
        }

        _balance -= amount;
        _transactions.Add(new Transaction(DateTime.Now, "Withdrawal", -amount, _balance));
        return true;
    }

    // Transfer method
    public bool Transfer(BankAccount destination, decimal amount)
    {
        if (destination == null)
        {
            Console.WriteLine("Destination account cannot be null");
            return false;
        }

        if (Withdraw(amount))
        {
            destination.Deposit(amount);
            _transactions.Add(new Transaction(DateTime.Now, $"Transfer to {destination.Owner}", -amount, _balance));
            return true;
        }
        
        return false;
    }

    // Get transaction history
    public string GetTransactionHistory()
    {
        string history = $"Transaction History for {Owner} (Account: {AccountNumber})\n";
        history += new string('-', 70) + "\n";
        history += $"{"Date",-20} {"Type",-15} {"Amount",12} {"Balance",12}\n";
        history += new string('-', 70) + "\n";

        foreach (var transaction in _transactions)
        {
            history += $"{transaction.Date,-20:yyyy-MM-dd HH:mm} {transaction.Type,-15} {transaction.Amount,12:C} {transaction.BalanceAfter,12:C}\n";
        }

        return history;
    }

    // Generate unique account number
    private static string GenerateAccountNumber()
    {
        return $"ACC-{DateTime.Now.Ticks % 100000:D5}";
    }

    // Override ToString
    public override string ToString()
    {
        return $"Account {AccountNumber}: {Owner} - Balance: {Balance:C}";
    }
}

// Transaction record
public class Transaction
{
    public DateTime Date { get; }
    public string Type { get; }
    public decimal Amount { get; }
    public decimal BalanceAfter { get; }

    public Transaction(DateTime date, string type, decimal amount, decimal balanceAfter)
    {
        Date = date;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
    }
}
```

## Solution 3: Inheritance - Vehicle System

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== VEHICLE INHERITANCE DEMO ===\n");

        // Create vehicles
        Car car = new Car("Toyota", 2024, 4);
        Motorcycle motorcycle = new Motorcycle("Harley", 2023, false);

        // Demonstrate polymorphism
        Vehicle[] vehicles = { car, motorcycle };

        foreach (Vehicle vehicle in vehicles)
        {
            Console.WriteLine($"\n--- {vehicle.GetType().Name} ---");
            vehicle.Start();
            vehicle.Accelerate(50);
            Console.WriteLine($"Speed: {vehicle.Speed} km/h");
            
            // Call specific methods based on type
            if (vehicle is Car c)
            {
                c.Honk();
            }
            else if (vehicle is Motorcycle m)
            {
                m.Wheelie();
            }
            
            vehicle.Stop();
        }

        // Demonstrate properties
        Console.WriteLine($"\nCar has {car.Doors} doors");
        Console.WriteLine($"Motorcycle has sidecar: {motorcycle.HasSidecar}");
    }
}

// Base class
public abstract class Vehicle
{
    // Properties
    public string Brand { get; set; }
    public int Year { get; set; }
    public int Speed { get; protected set; }

    // Constructor
    public Vehicle(string brand, int year)
    {
        Brand = brand;
        Year = year;
        Speed = 0;
    }

    // Virtual methods (can be overridden)
    public virtual void Start()
    {
        Console.WriteLine($"{Brand} vehicle starting...");
    }

    public virtual void Stop()
    {
        Speed = 0;
        Console.WriteLine($"{Brand} stopped");
    }

    // Common method for all vehicles
    public void Accelerate(int increment)
    {
        Speed += increment;
        Console.WriteLine($"{Brand} accelerated to {Speed} km/h");
    }

    // Abstract method - must be overridden
    public abstract string GetVehicleType();
}

// Derived class: Car
public class Car : Vehicle
{
    // Additional property
    public int Doors { get; set; }

    // Constructor
    public Car(string brand, int year, int doors) : base(brand, year)
    {
        Doors = doors;
    }

    // Override virtual method
    public override void Start()
    {
        Console.WriteLine($"{Brand} car engine starting... Vroom! Vroom!");
    }

    // Car-specific method
    public void Honk()
    {
        Console.WriteLine($"{Brand} honks: Beep beep!");
    }

    // Implement abstract method
    public override string GetVehicleType()
    {
        return "Car";
    }

    public override string ToString()
    {
        return $"{Brand} Car ({Year}) with {Doors} doors";
    }
}

// Derived class: Motorcycle
public class Motorcycle : Vehicle
{
    // Additional property
    public bool HasSidecar { get; set; }

    // Constructor
    public Motorcycle(string brand, int year, bool hasSidecar) : base(brand, year)
    {
        HasSidecar = hasSidecar;
    }

    // Override virtual method
    public override void Start()
    {
        Console.WriteLine($"{Brand} motorcycle engine starting... Brap brap!");
    }

    // Motorcycle-specific method
    public void Wheelie()
    {
        if (Speed > 30)
            Console.WriteLine($"{Brand} is doing a wheelie! 🏍️");
        else
            Console.WriteLine($"Need more speed for a wheelie! (current: {Speed} km/h)");
    }

    // Implement abstract method
    public override string GetVehicleType()
    {
        return "Motorcycle";
    }

    public override string ToString()
    {
        return $"{Brand} Motorcycle ({Year}) {(HasSidecar ? "with sidecar" : "")}";
    }
}

// Bonus: ElectricCar inheriting from Car
public class ElectricCar : Car
{
    public int BatteryRange { get; set; }

    public ElectricCar(string brand, int year, int doors, int batteryRange) 
        : base(brand, year, doors)
    {
        BatteryRange = batteryRange;
    }

    public override void Start()
    {
        Console.WriteLine($"{Brand} electric car starting silently... ⚡");
    }

    public void Charge()
    {
        Console.WriteLine($"{Brand} charging... Range: {BatteryRange} km");
    }
}
```

## Solution 4: Polymorphism - Shape Hierarchy

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SHAPE POLYMORPHISM DEMO ===\n");

        // Create array of shapes
        Shape[] shapes = new Shape[]
        {
            new Circle("Red", 5),
            new Rectangle("Blue", 4, 6),
            new Triangle("Green", 3, 4),
            new Circle("Yellow", 3),
            new Rectangle("Purple", 5, 5) // Square
        };

        double totalArea = 0;

        // Process polymorphically
        foreach (Shape shape in shapes)
        {
            shape.Display();
            double area = shape.GetArea();
            Console.WriteLine($"  Area: {area:F2}");
            totalArea += area;
            Console.WriteLine();
        }

        Console.WriteLine(new string('-', 30));
        Console.WriteLine($"Total Area: {totalArea:F2}");

        // Demonstrate additional features
        Console.WriteLine("\n--- Shape Comparison ---");
        Circle c1 = new Circle("Red", 5);
        Circle c2 = new Circle("Blue", 5);
        Console.WriteLine($"c1 equals c2? {c1.Equals(c2)}"); // Different colors, different objects
    }
}

// Abstract base class
public abstract class Shape
{
    public string Color { get; set; }

    public Shape(string color)
    {
        Color = color;
    }

    // Abstract method - must be implemented by derived classes
    public abstract double GetArea();

    // Virtual method - can be overridden
    public virtual void Display()
    {
        Console.WriteLine($"{Color} {GetType().Name}");
    }

    // Override ToString
    public override string ToString()
    {
        return $"{Color} {GetType().Name}";
    }
}

// Circle class
public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(string color, double radius) : base(color)
    {
        Radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"  Radius: {Radius}");
    }

    public double GetCircumference()
    {
        return 2 * Math.PI * Radius;
    }
}

// Rectangle class
public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(string color, double width, double height) : base(color)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"  Dimensions: {Width} x {Height}");
    }

    public double GetPerimeter()
    {
        return 2 * (Width + Height);
    }
}

// Triangle class
public class Triangle : Shape
{
    public double Base { get; set; }
    public double Height { get; set; }

    public Triangle(string color, double @base, double height) : base(color)
    {
        Base = @base;
        Height = height;
    }

    public override double GetArea()
    {
        return 0.5 * Base * Height;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"  Base: {Base}, Height: {Height}");
    }
}

// Bonus: Square inheriting from Rectangle
public class Square : Rectangle
{
    public Square(string color, double side) : base(color, side, side)
    {
    }

    public override void Display()
    {
        Console.WriteLine($"{Color} Square");
        Console.WriteLine($"  Side: {Width}");
    }
}
```

## Solution 5: Interface - Drawable

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== INTERFACE DEMO ===\n");

        // Create objects
        Circle circle = new Circle(5);
        Rectangle rect = new Rectangle(10, 20);
        Text text = new Text("Hello World");

        // Store in interface lists
        IDrawable[] drawables = { circle, rect, text };
        IMovable[] movables = { circle, rect };
        IResizable[] resizables = { circle };

        // Draw all drawables
        Console.WriteLine("Drawing all objects:");
        foreach (IDrawable d in drawables)
        {
            d.Draw();
        }

        // Move all movable objects
        Console.WriteLine("\nMoving objects:");
        foreach (IMovable m in movables)
        {
            m.Move(10, 20);
        }

        // Resize resizable objects
        Console.WriteLine("\nResizing objects:");
        foreach (IResizable r in resizables)
        {
            r.Resize(2);
        }

        // Show final state
        Console.WriteLine("\nFinal state:");
        Console.WriteLine($"Circle: Position=({circle.X},{circle.Y}), Radius={circle.Radius}");
        Console.WriteLine($"Rectangle: Position=({rect.X},{rect.Y}), Size={rect.Width}x{rect.Height}");
    }
}

// Interfaces
public interface IDrawable
{
    void Draw();
}

public interface IMovable
{
    void Move(int deltaX, int deltaY);
}

public interface IResizable
{
    void Resize(double factor);
}

// Circle implements all interfaces
public class Circle : IDrawable, IMovable, IResizable
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public double Radius { get; private set; }

    public Circle(double radius)
    {
        Radius = radius;
        X = 0;
        Y = 0;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing Circle at ({X},{Y}) with radius {Radius}");
    }

    public void Move(int deltaX, int deltaY)
    {
        X += deltaX;
        Y += deltaY;
        Console.WriteLine($"Circle moved to ({X},{Y})");
    }

    public void Resize(double factor)
    {
        Radius *= factor;
        Console.WriteLine($"Circle resized, new radius: {Radius:F1}");
    }
}

// Rectangle implements IDrawable and IMovable
public class Rectangle : IDrawable, IMovable
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public double Width { get; private set; }
    public double Height { get; private set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
        X = 0;
        Y = 0;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing Rectangle at ({X},{Y}) with size {Width}x{Height}");
    }

    public void Move(int deltaX, int deltaY)
    {
        X += deltaX;
        Y += deltaY;
        Console.WriteLine($"Rectangle moved to ({X},{Y})");
    }
}

// Text implements only IDrawable
public class Text : IDrawable
{
    public string Content { get; set; }

    public Text(string content)
    {
        Content = content;
    }

    public void Draw()
    {
        Console.WriteLine($"Drawing Text: {Content}");
    }
}

// Bonus: Interface default methods (C# 8.0+)
public interface ILogger
{
    void Log(string message);
    
    // Default implementation
    void LogError(string error)
    {
        Log($"ERROR: {error}");
    }
}

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Log: {message}");
    }
    // LogError comes from interface default
}
```

## Solution 6: Static Class - MathHelper

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== STATIC MATH HELPER ===\n");

        // Demonstrate static class usage (no instance needed)
        Console.WriteLine($"MathHelper.Pi = {MathHelper.Pi}");
        Console.WriteLine($"MathHelper.E = {MathHelper.E}");
        Console.WriteLine();

        // Perform operations
        Console.WriteLine($"Add(5, 3) = {MathHelper.Add(5, 3)}");
        Console.WriteLine($"Subtract(10, 4) = {MathHelper.Subtract(10, 4)}");
        Console.WriteLine($"Multiply(6, 7) = {MathHelper.Multiply(6, 7)}");
        Console.WriteLine($"Divide(15, 3) = {MathHelper.Divide(15, 3)}");
        Console.WriteLine($"Power(2, 8) = {MathHelper.Power(2, 8)}");
        Console.WriteLine($"Factorial(5) = {MathHelper.Factorial(5)}");
        Console.WriteLine($"Absolute(-42) = {MathHelper.Absolute(-42)}");
        Console.WriteLine($"Max(100, 200) = {MathHelper.Max(100, 200)}");
        Console.WriteLine($"Min(100, 200) = {MathHelper.Min(100, 200)}");

        // Show operation count
        Console.WriteLine($"\nTotal operations performed: {MathHelper.OperationCount}");

        // Demonstrate that MathHelper cannot be instantiated
        // MathHelper m = new MathHelper(); // ERROR! Cannot create instance of static class
    }
}

// Static class - cannot be instantiated, all members must be static
public static class MathHelper
{
    // Static fields (constants)
    public const double Pi = 3.141592653589793;
    public const double E = 2.718281828459045;

    // Static property to track operation count
    public static int OperationCount { get; private set; }

    // Static constructor - runs once when class is first used
    static MathHelper()
    {
        OperationCount = 0;
        Console.WriteLine("MathHelper initialized");
    }

    // Static methods
    public static int Add(int a, int b)
    {
        OperationCount++;
        return a + b;
    }

    public static double Add(double a, double b)
    {
        OperationCount++;
        return a + b;
    }

    public static int Subtract(int a, int b)
    {
        OperationCount++;
        return a - b;
    }

    public static int Multiply(int a, int b)
    {
        OperationCount++;
        return a * b;
    }

    public static double Divide(double a, double b)
    {
        OperationCount++;
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero");
        return a / b;
    }

    public static double Power(double baseNum, double exponent)
    {
        OperationCount++;
        return Math.Pow(baseNum, exponent);
    }

    public static long Factorial(int n)
    {
        OperationCount++;
        if (n < 0)
            throw new ArgumentException("Factorial not defined for negative numbers");
        
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    public static int Absolute(int n)
    {
        OperationCount++;
        return n < 0 ? -n : n;
    }

    public static int Max(int a, int b)
    {
        OperationCount++;
        return a > b ? a : b;
    }

    public static int Min(int a, int b)
    {
        OperationCount++;
        return a < b ? a : b;
    }

    // Generic method
    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        OperationCount++;
        return a.CompareTo(b) > 0 ? a : b;
    }

    // Extension method (can be added to static classes)
    public static bool IsEven(this int number)
    {
        return number % 2 == 0;
    }

    public static bool IsPrime(this int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int limit = (int)Math.Sqrt(number);
        for (int i = 3; i <= limit; i += 2)
        {
            if (number % i == 0)
                return false;
        }
        return true;
    }
}
```

## Solution 7: Composition - Computer System

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== COMPUTER COMPOSITION DEMO ===\n");

        // Create components
        CPU cpu = new CPU("Intel i7", 8, 3.5);
        RAM ram = new RAM("DDR4", 16);
        HardDrive hdd = new HardDrive("SSD", 512);

        // Create computer with components
        Computer myPC = new Computer("My Gaming PC", cpu, ram, hdd);
        
        // Display specs
        Console.WriteLine(myPC.GetSpecs());

        // Start computer
        Console.WriteLine("\n" + myPC.Start());

        // Perform operations
        myPC.RunProgram("Visual Studio");
        myPC.RunProgram("Chrome");

        // Upgrade RAM
        Console.WriteLine("\n--- Upgrading RAM ---");
        RAM newRam = new RAM("DDR4", 32);
        myPC.UpgradeRAM(newRam);
        Console.WriteLine(myPC.GetSpecs());

        // Check status
        Console.WriteLine($"\nComputer running: {myPC.IsRunning}");
        Console.WriteLine($"Programs running: {myPC.RunningProgramsCount}");
    }
}

// Component classes
public class CPU
{
    public string Model { get; set; }
    public int Cores { get; set; }
    public double Speed { get; set; } // GHz

    public CPU(string model, int cores, double speed)
    {
        Model = model;
        Cores = cores;
        Speed = speed;
    }

    public string Initialize()
    {
        return $"CPU {Model} initializing... {Cores} cores at {Speed}GHz";
    }

    public string ExecuteInstruction(string instruction)
    {
        return $"CPU executing: {instruction}";
    }

    public override string ToString()
    {
        return $"{Model} {Cores}-core @ {Speed}GHz";
    }
}

public class RAM
{
    public string Type { get; set; }
    public int SizeGB { get; set; }

    public RAM(string type, int sizeGB)
    {
        Type = type;
        SizeGB = sizeGB;
    }

    public string Check()
    {
        return $"RAM checking: {SizeGB}GB {Type}";
    }

    public string Load(string data)
    {
        return $"Loading {data} into RAM";
    }

    public override string ToString()
    {
        return $"{SizeGB}GB {Type}";
    }
}

public class HardDrive
{
    public string Type { get; set; }
    public int SizeGB { get; set; }
    private int usedSpace;

    public HardDrive(string type, int sizeGB)
    {
        Type = type;
        SizeGB = sizeGB;
        usedSpace = 0;
    }

    public string SpinUp()
    {
        return $"Hard drive spinning up... {SizeGB}GB {Type}";
    }

    public string Read(string file)
    {
        return $"Reading {file} from disk";
    }

    public string Write(string file, int sizeMB)
    {
        usedSpace += sizeMB;
        return $"Writing {file} ({sizeMB}MB) to disk. Used space: {usedSpace}MB/{SizeGB * 1024}MB";
    }

    public override string ToString()
    {
        return $"{SizeGB}GB {Type}";
    }
}

// Computer class - composes all components
public class Computer
{
    // Properties
    public string Name { get; set; }
    public bool IsRunning { get; private set; }
    public int RunningProgramsCount { get; private set; }

    // Composition - Computer HAS-A CPU, RAM, HardDrive
    private CPU _cpu;
    private RAM _ram;
    private HardDrive _hdd;

    // Constructor - dependency injection
    public Computer(string name, CPU cpu, RAM ram, HardDrive hdd)
    {
        Name = name;
        _cpu = cpu;
        _ram = ram;
        _hdd = hdd;
        IsRunning = false;
        RunningProgramsCount = 0;
    }

    // Computer behavior
    public string Start()
    {
        string result = $"Computer {Name} starting...\n";
        result += $"  {_cpu.Initialize()}\n";
        result += $"  {_ram.Check()}\n";
        result += $"  {_hdd.SpinUp()}\n";
        result += "Computer ready!";
        IsRunning = true;
        return result;
    }

    public string Shutdown()
    {
        IsRunning = false;
        RunningProgramsCount = 0;
        return $"Computer {Name} shutting down... Goodbye!";
    }

    public string RunProgram(string programName)
    {
        if (!IsRunning)
            return "Computer is off! Please start first.";

        RunningProgramsCount++;
        string result = $"Running {programName}:\n";
        result += $"  {_ram.Load(programName)}\n";
        result += $"  {_hdd.Read(programName)}\n";
        result += $"  {_cpu.ExecuteInstruction(programName)}";
        return result;
    }

    public string GetSpecs()
    {
        return $@"
Computer: {Name}
  CPU: {_cpu}
  RAM: {_ram}
  Hard Drive: {_hdd}";
    }

    // Upgrade methods
    public void UpgradeRAM(RAM newRam)
    {
        _ram = newRam;
        Console.WriteLine($"RAM upgraded to {_ram}");
    }

    public void UpgradeCPU(CPU newCpu)
    {
        _cpu = newCpu;
        Console.WriteLine($"CPU upgraded to {_cpu}");
    }
}
```

## Solution 8: Event System - Stock Market


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== STOCK MARKET EVENT DEMO ===\n");

        // Create stock
        Stock msft = new Stock("MSFT", 100.00m);
        Console.WriteLine($"Stock {msft.Symbol} created at ${msft.Price:F2}\n");

        // Create investors
        Investor alice = new Investor("Alice");
        Investor bob = new Investor("Bob");
        Investor charlie = new Investor("Charlie");

        // Subscribe to events
        msft.PriceChanged += alice.OnPriceChanged;
        msft.PriceChanged += bob.OnPriceChanged;

        Console.WriteLine("Investors Alice and Bob subscribed\n");

        // Update prices
        msft.UpdatePrice(105.00m);
        Console.WriteLine();
        
        msft.UpdatePrice(102.00m);
        Console.WriteLine();

        // Unsubscribe Bob
        msft.PriceChanged -= bob.OnPriceChanged;
        Console.WriteLine("Bob unsubscribed\n");

        // Update price again
        msft.UpdatePrice(108.00m);
        Console.WriteLine();

        // Show statistics
        msft.DisplayHistory();
    }
}

// Custom event arguments
public class PriceChangedEventArgs : EventArgs
{
    public decimal OldPrice { get; }
    public decimal NewPrice { get; }
    public decimal Change => NewPrice - OldPrice;
    public DateTime Timestamp { get; }

    public PriceChangedEventArgs(decimal oldPrice, decimal newPrice)
    {
        OldPrice = oldPrice;
        NewPrice = newPrice;
        Timestamp = DateTime.Now;
    }
}

// Delegate declaration
public delegate void PriceChangedEventHandler(object sender, PriceChangedEventArgs e);

// Stock class (publisher)
public class Stock
{
    // Properties
    public string Symbol { get; }
    public decimal Price { get; private set; }
    
    // Event declaration
    public event PriceChangedEventHandler PriceChanged;

    // Price history
    private List<PriceChangedEventArgs> _priceHistory;

    public Stock(string symbol, decimal initialPrice)
    {
        Symbol = symbol;
        Price = initialPrice;
        _priceHistory = new List<PriceChangedEventArgs>();
    }

    // Method to raise the event
    protected virtual void OnPriceChanged(PriceChangedEventArgs e)
    {
        _priceHistory.Add(e);
        PriceChanged?.Invoke(this, e);
    }

    // Update price and trigger event
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice == Price) return;

        decimal oldPrice = Price;
        Price = newPrice;
        
        var args = new PriceChangedEventArgs(oldPrice, newPrice);
        OnPriceChanged(args);
    }

    // Display price history
    public void DisplayHistory()
    {
        Console.WriteLine($"\n--- {Symbol} Price History ---");
        foreach (var change in _priceHistory)
        {
            string arrow = change.Change > 0 ? "↑" : "↓";
            Console.WriteLine($"{change.Timestamp:HH:mm:ss} - ${change.OldPrice:F2} {arrow} ${change.NewPrice:F2} ({change.Change:+#.##;-#.##;0})");
        }
    }
}

// Investor class (subscriber)
public class Investor
{
    public string Name { get; }

    public Investor(string name)
    {
        Name = name;
    }

    // Event handler
    public void OnPriceChanged(object sender, PriceChangedEventArgs e)
    {
        Stock stock = sender as Stock;
        string arrow = e.Change > 0 ? "▲" : "▼";
        Console.WriteLine($"{Name} notified: {stock?.Symbol} {arrow} ${e.NewPrice:F2} (change: {e.Change:+#.##;-#.##;0})");
    }
}

// Bonus: Stock portfolio tracking multiple stocks
public class Portfolio
{
    private Dictionary<string, Stock> _stocks;
    private decimal _totalValue;

    public Portfolio()
    {
        _stocks = new Dictionary<string, Stock>();
    }

    public void AddStock(Stock stock)
    {
        _stocks[stock.Symbol] = stock;
        stock.PriceChanged += OnAnyStockChanged;
    }

    private void OnAnyStockChanged(object sender, PriceChangedEventArgs e)
    {
        Stock stock = sender as Stock;
        Console.WriteLine($"Portfolio update: {stock?.Symbol} changed by {e.Change:C}");
        CalculateTotalValue();
    }

    private void CalculateTotalValue()
    {
        _totalValue = _stocks.Sum(s => s.Value.Price);
        Console.WriteLine($"Portfolio total value: {_totalValue:C}");
    }
}
```

## Solution 9: Abstract Class - Employee System


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EMPLOYEE SYSTEM ===\n");

        // Create different types of employees
        FullTimeEmployee alice = new FullTimeEmployee("Alice", 101, 60000, 5000);
        PartTimeEmployee bob = new PartTimeEmployee("Bob", 102, 25, 80);
        Contractor charlie = new Contractor("Charlie", 103, 15000);
        FullTimeEmployee diana = new FullTimeEmployee("Diana", 104, 75000, 8000);

        // Store in list (polymorphism)
        List<Employee> employees = new List<Employee> { alice, bob, charlie, diana };

        // Display all employees and calculate payroll
        decimal totalPayroll = 0;
        
        Console.WriteLine("Employee List:");
        Console.WriteLine(new string('-', 60));
        
        foreach (Employee emp in employees)
        {
            emp.DisplayInfo();
            decimal salary = emp.CalculateSalary();
            Console.WriteLine($"  Salary: {salary:C}");
            totalPayroll += salary;
            Console.WriteLine();
        }

        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"Total Payroll: {totalPayroll:C}");

        // Demonstrate polymorphism in action
        Console.WriteLine("\n--- Processing Payroll ---");
        foreach (Employee emp in employees)
        {
            emp.ProcessPayment();
        }
    }
}

// Abstract base class
public abstract class Employee
{
    // Properties
    public string Name { get; set; }
    public int Id { get; set; }
    protected decimal BaseSalary { get; set; } // Protected for derived classes

    // Constructor
    public Employee(string name, int id, decimal baseSalary)
    {
        Name = name;
        Id = id;
        BaseSalary = baseSalary;
    }

    // Abstract method - must be implemented by derived classes
    public abstract decimal CalculateSalary();

    // Virtual method - can be overridden
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id} - {Name}");
    }

    // Concrete method - same for all
    public void ProcessPayment()
    {
        decimal amount = CalculateSalary();
        Console.WriteLine($"Processing payment of {amount:C} for {Name}");
    }
}

// Full-time employee
public class FullTimeEmployee : Employee
{
    public decimal Bonus { get; set; }

    public FullTimeEmployee(string name, int id, decimal baseSalary, decimal bonus) 
        : base(name, id, baseSalary)
    {
        Bonus = bonus;
    }

    public override decimal CalculateSalary()
    {
        return BaseSalary / 12 + Bonus; // Monthly salary + bonus
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  [Full-Time] Base: {BaseSalary:C}/year, Bonus: {Bonus:C}");
    }
}

// Part-time employee
public class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public PartTimeEmployee(string name, int id, decimal hourlyRate, int hoursWorked) 
        : base(name, id, 0) // Base salary not used
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  [Part-Time] Rate: {HourlyRate:C}/hr, Hours: {HoursWorked}");
    }
}

// Contractor
public class Contractor : Employee
{
    public decimal ContractAmount { get; set; }

    public Contractor(string name, int id, decimal contractAmount) 
        : base(name, id, contractAmount)
    {
        ContractAmount = contractAmount;
    }

    public override decimal CalculateSalary()
    {
        return ContractAmount; // Fixed contract amount
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  [Contractor] Contract: {ContractAmount:C}");
    }
}

// Bonus: Manager inherits from FullTimeEmployee
public class Manager : FullTimeEmployee
{
    public List<Employee> Team { get; set; }

    public Manager(string name, int id, decimal baseSalary, decimal bonus) 
        : base(name, id, baseSalary, bonus)
    {
        Team = new List<Employee>();
    }

    public override decimal CalculateSalary()
    {
        return base.CalculateSalary() + Team.Count * 100; // Bonus per team member
    }

    public void AddTeamMember(Employee emp)
    {
        Team.Add(emp);
        Console.WriteLine($"{emp.Name} added to {Name}'s team");
    }
}
```

## Solution 10: Generic Class - Repository


```csharp
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GENERIC REPOSITORY DEMO ===\n");

        // Repository for integers
        Console.WriteLine("Repository of integers:");
        Repository<int> intRepo = new Repository<int>();
        
        intRepo.ItemAdded += (sender, item) => Console.WriteLine($"  Added: {item}");
        intRepo.ItemRemoved += (sender, item) => Console.WriteLine($"  Removed: {item}");

        intRepo.Add(10);
        intRepo.Add(20);
        intRepo.Add(30);
        intRepo.Add(40);
        intRepo.Add(20); // Duplicate allowed

        Console.WriteLine($"Count: {intRepo.Count}");
        Console.WriteLine($"Contains 30? {intRepo.Contains(30)}");
        Console.WriteLine($"Find >25: {string.Join(", ", intRepo.Find(x => x > 25))}");
        
        intRepo.Remove(20);
        Console.WriteLine($"After removing first 20: {string.Join(", ", intRepo.GetAll())}");

        // Repository for strings
        Console.WriteLine("\nRepository of strings:");
        Repository<string> stringRepo = new Repository<string>();
        
        stringRepo.Add("apple");
        stringRepo.Add("banana");
        stringRepo.Add("cherry");
        stringRepo.Add("date");

        Console.WriteLine($"All items: {string.Join(", ", stringRepo.GetAll())}");
        Console.WriteLine($"Find starting with 'c': {string.Join(", ", stringRepo.Find(s => s.StartsWith("c")))}");

        // Repository for custom objects
        Console.WriteLine("\nRepository of Person objects:");
        Repository<Person> personRepo = new Repository<Person>();
        
        personRepo.Add(new Person("Alice", 25));
        personRepo.Add(new Person("Bob", 30));
        personRepo.Add(new Person("Charlie", 35));

        foreach (Person p in personRepo)
        {
            Console.WriteLine($"  {p}");
        }

        // Using LINQ with repository
        var adults = personRepo.Where(p => p.Age > 28);
        Console.WriteLine("\nAdults (>28):");
        foreach (Person p in adults)
        {
            Console.WriteLine($"  {p}");
        }
    }
}

// Generic repository class
public class Repository<T> : IEnumerable<T>
{
    private List<T> _items;
    private int _capacity;

    // Events
    public event EventHandler<T> ItemAdded;
    public event EventHandler<T> ItemRemoved;
    public event EventHandler RepositoryCleared;

    // Properties
    public int Count => _items.Count;
    public int Capacity => _capacity;
    public bool IsReadOnly => false;

    // Indexer
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _items.Count)
                throw new IndexOutOfRangeException();
            return _items[index];
        }
        set
        {
            if (index < 0 || index >= _items.Count)
                throw new IndexOutOfRangeException();
            _items[index] = value;
        }
    }

    // Constructors
    public Repository()
    {
        _items = new List<T>();
        _capacity = int.MaxValue;
    }

    public Repository(int capacity)
    {
        _items = new List<T>(capacity);
        _capacity = capacity;
    }

    public Repository(IEnumerable<T> collection)
    {
        _items = new List<T>(collection);
        _capacity = int.MaxValue;
    }

    // Add methods
    public void Add(T item)
    {
        if (_items.Count >= _capacity)
            throw new InvalidOperationException("Repository capacity exceeded");

        _items.Add(item);
        OnItemAdded(item);
    }

    public void AddRange(IEnumerable<T> items)
    {
        foreach (T item in items)
        {
            Add(item);
        }
    }

    // Remove methods
    public bool Remove(T item)
    {
        bool removed = _items.Remove(item);
        if (removed)
            OnItemRemoved(item);
        return removed;
    }

    public int RemoveAll(Predicate<T> predicate)
    {
        int count = 0;
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            if (predicate(_items[i]))
            {
                T item = _items[i];
                _items.RemoveAt(i);
                OnItemRemoved(item);
                count++;
            }
        }
        return count;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Count)
            throw new IndexOutOfRangeException();
        
        T item = _items[index];
        _items.RemoveAt(index);
        OnItemRemoved(item);
    }

    // Query methods
    public bool Contains(T item)
    {
        return _items.Contains(item);
    }

    public T Find(Predicate<T> predicate)
    {
        return _items.Find(predicate);
    }

    public List<T> FindAll(Predicate<T> predicate)
    {
        return _items.FindAll(predicate);
    }

    public IEnumerable<T> Where(Func<T, bool> predicate)
    {
        return _items.Where(predicate);
    }

    public T FirstOrDefault(Func<T, bool> predicate)
    {
        return _items.FirstOrDefault(predicate);
    }

    // Get all items
    public List<T> GetAll()
    {
        return new List<T>(_items); // Return copy
    }

    // Clear
    public void Clear()
    {
        _items.Clear();
        RepositoryCleared?.Invoke(this, EventArgs.Empty);
    }

    // Event invokers
    protected virtual void OnItemAdded(T item)
    {
        ItemAdded?.Invoke(this, item);
    }

    protected virtual void OnItemRemoved(T item)
    {
        ItemRemoved?.Invoke(this, item);
    }

    // IEnumerable implementation
    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

// Simple Person class for testing
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name} ({Age})";
    }
}
```

## Solution 11: Singleton Pattern - Configuration


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SINGLETON CONFIGURATION MANAGER ===\n");

        // Get the singleton instance
        Console.WriteLine("Getting configuration instance...");
        ConfigurationManager config1 = ConfigurationManager.Instance;

        // Set some settings
        config1.SetSetting("Database", "Server=localhost;Database=MyDB");
        config1.SetSetting("AppName", "MyApplication");
        config1.SetSetting("Version", "1.0.0");

        // Get another reference (same instance)
        Console.WriteLine("\nGetting another instance...");
        ConfigurationManager config2 = ConfigurationManager.Instance;

        // Verify they're the same
        Console.WriteLine($"Are both instances the same? {ReferenceEquals(config1, config2)}");

        // Display settings from second reference
        Console.WriteLine("\nSettings from second reference:");
        Console.WriteLine($"Database: {config2.GetSetting("Database")}");
        Console.WriteLine($"AppName: {config2.GetSetting("AppName")}");
        Console.WriteLine($"Version: {config2.GetSetting("Version")}");

        // Try to get non-existent setting
        Console.WriteLine($"\nNon-existent setting: {config2.GetSetting("NotFound", "DefaultValue")}");

        // Show all settings
        config2.DisplayAllSettings();

        // Demonstrate thread safety
        Console.WriteLine("\n--- Thread Safety Demo ---");
        Parallel.For(0, 10, i =>
        {
            ConfigurationManager threadConfig = ConfigurationManager.Instance;
            Console.WriteLine($"Thread {i}: Instance hash = {threadConfig.GetHashCode()}");
        });
    }
}

// Singleton class
public sealed class ConfigurationManager
{
    // Static instance - volatile for thread safety
    private static volatile ConfigurationManager _instance;
    private static readonly object _lock = new object();

    // Configuration storage
    private Dictionary<string, string> _settings;
    private DateTime _createdAt;

    // Private constructor - prevents external instantiation
    private ConfigurationManager()
    {
        _settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        _createdAt = DateTime.Now;
        LoadDefaults();
        Console.WriteLine($"ConfigurationManager instance created at {_createdAt:HH:mm:ss.fff}");
    }

    // Public static property to get the instance (thread-safe)
    public static ConfigurationManager Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ConfigurationManager();
                    }
                }
            }
            return _instance;
        }
    }

    // Load default settings
    private void LoadDefaults()
    {
        _settings["Environment"] = "Development";
        _settings["LogLevel"] = "Information";
        _settings["MaxRetries"] = "3";
        _settings["Timeout"] = "30";
    }

    // Get setting with key
    public string GetSetting(string key)
    {
        return _settings.TryGetValue(key, out string value) ? value : null;
    }

    // Get setting with default value
    public string GetSetting(string key, string defaultValue)
    {
        return _settings.TryGetValue(key, out string value) ? value : defaultValue;
    }

    // Set setting
    public void SetSetting(string key, string value)
    {
        _settings[key] = value;
        Console.WriteLine($"Setting '{key}' = '{value}'");
    }

    // Check if setting exists
    public bool HasSetting(string key)
    {
        return _settings.ContainsKey(key);
    }

    // Remove setting
    public bool RemoveSetting(string key)
    {
        return _settings.Remove(key);
    }

    // Clear all settings
    public void ClearAllSettings()
    {
        _settings.Clear();
        LoadDefaults();
        Console.WriteLine("All settings cleared and defaults reloaded");
    }

    // Display all settings
    public void DisplayAllSettings()
    {
        Console.WriteLine($"\n--- All Settings (Instance age: {(DateTime.Now - _createdAt).TotalSeconds:F1}s) ---");
        foreach (var kvp in _settings)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
    }

    // Save to file (simulated)
    public void SaveToFile(string filePath)
    {
        // Simulate saving
        Console.WriteLine($"Settings saved to {filePath}");
    }

    // Load from file (simulated)
    public void LoadFromFile(string filePath)
    {
        // Simulate loading
        Console.WriteLine($"Settings loaded from {filePath}");
    }

    // Prevent cloning
    private ConfigurationManager Clone()
    {
        throw new NotSupportedException("Cannot clone singleton");
    }
}
```


## Solution 12: Factory Pattern - Document Creator


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== DOCUMENT FACTORY DEMO ===\n");

        // Create documents using factory
        DocumentFactory factory = new DocumentFactory();

        // Create different document types
        Document pdf = factory.CreateDocument("pdf");
        Document word = factory.CreateDocument("word");
        Document text = factory.CreateDocument("text");
        Document html = factory.CreateDocument("html");

        Console.WriteLine();

        // Use the documents
        pdf.Open();
        pdf.Write("This is a PDF document");
        pdf.Save("report.pdf");
        pdf.Close();

        Console.WriteLine();

        word.Open();
        word.Write("This is a Word document");
        word.Save("report.docx");
        word.Close();

        Console.WriteLine();

        text.Open();
        text.Write("This is a text document");
        text.Save("notes.txt");
        text.Close();

        // Try invalid type
        Console.WriteLine();
        Document invalid = factory.CreateDocument("excel");
        if (invalid == null)
        {
            Console.WriteLine("Invalid document type 'excel' - no document created");
        }

        // Show statistics
        factory.DisplayStatistics();

        // Demonstrate document comparison
        Console.WriteLine("\n--- Document Comparison ---");
        Document pdf2 = factory.CreateDocument("pdf");
        pdf2.Open();
        pdf2.Write("Another PDF");
        pdf2.Save("another.pdf");
        
        Console.WriteLine($"Total documents created: {Document.TotalDocumentsCreated}");
    }
}

// Abstract product
public abstract class Document
{
    // Static counter
    public static int TotalDocumentsCreated { get; private set; }

    public string FileName { get; protected set; }
    public DateTime CreatedAt { get; }
    public bool IsOpen { get; protected set; }
    protected StringBuilder Content { get; }

    static Document()
    {
        TotalDocumentsCreated = 0;
    }

    public Document()
    {
        CreatedAt = DateTime.Now;
        IsOpen = false;
        Content = new StringBuilder();
        TotalDocumentsCreated++;
    }

    public abstract void Open();
    public abstract void Save(string fileName);
    
    public virtual void Close()
    {
        if (IsOpen)
        {
            IsOpen = false;
            Console.WriteLine($"{GetType().Name} closing...");
        }
    }

    public void Write(string text)
    {
        if (!IsOpen)
        {
            Console.WriteLine("Cannot write: Document is closed");
            return;
        }
        Content.AppendLine(text);
        Console.WriteLine($"Writing to {GetType().Name}: {text}");
    }

    public string ReadAll()
    {
        return Content.ToString();
    }

    public override string ToString()
    {
        return $"{GetType().Name} created at {CreatedAt:HH:mm:ss}";
    }
}

// Concrete products
public class PDFDocument : Document
{
    public PDFDocument()
    {
        Console.WriteLine("PDF Document created");
    }

    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine("PDF Document: Opening Adobe Acrobat reader");
    }

    public override void Save(string fileName)
    {
        FileName = fileName;
        Console.WriteLine($"PDF Document: Saving as {fileName} with compression");
    }

    public void AddBookmark(string bookmark)
    {
        Console.WriteLine($"Adding bookmark: {bookmark}");
    }
}

public class WordDocument : Document
{
    public WordDocument()
    {
        Console.WriteLine("Word Document created");
    }

    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine("Word Document: Opening Microsoft Word");
    }

    public override void Save(string fileName)
    {
        FileName = fileName;
        Console.WriteLine($"Word Document: Saving as {fileName} with formatting");
    }

    public void SpellCheck()
    {
        Console.WriteLine("Running spell check...");
    }
}

public class TextDocument : Document
{
    public TextDocument()
    {
        Console.WriteLine("Text Document created");
    }

    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine("Text Document: Opening Notepad");
    }

    public override void Save(string fileName)
    {
        FileName = fileName;
        Console.WriteLine($"Text Document: Saving as {fileName} as plain text");
    }
}

public class HTMLDocument : Document
{
    public HTMLDocument()
    {
        Console.WriteLine("HTML Document created");
    }

    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine("HTML Document: Opening in browser");
    }

    public override void Save(string fileName)
    {
        FileName = fileName;
        Console.WriteLine($"HTML Document: Saving as {fileName} with web formatting");
    }

    public void Preview()
    {
        Console.WriteLine("Previewing in browser...");
    }
}

// Factory class
public class DocumentFactory
{
    private Dictionary<string, int> _creationCount;

    public DocumentFactory()
    {
        _creationCount = new Dictionary<string, int>();
    }

    public Document CreateDocument(string type)
    {
        Document document = null;

        switch (type.ToLower())
        {
            case "pdf":
                document = new PDFDocument();
                break;
            case "word":
                document = new WordDocument();
                break;
            case "text":
                document = new TextDocument();
                break;
            case "html":
                document = new HTMLDocument();
                break;
            default:
                return null;
        }

        // Track statistics
        if (_creationCount.ContainsKey(type))
            _creationCount[type]++;
        else
            _creationCount[type] = 1;

        return document;
    }

    public void DisplayStatistics()
    {
        Console.WriteLine("\n--- Document Creation Statistics ---");
        foreach (var kvp in _creationCount)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value} document(s)");
        }
        Console.WriteLine($"  Total: {_creationCount.Values.Sum()}");
    }
}
```


## Solution 13: Observer Pattern - Weather Station


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== WEATHER STATION OBSERVER DEMO ===\n");

        // Create weather station (subject)
        WeatherStation weatherStation = new WeatherStation();

        // Create displays (observers)
        PhoneDisplay phoneDisplay = new PhoneDisplay("Alice's Phone");
        WindowDisplay windowDisplay = new WindowDisplay("Living Room");
        WebsiteDisplay websiteDisplay = new WebsiteDisplay("Weather.com");

        // Subscribe to weather station
        weatherStation.Attach(phoneDisplay);
        weatherStation.Attach(windowDisplay);
        weatherStation.Attach(websiteDisplay);

        Console.WriteLine("All displays subscribed\n");

        // Simulate weather changes
        Console.WriteLine("Weather update 1:");
        weatherStation.SetMeasurements(25.0f, 60.0f, 1013.0f);
        
        Console.WriteLine("\nWeather update 2:");
        weatherStation.SetMeasurements(26.5f, 58.0f, 1012.5f);

        // Unsubscribe one observer
        Console.WriteLine("\nWindow display unsubscribed");
        weatherStation.Detach(windowDisplay);

        Console.WriteLine("\nWeather update 3:");
        weatherStation.SetMeasurements(24.0f, 65.0f, 1014.0f);

        // Show statistics
        weatherStation.DisplayStatistics();
    }
}

// Observer interface
public interface IObserver
{
    void Update(float temperature, float humidity, float pressure);
}

// Subject interface
public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

// Concrete Subject
public class WeatherStation : ISubject
{
    private List<IObserver> _observers;
    private float _temperature;
    private float _humidity;
    private float _pressure;
    
    // Statistics
    private List<float> _temperatureHistory;
    private List<float> _humidityHistory;
    private List<float> _pressureHistory;

    public WeatherStation()
    {
        _observers = new List<IObserver>();
        _temperatureHistory = new List<float>();
        _humidityHistory = new List<float>();
        _pressureHistory = new List<float>();
    }

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine($"Observer attached: {observer.GetType().Name}");
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($"Observer detached: {observer.GetType().Name}");
    }

    public void Notify()
    {
        foreach (IObserver observer in _observers)
        {
            observer.Update(_temperature, _humidity, _pressure);
        }
    }

    public void SetMeasurements(float temperature, float humidity, float pressure)
    {
        _temperature = temperature;
        _humidity = humidity;
        _pressure = pressure;
        
        _temperatureHistory.Add(temperature);
        _humidityHistory.Add(humidity);
        _pressureHistory.Add(pressure);

        MeasurementsChanged();
    }

    private void MeasurementsChanged()
    {
        Console.WriteLine($"Weather station: {_temperature:F1}°C, {_humidity:F0}%, {_pressure:F0}hPa");
        Notify();
    }

    public void DisplayStatistics()
    {
        Console.WriteLine("\n--- Weather Statistics ---");
        Console.WriteLine($"Temperature: Min {_temperatureHistory.Min():F1}°C, Max {_temperatureHistory.Max():F1}°C, Avg {_temperatureHistory.Average():F1}°C");
        Console.WriteLine($"Humidity: Min {_humidityHistory.Min():F0}%, Max {_humidityHistory.Max():F0}%, Avg {_humidityHistory.Average():F0}%");
        Console.WriteLine($"Pressure: Min {_pressureHistory.Min():F0}hPa, Max {_pressureHistory.Max():F0}hPa, Avg {_pressureHistory.Average():F0}hPa");
    }
}

// Concrete Observer 1
public class PhoneDisplay : IObserver
{
    private string _owner;

    public PhoneDisplay(string owner)
    {
        _owner = owner;
    }

    public void Update(float temperature, float humidity, float pressure)
    {
        float feelsLike = temperature + 0.2f * humidity - 5; // Simplified heat index
        Console.WriteLine($"  {_owner}'s Phone Display: {temperature:F1}°C, feels like {feelsLike:F1}°C, {humidity:F0}% humidity");
    }
}

// Concrete Observer 2
public class WindowDisplay : IObserver
{
    private string _location;

    public WindowDisplay(string location)
    {
        _location = location;
    }

    public void Update(float temperature, float humidity, float pressure)
    {
        string weatherDescription = temperature switch
        {
            > 30 => "🔥 Hot",
            > 20 => "😊 Warm",
            > 10 => "🙂 Cool",
            > 0 => "❄️ Cold",
            _ => "🧊 Freezing"
        };
        
        Console.WriteLine($"  {_location} Window: {weatherDescription} - {temperature:F1}°C");
    }
}

// Concrete Observer 3
public class WebsiteDisplay : IObserver
{
    private string _websiteName;

    public WebsiteDisplay(string websiteName)
    {
        _websiteName = websiteName;
    }

    public void Update(float temperature, float humidity, float pressure)
    {
        string pressureTrend = pressure > 1013 ? "rising" : pressure < 1013 ? "falling" : "stable";
        
        Console.WriteLine($"  {_websiteName}: Temp {temperature:F1}°C | Humidity {humidity:F0}% | Pressure {pressure:F0}hPa ({pressureTrend})");
    }
}

// Bonus: Push vs Pull models
public interface IPullObserver
{
    void Update(); // Pull data from subject
}

public class PullWeatherStation
{
    private float _temperature;
    private List<IPullObserver> _observers;

    public float Temperature => _temperature;

    public void Attach(IPullObserver observer) { }
    public void Detach(IPullObserver observer) { }
    public void Notify() { }
}
```


## Solution 14: Operator Overloading - Complex Numbers


```csharp
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== COMPLEX NUMBERS WITH OPERATOR OVERLOADING ===\n");

        // Create complex numbers
        Complex c1 = new Complex(3, 4);
        Complex c2 = new Complex(1, -2);
        Complex c3 = new Complex(3, 4); // Same as c1

        Console.WriteLine($"c1 = {c1}");
        Console.WriteLine($"c2 = {c2}");
        Console.WriteLine($"c3 = {c3}\n");

        // Arithmetic operations
        Console.WriteLine($"c1 + c2 = {c1 + c2}");
        Console.WriteLine($"c1 - c2 = {c1 - c2}");
        Console.WriteLine($"c1 * c2 = {c1 * c2}");
        Console.WriteLine($"c1 / c2 = {c1 / c2:F2}\n");

        // Comparison operations
        Console.WriteLine($"c1 == c2? {c1 == c2}");
        Console.WriteLine($"c1 != c2? {c1 != c2}");
        Console.WriteLine($"c1 == c3? {c1 == c3}\n");

        // Unary operations
        Console.WriteLine($"-c1 = {-c1}");
        Console.WriteLine($"++c1 = {++c1}");
        Console.WriteLine($"--c1 = {--c1}\n");

        // Implicit and explicit conversions
        double d = 5.5;
        Complex fromDouble = d; // Implicit conversion
        Console.WriteLine($"Implicit conversion double 5.5 → {fromDouble}");

        Complex toConvert = new Complex(3, 4);
        double magnitude = (double)toConvert; // Explicit conversion
        Console.WriteLine($"Explicit conversion {toConvert} → |z| = {magnitude:F2}\n");

        // Static methods
        Console.WriteLine($"|c2| = {Complex.Abs(c2):F2}");
        Console.WriteLine($"Conjugate of c2 = {Complex.Conjugate(c2)}");
        Console.WriteLine($"Phase of c2 = {Complex.Phase(c2) * 180 / Math.PI:F2}°\n");

        // Demonstrate with array
        Complex[] numbers = {
            new Complex(1, 1),
            new Complex(2, -2),
            new Complex(3, 0),
            new Complex(0, 4)
        };

        Console.WriteLine("Complex numbers array:");
        foreach (Complex c in numbers)
        {
            Console.WriteLine($"  {c} |z|={Complex.Abs(c):F2}");
        }
    }
}

public struct Complex : IEquatable<Complex>
{
    // Properties
    public double Real { get; }
    public double Imaginary { get; }

    // Constructor
    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    // String representation
    public override string ToString()
    {
        if (Imaginary == 0)
            return $"{Real:F2}";
        if (Real == 0)
            return $"{Imaginary:F2}i";
        if (Imaginary < 0)
            return $"{Real:F2} - {Math.Abs(Imaginary):F2}i";
        return $"{Real:F2} + {Imaginary:F2}i";
    }

    // Equality
    public override bool Equals(object obj)
    {
        return obj is Complex other && Equals(other);
    }

    public bool Equals(Complex other)
    {
        return Real == other.Real && Imaginary == other.Imaginary;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    // Binary operators
    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }

    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
    }

    public static Complex operator *(Complex a, Complex b)
    {
        return new Complex(
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real
        );
    }

    public static Complex operator /(Complex a, Complex b)
    {
        double denominator = b.Real * b.Real + b.Imaginary * b.Imaginary;
        return new Complex(
            (a.Real * b.Real + a.Imaginary * b.Imaginary) / denominator,
            (a.Imaginary * b.Real - a.Real * b.Imaginary) / denominator
        );
    }

    // Unary operators
    public static Complex operator -(Complex a)
    {
        return new Complex(-a.Real, -a.Imaginary);
    }

    public static Complex operator ++(Complex a)
    {
        return new Complex(a.Real + 1, a.Imaginary + 1);
    }

    public static Complex operator --(Complex a)
    {
        return new Complex(a.Real - 1, a.Imaginary - 1);
    }

    // Comparison operators
    public static bool operator ==(Complex a, Complex b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(Complex a, Complex b)
    {
        return !a.Equals(b);
    }

    // Conversion operators
    public static implicit operator Complex(double d)
    {
        return new Complex(d, 0);
    }

    public static explicit operator double(Complex c)
    {
        return Math.Sqrt(c.Real * c.Real + c.Imaginary * c.Imaginary);
    }

    // Static methods
    public static double Abs(Complex c)
    {
        return Math.Sqrt(c.Real * c.Real + c.Imaginary * c.Imaginary);
    }

    public static Complex Conjugate(Complex c)
    {
        return new Complex(c.Real, -c.Imaginary);
    }

    public static double Phase(Complex c)
    {
        return Math.Atan2(c.Imaginary, c.Real);
    }

    public static Complex FromPolar(double magnitude, double angle)
    {
        return new Complex(
            magnitude * Math.Cos(angle),
            magnitude * Math.Sin(angle)
        );
    }
}
```


## Solution 15: LINQ with Custom Classes


```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SCHOOL MANAGEMENT WITH LINQ ===\n");

        // Create school
        School school = new School("Code Academy");

        // Add students
        school.AddStudent(new Student(101, "Alice", 20, 3.8));
        school.AddStudent(new Student(102, "Bob", 22, 3.2));
        school.AddStudent(new Student(103, "Charlie", 19, 4.0));
        school.AddStudent(new Student(104, "Diana", 21, 3.6));
        school.AddStudent(new Student(105, "Eve", 20, 2.9));
        school.AddStudent(new Student(106, "Frank", 23, 3.1));
        school.AddStudent(new Student(107, "Grace", 22, 3.9));
        school.AddStudent(new Student(108, "Henry", 20, 2.8));
        school.AddStudent(new Student(109, "Ivy", 21, 3.5));
        school.AddStudent(new Student(110, "Jack", 22, 3.3));

        // Add courses
        school.AddCourse(new Course("MATH101", "Calculus I", 3));
        school.AddCourse(new Course("PHYS101", "Physics I", 4));
        school.AddCourse(new Course("CS101", "Programming Fundamentals", 4));
        school.AddCourse(new Course("ENG101", "English Composition", 3));

        // Enroll students
        school.EnrollStudent(101, "MATH101", 92);
        school.EnrollStudent(101, "CS101", 88);
        school.EnrollStudent(101, "PHYS101", 85);
        
        school.EnrollStudent(102, "MATH101", 78);
        school.EnrollStudent(102, "ENG101", 82);
        
        school.EnrollStudent(103, "CS101", 95);
        school.EnrollStudent(103, "MATH101", 91);
        school.EnrollStudent(103, "PHYS101", 93);
        
        school.EnrollStudent(104, "MATH101", 88);
        school.EnrollStudent(104, "CS101", 86);
        
        school.EnrollStudent(105, "ENG101", 75);
        
        school.EnrollStudent(106, "PHYS101", 72);
        school.EnrollStudent(106, "MATH101", 68);
        
        school.EnrollStudent(107, "CS101", 94);
        school.EnrollStudent(107, "MATH101", 92);
        
        school.EnrollStudent(108, "ENG101", 71);
        
        school.EnrollStudent(109, "CS101", 84);
        school.EnrollStudent(109, "PHYS101", 82);
        
        school.EnrollStudent(110, "MATH101", 79);

        // Display school info
        school.DisplaySchoolInfo();

        // LINQ Queries
        Console.WriteLine("\n=== LINQ QUERIES ===\n");

        // 1. Students with GPA > 3.5
        var honorRoll = school.GetHonorRoll(3.5);
        Console.WriteLine("Honor Roll (GPA > 3.5):");
        foreach (var student in honorRoll)
        {
            Console.WriteLine($"  {student}");
        }

        // 2. Courses by popularity
        var popularCourses = school.GetCoursesByPopularity();
        Console.WriteLine("\nCourses by popularity:");
        foreach (var course in popularCourses)
        {
            Console.WriteLine($"  {course.CourseCode}: {course.StudentCount} students");
        }

        // 3. Average grade per course
        var avgGrades = school.GetAverageGradesPerCourse();
        Console.WriteLine("\nAverage grades per course:");
        foreach (var avg in avgGrades)
        {
            Console.WriteLine($"  {avg.CourseCode}: {avg.AverageGrade:F1}");
        }

        // 4. Students taking multiple courses
        var multiCourseStudents = school.GetStudentsWithMultipleCourses(2);
        Console.WriteLine("\nStudents taking 2+ courses:");
        foreach (var student in multiCourseStudents)
        {
            Console.WriteLine($"  {student.Name} ({student.Courses.Count} courses)");
        }

        // 5. Best students per course
        var bestPerCourse = school.GetBestStudentPerCourse();
        Console.WriteLine("\nBest student per course:");
        foreach (var best in bestPerCourse)
        {
            Console.WriteLine($"  {best.CourseCode}: {best.StudentName} ({best.Grade})");
        }

        // 6. Course difficulty ranking
        var difficultyRanking = school.GetCourseDifficultyRanking();
        Console.WriteLine("\nCourse difficulty ranking (by average grade):");
        int rank = 1;
        foreach (var course in difficultyRanking)
        {
            Console.WriteLine($"  {rank++}. {course.CourseCode}: {course.AverageGrade:F1}");
        }

        // 7. Student performance summary
        var performanceSummary = school.GetStudentPerformanceSummary();
        Console.WriteLine("\nStudent Performance Summary:");
        foreach (var summary in performanceSummary.Take(5))
        {
            Console.WriteLine($"  {summary.StudentName}: GPA={summary.GPA:F2}, Courses={summary.CourseCount}, AvgGrade={summary.AverageGrade:F1}");
        }

        // 8. Generate transcript for a student
        Console.WriteLine("\n--- Transcript for Alice (ID: 101) ---");
        var transcript = school.GenerateTranscript(101);
        Console.WriteLine(transcript);
    }
}

// School class with LINQ queries
public class School
{
    public string Name { get; }
    private List<Student> _students;
    private List<Course> _courses;
    private List<Enrollment> _enrollments;

    public School(string name)
    {
        Name = name;
        _students = new List<Student>();
        _courses = new List<Course>();
        _enrollments = new List<Enrollment>();
    }

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }

    public void AddCourse(Course course)
    {
        _courses.Add(course);
    }

    public void EnrollStudent(int studentId, string courseCode, int grade)
    {
        var student = _students.FirstOrDefault(s => s.Id == studentId);
        var course = _courses.FirstOrDefault(c => c.CourseCode == courseCode);

        if (student != null && course != null)
        {
            var enrollment = new Enrollment(student, course, grade);
            _enrollments.Add(enrollment);
            student.Courses.Add(course);
        }
    }

    public void DisplaySchoolInfo()
    {
        Console.WriteLine($"School: {Name}");
        Console.WriteLine($"Students: {_students.Count}");
        Console.WriteLine($"Courses: {_courses.Count}");
        Console.WriteLine($"Enrollments: {_enrollments.Count}");
    }

    // LINQ Query 1: Honor Roll
    public IEnumerable<Student> GetHonorRoll(double minGPA)
    {
        return _students.Where(s => s.GPA >= minGPA)
                       .OrderByDescending(s => s.GPA);
    }

    // LINQ Query 2: Courses by popularity
    public IEnumerable<dynamic> GetCoursesByPopularity()
    {
        return from e in _enrollments
               group e by e.Course into g
               orderby g.Count() descending
               select new
               {
                   g.Key.CourseCode,
                   g.Key.Title,
                   StudentCount = g.Count()
               };
    }

    // LINQ Query 3: Average grades per course
    public IEnumerable<dynamic> GetAverageGradesPerCourse()
    {
        return from e in _enrollments
               group e by e.Course into g
               select new
               {
                   CourseCode = g.Key.CourseCode,
                   AverageGrade = g.Average(x => x.Grade)
               };
    }

    // LINQ Query 4: Students with multiple courses
    public IEnumerable<Student> GetStudentsWithMultipleCourses(int minCourses)
    {
        return _students.Where(s => s.Courses.Count >= minCourses)
                       .OrderByDescending(s => s.Courses.Count);
    }

    // LINQ Query 5: Best student per course
    public IEnumerable<dynamic> GetBestStudentPerCourse()
    {
        return from e in _enrollments
               group e by e.Course into g
               let best = g.OrderByDescending(x => x.Grade).First()
               select new
               {
                   CourseCode = g.Key.CourseCode,
                   StudentName = best.Student.Name,
                   Grade = best.Grade
               };
    }

    // LINQ Query 6: Course difficulty ranking
    public IEnumerable<dynamic> GetCourseDifficultyRanking()
    {
        return from e in _enrollments
               group e by e.Course into g
               let avgGrade = g.Average(x => x.Grade)
               orderby avgGrade
               select new
               {
                   g.Key.CourseCode,
                   AverageGrade = avgGrade
               };
    }

    // LINQ Query 7: Student performance summary
    public IEnumerable<dynamic> GetStudentPerformanceSummary()
    {
        return from s in _students
               let studentGrades = _enrollments.Where(e => e.Student.Id == s.Id)
               let avgGrade = studentGrades.Any() ? studentGrades.Average(e => e.Grade) : 0
               select new
               {
                   s.Name,
                   s.GPA,
                   CourseCount = s.Courses.Count,
                   AverageGrade = avgGrade
               };
    }

    // LINQ Query 8: Generate transcript
    public string GenerateTranscript(int studentId)
    {
        var student = _students.FirstOrDefault(s => s.Id == studentId);
        if (student == null) return "Student not found";

        var enrollments = _enrollments.Where(e => e.Student.Id == studentId)
                                     .OrderBy(e => e.Course.CourseCode);

        var transcript = new System.Text.StringBuilder();
        transcript.AppendLine($"Transcript for {student.Name} (ID: {student.Id})");
        transcript.AppendLine($"GPA: {student.GPA:F2}");
        transcript.AppendLine(new string('-', 50));
        transcript.AppendLine($"{"Course",-10} {"Title",-20} {"Credits",-8} {"Grade",-5}");
        transcript.AppendLine(new string('-', 50));

        int totalCredits = 0;
        double totalPoints = 0;

        foreach (var e in enrollments)
        {
            transcript.AppendLine($"{e.Course.CourseCode,-10} {e.Course.Title,-20} {e.Course.Credits,-8} {e.Grade,-5}");
            totalCredits += e.Course.Credits;
            totalPoints += e.Grade * e.Course.Credits;
        }

        if (totalCredits > 0)
        {
            double weightedAvg = totalPoints / totalCredits;
            transcript.AppendLine(new string('-', 50));
            transcript.AppendLine($"Total Credits: {totalCredits}");
            transcript.AppendLine($"Weighted Average: {weightedAvg:F2}");
        }

        return transcript.ToString();
    }
}

// Supporting classes
public class Student
{
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public double GPA { get; set; }
    public List<Course> Courses { get; }

    public Student(int id, string name, int age, double gpa)
    {
        Id = id;
        Name = name;
        Age = age;
        GPA = gpa;
        Courses = new List<Course>();
    }

    public override string ToString()
    {
        return $"{Name} (ID: {Id}, Age: {Age}, GPA: {GPA:F2})";
    }
}

public class Course
{
    public string CourseCode { get; }
    public string Title { get; }
    public int Credits { get; }

    public Course(string code, string title, int credits)
    {
        CourseCode = code;
        Title = title;
        Credits = credits;
    }

    public override string ToString()
    {
        return $"{CourseCode}: {Title} ({Credits} credits)";
    }
}

public class Enrollment
{
    public Student Student { get; }
    public Course Course { get; }
    public int Grade { get; }

    public Enrollment(Student student, Course course, int grade)
    {
        Student = student;
        Course = course;
        Grade = grade;
    }
}
```


