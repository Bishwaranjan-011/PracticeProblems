namespace ConsoleApp4
{
    internal class ExceptionDemo
    {

        static void Main()
        {
            try
            {
                Console.Write("Enter 1st number: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Enter 2nd number: ");
                int y = int.Parse(Console.ReadLine());

                if (y==1)   // To define the use of Finally Block
                {
                    return;
                }

                int z = x / y;
                Console.WriteLine("The Result is : " + z);
            }
            catch (DivideByZeroException ex1)
            {
                Console.WriteLine(ex1.Message);
            }
            catch (FormatException ex2)
            {
                Console.WriteLine(ex2.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block is executed");
            }
            Console.WriteLine("End of the Program");
            Console.ReadKey();
        }

    }
}
