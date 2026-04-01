namespace Lesson13_冒泡排序
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("冒泡排序");

            #region 排序的基本概念
            //排序是计算机内经常进行的一种操作 其目的是将一组无序的记录序列调整为有序的记录序列

            //在程序中 序列一般存储在序列当中
            //所以 排序往往是对数组进行排序
            int[] arr = new int[] { 8, 7, 1, 5, 4, 2, 6, 3, 9 };
            //把数组里面的内容变为有序的
            #endregion

            #region 冒泡排序基本原理
            //两两相邻
            //不停比较
            //不停交换
            //比较n轮
            #endregion

            #region 代码实现
            int temp = 0;
            for(int n = 0; n < arr.Length; n++)
            {
                for(int i = 0; i < arr.Length - n - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        temp = arr[i + 1];
                        arr[i + 1] = arr[i];
                        arr[i] = temp;
                    }
                }
            }

            for(int i=0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }

            //优化
            //1.确定位置的数字 不用比较了
            //2.特殊情况的优化 增加标识
            #endregion
        }
    }
}
