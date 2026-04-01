namespace Lesson2_习题
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            int[] arr1 = new int[100];
            for(int i = 0; i < arr1.Length; i++)
            {
                arr1[i] = i;
            }
            for (int i = 0; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }

            //2
            int[] arrA = new int[5] { 1, 2, 3, 4, 5 };
            int[] arrB = new int[arrA.Length];
            for (int i = 0;i < arrA.Length; i++)
            {
                arrB[i] = arrA[i] * 2;
            }
            for (int i = 0; i < arrB.Length; i++)
            {
                Console.WriteLine(arrB[i]);
            }

            //3
            Random r = new Random();
            int[] arr2 = new int[10];
            for (int i = 0; i < arr2.Length; i++)
            {
                arr2[i] = r.Next(0, 101);
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.WriteLine(arr2[i]);
            }

            //4
            int min = 100, max = 0;
            int sum = 0;
            float avg = 0;
            for (int i = 0; i < arr2.Length; i++)
            {
                if (arr2[i] < min)
                {
                    min = arr2[i];
                }
                if (arr2[i] > max)
                {
                    max = arr2[i];
                }
                sum+= arr2[i];
            }
            avg = (float)sum / arr2.Length;
            Console.WriteLine("最大值{0}，最小值{1}，总和{2}，平均值{3}", max, min, sum, avg);

            //5
            int temp;
            for(int i = 0; i < arr2.Length / 2; i++)
            {
                temp = arr2[arr2.Length - 1 - i];
                arr2[arr2.Length - 1 - i] = arr2[i];
                arr2[i] = temp;
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.WriteLine(arr2[i]);
            }

            //6
            int[] arr3 = new int[10];
            for(int i = 0; i < arr3.Length; i++)
            {
                arr3[i] = r.Next(-100, 101);
            }
            for (int i = 0; i < arr3.Length; i++)
            {
                Console.WriteLine(arr3[i]);
            }

            for (int i = 0; i < arr3.Length; i++)
            {
                if(arr3[i] < 0)
                {
                    arr3[i] -= 1;
                }
                else if(arr3[i] > 0)
                {
                    arr3[i] += 1;
                }
            }
            for (int i = 0; i < arr3.Length; i++)
            {
                Console.WriteLine(arr3[i]);
            }

            //7
            //int min1 = 100, max1 = 0;
            //int sum1 = 0;
            //float avg1 = 0;
            //int[] arr4 = new int[10];
            //for(int i = 0; i < arr4.Length; i++)
            //{
            //    Console.WriteLine("请输入第{0}个同学的成绩", i + 1);
            //    arr4[i] = int.Parse(Console.ReadLine());
            //    if (arr4[i] < min1)
            //    {
            //        min1 = arr4[i];
            //    }
            //    if (arr4[i] > max1)
            //    {
            //        max1 = arr4[i];
            //    }
            //    sum1 += arr4[i];
            //}
            //avg1 = (float)sum1 / arr4.Length;
            //Console.WriteLine("最高分{0}，最低分{1}，平均分{2}", max1, min1, avg1);

            //8
            string[] array = new string[25];
            for (int i = 0; i < array.Length; i++)
            {
                if (i % 2 == 0)
                {
                    array[i] = "■";
                }
                else
                {
                    array[i] = "□";
                }
            }
            for (int i = 0;i< array.Length; i++)
            {
                Console.Write(array[i]);
                if ((i+1) % 5 == 0)
                {
                    Console.WriteLine();
                }
            }
        }
    }
}
