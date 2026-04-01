namespace Lesson13_习题
{
    internal class Program
    {

        static int[] BubbleSort(int[] nums, bool isRaise)
        {
            int temp;
            for (int n = 0; n < nums.Length; n++)
            {
                for (int i = 0; i < nums.Length - 1 - n; i++)
                {
                    if (nums[i] > nums[i + 1] && isRaise)
                    {
                        temp = nums[i + 1];
                        nums[i + 1] = nums[i];
                        nums[i] = temp;
                    }

                    if (nums[i] < nums[i + 1] && !isRaise)
                    {
                        temp = nums[i + 1];
                        nums[i + 1] = nums[i];
                        nums[i] = temp;
                    }
                }
            }
            return nums;
        }

        static void Main(string[] args)
        {
            //1
            int[] arr1 = new int[20];
            Random r = new Random();
            for (int i = 0; i < arr1.Length; i++)
            {
                arr1[i] = r.Next(0,101);
            }

            int temp;
            for (int n = 0; n < arr1.Length; n++)
            {
                for (int i=0; i<arr1.Length-1-n; i++)
                {
                    if (arr1[i] > arr1[i + 1])
                    {
                        temp = arr1[i + 1];
                        arr1[i + 1] = arr1[i];
                        arr1[i] = temp;
                    }
                }
            }
            
            for (int i = 0; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }

            for (int n = 0; n < arr1.Length; n++)
            {
                for (int i = 0; i < arr1.Length - 1 - n; i++)
                {
                    if (arr1[i] < arr1[i + 1])
                    {
                        temp = arr1[i + 1];
                        arr1[i + 1] = arr1[i];
                        arr1[i] = temp;
                    }
                }
            }

            for (int i = 0; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }

            //2
            Console.WriteLine();
            int[] arr2 = new int[20];
            for (int i = 0; i < arr2.Length; i++)
            {
                arr2[i] = r.Next(0, 101);
            }

            BubbleSort(arr2,false);

            for (int i = 0; i < arr2.Length; i++)
            {
                Console.WriteLine(arr2[i]);
            }
        }
    }
}
