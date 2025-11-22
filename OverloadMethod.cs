namespace ConsoleApp4
{
    internal class OverloadMethod
    {
        public void Test()
        {
            Console.WriteLine("1st method:");
        }
        public void Test(int i)
        {
            Console.WriteLine("2nd method : " + i);
        }
        public void Test(string s)
        {
            Console.WriteLine("3rd method : " + s);
        }
        public void Test(int i, string s)
        {
            Console.WriteLine("4th method : " + i , s);
        }
        public void Test(string s, int i)
        {
            Console.WriteLine("5th method : " + s, i);
        }
        static void Main(string[] args)
        {
            OverloadMethod p = new OverloadMethod();
            p.Test();
            p.Test(12);
            p.Test("Biswa");
            p.Test(12, "Biswa");
            p.Test("Biswa", 12);
        }
    }
}
