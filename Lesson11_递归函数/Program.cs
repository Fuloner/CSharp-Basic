namespace Lesson11_递归函数
{
    internal class Program
    {

        #region 基本概念
        //递归函数 就是让函数自己调用自己
        static void Fun()
        {
            Fun();
        }

        //一个正确的递归函数
        //1.必须有结束调用的条件
        //2.用于条件判断的 这个条件 必须改变 能够达到停止的目的
        #endregion

        #region 实例
        //用递归函数 打印出 0到10
        static void FunN(int n)
        {
            if (n <= 10)
            {
                Console.WriteLine(n);
            }
            else
            {
                return;
            }
            FunN(n + 1);
        }
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("递归函数");

            FunN(0);
        }
    }
}
