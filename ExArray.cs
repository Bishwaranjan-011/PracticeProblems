namespace ConsoleApp4
{
    internal class ExArray
    {
        public int[] arr = { 1, 2, 3, 4 };
        
        public void DisplayArea()
        {
            for (int i = 0; i <= arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
        }
        

        static void Main()
        {
            ExArray Ex = new ExArray();
            try
            {
                Ex.DisplayArea();
            }
            catch (IndexOutOfRangeException ex1)
            {
               Console.WriteLine(ex1.Message);
            }
            finally
            {
                Console.WriteLine("End of Execution");
            }
        }
    }
}
