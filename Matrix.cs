namespace ConsoleApp4
{
    internal class Matrix : Object
    {
        int a, b, c, d;
        public Matrix(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }
        public override string ToString()
        {
            return a + " " + b + "\n" + c + " " + d + "\n";
        }
        public static Matrix operator +(Matrix obj1, Matrix obj2)
        {
            Matrix obj = new Matrix(obj1.a + obj2.a, obj1.b + obj2.b, obj1.c + obj2.c, obj1.d + obj2.d);
            return obj;
        }
        public static Matrix operator -(Matrix obj1, Matrix obj2)
        {
            Matrix obj = new Matrix(obj1.a - obj2.a, obj1.b - obj2.b, obj1.c - obj2.c, obj1.d - obj2.d);
            return obj;
        }
    }
    class TestMatrix
    {
        static void Main()
        {
            Matrix M1 = new Matrix(20,18,16,14);
            Matrix M2 = new Matrix(10,8,6,4);

            Matrix M3 = M1 + M2;
            Matrix M4 = M1 - M2;

            Console.WriteLine(M1);
            Console.WriteLine(M2);
            Console.WriteLine(M3);
            Console.WriteLine(M4);
        }
    }
}
