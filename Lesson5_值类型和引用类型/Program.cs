namespace Lesson5_值类型和引用类型
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("值类型和引用类型");

            #region 变量类型的复习
            //无符号整型
            byte b = 1;
            ushort us = 1;
            uint ui = 1;
            ulong ul = 1;

            //有符号整型
            sbyte sb = 1;
            short s = 1;
            int i = 1;
            long l = 1;

            //浮点型
            float f = 1.1f;
            double d = 1.1;
            decimal de = 1.1m;

            //特殊类型
            bool bo = true;
            char c = 'A';
            string str = "strs";

            //复杂数据类型
            //enum 枚举
            //数组 一维 二维 交错

            //把以上 变量类型 分为 值类型 和 引用类型
            //引用类型 string 数组 类
            //变量类型 其他 结构体
            #endregion

            #region 值类型和引用类型的区别
            //1.使用上的区别
            //值类型
            int a = 10;

            //引用类型
            int[] arr=new int[] { 1,2,3,4,5};


            //申明a2让其等于a
            int a2 = a;
            //申明arr2让其等于arr
            int[] arr2 = arr;
            Console.WriteLine("a={0},a2={1}", a, a2);
            Console.WriteLine("arr[0]={0},arr2[0]={1}", arr[0], arr2[0]);

            a2 = 20;
            arr2[0] = 5;
            Console.WriteLine("修改了a2和arr2之后");
            Console.WriteLine("a={0},a2={1}", a, a2);
            Console.WriteLine("arr[0]={0},arr2[0]={1}", arr[0], arr2[0]);

            //值类型 在相互赋值时 把内容拷贝给了对方 它变我不变
            //引用类型 相互赋值 是让两者指向同一个值 它变我也变

            //2.为什么有以上区别
            //值类型 和 引用类型 存储在的 内存区域 是不同的 存储方式是不同的
            //索引就造成了它们在使用上的区别

            //值类型存储在 栈空间 系统分配 自动回收 小而快
            //引用类型存储在 堆空间 手动申请和释放 大而慢

            arr2 = new int[] { 99, 3, 2, 1 };
            Console.WriteLine("arr[0]={0},arr2[0]={1}", arr[0], arr2[0]);
            #endregion
        }
    }
}
