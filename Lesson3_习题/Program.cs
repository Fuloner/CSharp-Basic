namespace Lesson3_习题
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            //int[,] array = new int[100, 100];
            //for(int i = 0; i < array.GetLength(0); i++)
            //{
            //    for(int j = 0; j < array.GetLength(1); j++)
            //    {
            //        array[i, j] = i * 100 + j + 1;
            //        Console.WriteLine(array[i, j]);
            //    }
            //}

            //2
            int[,] array2 = new int[4, 4];
            Random r = new Random();
            for (int i = 0; i < array2.GetLength(0); i++)
            {
                for (int j = 0; j < array2.GetLength(1); j++)
                {
                    if (i >= j)
                    {
                        array2[i, j] = r.Next(1, 101);
                    }
                }
            }

            for (int i = 0; i < array2.GetLength(0); i++)
            {
                for (int j = 0; j < array2.GetLength(1); j++)
                {
                    Console.Write(array2[i, j] + " ");
                }
                Console.WriteLine();
            }

            //3
            int[,] array3 = new int[3, 3];
            int sum = 0;
            for (int i = 0; i < array3.GetLength(0); i++)
            {
                for (int j = 0; j < array3.GetLength(1); j++)
                {
                    array3[i, j] = r.Next(1, 11);
                    if (i == j)
                    {
                        sum += array3[i, j];
                    }

                }
            }

            for (int i = 0; i < array3.GetLength(0); i++)
            {
                for (int j = 0; j < array3.GetLength(1); j++)
                {
                    Console.Write(array3[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine(sum);

            //4
            int[,] array4 = new int[5, 5];
            int max = 0;
            int p = 0;
            int q = 0;
            for (int i = 0; i < array4.GetLength(0); i++)
            {
                for (int j = 0; j < array4.GetLength(1); j++)
                {
                    array4[i, j] = r.Next(1, 501);
                    if (array4[i, j] > max)
                    {
                        max = array4[i, j];
                        p = i;
                        q = j;
                    }

                }
            }

            for (int i = 0; i < array4.GetLength(0); i++)
            {
                for (int j = 0; j < array4.GetLength(1); j++)
                {
                    Console.Write(array4[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine(max + " " + p + " " + q);

            //5
            int[,] array_0 = new int[5, 5] {{ 0,0,0,0,0},
                                            { 0,0,0,0,0},
                                            { 0,1,0,0,0},
                                            { 0,0,1,1,0},
                                            { 0,0,0,0,0}};
            int[,] array_1 = new int[5, 5];
            for (int i = 0;i < array_0.GetLength(0); i++)
            {
                for(int j = 0;j < array_0.GetLength(1); j++)
                {
                    if(array_0[i,j] == 1)
                    {
                        for(int a=0;a<array_1.GetLength(0); a++)
                        {
                            array_1[i, a] = 1;
                            array_1[a, j] = 1;
                        }
                    }
                }
            }

            for (int i = 0; i < array_1.GetLength(0); i++)
            {
                for (int j = 0; j < array_1.GetLength(1); j++)
                {
                    Console.Write(array_1[i, j] + " ");
                }
                Console.WriteLine();
            }

            //5 方法2
            int[,] array_2 = new int[5, 5] {{ 0,0,0,0,0},
                                            { 0,0,0,0,0},
                                            { 0,1,0,0,0},
                                            { 0,0,1,1,0},
                                            { 0,0,0,0,0}};
            bool[] hang = new bool[5];
            bool[] lie = new bool[5];
            for (int i = 0; i < array_1.GetLength(0); i++)
            {
                for (int j = 0; j < array_1.GetLength(1); j++)
                {
                    if (array_2[i, j] == 1)
                    {
                        hang[i] = true;
                        lie[j] = true;
                    }
                }
            }

            for (int i = 0; i < array_1.GetLength(0); i++)
            {
                for (int j = 0; j < array_1.GetLength(1); j++)
                {
                    if (hang[i] || lie[j])
                    {
                        array_2[i, j] = 1;
                    }
                }
            }

            for (int i = 0; i < array_2.GetLength(0); i++)
            {
                for (int j = 0; j < array_2.GetLength(1); j++)
                {
                    Console.Write(array_2[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
