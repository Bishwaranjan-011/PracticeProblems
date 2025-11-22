using System;
using System.Diagnostics;

namespace ConsoleApp4
{
    internal class ThreadDemo
    {
        public static void IncrementCounter1()
        {
            long Count = 0;
            for(long i = 0; i <= 10000000; i++)
            {
                Count ++;
            }
            Console.WriteLine("IncrementCounter1: " + Count);
        }
        public static void IncrementCounter2()
        {
            long Count = 0;
            for (long i = 0; i <= 10000000; i++)
            {
                Count++;
            }
            Console.WriteLine("IncrementCounter2: " + Count);
        }
        static void Main()
        {
            Thread t1 = new Thread(IncrementCounter1);
            Thread t2 = new Thread(IncrementCounter2);
           
            Stopwatch sw = new Stopwatch();
            Stopwatch sw2 = new Stopwatch();

            sw.Start();
            t1.Start();
            t2.Start();
            sw.Stop();
            t1.Join(); t2.Join();

            sw2.Start();
            IncrementCounter1();
            IncrementCounter2();
            sw2.Stop();

            Console.WriteLine(sw.ElapsedMilliseconds);
            Console.WriteLine(sw2.ElapsedMilliseconds);
        }
    }
}
