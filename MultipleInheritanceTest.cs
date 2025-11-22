namespace ConsoleApp4
{
    interface Interface1
    {
        void Test();
        void Show();
    }
    interface Interface2
    {
        void Test();
        void Show();
    }
    class MultipleInheritanceTest : Interface1, Interface2
    {
        public void Test()
        {
            Console.WriteLine("Interfaces method Implemented in Child class");
        }
        void Interface1.Show()
        {
            Console.WriteLine("Interface 1 is Implemented");
        }
        void Interface2.Show()
        {
            Console.WriteLine("Interface 2 is Implemented");
        }
        static void Main()
        {
            MultipleInheritanceTest obj = new MultipleInheritanceTest();
            obj.Test();

            Interface1 i1 = obj;
            i1.Show();
            Interface2 i2 = obj; 
            i2.Show();
        }
    }
}
