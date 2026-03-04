using System;

namespace Module02.Examples
{
    class TypeConversionExample
    {
        static void Main()
        {
            Console.WriteLine("=== TYPE CONVERSION IN C# ===\n");

            // ===== 1. IMPLICIT CONVERSION (AUTOMATIC) =====
            Console.WriteLine("1. IMPLICIT CONVERSION (No data loss possible)");
            Console.WriteLine(new string('-', 60));

            // int to long (always safe)
            int intValue = 100;
            long longValue = intValue;  // Implicit conversion
            Console.WriteLine($"int {intValue} → long {longValue}");

            // int to double (always safe)
            double doubleFromInt = intValue;  // Implicit conversion
            Console.WriteLine($"int {intValue} → double {doubleFromInt:F2}");

            // float to double (always safe)
            float floatValue = 3.14f;
            double doubleFromFloat = floatValue;  // Implicit conversion
            Console.WriteLine($"float {floatValue} → double {doubleFromFloat}");

            // char to int (char's numeric value)
            char letter = 'A';
            int asciiValue = letter;  // Implicit conversion
            Console.WriteLine($"char '{letter}' → int {asciiValue} (ASCII value)");

            // Derived type to base type
            string text = "Hello";
            object obj = text;  // Implicit conversion (string → object)
            Console.WriteLine($"string → object: {obj}");

            // ===== 2. EXPLICIT CONVERSION (CASTING) =====
            Console.WriteLine("\n2. EXPLICIT CONVERSION (Casting - potential data loss)");
            Console.WriteLine(new string('-', 60));

            // double to int (loses decimal part)
            double pi = 3.14159;
            int intPi = (int)pi;  // Explicit cast
            Console.WriteLine($"double {pi} → int {intPi} (decimal lost!)");

            // long to int (potential overflow)
            long largeValue = 2_147_483_647L;
            int intFromLong = (int)largeValue;
            Console.WriteLine($"long {largeValue} → int {intFromLong}");

            // Try with larger value
            long tooLarge = 3_000_000_000L;
            int overflowed = (int)tooLarge;
            Console.WriteLine($"long {tooLarge} → int {overflowed} (overflow!)");

            // double to float (loses precision)
            double preciseDouble = 3.14159265358979;
            float lessPreciseFloat = (float)preciseDouble;
            Console.WriteLine($"double {preciseDouble} → float {lessPreciseFloat} (precision lost)");

            // object to string (unboxing)
            object obj2 = "Hello World";
            string str2 = (string)obj2;  // Explicit cast needed
            Console.WriteLine($"object → string: {str2}");

            // ===== 3. CONVERSION WITH THE CONVERT CLASS =====
            Console.WriteLine("\n3. CONVERSION WITH Convert CLASS");
            Console.WriteLine(new string('-', 60));

            string numberStr = "123";
            int convertedInt = Convert.ToInt32(numberStr);
            double convertedDouble = Convert.ToDouble("45.67");
            bool convertedBool = Convert.ToBoolean("true");
            DateTime convertedDate = Convert.ToDateTime("2024-01-15");

            Console.WriteLine($"Convert.ToInt32(\"123\"): {convertedInt}");
            Console.WriteLine($"Convert.ToDouble(\"45.67\"): {convertedDouble}");
            Console.WriteLine($"Convert.ToBoolean(\"true\"): {convertedBool}");
            Console.WriteLine($"Convert.ToDateTime(\"2024-01-15\"): {convertedDate:d}");

            // Rounding with Convert
            double dbl = 3.7;
            int rounded = Convert.ToInt32(dbl);  // Rounds to nearest even (banker's rounding)
            int casted = (int)dbl;                // Truncates
            Console.WriteLine($"\nRounding comparison for {dbl}:");
            Console.WriteLine($"Convert.ToInt32: {rounded} (rounds)");
            Console.WriteLine($"(int) cast: {casted} (truncates)");

            // ===== 4. PARSE AND TRYPARSE METHODS =====
            Console.WriteLine("\n4. Parse() AND TryParse() METHODS");
            Console.WriteLine(new string('-', 60));

            // Parse() - throws exception if fails
            Console.WriteLine("Parse() - throws exception on failure:");
            string validNumber = "456";
            int parsedInt = int.Parse(validNumber);
            Console.WriteLine($"int.Parse(\"{validNumber}\"): {parsedInt}");

            // TryParse() - returns bool, no exception
            Console.WriteLine("\nTryParse() - safe, returns bool:");
            string invalidInput = "abc";
            
            if (int.TryParse(invalidInput, out int tryParsedInt))
            {
                Console.WriteLine($"Success: {tryParsedInt}");
            }
            else
            {
                Console.WriteLine($"Failed to parse \"{invalidInput}\" - no exception thrown!");
            }

            // Multiple TryParse examples
            string[] testInputs = { "123", "45.67", "true", "2024-01-15", "abc" };
            
            foreach (string input in testInputs)
            {
                if (int.TryParse(input, out int intResult))
                    Console.WriteLine($"\"{input}\" → int: {intResult}");
                else if (double.TryParse(input, out double doubleResult))
                    Console.WriteLine($"\"{input}\" → double: {doubleResult}");
                else if (bool.TryParse(input, out bool boolResult))
                    Console.WriteLine($"\"{input}\" → bool: {boolResult}");
                else if (DateTime.TryParse(input, out DateTime dateResult))
                    Console.WriteLine($"\"{input}\" → date: {dateResult:d}");
                else
                    Console.WriteLine($"\"{input}\" → could not convert");
            }

            // ===== 5. HELPER METHODS (ToString, etc.) =====
            Console.WriteLine("\n5. HELPER CONVERSION METHODS");
            Console.WriteLine(new string('-', 60));

            // ToString() - everything can be converted to string
            int num = 42;
            string numString = num.ToString();
            bool flag = true;
            string flagString = flag.ToString();
            DateTime now = DateTime.Now;
            string nowString = now.ToString("yyyy-MM-dd");

            Console.WriteLine($"int {num} → string: \"{numString}\"");
            Console.WriteLine($"bool {flag} → string: \"{flagString}\"");
            Console.WriteLine($"DateTime → string: \"{nowString}\"");

            // GetType() - find out what type something is
            object[] mixed = { 42, 3.14, "hello", true, 'A' };
            foreach (object item in mixed)
            {
                Console.WriteLine($"{item} is of type {item.GetType().Name}");
            }

            // ===== 6. BOXING AND UNBOXING =====
            Console.WriteLine("\n6. BOXING AND UNBOXING");
            Console.WriteLine(new string('-', 60));

            // Boxing - value type to object
            int value = 123;
            object boxed = value;  // Boxing
            Console.WriteLine($"Boxing: int {value} → object {boxed}");

            // Unboxing - object to value type
            int unboxed = (int)boxed;  // Unboxing
            Console.WriteLine($"Unboxing: object → int {unboxed}");

            // Performance impact demonstration
            Console.WriteLine("\nPerformance impact of boxing:");
            int iterations = 1_000_000;
            
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int sum1 = 0;
            for (int i = 0; i < iterations; i++)
            {
                sum1 += i;  // No boxing
            }
            watch.Stop();
            Console.WriteLine($"Without boxing: {watch.ElapsedMilliseconds}ms");

            watch.Restart();
            object objSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                objSum = i;  // Boxing each iteration!
            }
            watch.Stop();
            Console.WriteLine($"With boxing: {watch.ElapsedMilliseconds}ms (much slower!)");

