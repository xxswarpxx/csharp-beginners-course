# Module 07: Classes and OOP - Exercises

## Exercise 1: Basic Class - Person 👤
**Difficulty:** ⭐☆☆☆☆

Create a simple Person class with basic properties and methods.

**Requirements:**
1. Create a class `Person` with:
   - Properties: `Name` (string), `Age` (int)
   - Method: `Introduce()` that prints "Hi, I'm [Name] and I'm [Age] years old"
2. Create 3 Person objects
3. Call Introduce() on each

**Example Output:```
Person 1: Hi, I'm Alice and I'm 25 years old
Person 2: Hi, I'm Bob and I'm 30 years old
Person 3: Hi, I'm Charlie and I'm 22 years old
```

## Exercise 2: Bank Account Class 🏦
**Difficulty:** ⭐⭐☆☆☆

Create a BankAccount class with encapsulation.

**Requirements:**
1. Private field `_balance`
2. Public property `Balance` with only getter
3. Methods:
   - `Deposit(amount)` - adds to balance (must be positive)
   - `Withdraw(amount)` - subtracts if sufficient funds (returns bool)
   - `GetBalance()` - returns current balance
4. Constructor that sets initial balance
5. Transaction counter (static)

**Example Output:```
Creating account for Alice with $1000
Deposit $500: Success, balance $1500
Withdraw $200: Success, balance $1300
Withdraw $2000: Failed, insufficient funds
Final balance: $1300
Total accounts created: 1
```

## Exercise 3: Inheritance - Vehicle System 🚗
**Difficulty:** ⭐⭐☆☆☆

Create a vehicle hierarchy using inheritance.

**Requirements:**
1. Base class `Vehicle` with:
   - Properties: `Brand`, `Year`, `Speed`
   - Methods: `Start()`, `Stop()`, `Accelerate(int increment)`
2. Derived class `Car` adds:
   - Property: `Doors`
   - Method: `Honk()`
3. Derived class `Motorcycle` adds:
   - Property: `HasSidecar`
   - Method: `Wheelie()`
4. Override `Start()` in each to show different messages

**Example Output:```
Car started: Vroom! Car engine starting...
Motorcycle started: Brap brap! Bike engine starting...

Car: Toyota 2024 accelerating to 50 km/h
Car honks: Beep beep!

Motorcycle: Harley 2023 doing a wheelie! Has sidecar: False
```

## Exercise 4: Polymorphism - Shape Hierarchy 🔺
**Difficulty:** ⭐⭐⭐☆☆

Create a shape hierarchy demonstrating polymorphism.

**Requirements:**
1. Abstract base class `Shape` with:
   - Property: `Color`
   - Abstract method: `GetArea()`
   - Virtual method: `Display()`
2. Derived classes:
   - `Circle` (radius)
   - `Rectangle` (width, height)
   - `Triangle` (base, height)
3. Create array of shapes and calculate total area

**Example Output:```
Shapes:
Red Circle (radius 5): Area = 78.54
Blue Rectangle (4x6): Area = 24.00
Green Triangle (base 3, height 4): Area = 6.00

Total area: 108.54
```

## Exercise 5: Interface - Drawable 🎨
**Difficulty:** ⭐⭐⭐☆☆

Implement multiple interfaces to demonstrate interface segregation.

**Requirements:**
1. Interfaces:
   - `IDrawable` with method `Draw()`
   - `IMovable` with method `Move(int x, int y)`
   - `IResizable` with method `Resize(double factor)`
2. Classes:
   - `Circle` implements all three
   - `Rectangle` implements IDrawable and IMovable
   - `Text` implements IDrawable only
3. Create list of IDrawable objects and draw them all

**Example Output:```
Drawing Circle at (10,20) with radius 5
Drawing Rectangle at (0,0) with size 10x20
Drawing Text: Hello World

Moving Circle to (15,25)
Resizing Circle by factor 2 (new radius: 10)
```

## Exercise 6: Static Class - MathHelper 🧮
**Difficulty:** ⭐⭐☆☆☆

Create a static utility class with mathematical functions.

**Requirements:**
1. Static class `MathHelper` with:
   - Static methods: `Add`, `Subtract`, `Multiply`, `Divide`, `Power`, `Factorial`
   - Static field: `Pi` (constant)
   - Static property: `OperationCount` (tracks calls)
2. All methods should update OperationCount
3. Demonstrate usage without creating instance

