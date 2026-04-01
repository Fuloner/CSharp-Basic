namespace Lesson10_函数重载
{
    internal class Program
    {
        #region 基本概念
        //在同意语句块(class或struct)中
        //函数名相同
        //参数的数量不同
        //或者
        //参数的数量相同 但参数的类型或顺序不同

        //作用：
        //1.命名一组功能相似的函数 减少函数名的数量 避免命名空间的污染
        //2.提升程序可读性
        #endregion

        #region 实例
        //注意：
        //1.重载和返回值类型无关 只和参数类型 个数 顺序有关
        //2.调用时 程序会自己根据传入的参数类型判断使用哪一个重载

        static int CalSum(int a, int b)
        {
            return a + b;
        }

        //参数数量不同
        static int CalSum(int a, int b, int c)
        {
            return a + b + c;
        }

        //数量相同 类型不同
        static float CalSum(float a, float b)
        {
            return a + b;
        }

        //数量相同 类型不同
        static float CalSum(int a, float b)
        {
            return a + b;
        }

        //数量相同 顺序不同
        static float CalSum(float a, int b)
        {
            return a + b;
        }

        //ref 和 out
        //ref 和 out 不能同时修饰 即 ref和out算同一种重载
        static int CalSum(ref int a, int b)
        {
            return a + b;
        }

        static int CalSum(int a,out int b)
        {
            b = 0;
            return a + b;
        }

        //变长参数算重载 可选参数不算重载

        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("函数重载");

            Console.WriteLine(CalSum(1, 2));
            Console.WriteLine(CalSum(1, 2, 3));
            Console.WriteLine(CalSum(1.1f, 2));
            Console.WriteLine(CalSum(1.1f, 2.2f));
        }
    }
}
