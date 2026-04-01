namespace Lesson7_习题
{
    internal class Program
    {

        static int CompareInt32( int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }

        static double[] CalCircle(double r)
        {
            double L = 2 * Math.PI * r;
            double S = Math.PI * r * r;
            double[] res = new double[2] { L, S };
            return res;
        }

        static float[] calArray(float[] nums)
        {
            float max = -1e10f;
            float min = 1e10f;
            float sum = 0;
            float avg = 0;
            for (int i=0; i < nums.Length; i++)
            {
                sum += nums[i];
                if (nums[i] > max)
                {
                    max = nums[i];
                }
                if (nums[i] < min)
                {
                    min = nums[i];
                }
            }
            avg = sum / nums.Length;

            float[] res = new float[4] { sum, max, min, avg };
            return res;
        }

        static bool IsPrime(int num)
        {
            for (int i = 2; i < num / 2; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static bool IsLeap(int year)
        {
            if (year%400==0 || (year % 4 == 0 && year % 100 != 0))
            {
                return true;
            }
            return false;
        }
        static void Main(string[] args)
        {
            //1
            Console.WriteLine(CompareInt32(3, 2));

            //2
            double[] ans = CalCircle(3);
            Console.WriteLine(ans[0] + " " + ans[1]);

            //3
            float[] ans2 = calArray(new float[] { 1.1f, 2.2f, 3.3f, 4.4f, 5.5f, 6.6f });
            Console.WriteLine(ans2[0] + " " + ans2[1] + " " + ans2[2] + " " + ans2[3]);

            //4
            Console.WriteLine(IsPrime(8));

            //5
            Console.WriteLine(IsLeap(1800));
        }
    }
}
