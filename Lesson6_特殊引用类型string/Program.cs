namespace Lesson6_特殊引用类型string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("特殊引用类型string");

            #region 复习值和引用类型
            //值类型 它变我不变 存储在栈内存中
            // 无符号整型 有符号整型 浮点数 char bool 结构体

            //引用类型 它变我也变 存储在堆内存中
            // 数组 string 类

            #endregion

            #region string的它变我不变
            string str1 = "123";
            string str2 = str1;
            //因为string是引用类型 按理说 应该是它变我也变 
            str2 = "321";
            //string非常特殊 它具备值类型的特征 它变我不变

            Console.WriteLine(str1);
            Console.WriteLine(str2);

            //string虽然方便 但是频繁改变string 重新赋值
            //会产生 内存垃圾
            //优化替代方案会在C#核心中讲解
            #endregion

            //通过断点调试 在内存窗口中查看内存信息
        }
    }
}
