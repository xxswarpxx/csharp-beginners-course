using System;

namespace Module07.Examples
{
    // ===== ABSTRACT BASE CLASS =====
    public abstract class Shape
    {
        public string Color { get; set; }
        
        public Shape(string color)
        {
            Color = color;
        }
        
        // Abstract method (must be overridden)
        public abstract double CalculateArea();
        
        // Virtual method (can be overridden)
        public virtual void Display()
        {
            Console.WriteLine($"This is a {Color} shape");
        }
        
        // Non-virtual method
        public void ShowColor()
        {
            Console.WriteLine($"Color: {Color}");
        }
    }
    
    // ===== DERIVED CLASS 1 =====
    public class Circle : Shape
    {
        public double Radius { get; set; }
        
        public Circle(string color, double radius) : base(color)
        {
            Radius = radius;
        }
        
        // Override abstract method
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
        
        // Override virtual method
        public override void Display()
        {
            Console.WriteLine($"This is a {Color} circle with radius {Radius}");
        }
        
        // New method specific to Circle
        public double CalculateCircumference()
        {
            return 2 * Math.PI * Radius;
        }
    }
    
    // ===== DERIVED CLASS 2 =====
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        
        public Rectangle(string color, double width, double height) : base(color)
        {
            Width = width;
            Height = height;
        }
        
        public override double CalculateArea()
        {
            return Width * Height;
        }
        
        public override void Display()
        {
            Console.WriteLine($"This is a {Color} rectangle {Width} x {Height}");
        }
        
