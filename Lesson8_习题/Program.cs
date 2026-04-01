namespace Lesson8_习题
{
    internal class Program
    {

        static bool CheckLoad(string account, string password, ref string wrongMessage)
        {
            if (account == "Pyt" &&  password == "123456")
            {
                return true;
            }
            else if (account != "Pyt")
            {
                wrongMessage = "用户名错误";
                return false;
            }
            else if (password != "123456")
            {
                wrongMessage = "密码错误";
                return false;
            }
            return false;
        }
        static void Main(string[] args)
        {
            //1
            //ref传入的值必须初始化 但是在内部 可以不修改
            //out出入的值可以不初始化 但是在内部 必须修改该值

            //2
            Console.WriteLine("请输入用户名");
            string account = Console.ReadLine();
            Console.WriteLine("请输入密码");
            string password = Console.ReadLine();
            string wrongMessage = "";
            bool isLoad = CheckLoad(account, password, ref wrongMessage);
            Console.WriteLine(isLoad ? "登录成功" : wrongMessage);
        }
    }
}
