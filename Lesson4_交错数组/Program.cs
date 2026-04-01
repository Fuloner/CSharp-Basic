namespace Lesson4_交错数组
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("交错数组");

            #region 基本概念
            //交错数组 是 数组的数组 每个维度的数量可以不同

            //二维数组每行的列数相同 交错数组每行的列数可能不同
            //一般使用二维数组 很少使用交错数组
            #endregion

            #region 数组的申明

            //变量类型[][] 交错数组名;
            int[][] arr1;

            //变量类型[][] 交错数组名 = new 变量类型[行数][];
            int[][] arr2 = new int[3][];

            //变量类型[][] 交错数组名 = new 变量类型[行数][]{一维数组1,一维数组2,...};
            int[][] arr3 = new int[3][] { new int[] { 1, 2, 3 }, 
                                          new int[] { 1, 2, 3, 4 }, 
                                          new int[] { 1, 2, 3, 4, 5 } };

            //变量类型[][] 交错数组名 = new 变量类型[][]{一维数组1,一维数组2,...};
            int[][] arr4 = new int[][] { new int[] { 1, 2, 3 },
                                         new int[] { 1, 2, 3, 4 },
                                         new int[] { 1, 2, 3, 4, 5 } };

            //变量类型[][] 交错数组名 = {一维数组1,一维数组2,...};
            int[][] arr5 = { new int[] { 1, 2, 3 },
                             new int[] { 1, 2, 3, 4 },
                             new int[] { 1, 2, 3, 4, 5 } };
            #endregion

            #region 数组的使用
            int[][] array = { new int[] { 1, 2, 3 },
                              new int[] { 4, 5 } };
            //1.数组的长度
            //行
            Console.WriteLine(array.GetLength(0));
            //列
            Console.WriteLine(array[0].Length);
            Console.WriteLine(array[1].Length);

            //2.获取数组中的元素
            Console.WriteLine(array[0][1]);

            //3.修改数组中的元素
            array[0][1] = 99;

            //4.遍历交错数组
            for(int i=0; i < array.GetLength(0); i++)
            {
                for(int j = 0; j < array[i].Length; j++)
                {
                    Console.Write(array[i][j]+" ");
                }
                Console.WriteLine();
            }

            //5.增加数组中的元素
            int[][] array2 = new int[3][]{ new int[] { 0, 0, 0, 0},
                                           new int[] { 0, 0},
                                           new int[] { 0} };
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    array2[i][j] = array[i][j];
                }
            }
            array = array2;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    Console.Write(array[i][j] + " ");
                }
                Console.WriteLine();
            }

            //6.删除数组中的元素
            int[][] array3 = new int[2][]{ new int[] { 0, 0, 0},
                                           new int[] { 0, 0}};
            for (int i = 0; i < array3.GetLength(0); i++)
            {
                for (int j = 0; j < array3[i].Length; j++)
                {
                    array3[i][j] = array[i][j];
                }
            }
            array = array3;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    Console.Write(array[i][j] + " ");
                }
                Console.WriteLine();
            }

            //7.查找数组中的元素
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array[i].Length; j++)
                {
                    if(array[i][j] == 3)
                    {
                        Console.WriteLine(i + " " + j);
                    }
                }
            }
            #endregion
        }
    }
}
