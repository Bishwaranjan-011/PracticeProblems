namespace ConsoleApp4
{
    internal class LoadParent
    {
        public void Show()
        {
            Console.WriteLine("Parent Show Method is called.");
        }
        public virtual void Test()
        {
            Console.WriteLine("Parent Test Method is called.");
        }
    }
    class LoadChild : LoadParent
    {
        public void Show(int i)
        {
            Console.WriteLine("Child Show Method is called: " + i);
        }
        public override void Test() 
        {
            Console.WriteLine("Child Test Method is called.");
        }
        public static void Main()
        {
            LoadChild p = new LoadChild();
            p.Show();
            p.Show(10);
            p.Test();

        } 
    }
}
