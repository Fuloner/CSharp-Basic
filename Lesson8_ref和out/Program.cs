namespace Lesson8_ref和out
{
    internal class Program
    {

        #region 学习ref和out的原因
        //他们可以解决 在函数内部改变外部传入的内容 里面变了 外面也要变

        static void ChangeValue(int value)
        {
            value = 3;
        }

        static void ChangeArrayValue(int[] value)
        {
            value[0] = 3;
        }

        static void ChangeArray(int[] value)
        {
            //重新申明了一个 数组
            value = new int[] { 1, 2, 3 };
        }
        #endregion

        #region ref和out的使用
        //函数参数的修饰符
        //当传入的值类型参数在内部修改时 或者引用类型参数在内部重新申明时
        //外部的值会发生变化

        //out传入的变量必须在内部赋值 ref不用

        //ref
        static void ChangeValueRef(ref int value)
        {
            value = 3;//注释后不报错
        }

        static void ChangeArrayRef(ref int[] value)
        {
            value = new int[] { 1, 2, 3 };
        }

        //out
        static void ChangeValueOut(out int value)
        {
            value = 3;//注释后报错
        }

        static void ChangeArrayOut(out int[] value)
        {
            value = new int[] { 1, 2, 3 };
        }

        #endregion

        #region ref和out的区别
        //1.ref传入的变量必须初始化 out不用
        //2.out传入的变量必须在内部赋值 ref不用

        //ref传入的变量必须初始化 但是在内部 可改可不改
        //out传入的变量不用初始化 但是在内部 必须修改该值
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("ref和out");

            //test
            //ref传入的变量必须初始化 out不用
            //int t;
            //ChangeValueRef(ref t);//报错
            //ChangeValueOut(out t);//不报错

            int a = 1;
            ChangeValue(a);
            Console.WriteLine(a);//1

            ChangeValueRef(ref a);
            Console.WriteLine(a);//3

            int[] arr = new int[3] { 1, 2, 3 };
            ChangeArrayValue(arr);
            Console.WriteLine(arr[0]);//3

            ChangeArray(arr);
            Console.WriteLine(arr[0]);//3

            ChangeArrayRef(ref arr);
            Console.WriteLine(arr[0]);//1

            int a2 = 1;
            int[] arr2 = new int[3] { 3, 2, 3 };

            ChangeValueOut(out a2);
            Console.WriteLine(a2);

            ChangeArrayOut(out arr2);
            Console.WriteLine(arr2[0]);

        }
    }
}
