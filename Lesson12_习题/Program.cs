namespace Lesson12_习题
{

    struct Student
    {
        public string name;
        public string sex;
        public int age;
        public int bj;
        public string major;

        public Student(string name, string sex, int age, int bj, string major)
        {
            this.name = name;
            this.sex = sex;
            this.age = age;
            this.bj = bj;
            this.major = major;
        }

        public void Speak()
        {
            Console.WriteLine("名字{0}，性别{1}，年龄{2}，bj{3}，专业{4}", name, sex, age, bj, major);
        }

    }

    struct Rec
    {
        public int width;
        public int height;

        public Rec(int width, int height)
        {
            this.width = width;
            this.height = height;
        }

        public void Cal()
        {
            int L = 2 * (width + height);
            int S = width * height;
            Console.WriteLine("长{0}，宽{1}，周长{2}，面积{3}", height, width, L, S); 
        }

    }

    struct Player
    {
        public string name;
        public string job;
        public string skill;

        public Player(string name, string job)
        {
            this.name = name;
            this.job = job;
            if (job == "战士")
            {
                this.skill = "冲锋";
            }
            else if(job == "猎人")
            {
                this.skill = "假死";
            }
            else if (job == "法师")
            {
                this.skill = "奥术冲击";
            }
            else
            {
                this.skill = "";
            }
        }

        public void AtkMessage()
        {
            Console.WriteLine("{0}{1}释放了{2}", job, name, skill);
        }
    }

    struct Monster
    {
        public int monsterX;
        public int monsterY;
        public int monsterHp;
        public int monsterMp;
        public int monsterAtk;
        public int monsterDef;
        public string monsterName;

        public Monster(string monsterName, int monsterAtk)
        {
            this.monsterX = 0;
            this.monsterY = 0;
            this.monsterHp = 100;
            this.monsterMp = 100;
            this.monsterDef = 10;
            this.monsterName = monsterName;
            this.monsterAtk = monsterAtk;
        }

        public void Introduction()
        {
            Console.WriteLine("怪兽名称{0},攻击力{1}", monsterName, monsterAtk);
        }

        public void MonsterAtkMessage(int outmanHp)
        {
            Console.WriteLine("小怪兽攻击了奥特曼，造成{0}点伤害，奥特曼剩余血量{1}", monsterAtk, outmanHp);
        }

        public void MonsterAtkMessage(ref Outman outman)
        {
            outman.outmanHp -= monsterAtk;
            Console.WriteLine("小怪兽攻击了奥特曼，造成{0}点伤害，奥特曼剩余血量{1}", monsterAtk, outman.outmanHp);
        }
    }

    struct Outman
    {
        public int outmanX;
        public int outmanY;
        public int outmanHp;
        public int outmanMp;
        public int outmanAtk;
        public int outmanDef;
        public string outmanName;

        public Outman(string outmanName, int outmanrAtk)
        {
            this.outmanX = 0;
            this.outmanY = 0;
            this.outmanHp = 100;
            this.outmanMp = 100;
            this.outmanDef = 10;
            this.outmanName = outmanName;
            this.outmanAtk = outmanrAtk;
        }

        public void OutmanAtkMessage(int monsterHp)
        {
            Console.WriteLine("奥特曼攻击了小怪兽，造成{0}点伤害，小怪兽剩余血量{1}",outmanAtk,monsterHp);
        }

        public void OutmanAtkMessage(ref Monster monster)
        {
            monster.monsterHp -= outmanAtk;
            Console.WriteLine("奥特曼攻击了小怪兽，造成{0}点伤害，小怪兽剩余血量{1}", outmanAtk, monster.monsterHp);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Student s1 = new Student("Pyt", "男", 20, 1, "计科");
            Student s2 = new Student("Ghj", "女", 19, 2, "医科");

            s1.Speak();
            s2.Speak();

            //2
            //private 私有的 只能在结构体内部调用
            //public 公共的 可以在结构体外部调用

            //3
            Rec r1 = new Rec(3, 4);
            r1.Cal();

            //4
            Player p1 = new Player("Pyt", "战士");
            p1.AtkMessage();

            //5

            //6
            Random r = new Random();
            Monster[] monsters = new Monster[10];
            string monsterName = "";
            int monsterAtk = 0;
            for (int i = 0;i<monsters.Length; i++)
            {
                monsterName = "小怪兽" + i;
                monsterAtk = r.Next(7, 14);
                monsters[i] = new Monster(monsterName, monsterAtk);
                monsters[i].Introduction();

            }

            //7
            Monster m1 = new Monster("小怪兽", 10);
            Outman o1 = new Outman("奥特曼", 9);
            while (true)
            {
                if(o1.outmanHp > 0)
                {
                    m1.monsterHp -= o1.outmanAtk;
                    o1.OutmanAtkMessage(m1.monsterHp);
                }
                else
                {
                    Console.WriteLine("{0}被打败了",o1.outmanName);
                    break;
                }

                if (m1.monsterHp > 0)
                {
                    o1.outmanHp -= m1.monsterAtk;
                    m1.MonsterAtkMessage(o1.outmanHp);
                }
                else
                {
                    Console.WriteLine("{0}被打败了",m1.monsterName);
                    break;
                }
            }

            Monster m2 = new Monster("小怪兽", 10);
            Outman o2 = new Outman("奥特曼", 9);
            while (true)
            {
                if (o2.outmanHp > 0)
                {
                    o2.OutmanAtkMessage(ref m2);
                }
                else
                {
                    Console.WriteLine("{0}被打败了", o2.outmanName);
                    break;
                }

                if (m2.monsterHp > 0)
                {
                    m2.MonsterAtkMessage(ref o2);
                }
                else
                {
                    Console.WriteLine("{0}被打败了", m2.monsterName);
                    break;
                }
            }
        }
    }
}
