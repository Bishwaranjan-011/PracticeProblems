using System;
namespace ConsoleApp4
{
    struct MyStruct
    {
        int x;
        public  MyStruct(int i)
        {
            this.x = i;
            Console.WriteLine($"Parameterized {i}");
        }
        public void show()
        {
            Console.WriteLine("Structer is called");
        }
        static void Main()
        {
            MyStruct obj;
            obj.x = 10;
            obj.show();

            MyStruct obj1 = new MyStruct();
            obj1.show();

            MyStruct obj2 = new MyStruct(30);
            //obj2.show();

        }
    }
}