namespace ConsoleApp4
{

    class ExNull
    {
        static void Main()
        {
            string message = null; // message is not initialized with any object

            try
            {
                // This line will throw a NullReferenceException
                Console.WriteLine(message.ToUpper());
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine("A NullReferenceException occurred!");
                Console.WriteLine("Details: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block executed — cleaning up resources if any.");
            }

            Console.WriteLine("Program continues after exception handling.");
        }
    }
}
