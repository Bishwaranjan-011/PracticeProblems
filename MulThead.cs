namespace ConsoleApp4
{
    internal class MulThead
    {
        static void Test1()
        {
            for(int i = 1; i <= 50; i++)
            {
                Console.WriteLine("Test 1: " + i);
                if(i == 20)
                {
                    Console.WriteLine("Sleep");
                    Thread.Sleep(5000);
                    Console.WriteLine("WeakUp");
                }
            }
            Console.WriteLine("Thread 1 is Exiting.");
        }
        static void Test2()
        {
            for (int i = 1; i <= 50; i++)
            {
                Console.WriteLine("Test 2: " + i);
            }
            Console.WriteLine("Thread 2 is Exiting.");
        }
        static void Test3()
        {
            for (int i = 1; i <= 50; i++)
            {
                Console.WriteLine("Test 3: " + i);
            }
            Console.WriteLine("Thread 3 is Exiting.");
        }

        static void Main()
        {
            Thread T1 = new Thread(Test1);
            Thread T2 = new Thread(Test2);
            Thread T3 = new Thread(Test3);
            T1.Start();
            T2.Start();
            T3.Start();

            //Test1();
            //Test2();
            //Test3();

            Console.ReadKey();
        }
    }
}
