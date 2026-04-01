namespace Lesson1_枚举习题
{
    enum E_QQType
    {
        Online = 1,
        Offline,
        Qme,
        Charging,
    }

    enum E_CoffeeType
    {
        Middel = 1,
        Big,
        Super,
    }

    enum E_SexType
    {
        Male,
        Female
    }

    enum E_JobType
    {
        Warrior,
        Hunter,
        Monk
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("请选择QQ状态，输入1-4之间的整数即可");
            Console.WriteLine("1.在线");
            Console.WriteLine("2.离线");
            Console.WriteLine("3.Q我");
            Console.WriteLine("4.充电");
            int input = Convert.ToInt32(Console.ReadLine());
            E_QQType qqType = (E_QQType)input;
            Console.WriteLine(qqType);

            //2
            Console.WriteLine("请选择购买的咖啡类型");
            Console.WriteLine("1.中杯");
            Console.WriteLine("2.大杯");
            Console.WriteLine("3.超大杯");
            int input2 = int.Parse(Console.ReadLine());
            E_CoffeeType coffeeType=(E_CoffeeType)input2;
            switch (coffeeType)
            {
                case E_CoffeeType.Middel:
                    Console.WriteLine("您购买了中杯咖啡，花费了35元");
                    break;
                case E_CoffeeType.Big:
                    Console.WriteLine("您购买了大杯咖啡，花费了40元");
                    break;
                case E_CoffeeType.Super:
                    Console.WriteLine("您购买了超大杯咖啡，花费了43元");
                    break;
                default:
                    break;
            }

            //3
            Console.WriteLine("请选择英雄性别 男0 女1");
            int sexInput = int.Parse(Console.ReadLine());
            Console.WriteLine("请选择英雄职业 战士0 猎人1 法师2");
            int jobInput = int.Parse(Console.ReadLine());
            E_SexType sexType = (E_SexType)sexInput;
            E_JobType jobType = (E_JobType)jobInput;
            int Atk = 0;
            int Def = 0;
            string heroType="";
            string skill="";
            switch (sexType)
            {
                case E_SexType.Male:
                    heroType += "男性";
                    Atk += 50;
                    Def += 100;
                    break;
                case E_SexType.Female:
                    heroType += "女性";
                    Atk += 150;
                    Def += 20;
                    break;
                default:
                    break;
            }
            switch (jobType)
            {
                case E_JobType.Warrior:
                    heroType += "战士";
                    Atk += 20;
                    Def += 100;
                    skill = "冲锋";
                    break;
                case E_JobType.Hunter:
                    heroType += "猎人";
                    Atk += 120;
                    Def += 30;
                    skill = "假死";
                    break;
                case E_JobType.Monk:
                    heroType += "法师";
                    Atk += 200;
                    Def += 20;
                    skill = "奥术冲击";
                    break;
                default:
                    break;
            }
            Console.WriteLine("你选择了\"{0}\"，攻击力：{1}，防御力：{2}，职业技能：{3}", heroType, Atk, Def, skill);
        }
    }
}