**Example Output:```
MathHelper.Pi = 3.14159265358979
Add(5,3) = 8
Subtract(10,4) = 6
Multiply(6,7) = 42
Divide(15,3) = 5
Power(2,8) = 256
Factorial(5) = 120

Total operations: 6
```

## Exercise 7: Composition - Computer System 💻
**Difficulty:** ⭐⭐⭐☆☆

Demonstrate composition by building a computer system.

**Requirements:**
1. Classes:
   - `CPU` (cores, speed)
   - `RAM` (size, type)
   - `HardDrive` (size, type)
   - `Computer` that contains CPU, RAM, HardDrive
2. Computer has methods:
   - `Start()`
   - `GetSpecs()` returns full description
   - `Upgrade(component)`

**Example Output:```
Computer Specifications:
CPU: Intel i7 8-core @ 3.5GHz
RAM: 16GB DDR4
Hard Drive: 512GB SSD

Computer starting...
CPU initializing...
RAM checking...
Hard Drive spinning up...
Computer ready!

Upgrading RAM to 32GB...
New specs: 32GB DDR4
```

## Exercise 8: Event System - Stock Market 📈
**Difficulty:** ⭐⭐⭐⭐☆

Create a simple event system using delegates and events.

**Requirements:**
1. Class `Stock` with:
   - Properties: `Symbol`, `Price`
   - Event: `PriceChanged`
   - Method: `UpdatePrice(newPrice)`
2. Class `Investor` subscribes to price changes
3. When price changes, notify all investors
4. Track price history

**Example Output:```
Stock MSFT created at $100.00
Investor Alice subscribed
Investor Bob subscribed

Price changed to $105.00
  Alice notified: MSFT now $105.00 (change: +$5.00)
  Bob notified: MSFT now $105.00 (change: +$5.00)

Price changed to $102.00
  Alice notified: MSFT now $102.00 (change: -$3.00)
  Bob notified: MSFT now $102.00 (change: -$3.00)

Bob unsubscribed
Price changed to $108.00
  Alice notified: MSFT now $108.00 (change: +$6.00)
```

## Exercise 9: Abstract Class - Employee System 👔
**Difficulty:** ⭐⭐⭐☆☆

Create an employee management system using abstract classes.

**Requirements:**
1. Abstract class `Employee` with:
   - Properties: `Name`, `Id`, `BaseSalary`
   - Abstract method: `CalculateSalary()`
   - Virtual method: `DisplayInfo()`
2. Derived classes:
   - `FullTimeEmployee` (bonus)
   - `PartTimeEmployee` (hourly rate, hours worked)
   - `Contractor` (fixed contract amount)
3. List of employees and calculate total payroll

**Example Output:```
Employee List:
[FTE] Alice (ID:101) - Salary: $60,000 + $5,000 bonus = $65,000
[PTE] Bob (ID:102) - 80 hours @ $25/hr = $2,000
[CON] Charlie (ID:103) - Contract: $15,000

Total payroll: $82,000
```

## Exercise 10: Generic Class - Repository 📚
**Difficulty:** ⭐⭐⭐⭐☆

Create a generic repository class for data storage.

**Requirements:**
1. Generic class `Repository<T>` with:
   - Methods: `Add(T item)`, `Remove(T item)`, `Find(Predicate<T>)`, `GetAll()`
   - Property: `Count`
2. Use with different types (int, string, custom class)
3. Implement `IEnumerable<T>`
4. Add event when items are added/removed

**Example Output:```
Repository of integers:
Added: 10, 20, 30, 40
Count: 4
Find >25: 30, 40
Removed 20
All items: 10, 30, 40

Repository of strings:
Added: "apple", "banana", "cherry"
Contains "banana"? True
Find starting with 'c': "cherry"
```

## Exercise 11: Singleton Pattern - Configuration ⚙️
**Difficulty:** ⭐⭐⭐☆☆

Implement the Singleton design pattern for a configuration manager.

**Requirements:**
1. Class `ConfigurationManager` that can only have one instance
2. Store configuration settings (Dictionary<string, string>)
3. Methods: `GetSetting(key)`, `SetSetting(key, value)`, `LoadDefaults()`
4. Ensure thread safety
5. Demonstrate single instance

**Example Output:```
Getting configuration instance...
Setting database connection string...
Getting another instance (same object)...

Configuration settings:
Database: Server=localhost;Database=MyDB
AppName: MyApplication
Version: 1.0.0

Are both instances the same? True
```

## Exercise 12: Factory Pattern - Document Creator 📄
**Difficulty:** ⭐⭐⭐⭐☆

