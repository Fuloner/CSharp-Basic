namespace Lesson9_习题
{
    internal class Program
    {
        static int[] CalSumAvg(params int[] nums)
        {
            int sum = 0;
            int avg = 0;
            for(int i = 0; i < nums.Length; i++)
            {
                sum += nums[i];
            }
            avg = sum / nums.Length;
            int[] res = { sum, avg};
            return res;
        }

        static int[] CalOddEven(params int[] nums)
        {
            int sumOdd = 0;
            int sumEven = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i]%2 == 0)
                {
                    sumEven += nums[i];
                }
                else
                {
                    sumOdd += nums[i];
                }
            }

            int[] res = { sumOdd, sumEven };
            return res;
        }
        static void Main(string[] args)
        {
            //1
            int[] ans1 = CalSumAvg(1, 2, 3, 4, 5, 6);
            Console.WriteLine(ans1[0] + " " + ans1[1]);
            //2
            int[] ans2 = CalOddEven(1, 2, 3, 4, 5, 6);
            Console.WriteLine(ans2[0] + " " + ans2[1]);
        }
    }
}
