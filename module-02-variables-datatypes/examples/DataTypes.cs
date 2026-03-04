using System;

namespace Module02.Examples
{
    class DataTypesExample
    {
        static void Main()
        {
            Console.WriteLine("=== C# DATA TYPES COMPREHENSIVE EXAMPLE ===\n");

            // ===== INTEGER TYPES =====
            Console.WriteLine("1. INTEGER TYPES (Whole Numbers)");
            Console.WriteLine(new string('-', 50));

            byte byteValue = 255;  // 0 to 255
            sbyte sbyteValue = -128; // -128 to 127
            short shortValue = 32767; // -32,768 to 32,767
            ushort ushortValue = 65535; // 0 to 65,535
            int intValue = 2147483647; // -2.1B to 2.1B
            uint uintValue = 4294967295; // 0 to 4.2B
            long longValue = 9223372036854775807; // Huge!
            ulong ulongValue = 18446744073709551615; // Even bigger!

            Console.WriteLine($"byte    : {byteValue,3} (Min: {byte.MinValue,3}, Max: {byte.MaxValue,3})");
            Console.WriteLine($"sbyte   : {sbyteValue,4} (Min: {sbyte.MinValue,4}, Max: {sbyte.MaxValue,4})");
            Console.WriteLine($"short   : {shortValue,6} (Min: {short.MinValue,6}, Max: {short.MaxValue,6})");
            Console.WriteLine($"ushort  : {ushortValue,5} (Min: {ushort.MinValue,5}, Max: {ushort.MaxValue,5})");
            Console.WriteLine($"int     : {intValue,10} (Min: {int.MinValue,10}, Max: {int.MaxValue,10})");
            Console.WriteLine($"uint    : {uintValue,10} (Min: {uint.MinValue,10}, Max: {uint.MaxValue,10})");
            Console.WriteLine($"long    : {longValue,19} (Min: {long.MinValue,19}, Max: {long.MaxValue,19})");
            Console.WriteLine($"ulong   : {ulongValue,20}");

            // ===== FLOATING POINT TYPES =====
            Console.WriteLine("\n2. FLOATING POINT TYPES (Decimal Numbers)");
            Console.WriteLine(new string('-', 50));

            float floatValue = 3.14159f;  // Note: 'f' suffix required
            double doubleValue = 3.141592653589793;  // No suffix needed
            decimal decimalValue = 3.14159265358979323846m;  // 'm' suffix required

            Console.WriteLine($"float   : {floatValue} (Precision: ~6-9 digits)");
            Console.WriteLine($"double  : {doubleValue} (Precision: ~15-17 digits)");
            Console.WriteLine($"decimal : {decimalValue} (Precision: 28-29 digits)");

            // Precision demonstration
            Console.WriteLine("\nPrecision Comparison:");
            float floatPi = 3.14159265358979323846f;
            double doublePi = 3.14159265358979323846;
            decimal decimalPi = 3.14159265358979323846m;

            Console.WriteLine($"float   : {floatPi}");
            Console.WriteLine($"double  : {doublePi}");
            Console.WriteLine($"decimal : {decimalPi}");

            // ===== BOOLEAN TYPE =====
            Console.WriteLine("\n3. BOOLEAN TYPE (True/False)");
            Console.WriteLine(new string('-', 50));

            bool isTrue = true;
            bool isFalse = false;
            bool isGreater = 10 > 5;  // true
            bool isEqual = 5 == 10;    // false

            Console.WriteLine($"isTrue    : {isTrue}");
            Console.WriteLine($"isFalse   : {isFalse}");
            Console.WriteLine($"10 > 5    : {isGreater}");
            Console.WriteLine($"5 == 10   : {isEqual}");

            // Boolean logic
            bool a = true, b = false;
            Console.WriteLine($"\nBoolean Logic:");
            Console.WriteLine($"true AND false  : {a && b}");
            Console.WriteLine($"true OR false   : {a || b}");
            Console.WriteLine($"NOT true        : {!a}");

            // ===== CHARACTER TYPE =====
            Console.WriteLine("\n4. CHARACTER TYPE (Single Characters)");
            Console.WriteLine(new string('-', 50));

            char letterA = 'A';
            char digit9 = '9';
            char symbol = '@';
            char unicode = '\u0041';  // Unicode 'A'
            char newline = '\n';       // Escape sequence

            Console.WriteLine($"Letter      : {letterA}");
            Console.WriteLine($"Digit       : {digit9}");
            Console.WriteLine($"Symbol      : {symbol}");
            Console.WriteLine($"Unicode A   : {unicode}");
            
            // Character methods
            Console.WriteLine($"\nCharacter Methods:");
            Console.WriteLine($"IsLetter('A')    : {char.IsLetter('A')}");
            Console.WriteLine($"IsDigit('9')     : {char.IsDigit('9')}");
            Console.WriteLine($"IsLetterOrDigit  : {char.IsLetterOrDigit('@')}");
            Console.WriteLine($"IsWhiteSpace(' ') : {char.IsWhiteSpace(' ')}");
            Console.WriteLine($"ToUpper('a')     : {char.ToUpper('a')}");
            Console.WriteLine($"ToLower('Z')     : {char.ToLower('Z')}");

            // ===== STRING TYPE =====
            Console.WriteLine("\n5. STRING TYPE (Text)");
            Console.WriteLine(new string('-', 50));

            string empty = "";
            string whitespace = "   ";
            string hello = "Hello";
            string world = "World";
            string combined = hello + " " + world;  // Concatenation
            string interpolated = $"{hello} {world}!";  // Interpolation
            string verbatim = @"C:\Users\Documents";  // Verbatim string
            string multiLine = @"This is a
multi-line
string";

            Console.WriteLine($"Empty string         : '{empty}'");
            Console.WriteLine($"Whitespace string    : '{whitespace}'");
            Console.WriteLine($"Hello                : '{hello}'");
            Console.WriteLine($"World                : '{world}'");
            Console.WriteLine($"Combined             : '{combined}'");
            Console.WriteLine($"Interpolated         : '{interpolated}'");
            Console.WriteLine($"Verbatim path        : '{verbatim}'");
            Console.WriteLine($"Multi-line string    :\n{multiLine}");

            // String properties and methods
            Console.WriteLine($"\nString Methods:");
            Console.WriteLine($"Length of '{hello}'   : {hello.Length}");
            Console.WriteLine($"ToUpper               : {hello.ToUpper()}");
            Console.WriteLine($"ToLower               : {hello.ToLower()}");
            Console.WriteLine($"Contains 'ell'        : {hello.Contains("ell")}");
            Console.WriteLine($"Starts with 'He'      : {hello.StartsWith("He")}");
            Console.WriteLine($"Ends with 'lo'        : {hello.EndsWith("lo")}");
            Console.WriteLine($"IndexOf 'l'           : {hello.IndexOf('l')}");
            Console.WriteLine($"LastIndexOf 'l'       : {hello.LastIndexOf('l')}");
            Console.WriteLine($"Substring(1,3)        : {hello.Substring(1, 3)}");
            Console.WriteLine($"Replace 'l' with 'L'  : {hello.Replace('l', 'L')}");

            // ===== OBJECT TYPE (Base of all types) =====
            Console.WriteLine("\n6. OBJECT TYPE (Base Type)");
            Console.WriteLine(new string('-', 50));

            object obj1 = 42;
            object obj2 = "Hello";
            object obj3 = 3.14;
            object obj4 = true;

            Console.WriteLine($"object with int    : {obj1} (Type: {obj1.GetType()})");
            Console.WriteLine($"object with string : {obj2} (Type: {obj2.GetType()})");
            Console.WriteLine($"object with double : {obj3} (Type: {obj3.GetType()})");
            Console.WriteLine($"object with bool   : {obj4} (Type: {obj4.GetType()})");

            // ===== DATE AND TIME TYPES =====
            Console.WriteLine("\n7. DATE AND TIME TYPES");
            Console.WriteLine(new string('-', 50));

            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;
            DateTime utcNow = DateTime.UtcNow;
            DateTime specificDate = new DateTime(2024, 1, 15, 14, 30, 0);

            Console.WriteLine($"Now           : {now}");
            Console.WriteLine($"Today         : {today}");
            Console.WriteLine($"UTC Now       : {utcNow}");
            Console.WriteLine($"Specific Date : {specificDate}");
            Console.WriteLine($"Day of week   : {now.DayOfWeek}");
            Console.WriteLine($"Day of year   : {now.DayOfYear}");

            // TimeSpan for durations
            TimeSpan duration = new TimeSpan(2, 30, 15); // 2 hours, 30 minutes, 15 seconds
            TimeSpan difference = now - specificDate;

            Console.WriteLine($"\nDuration      : {duration}");
            Console.WriteLine($"Difference    : {difference.Days} days, {difference.Hours} hours");

            // ===== NULLABLE TYPES =====
            Console.WriteLine("\n8. NULLABLE TYPES");
            Console.WriteLine(new string('-', 50));

            int? nullableInt = null;
            double? nullableDouble = null;
            bool? nullableBool = null;

            Console.WriteLine($"Nullable int    : {nullableInt?.ToString() ?? "null"}");
            Console.WriteLine($"Nullable double : {nullableDouble?.ToString() ?? "null"}");
            Console.WriteLine($"Nullable bool   : {nullableBool?.ToString() ?? "null"}");

            nullableInt = 42;
            nullableDouble = 3.14;
            nullableBool = true;

            Console.WriteLine($"\nAfter assignment:");
            Console.WriteLine($"Nullable int    : {nullableInt}");
            Console.WriteLine($"Nullable double : {nullableDouble}");
            Console.WriteLine($"Nullable bool   : {nullableBool}");

            // ===== TYPE SIZES =====
            Console.WriteLine("\n9. TYPE SIZES (in bytes)");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine($"bool    : {sizeof(bool)} byte");
            Console.WriteLine($"byte    : {sizeof(byte)} byte");
            Console.WriteLine($"char    : {sizeof(char)} bytes");
            Console.WriteLine($"int     : {sizeof(int)} bytes");
            Console.WriteLine($"float   : {sizeof(float)} bytes");
            Console.WriteLine($"double  : {sizeof(double)} bytes");
            Console.WriteLine($"decimal : 16 bytes");
            Console.WriteLine($"long    : {sizeof(long)} bytes");
            
            // ===== DEFAULT VALUES =====
            Console.WriteLine("\n10. DEFAULT VALUES");
            Console.WriteLine(new string('-', 50));

            int defaultInt = default;
            bool defaultBool = default;
            string defaultString = default;
            DateTime defaultDateTime = default;

            Console.WriteLine($"default int      : {defaultInt}");
            Console.WriteLine($"default bool     : {defaultBool}");
            Console.WriteLine($"default string   : {defaultString ?? "null"}");
            Console.WriteLine($"default DateTime : {defaultDateTime}");

            // ===== PRACTICAL EXAMPLES =====
            Console.WriteLine("\n11. PRACTICAL EXAMPLES");
            Console.WriteLine(new string('-', 50));

            // Example 1: Person information
            string personName = "Alice Smith";
            int personAge = 28;
            double personHeight = 1.72;
            bool isEmployed = true;
            char gender = 'F';

            Console.WriteLine($"Person: {personName}, Age: {personAge}, Height: {personHeight}m");
            Console.WriteLine($"Employed: {isEmployed}, Gender: {gender}");

            // Example 2: Product pricing
            string productName = "Laptop";
            decimal productPrice = 999.99m;
            double taxRate = 0.08;
            int quantity = 2;

            decimal subtotal = productPrice * quantity;
            decimal tax = subtotal * (decimal)taxRate;
            decimal total = subtotal + tax;

            Console.WriteLine($"\nProduct: {productName}");
            Console.WriteLine($"Price: {productPrice:C}, Quantity: {quantity}");
            Console.WriteLine($"Subtotal: {subtotal:C}");
            Console.WriteLine($"Tax (8%): {tax:C}");
            Console.WriteLine($"Total: {total:C}");

            // Example 3: Temperature readings
            double[] temperatures = { 23.5, 24.0, 22.8, 23.1, 24.5 };
            double sum = 0;
            foreach (double temp in temperatures)
            {
                sum += temp;
            }
            double average = sum / temperatures.Length;
            Console.WriteLine($"\nAverage temperature: {average:F1}°C");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
