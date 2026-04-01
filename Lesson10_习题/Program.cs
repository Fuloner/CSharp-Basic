namespace Lesson10_习题
{
    internal class Program
    {

        static int MaxNum(int a, int b)
        {
            int res = a > b ? a : b;
            return res;
        }

        static float MaxNum(float a, float b)
        {
            float res = a > b ? a : b;
            return res;
        }

        static double MaxNum(double a, double b)
        {
            double res = a > b ? a : b;
            return res;
        }

        static int MaxNum(params int[] nums)
        {
            int res = nums[1];
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > res)
                {
                    res = nums[i];
                }
            }
            return res;
        }

        static float MaxNum(params float[] nums)
        {
            float res = nums[1];
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > res)
                {
                    res = nums[i];
                }
            }
            return res;
        }

        static double MaxNum(params double[] nums)
        {
            double res = nums[1];
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > res)
                {
                    res = nums[i];
                }
            }
            return res;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            Console.WriteLine(MaxNum(1, 2, 3));
            Console.WriteLine(MaxNum(1.1f, 2.3f, 3.2f, 2.8f));
            Console.WriteLine(MaxNum(1.1, 2.3, 3.2, 2.8));
        }
    }
}