        public double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
    }
    
    // ===== DERIVED CLASS 3 =====
    public class Triangle : Shape
    {
        public double Base { get; set; }
        public double Height { get; set; }
        
        public Triangle(string color, double @base, double height) : base(color)
        {
            Base = @base;
            Height = height;
        }
        
        public override double CalculateArea()
        {
            return 0.5 * Base * Height;
        }
        
        public override void Display()
        {
            Console.WriteLine($"This is a {Color} triangle with base {Base} and height {Height}");
        }
    }
    
    // ===== METHOD OVERLOADING (Compile-time Polymorphism) =====
    public class Calculator
    {
        // Same method name, different parameters
        public int Add(int a, int b)
        {
            Console.WriteLine("Adding two ints");
            return a + b;
        }
        
        public double Add(double a, double b)
        {
            Console.WriteLine("Adding two doubles");
            return a + b;
        }
        
        public int Add(int a, int b, int c)
        {
            Console.WriteLine("Adding three ints");
            return a + b + c;
        }
        
        public string Add(string a, string b)
        {
            Console.WriteLine("Concatenating strings");
            return a + " " + b;
        }
        
        public int Add(params int[] numbers)
        {
            Console.WriteLine("Adding multiple ints");
            return numbers.Sum();
        }
    }
    
    // ===== OPERATOR OVERLOADING =====
    public class Vector
    {
        public double X { get; set; }
        public double Y { get; set; }
        
        public Vector(double x, double y)
        {
            X = x;
            Y = y;
        }
        
        // Overload + operator
        public static Vector operator +(Vector a, Vector b)
        {
            return new Vector(a.X + b.X, a.Y + b.Y);
        }
        
        // Overload - operator
        public static Vector operator -(Vector a, Vector b)
        {
            return new Vector(a.X - b.X, a.Y - b.Y);
        }
        
        // Overload * operator (scalar multiplication)
        public static Vector operator *(Vector v, double scalar)
        {
            return new Vector(v.X * scalar, v.Y * scalar);
        }
        
        // Overload == operator
        public static bool operator ==(Vector a, Vector b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.X == b.X && a.Y == b.Y;
        }
        
        // Overload != operator
        public static bool operator !=(Vector a, Vector b)
        {
            return !(a == b);
        }
        
        // Override Equals and GetHashCode when overloading ==
        public override bool Equals(object obj)
        {
            if (obj is Vector v)
                return X == v.X && Y == v.Y;
            return false;
        }
        
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
        
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== POLYMORPHISM DEMO ===\n");
            
            // ===== 1. RUNTIME POLYMORPHISM (Method Overriding) =====
            Console.WriteLine("1. RUNTIME POLYMORPHISM");
            Console.WriteLine(new string('-', 40));
            
            // Create array of shapes (polymorphic)
            Shape[] shapes = new Shape[]
            {
                new Circle("Red", 5),
                new Rectangle("Blue", 4, 6),
                new Triangle("Green", 3, 4),
                new Circle("Yellow", 3),
                new Rectangle("Purple", 5, 5)
            };
            
            // Process polymorphically
            foreach (Shape shape in shapes)
            {
                shape.Display();  // Calls appropriate version
                double area = shape.CalculateArea();
                Console.WriteLine($"  Area: {area:F2}");
                
                // Check specific type to call type-specific methods
                if (shape is Circle c)
                {
                    Console.WriteLine($"  Circumference: {c.CalculateCircumference():F2}");
                }
                else if (shape is Rectangle r)
                {
                    Console.WriteLine($"  Perimeter: {r.CalculatePerimeter():F2}");
                }
                Console.WriteLine();
            }
            
            // ===== 2. METHOD OVERLOADING (Compile-time Polymorphism) =====
            Console.WriteLine("\n2. COMPILE-TIME POLYMORPHISM (Method Overloading)");
            Console.WriteLine(new string('-', 40));
            
            Calculator calc = new Calculator();
            
            Console.WriteLine($"Add(5, 3): {calc.Add(5, 3)}");
            Console.WriteLine($"Add(5.5, 3.3): {calc.Add(5.5, 3.3)}");
            Console.WriteLine($"Add(1, 2, 3): {calc.Add(1, 2, 3)}");
            Console.WriteLine($"Add(\"Hello\", \"World\"): {calc.Add("Hello", "World")}");
            Console.WriteLine($"Add(1, 2, 3, 4, 5): {calc.Add(1, 2, 3, 4, 5)}");
            
            // ===== 3. OPERATOR OVERLOADING =====
            Console.WriteLine("\n3. OPERATOR OVERLOADING");
            Console.WriteLine(new string('-', 40));
            
            Vector v1 = new Vector(3, 4);
            Vector v2 = new Vector(1, 2);
            
            Console.WriteLine($"v1 = {v1}");
            Console.WriteLine($"v2 = {v2}");
            Console.WriteLine($"v1 + v2 = {v1 + v2}");
            Console.WriteLine($"v1 - v2 = {v1 - v2}");
            Console.WriteLine($"v1 * 2 = {v1 * 2}");
            Console.WriteLine($"v1 == v2? {v1 == v2}");
            
            Vector v3 = new Vector(3, 4);
            Console.WriteLine($"v1 == v3? {v1 == v3}");
            
            // ===== 4. POLYMORPHIC BEHAVIOR WITH INTERFACES =====
            Console.WriteLine("\n4. POLYMORPHISM WITH INTERFACES");
            Console.WriteLine(new string('-', 40));
            
            IDrawable[] drawables = new IDrawable[]
            {
                new DrawableCircle(5),
                new DrawableRectangle(4, 6),
                new DrawableText("Hello World")
            };
            
            foreach (IDrawable d in drawables)
            {
                d.Draw();
            }
            
            // ===== 5. VIRTUAL METHODS AND 'BASE' KEYWORD =====
            Console.WriteLine("\n5. VIRTUAL METHODS AND 'base' KEYWORD");
            Console.WriteLine(new string('-', 40));
            
            Employee emp = new Employee("Alice", 50000);
            Manager mgr = new Manager("Bob", 80000, 10000);
            
            emp.DisplayInfo();
            mgr.DisplayInfo();  // Calls overridden version
            
            // ===== 6. TYPE TESTING AND CASTING =====
            Console.WriteLine("\n6. TYPE TESTING AND CASTING");
            Console.WriteLine(new string('-', 40));
            
            object[] objects = { 42, "Hello", new Circle("Blue", 5), 3.14, new Rectangle("Red", 2, 3) };
            
            foreach (object obj in objects)
            {
                // 'is' operator with pattern matching
                if (obj is int i)
                {
                    Console.WriteLine($"Integer: {i}");
                }
                else if (obj is string s)
                {
                    Console.WriteLine($"String: {s}");
                }
                else if (obj is Shape shape)
                {
                    Console.Write($"Shape: ");
                    shape.Display();
                }
                else
                {
                    Console.WriteLine($"Unknown type: {obj.GetType().Name}");
                }
            }
            
            // ===== 7. SEALED METHODS =====
            Console.WriteLine("\n7. SEALED METHODS");
            Console.WriteLine(new string('-', 40));
            
            BaseClass baseObj = new BaseClass();
            DerivedClass derivedObj = new DerivedClass();
            FurtherDerived furtherObj = new FurtherDerived();
            
            baseObj.VirtualMethod();
            derivedObj.VirtualMethod();
            furtherObj.VirtualMethod(); // Can't override sealed method
            
            // ===== 8. NEW VS OVERRIDE =====
            Console.WriteLine("\n8. NEW VS OVERRIDE");
            Console.WriteLine(new string('-', 40));
            
            Parent p = new Parent();
            Child c2 = new Child();
            Parent pc = new Child(); // Polymorphic reference
            
            p.Show();    // Parent's Show
            c2.Show();   // Child's Show (new)
            pc.Show();   // Parent's Show (not polymorphic because of 'new')
        }
    }
    
    // ===== INTERFACE FOR DRAWABLE DEMO =====
    public interface IDrawable
    {
        void Draw();
    }
    
    public class DrawableCircle : IDrawable
    {
        public double Radius { get; set; }
        
        public DrawableCircle(double radius)
        {
            Radius = radius;
        }
        
        public void Draw()
        {
            Console.WriteLine($"Drawing circle with radius {Radius}");
        }
    }
    
    public class DrawableRectangle : IDrawable
    {
        public double Width { get; set; }
        public double Height { get; set; }
        
        public DrawableRectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        
        public void Draw()
        {
            Console.WriteLine($"Drawing rectangle {Width} x {Height}");
        }
    }
    
    public class DrawableText : IDrawable
    {
        public string Text { get; set; }
        
        public DrawableText(string text)
        {
            Text = text;
        }
        
        public void Draw()
        {
            Console.WriteLine($"Drawing text: {Text}");
        }
    }
    
    // ===== VIRTUAL METHOD AND BASE DEMO =====
    public class Employee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }
        
        public Employee(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
        }
        
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Employee: {Name}, Salary: {Salary:C}");
        }
    }
    
    public class Manager : Employee
    {
        public decimal Bonus { get; set; }
        
        public Manager(string name, decimal salary, decimal bonus) : base(name, salary)
        {
            Bonus = bonus;
        }
        
        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Call base method
            Console.WriteLine($"  Bonus: {Bonus:C}");
            Console.WriteLine($"  Total: {Salary + Bonus:C}");
        }
    }
    
    // ===== SEALED METHOD DEMO =====
    public class BaseClass
    {
        public virtual void VirtualMethod()
        {
            Console.WriteLine("BaseClass.VirtualMethod");
        }
    }
    
    public class DerivedClass : BaseClass
    {
        public override void VirtualMethod()
        {
            Console.WriteLine("DerivedClass.VirtualMethod");
        }
    }
    
    public class FurtherDerived : DerivedClass
    {
        // Cannot override because VirtualMethod is sealed in DerivedClass
        // If DerivedClass had 'sealed override', this would be error
        public override void VirtualMethod()
        {
            Console.WriteLine("FurtherDerived.VirtualMethod");
        }
    }
    
    // ===== NEW VS OVERRIDE DEMO =====
    public class Parent
    {
        public void Show()
        {
            Console.WriteLine("Parent.Show");
        }
        
        public virtual void Display()
        {
            Console.WriteLine("Parent.Display");
        }
    }
    
    public class Child : Parent
    {
        // 'new' hides the parent method (not polymorphic)
        public new void Show()
        {
            Console.WriteLine("Child.Show");
        }
        
        // 'override' replaces parent method (polymorphic)
        public override void Display()
        {
            Console.WriteLine("Child.Display");
        }
    }
}