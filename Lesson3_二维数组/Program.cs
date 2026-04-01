namespace Lesson3_二维数组
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("二维数组");

            #region 基本概念
            // 二维数组是使用两个下标（索引）来确定元素的数组
            // 两个下标可以理解成 行标 和 列标
            #endregion

            #region 二维数组的申明

            //变量类型[,] 二维数组变量名;
            int[,] arr;// 申明过后 会在后面进行初始化

            //变量类型[,] 二维数组变量名 = new 变量类型[行,列];
            int[,] arr2 = new int[1, 2];

            //变量类型[,] 二维数组变量名 = new 变量类型[行,列]{{0行内容1,0行内容2,0行内容3,...},{1行内容1,1行内容2,1行内容3,...},...};
            int[,] arr3 = new int[3, 3] { { 1, 2, 3 }, 
                                          { 4, 5, 6 }, 
                                          { 7, 8, 9 } };

            //变量类型[,] 二维数组变量名 = new 变量类型[,]{{0行内容1,0行内容2,0行内容3,...},{1行内容1,1行内容2,1行内容3,...},...};
            int[,] arr4 = new int[,] { { 1, 2, 3 },
                                       { 4, 5, 6 },
                                       { 7, 8, 9 } };

            //变量类型[,] 二维数组变量名 = {{0行内容1,0行内容2,0行内容3,...},{1行内容1,1行内容2,1行内容3,...},...};
            int[,] arr5 = { { 1, 2, 3 },
                            { 4, 5, 6 },
                            { 7, 8, 9 } };

            #endregion

            #region 二维数组的使用
            int[,] array = new int[2,3] { { 1, 2, 3 },
                                          { 4, 5, 6 } };
            //1.二维数组的长度
            //我们要获取 行和列 分别是多长
            //得到行数
            Console.WriteLine(array.GetLength(0));
            //得到列数
            Console.WriteLine(array.GetLength(1));

            //2.获取二维数组中的元素
            Console.WriteLine(array[0,1]);
            Console.WriteLine(array[1,2]);

            //3.修改二维数组中的元素
            array[0, 0] = 99;
            Console.WriteLine(array[0,0]);

            //4.遍历二维数组
            for(int i = 0; i < array.GetLength(0); i++)
            {
                for(int j = 0; j < array.GetLength(1); j++)
                {
                    Console.WriteLine(array[i, j]);
                }
            }

            //5.增加数组的元素
            int[,] array2 = new int[3, 3];
            for(int i=0; i < array.GetLength(0); i++)
            {
                for(int j=0; j < array.GetLength(1); j++)
                {
                    array2[i, j] = array[i, j];
                }
            }
            array = array2;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.WriteLine(array[i, j]);
                }
            }

            //6.删除数组的元素
            int[,] array3 = new int[2, 3];
            for (int i = 0; i < array3.GetLength(0); i++)
            {
                for (int j = 0; j < array3.GetLength(1); j++)
                {
                    array3[i, j] = array[i, j];
                }
            }
            array= array3;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.WriteLine(array[i, j]);
                }
            }

            //7.查找数组的元素
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i,j] == 4)
                    {
                        Console.WriteLine(i+" "+j);
                    }
                }
            }
            #endregion
        }
    }
}
