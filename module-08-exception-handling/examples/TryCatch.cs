using System;
using System.IO;

namespace Module08.Examples
{
    class TryCatchExample
    {
        static void Main()
        {
            Console.WriteLine("=== TRY-CATCH EXAMPLES ===\n");

            // ===== 1. BASIC TRY-CATCH =====
            Console.WriteLine("1. BASIC TRY-CATCH");
            Console.WriteLine(new string('-', 50));

            try
            {
                Console.Write("Enter a number: ");
                int number = int.Parse(Console.ReadLine());
                Console.WriteLine($"You entered: {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: That's not a valid number!");
            }

            // ===== 2. MULTIPLE CATCH BLOCKS =====
            Console.WriteLine("\n2. MULTIPLE CATCH BLOCKS");
            Console.WriteLine(new string('-', 50));

            try
            {
                Console.Write("Enter numerator: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Enter denominator: ");
                int b = int.Parse(Console.ReadLine());

                int result = a / b;
                int[] numbers = new int[5];
                numbers[result] = 42;

                Console.WriteLine($"Result: {a} / {b} = {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Math Error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format Error: {ex.Message}");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Array Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }

            // ===== 3. CATCH WITH EXCEPTION OBJECT =====
            Console.WriteLine("\n3. CATCH WITH EXCEPTION OBJECT");
            Console.WriteLine(new string('-', 50));

            try
            {
                object obj = null;
                obj.ToString(); // This will throw NullReferenceException
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.WriteLine($"Source: {ex.Source}");
            }

            // ===== 4. NESTED TRY-CATCH =====
            Console.WriteLine("\n4. NESTED TRY-CATCH");
            Console.WriteLine(new string('-', 50));

            try
            {
                Console.WriteLine("Outer try block started");

                try
                {
                    Console.WriteLine("  Inner try block started");
                    Console.Write("  Enter a number: ");
                    int num = int.Parse(Console.ReadLine());
                    Console.WriteLine($"  You entered: {num}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"  Inner catch: {ex.Message}");
                }

                Console.WriteLine("Outer try block continuing...");

                // This will throw if we had an error in inner
                Console.Write("Enter another number: ");
                int another = int.Parse(Console.ReadLine());
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Outer catch: {ex.Message}");
            }

            // ===== 5. CATCHING DIFFERENT EXCEPTION TYPES =====
            Console.WriteLine("\n5. DIFFERENT EXCEPTION TYPES");
            Console.WriteLine(new string('-', 50));

            // DivideByZeroException
            try
            {
                int x = 10;
                int y = 0;
                int z = x / y;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"DivideByZero: {ex.Message}");
            }

            // NullReferenceException
            try
            {
                string str = null;
                int length = str.Length;
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"NullReference: {ex.Message}");
            }

            // IndexOutOfRangeException
            try
            {
                int[] arr = { 1, 2, 3 };
                int val = arr[5];
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"IndexOutOfRange: {ex.Message}");
            }

            // ArgumentException
            try
            {
                ProcessAge(-5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Argument Error: {ex.Message}");
            }

            // ===== 6. FILTERING EXCEPTIONS WITH WHEN =====
            Console.WriteLine("\n6. EXCEPTION FILTERS (C# 6+)");
            Console.WriteLine(new string('-', 50));

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    ProcessWithErrorCode(i);
                }
                catch (CustomAppException ex) when (ex.ErrorCode == 100)
                {
                    Console.WriteLine($"Handled error code 100: {ex.Message}");
                }
                catch (CustomAppException ex) when (ex.ErrorCode == 200)
                {
                    Console.WriteLine($"Handled error code 200: {ex.Message}");
                }
                catch (CustomAppException ex)
                {
                    Console.WriteLine($"Other app error: {ex.Message}");
                }
            }

            // ===== 7. RETHROWING EXCEPTIONS =====
            Console.WriteLine("\n7. RETHROWING EXCEPTIONS");
            Console.WriteLine(new string('-', 50));

            try
            {
                MethodThatRethrows();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught in Main: {ex.Message}");
                Console.WriteLine($"Stack Trace shows original location:");
                Console.WriteLine(ex.StackTrace);
            }

            // ===== 8. CATCH BLOCK ORDER IMPORTANCE =====
            Console.WriteLine("\n8. CATCH BLOCK ORDER (specific first, general last)");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("✓ CORRECT ORDER:");
            Console.WriteLine("  catch (DivideByZeroException ex)  // Specific first");
            Console.WriteLine("  catch (Exception ex)              // General last");

            Console.WriteLine("\n✗ WRONG ORDER (compiler error):");
            Console.WriteLine("  catch (Exception ex)  // This would catch everything!");
            Console.WriteLine("  catch (DivideByZeroException ex) // This never executes");
        }

        static void ProcessAge(int age)
        {
            if (age < 0)
                throw new ArgumentException("Age cannot be negative", nameof(age));
        }

        static void ProcessWithErrorCode(int code)
        {
            if (code == 0)
                throw new CustomAppException("Error 100 occurred", 100);
            if (code == 1)
                throw new CustomAppException("Error 200 occurred", 200);
            if (code == 2)
                throw new CustomAppException("Unknown error", 999);
        }

        static void MethodThatRethrows()
        {
            try
            {
                MethodThatThrows();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Inner method caught: {ex.Message}");
                Console.WriteLine("  Rethrowing...");
                throw; // Preserves stack trace
            }
        }

        static void MethodThatThrows()
        {
            throw new InvalidOperationException("Original error in MethodThatThrows");
        }
    }

    // Custom exception for filter demo
    public class CustomAppException : Exception
    {
        public int ErrorCode { get; }

        public CustomAppException(string message, int errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}