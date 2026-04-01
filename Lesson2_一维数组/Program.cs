namespace Lesson2_一维数组
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("一维数组");

            #region 基本概念
            //数组是存储一组相同类型数据的集合
            //数组分为 一维、二维、交错数组
            //一般情况 一维数组就简称为数组
            #endregion

            #region 数组的申明
            // 变量类型[] 数组名;//只是申明了数组 并没有明确长度
            // 变量类型可以是学过的 或者 没学过的所有变量类型
            int[] arr1;

            // 变量类型[] 数组名 = new 变量类型[数组的长度];
            int[] arr2 = new int[5]; //数组里的int值默认为0

            // 变量类型[] 数组名 = new 变量类型[数组的长度]{内容1, 内容2, 内容3,...};
            int[] arr3 = new int[5] { 1, 2, 3, 4, 5 };//长度和初始化时数组内容个数要相同

            // 变量类型[] 数组名 = new 变量类型[]{内容1, 内容2, 内容3,...};
            int[] arr4 = new int[] { 1, 2, 3 };//后面的内容决定了数组长度

            // 变量类型[] 数组名 = {内容1, 内容2, 内容3,...};
            int[] arr5 = { 1, 2, 3 };
            #endregion

            #region 数组的使用
            int[] array = { 1, 2, 3, 4, 5 };

            //1.数组的长度
            // 数组变量名.Length
            Console.WriteLine(array.Length);

            //2.获取数组中的元素
            //数组中的下标和索引 是从0开始的
            //通过下标去获得 数组中某个元素的值时 不能越界
            //数组下标范围是 0~Length-1
            Console.WriteLine(array[0]);

            //3.修改数组中的元素
            array[0] = 99;
            Console.WriteLine(array[0]);

            //4.遍历数组
            //通过循环 快速获取数组中的每一个元素
            Console.WriteLine("遍历数组");
            for(int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }

            //5.增加数组中的元素
            // 数组初始化以后 是不能直接 添加新的元素的
            Console.WriteLine("增加数组中的元素");
            int[] array2 = new int[6];
            for (int i = 0;i < array.Length; i++)
            {
                array2[i] = array[i];
            }
            array = array2;
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }

            //6.删除数组中的元素
            // 数组初始化以后 是不能直接 删除新的元素的
            Console.WriteLine("删除数组中的元素");
            int[] array3 = new int[5];
            for(int i = 0; i < array3.Length; i++)
            {
                array3[i] = array[i];
            }
            array = array3;
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }

            //7.查找数组中的元素
            Console.WriteLine("查找数组中的元素");
            for (int i = 0; i < array.Length; i++)
            {
                if(array[i] == 3)
                {
                    Console.WriteLine(i);
                    break;
                }
            }
            #endregion
        }
    }
}
