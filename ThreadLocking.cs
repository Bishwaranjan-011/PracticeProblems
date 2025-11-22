namespace ConsoleApp4
{
    internal class ThreadLocking
    {
        public void Display()
        {
            lock (this)
            {
                Console.Write("CS is an ");
                Thread.Sleep(5000);
                Console.WriteLine("Object Oriented Lang.");
            }
        }
        static void Main()
        {
            ThreadLocking t = new ThreadLocking();
            Thread t1 = new Thread(t.Display);
            Thread t2 = new Thread(t.Display);
            Thread t3 = new Thread(t.Display);
            t1.Start(); t2.Start(); t3.Start();

        }
    }
}
