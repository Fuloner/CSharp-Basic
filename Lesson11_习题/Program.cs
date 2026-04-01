namespace Lesson11_习题
{
    internal class Program
    {

        static void PrintN(int n)
        {
            if (n > 10)
            {
                return;
            }
            Console.WriteLine(n);
            PrintN(n + 1);
        }

        static int Factorial(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            else
            {
                return n * Factorial(n - 1);
            }
        }

        static int Factorial2(int n)
        {
            if (n == 10)
            {
                return 10 + 1;
            }
            else if (n == 1)
            {
                return n * Factorial2(n + 1);
            }
            else
            {
                return n * Factorial2(n + 1) + 1;
            }
        }

        static float Half(int n, float l)
        {
            if (n == 10)
            {
                return l;
            }
            else
            {
                return Half(n + 1, l / 2);
            }
        }

        static bool PrintN2(int num)
        {
            Console.WriteLine(num);
            return num == 200 || PrintN2(num+1);
        }
        static void Main(string[] args)
        {
            //1
            PrintN(0);
            
            //2
            Console.WriteLine(Factorial(10));

            //3
            Console.WriteLine(Factorial2(1));

            //4
            Console.WriteLine(Half(0, 100.0f));

            //5
            PrintN2(0);
        }
    }
}
