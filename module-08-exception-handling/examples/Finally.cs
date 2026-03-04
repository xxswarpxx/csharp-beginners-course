using System;
using System.IO;

namespace Module08.Examples
{
    class FinallyExample
    {
        static void Main()
        {
            Console.WriteLine("=== FINALLY BLOCK EXAMPLES ===\n");
            Console.WriteLine("The finally block ALWAYS executes, whether an exception occurs or not.\n");

            // ===== 1. BASIC FINALLY =====
            Console.WriteLine("1. BASIC FINALLY");
            Console.WriteLine(new string('-', 50));

            TryFinallyBasic();

            // ===== 2. FINALLY WITH EXCEPTION =====
            Console.WriteLine("\n2. FINALLY WITH EXCEPTION");
            Console.WriteLine(new string('-', 50));

            TryFinallyWithException();

            // ===== 3. FINALLY WITHOUT CATCH =====
            Console.WriteLine("\n3. FINALLY WITHOUT CATCH");
            Console.WriteLine(new string('-', 50));

            TryFinallyWithoutCatch();

            // ===== 4. MULTIPLE FINALLY BLOCKS =====
            Console.WriteLine("\n4. MULTIPLE FINALLY BLOCKS (nested)");
            Console.WriteLine(new string('-', 50));

            NestedFinally();

            // ===== 5. FINALLY FOR RESOURCE CLEANUP =====
            Console.WriteLine("\n5. FINALLY FOR RESOURCE CLEANUP");
            Console.WriteLine(new string('-', 50));

            ResourceCleanupDemo();

            // ===== 6. FINALLY WITH RETURN STATEMENT =====
            Console.WriteLine("\n6. FINALLY WITH RETURN STATEMENT");
            Console.WriteLine(new string('-', 50));

            int result = MethodWithReturnAndFinally();
            Console.WriteLine($"Method returned: {result}");

            // ===== 7. FINALLY EXECUTION ORDER =====
            Console.WriteLine("\n7. FINALLY EXECUTION ORDER");
            Console.WriteLine(new string('-', 50));

            FinallyExecutionOrder();

            // ===== 8. WHAT NOT TO DO IN FINALLY =====
            Console.WriteLine("\n8. WHAT NOT TO DO IN FINALLY");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine("❌ Don't throw exceptions in finally:");
            Console.WriteLine("   try { } finally { throw new Exception(); } // BAD!");

            Console.WriteLine("\n❌ Don't use return in finally:");
            Console.WriteLine("   try { return 42; } finally { return 0; } // Confusing!");

            Console.WriteLine("\n❌ Don't put complex logic in finally:");
            Console.WriteLine("   Keep it simple - just cleanup!");
        }

        static void TryFinallyBasic()
        {
            Console.WriteLine("Starting TryFinallyBasic...");
            
            try
            {
                Console.WriteLine("  Inside try block - doing work");
                Console.WriteLine("  Work completed successfully");
            }
            finally
            {
                Console.WriteLine("  FINALLY: This always executes");
            }

            Console.WriteLine("After try-finally (continues normally)");
        }

        static void TryFinallyWithException()
        {
            Console.WriteLine("Starting TryFinallyWithException...");

            try
            {
                Console.WriteLine("  Inside try block - about to throw");
                throw new InvalidOperationException("Something went wrong!");
                Console.WriteLine("  This line never executes");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Catch block: Caught {ex.Message}");
            }
            finally
            {
                Console.WriteLine("  FINALLY: This ALWAYS executes, even after exception");
            }

            Console.WriteLine("After try-catch-finally (continues normally)");
        }

        static void TryFinallyWithoutCatch()
        {
            Console.WriteLine("Starting TryFinallyWithoutCatch...");

            try
            {
                Console.WriteLine("  Inside try block - about to throw");
                throw new InvalidOperationException("This exception will propagate");
                Console.WriteLine("  This line never executes");
            }
            finally
            {
                Console.WriteLine("  FINALLY: This executes BEFORE the exception propagates");
            }

            // This line never executes because exception propagates
            Console.WriteLine("This line never reaches");
        }

        static void NestedFinally()
        {
            Console.WriteLine("Starting NestedFinally...");

            try
            {
                Console.WriteLine("  Outer try started");

                try
                {
                    Console.WriteLine("    Inner try started");
                    // No exception here
                    Console.WriteLine("    Inner try completed");
                }
                finally
                {
                    Console.WriteLine("    INNER finally");
                }

                Console.WriteLine("  Outer try continuing...");
                
                // This will throw
                throw new Exception("Outer exception");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Outer catch: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("  OUTER finally");
            }

            Console.WriteLine("After nested finally (continues normally)");
        }

        static void ResourceCleanupDemo()
        {
            FileStream file = null;
            StreamReader reader = null;

            try
            {
                Console.WriteLine("Opening file...");
                file = File.OpenRead("example.txt"); // This file may not exist
                
                Console.WriteLine("Reading file...");
                reader = new StreamReader(file);
                string content = reader.ReadToEnd();
                
                Console.WriteLine($"File content: {content}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Cleaning up resources...");
                
                if (reader != null)
                {
                    reader.Close();
                    Console.WriteLine("  Reader closed");
                }
                
                if (file != null)
                {
                    file.Close();
                    Console.WriteLine("  File closed");
                }
            }

            Console.WriteLine("After resource cleanup");
        }

        static int MethodWithReturnAndFinally()
        {
            Console.WriteLine("Entering MethodWithReturnAndFinally");

            try
            {
                Console.WriteLine("  Inside try - about to return");
                return 42;
            }
            finally
            {
                Console.WriteLine("  FINALLY: This executes AFTER the return value is determined");
                Console.WriteLine("  but BEFORE the method actually returns!");
            }

            // This line never executes
            Console.WriteLine("This never prints");
        }

        static void FinallyExecutionOrder()
        {
            Console.WriteLine("Demonstrating execution order with multiple exit points:");

            try
            {
                Console.WriteLine("  Try block started");
                
                if (DateTime.Now.Second % 2 == 0)
                {
                    Console.WriteLine("  Exiting via return");
                    return;
                }
                else
                {
                    Console.WriteLine("  Exiting via throw");
                    throw new Exception("Test exception");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("  Catch block executing");
            }
            finally
            {
                Console.WriteLine("  FINALLY block executes regardless of how we exit!");
            }

            Console.WriteLine("  After try-catch-finally");
        }
    }
}