Implement the Factory pattern for creating different document types.

**Requirements:**
1. Abstract class `Document`
2. Concrete classes: `PDFDocument`, `WordDocument`, `TextDocument`
3. Factory class `DocumentFactory` with method `CreateDocument(type)`
4. Each document has `Open()`, `Save()`, `Close()`
5. Track document statistics

**Example Output:```
Document Factory creating PDF...
PDF Document: Opening Acrobat reader
PDF Document: Saving as report.pdf
PDF Document: Closing

Document Factory creating Word...
Word Document: Opening Microsoft Word
Word Document: Saving as report.docx
Word Document: Closing

Documents created: PDF:1, Word:1, Text:0
```

## Exercise 13: Observer Pattern - Weather Station 🌤️
**Difficulty:** ⭐⭐⭐⭐⭐

Implement the Observer pattern for a weather monitoring system.

**Requirements:**
1. Subject: `WeatherStation` tracks temperature, humidity, pressure
2. Observers: `PhoneDisplay`, `WindowDisplay`, `WebsiteDisplay`
3. When weather changes, all observers are notified
4. Observers can subscribe/unsubscribe
5. Display current conditions differently for each observer

**Example Output:```
Weather Station starting...
Phone display subscribed
Window display subscribed

Weather changed: 25°C, 60% humidity, 1013 hPa
  Phone Display: Current conditions: 25°C, feels like 26°C
  Window Display: Outside: 25°C, Humidity: 60%

Window display unsubscribed
Weather changed: 26°C, 58% humidity, 1012 hPa
  Phone Display: Current conditions: 26°C, feels like 27°C

Weather statistics: Avg temp: 25.5°C, Min: 25°C, Max: 26°C
```

## Exercise 14: Operator Overloading - Complex Numbers 🔢
**Difficulty:** ⭐⭐⭐⭐☆

Create a Complex number class with operator overloading.

**Requirements:**
1. Class `Complex` with properties `Real` and `Imaginary`
2. Overload operators: `+`, `-`, `*`, `/`, `==`, `!=`
3. Override `ToString()`, `Equals()`, `GetHashCode()`
4. Implicit/explicit conversion to/from double
5. Static methods: `Abs()`, `Conjugate()`, `Phase()`

**Example Output:```
Complex numbers:
c1 = 3 + 4i
c2 = 1 - 2i

c1 + c2 = 4 + 2i
c1 - c2 = 2 + 6i
c1 * c2 = 11 - 2i
c1 / c2 = -1 + 2i

|c1| = 5
Conjugate of c1 = 3 - 4i
Phase of c1 = 53.13°

c1 == c2? False
```

## Exercise 15: LINQ with Custom Classes 🔍
**Difficulty:** ⭐⭐⭐⭐☆

Create a school management system with LINQ queries on collections.

**Requirements:**
1. Classes: `Student`, `Course`, `Enrollment`, `School`
2. School contains collections of students and courses
3. Implement LINQ queries:
   - Students above certain grade
   - Courses with most students
   - Average grade per course
   - Students taking multiple courses
   - Honor roll (GPA > 3.5)

**Example Output:```
School Database:
Students: 10, Courses: 4

Students with grade > 85:
  Alice (92), Bob (88), Charlie (95)

Courses by popularity:
  Math: 5 students
  Physics: 4 students
  Chemistry: 3 students

Average grades:
  Math: 84.2
  Physics: 81.5
  Chemistry: 79.8

Honor Roll (GPA > 3.5):
  Alice (3.8), Charlie (4.0), Diana (3.6)
```

## Self-Assessment Checklist ✅

After completing all exercises, check your understanding:

- [ ] Can I define classes with fields, properties, methods?
- [ ] Do I understand encapsulation and access modifiers?
- [ ] Can I use constructors properly?
- [ ] Do I understand inheritance and polymorphism?
- [ ] Can I create and use abstract classes?
- [ ] Do I know when to use interfaces?
- [ ] Can I implement static classes and members?
- [ ] Do I understand composition vs inheritance?
- [ ] Can I use events and delegates?
- [ ] Do I know design patterns basics?
- [ ] Can I override ToString(), Equals(), GetHashCode()?
- [ ] Do I understand generic classes?

## Reflection Questions 🤔

1. How do you decide between inheritance and composition?
2. When would you use an abstract class vs an interface?
3. Why is encapsulation important?
4. How do design patterns help in software design?
5. What's the difference between static and instance members?
6. How do events enable loose coupling?
7. When would you create a custom generic class?