namespace ConsoleApp4
{
    internal class MulThread3
    {
        //static void Test()
        //{
        //    for(int i = 1; i <= 100; i++)
        //    {
        //        Console.WriteLine("Test: " + i);
        //    }
        //}
        static void Test(object max)
        {
            int num = Convert.ToInt32(max);
            for (int i = 1; i <= num; i++)
            {
                Console.WriteLine("Test: " + i);
            }
        }

        static void Main()
        {
            ParameterizedThreadStart obj = new
                 ParameterizedThreadStart(Test);
            //ThreadStart obj = new ThreadStart(Test);
            // ThreadStart obj = Test;
            // ThreadStart obj = delegate () { Test(); };
            // ThreadStart obj = () => Test();
            Thread T = new Thread(obj);
            T.Start(50); // not typeSafe
        }
    }
}
