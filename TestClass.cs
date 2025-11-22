namespace ConsoleApp4
{
    public enum Days
    {
        Monday = 10, Tuesday = 66, Wednesday = 76,
        ThursDay = 99, Friday = 100
    }
    class TestClass
    {
        static void Main()
        {
            foreach (int i in Enum.GetValues(typeof(Days)))
            {
                Console.WriteLine(i + ":" + (Days)i );
            }
           // foreach (string s in Enum.GetNames(typeof(Days)))
            
            Console.ReadKey();
        }
    }
}
