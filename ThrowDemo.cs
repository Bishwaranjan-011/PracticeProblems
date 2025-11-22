namespace ConsoleApp4
{
    public class DivideByOddNoException : ApplicationException
    {
        public override string Message
        {
            get
            {
                return "Attemped to divide by odd number";
            }
        }
    }
    internal class ThrowDemo
    {
        static void Main()
        {
                Console.Write("Enter 1st number: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Enter 2nd number: ");
                int y = int.Parse(Console.ReadLine());

                if (y % 2 != 0)   // To define the use of Finally Block
                {
                //throw new ApplicationException("you are trying to devided an odd number");
                throw new DivideByOddNoException();
                }

                int z = x / y;
                Console.WriteLine("The Result is : " +z);
            
            Console.WriteLine("End of the Program");
            Console.ReadKey();
        }
    }
}
