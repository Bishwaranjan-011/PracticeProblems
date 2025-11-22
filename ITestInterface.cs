namespace ConsoleApp4
{
    interface ITestInterface
    {
        void Add(int a, int b);
    }
    interface ITestInterface2 : ITestInterface
    {
        void Sub(int a, int b);
    }
    class Implementation : ITestInterface2
    {
        public void Add(int a, int b)
        {
            Console.WriteLine(a+b);
        }
        public void Sub(int a, int b)
        {
            Console.WriteLine(a-b);
        }
        static void Main()
        {
            Implementation obj = new Implementation();
            obj.Add(10, 20);
            obj.Sub(30, 20);
        }
    }
}
