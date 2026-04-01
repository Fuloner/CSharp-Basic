namespace Lesson9_变长参数和参数默认值
{
    internal class Program
    {

        #region 函数语法复习
        //1.静态关键词 static 可选 目前必写
        //2.返回类型 没有写void 可以是任意变量类型
        //3.函数名 帕斯卡命名法
        //4.参数 0~n个 前面写ref或out 用来在函数内部改变变量的值
        //5.return 返回类型是void可以不用写 如果不是void则要返回对应类型 return可以打断函数语句块逻辑 
        #endregion

        #region 变长参数关键词
        //举例 函数要求n个整数的和
        //static int Sum(int a, int b,...)

        static int Sum(params int[] nums)
        {
            int res = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                res += nums[i];
            }
            return res;
        }
        
        //变长关键字 params

        //params int[] 意味着可以传入n个int参数 n可以等于0 传入的参数存储在arr数组中

        // 注意:
        //1.params关键字后面必为数组
        //2.数组的类型可以是任意类型

        //3.函数参数可以有 别的参数 和 params修饰的参数
        //4.函数参数中最多只能出现一个params关键字 并且一定是在最后一组参数 前面可以有n个其他参数

        static void Eat(string name,params string[] things)
        {
            for (int i = 0; i < things.Length; i++)
            {
                Console.WriteLine("{0}吃{1}",name,things[i]);
            }
        }
        #endregion

        #region 参数默认值
        //有参数默认值的参数 一般成为可选参数
        //作用是 当调用函数时可以不传入参数 不传就会使用默认值作为参数的值

        static void Speak(string str = "我没什么话可说")
        {
            Console.WriteLine(str);
        }

        //注意:
        //1.支持多参数默认值 每个参数都可以有默认值
        //2.如果要混用 可选参数 必须写在 普通参数后面
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("变长参数和参数默认值");

            Console.WriteLine(Sum(1, 2, 3, 4, 5));

            Eat("Pyt", "冰淇淋", "汉堡包", "火锅");

            Speak("1");
        }
    }
}
