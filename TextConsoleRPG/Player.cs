using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextConsoleRPG
{
    internal class Player
    {
        public string Name { get; set; }
        private int hp;
        public int HP
        {
            get { return hp; }
            set
            {
                if (value < 0)
                {
                    hp = 0;
                }
                else if (value > MaxHP)
                {
                    hp = MaxHP;
                }
                else
                {
                    hp = value;
                }
            }
        }
        private int MaxHP;

        private int level;
        public int Level
        {
            get { return level; }
            set
            {
                if (value < 1)
                {
                    level = 1;
                }
                else if (value > MaxLevel)
                {
                    level = MaxLevel;
                }
                else
                {
                    level = value;
                }
            }
        }

        private int MaxLevel;

        private int exp;
        public int Exp
        {
            get { return exp; }
            set
            {
                if (value < 0)
                {
                    exp = 0;
                }
                else if (value >= MaxExp)
                {
                    LevelUp();
                }
                else
                {
                    exp = value;
                }
            }
        }
        private int MaxExp;

        public int AttackPower;
        public int DefensePower;

        public Player(string name)
        {
            Name = name;
            HP = 100;
            MaxHP = 100;
            Level = 1;
            MaxLevel = 10;
            Exp = 0;

        }
        private void LevelUp()
        {
            Exp -= MaxExp;

            Level++;
            Console.WriteLine($"축하합니다! 레벨이 상승하였습니다! / {Level - 1} -> {Level}");

            MaxExp = (int)(MaxExp * 1.5f);
            MaxHP = (int)(MaxHP * 1.5f);

            HP = MaxHP;

            AttackPower += 10;
            DefensePower += 2;
        }


    }
}
