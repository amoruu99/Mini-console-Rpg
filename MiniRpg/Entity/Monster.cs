using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace MiniRpg.Entity
{
    internal class Monster : Entity
    {        
        public Monster(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
        :base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
        {

        }        
        public virtual void Said()
        {
            Console.WriteLine("Rumbling Sounds heard");
        }

        public static Monster CreateMonster()
        {
            Random random = new Random();
            var monsterType = random.Next(1, 3);            
            switch (monsterType)
            {
                case 1:
                    Goblin goblin1 = new Goblin("No Name", 0, 0, 0, 0, 0, random, 0);
                    goblin1.StatusGoblin();
                    goblin1.Said();
                    return goblin1;

                case 2:
                    Orc orc1 = new Orc("No Name", 0, 0, 0, 0, 0, random, 0);
                    orc1.StatusOrc();
                    orc1.Said();
                    return orc1;

                default:
                    throw new Exception("More monster to be updated");
            }
        }        

        private class Goblin : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Kekekeke!!, new prey new prey");
            }

            public Goblin(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
                     
            }
            public Monster StatusGoblin()
            {
                Name = "Goblin Alas";
                Damage = Random.Next(25, 36);
                MaxHp = 150;
                CurrentHp = MaxHp;
                MaxMana = 20;
                CurrentMana = MaxMana;
                MaxDefense = 15;
                return new Goblin(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class Orc : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Grok Grok, did you smell something?");
            }

            public Orc(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Orc";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new Orc(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class ShadowWolfes : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Grok Grok, did you smell something?");
            }

            public ShadowWolfes(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Shadow Wolfes";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new ShadowWolfes(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class HollowTreant : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Grok Grok, did you smell something?");
            }

            public HollowTreant(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Hollow Treant";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new HollowTreant(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class Slime : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Squish, Squish");
            }

            public Slime(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Slime";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new Slime(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class Draugr : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Bow before the dead or die, intruder");
            }

            public Draugr(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Draugr";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new Draugr(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class DraugrElite : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Beg for mercy, little worm!");
            }

            public DraugrElite(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Draugr Elite";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new DraugrElite(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }

        private class Viper : Monster
        {
            public override void Said()
            {
                Console.WriteLine("Beg for mercy, little worm!");
            }

            public Viper(string name, int damage, int maxHp, int currentHp, int maxMana, int currentMana, Random random, int maxDefense)
                : base(name, damage, maxHp, currentHp, maxMana, currentMana, random, maxDefense)
            {
            }

            public Monster StatusOrc()
            {
                Name = "Char-Bramble Viper";
                Damage = Random.Next(35, 51);
                MaxHp = 300;
                CurrentHp = MaxHp;
                MaxMana = 0;
                CurrentMana = MaxMana;
                MaxDefense = 50;
                return new Viper(Name, Damage, MaxHp, CurrentHp, MaxMana, CurrentMana, Random, MaxDefense);
            }
        }
    }
        
}