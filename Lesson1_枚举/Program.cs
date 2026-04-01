namespace Lesson1_枚举
{
    #region 基本概念
    //枚举是什么
    //它是一个被命名的整型常量的集合
    //一般用它来表示 状态 类型 等等

    //申明枚举和申明枚举变量
    //注意：申明枚举 和 申明枚举变量是 两个概念
    //申明枚举：创建一个自定义的枚举类型
    //申明枚举变量：使用申明的自定义枚举类型 创建一个枚举变量的实例

    //申明枚举语法
    //enum E_自定义枚举名
    //{
    //    自定义枚举项名, //枚举中包裹的 整型常量 第一个默认值是0 下面会一次累加
    //    自定义枚举项名1,//1
    //    自定义枚举项名2,//2
    //}

    //最后一项的,可写可不写

    //enum E_自定义枚举名
    //{
    //    自定义枚举项名 = 5, //第一个枚举项的默认值变成5了
    //    自定义枚举项名2,//6
    //    自定义枚举项名3,//7
    //    自定义枚举项名4 = 100,
    //    自定义枚举项名5,//101
    //}
    #endregion

    #region 在哪里申明枚举
    //1.namespace语句块中（常用）
    //2.class语句块中 struct语句块中
    //注意：枚举不能在函数语句块中申明

    enum E_MonsterType
    {
        Normal,//0

        Boss,//1
    }

    enum E_PlayerType
    {
        Main,
        Other,
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("枚举");

            #region 枚举的使用
            //申明枚举变量
            //自定义的枚举类型 变量名 = 默认值;（自定义的枚举类型.枚举项）
            E_PlayerType playerType = E_PlayerType.Main;

            if(playerType == E_PlayerType.Main)
            {
                Console.WriteLine("主玩家逻辑");
            }
            else if(playerType == E_PlayerType.Other)
            {
                Console.WriteLine("其他玩家逻辑");
            }

            //枚举和switch是天生一对
            E_MonsterType monsterType = E_MonsterType.Boss;
            switch(monsterType)
            {
                case E_MonsterType.Normal:
                    Console.WriteLine("普通怪物逻辑");
                    break;
                case E_MonsterType.Boss:
                    Console.WriteLine("Boss逻辑");
                    break;
                default:
                    break;
            }
            #endregion

            #region 枚举的类型转换
            //1.枚举和int的互转
            int i = (int)playerType;
            Console.WriteLine(i);
            //int转枚举
            playerType = 0;
            Console.WriteLine(playerType);
            playerType = (E_PlayerType)1;
            Console.WriteLine(playerType);

            //2.枚举和string互转
            string str = playerType.ToString();
            Console.WriteLine(str);
            //把string转成枚举
            //Parse后 第一个参数 你要转为的是哪个数据类型 第二个参数 用于转换的对应枚举项字符串
            //转换完毕后是一个通用的类型 我们需要用括号强转成我们想要的目标枚举类型
            playerType = (E_PlayerType)Enum.Parse(typeof(E_PlayerType), "Other");
            Console.WriteLine(playerType);
            #endregion

            #region 枚举的作用
            //在游戏开发中 对象很多时候 会有许多的状态 
            //比如玩家有动作状态 我们需要用一个变量或标识 来表示当前玩家处于的是哪种状态
            
            //枚举可以帮助我们 清晰地分清楚状态的含义
            #endregion
        }
    }
}
