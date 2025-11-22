namespace ConsoleApp4
{
    public class ParentHide
    {
        public virtual void Test()
        {
            Console.WriteLine("Method Test1 from parent class");
        }
        public void Test2()
        {
            Console.WriteLine("Method Test2 from parent class");
        }
    }
    class ChildHide : ParentHide
    {
        //Overriding
        public override void Test()
        {
            Console.WriteLine("Method Test1 from child class");
        }

        //Method Hiding
        public new void Test2()
        {
            Console.WriteLine("Method Test2 from child class");
        }
        static void Main()
        {
            ParentHide p = new ParentHide();
            p.Test();
            p.Test2();

            ChildHide c = new ChildHide();
            c.Test();
            c.Test2();
        }
    }
}