            // ===== 7. PRACTICAL CONVERSION SCENARIOS =====
            Console.WriteLine("\n7. PRACTICAL CONVERSION SCENARIOS");
            Console.WriteLine(new string('-', 60));

            // Scenario 1: User input
            Console.Write("Enter your age: ");
            string ageInput = Console.ReadLine();
            
            if (int.TryParse(ageInput, out int age))
            {
                Console.WriteLine($"You are {age} years old. Next year you'll be {age + 1}.");
            }
            else
            {
                Console.WriteLine("Invalid age entered!");
            }

            // Scenario 2: Calculator
            Console.Write("\nEnter first number: ");
            if (double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.Write("Enter second number: ");
                if (double.TryParse(Console.ReadLine(), out double num2))
                {
                    double result = num1 + num2;
                    Console.WriteLine($"{num1} + {num2} = {result}");
                }
            }

            // Scenario 3: Binary/Hex conversion
            int decimalNumber = 255;
            string binary = Convert.ToString(decimalNumber, 2);
            string hexadecimal = Convert.ToString(decimalNumber, 16);
            Console.WriteLine($"\nDecimal {decimalNumber} → Binary {binary} → Hex {hexadecimal}");

            // ===== 8. COMMON CONVERSION ERRORS =====
            Console.WriteLine("\n8. COMMON CONVERSION ERRORS (with solutions)");
            Console.WriteLine(new string('-', 60));

            // Error 1: Format exception
            Console.WriteLine("Error 1: FormatException when parsing non-numeric string");
            string badNumber = "123abc";
            Console.WriteLine($"Trying to parse \"{badNumber}\"...");
            
            try
            {
                int badParse = int.Parse(badNumber);
            }
            catch (FormatException)
            {
                Console.WriteLine($"  ✓ Caught FormatException - use TryParse() instead!");
            }

            // Error 2: Overflow exception
            Console.WriteLine("\nError 2: OverflowException when value too large");
            string hugeNumber = "9999999999";
            Console.WriteLine($"Trying to parse \"{hugeNumber}\" to int...");
            
            try
            {
                int hugeParse = int.Parse(hugeNumber);
            }
            catch (OverflowException)
            {
                Console.WriteLine($"  ✓ Caught OverflowException - use long or TryParse()!");
            }

            // Error 3: Invalid cast
            Console.WriteLine("\nError 3: InvalidCastException");
            object wrong = 123;
            Console.WriteLine($"Trying to cast object containing int to string...");
            
            try
            {
                string wrongCast = (string)wrong;
            }
            catch (InvalidCastException)
            {
                Console.WriteLine($"  ✓ Caught InvalidCastException - check types before casting!");
                Console.WriteLine($"  Correct way: string str = wrong.ToString();");
            }

            // ===== 9. CONVERSION BEST PRACTICES =====
            Console.WriteLine("\n9. CONVERSION BEST PRACTICES");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine("✓ Use implicit conversion when possible (no data loss)");
            Console.WriteLine("✓ Use explicit cast when you understand the risks");
            Console.WriteLine("✓ Use Convert class for rounding and type conversions");
            Console.WriteLine("✓ ALWAYS use TryParse() for user input");
            Console.WriteLine("✓ Use ToString() to convert anything to string");
            Console.WriteLine("✓ Check types with 'is' or 'as' before casting");

            // Example of safe casting
            object unknown = "Hello";
            if (unknown is string safeString)
            {
                Console.WriteLine($"\nSafe cast with 'is': {safeString}");
            }

            // As operator (for reference types)
            string asString = unknown as string;
            if (asString != null)
            {
                Console.WriteLine($"Safe cast with 'as': {asString}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}