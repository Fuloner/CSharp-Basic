namespace Lesson12_结构体
{

    #region 基本概念
    //结构体 是一种自定义变量类型 类似枚举需要自己定义
    //它是数据和函数的集合
    //在结构体中 可以申明各种变量和方法

    //作用 用来表现存在关系的数据集合 比如用结构体表现学生 动物 人类等
    #endregion

    #region 基本语法
    //1.结构体一般写在 namespace语句块中
    //2.结构体关键字struct

    //struct 自定义结构体名
    //{
    //    //第一部分
    //    //变量

    //    //第二部分
    //    //构造函数(可选)

    //    //第三部分
    //    //函数
    //}
    //注意 结构体名字 命名规范是 帕斯卡命名法

    #endregion

    #region 实例
    //表现学生数据的结构体
    struct Student
    {

        #region 访问修饰符
        //修饰结构体中变量和方法 是否能被外部使用
        //public 公共的 可以被外部访问
        //private 私有的 只能在内部使用
        //默认不写为 private
        #endregion

        //变量
        //结构体申明的变量不能直接初始化
        //变量类型 可以写任意类型 包括 结构体
        //Student s;//但是 不能是自己的结构体
        //年龄
        public int age;
        //性别
        public bool sex;
        //学号
        public int number;
        //姓名
        public string name;


        //构造函数
        #region 结构体的构造函数
        //基本概念
        //1.没有返回值
        //2.函数名必须和结构体名相同
        //3.必须有参数
        //4.如果申明了构造函数 那么必须在其中对所有变量数据初始化

        //构造函数 一般是用于在外部方便初始化的
        public Student(int age, bool sex, int number, string name)
        {
            //新的关键词 this
            //代表自己
            this.age = age;
            this.sex = sex;
            this.number = number;
            this.name = name;
        }

        //构造函数可以重载
        #endregion


        //函数
        //表现数据结构的行为

        //注意 在结构体中的方法 目前不需要加static关键字
        public void Speak()
        {
            //在函数中可以直接使用结构体内部申明的变量
            Console.WriteLine("我的名字是{0}，今年{1}岁了", name, age);
        }
        //可以根据需求写无数个
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("结构体");

            #region 结构体的使用
            //变量类型 变量名
            Student s1;
            s1.age = 10;
            s1.sex = false;
            s1.number = 1;
            s1.name = "Pyt";
            s1.Speak();

            Student s2 = new Student(18, true, 2, "Ghj");
            s2.Speak();
            #endregion
        }
    }
}
