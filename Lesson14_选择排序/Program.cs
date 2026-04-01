namespace Lesson14_选择排序
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("选择排序");

            #region 选择排序的基本原理
            //新建temp
            //依次比较
            //找出极值
            //放入目标位置
            //比较n轮
            #endregion

            #region 代码实现
            int[] arr = new int[] { 8, 7, 1, 5, 4, 2, 6, 3, 9 };

            int temp = 0;
            int value;
            for (int n = 0; n < arr.Length; n++)
            {
                temp = 0;
                for (int i = 0; i < arr.Length - n; i++)
                {
                    if (arr[i] > arr[temp])
                    {
                        temp = i;
                    }
                }
                value = arr[temp];
                arr[temp] = arr[arr.Length - 1 - n];
                arr[arr.Length - 1 - n] = value;
            }

            for (int i = 0;i< arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            #endregion
        }
    }
}
