namespace ConsoleApp4
{
    internal class MulThread4
    {
        static void Test1()
        {
            Console.WriteLine("Thread 1 is Starting.");
            for(int i = 0; i < 50; i++)
            {
                Console.WriteLine("Test1: " +i);
            }
            Thread.Sleep(5000); 
            Console.WriteLine("Thread 1 Exiting.");
        }
        static void Test2()
        {
            Console.WriteLine("Thread 2 is Starting.");
            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine("Test2: " + i);
            }
            Console.WriteLine("Thread 2 Exiting.");
        }
        static void Test3()
        {
            Console.WriteLine("Thread 3 is Starting.");
            for (int i = 0; i < 50; i++)
            {
                Console.WriteLine("Test3: " + i);
            }
            Console.WriteLine("Thread 3 Exiting.");
        }

        static void Main()
        {
            Console.WriteLine("Main Thread starting.");
            Thread T1 = new Thread(Test1);
            Thread T2 = new Thread(Test2);
            Thread T3 = new Thread(Test3);
            T1.Start(); T2.Start(); T3.Start();
            //Main Thread will alwayes exit in Last.
            T1.Join(3000); T2.Join(); T3.Join();
            Console.WriteLine("Main Thread Exiting.");
        }
    }
}
