using MiniRpg.Entity;
using System;

namespace MiniRpg.DataFlow
{
    internal class BattleManager
    {
        internal BattleManager(Character player)
        {
            this.player = player;
        }

        internal Character player;         
        internal Monster monster = Monster.CreateMonster();
        public void Encounter()
        {

            Console.WriteLine("A {0} has appeared!", monster.Name);
            Console.WriteLine($"Entering the Battle");
            Console.WriteLine("Do you want to fight? (Y/N)");
            string input = Console.ReadLine()?.Trim().ToUpper() ?? "";
            if (input == "Y")
            {                
                BattleStart();
            }
            else
            {
                int rng = new Random().Next(1, 51);
                if (rng <= 25)
                {
                    Console.WriteLine("Flee is failed, Attack");
                    BattleStart();
                } 
                else
                {
                    Console.WriteLine("Flee success. continuing...");
                }
                
            }
        }
        internal void BattleStart()
        {
            bool isDead = false;
            while (isDead != true)
            {
                Console.Clear();
                Character.ShowStatus(player);
                PlayerTurn();
                if (isFlee() == true)
                {
                    Console.WriteLine("You successfully escaped the battle!");
                    isDead = true;
                }
                if (monster.CurrentHp <= 0)
                {
                    Console.WriteLine("You Win!");
                    isDead = true;
                    
                }                
                MonsterTurn();
                if (player.CurrentHp <= 0)
                {
                    Console.WriteLine("You Lose!");
                    isDead = true;
                }
            }
        }

        internal void Attack(Entity.Entity attacker, Entity.Entity target)
        {
            int damage = attacker.Damage;
            int randomNumber = new Random().Next(1, 11);
            if (randomNumber <= 3)
            {
                Console.WriteLine($"{attacker.Name} Tried to Attack but Missed");
            }
            else if (randomNumber <= 8)
            {
                target.CurrentHp -= damage;
                if (target.CurrentHp <= 0)
                {
                    target.CurrentHp = 0;
                }
                Console.WriteLine($"{attacker.Name} attack {target.Name} for {damage} damage");
                Console.WriteLine($"{target.CurrentHp} Hp Left");                
            }
            else
            {
                int criticalDamage = Critical(damage);
                target.CurrentHp -= criticalDamage;
                if (target.CurrentHp <= 0)
                {
                    target.CurrentHp = 0;
                }
                Console.WriteLine($"{attacker.Name} Commit a Critical Hit. dealing {criticalDamage} damage");
                Console.WriteLine($"{target.CurrentHp} Hp Left");
            }
        }
        
        internal void PlayerTurn()
        {
            Console.WriteLine("Your turn to attack");
            BattleMenu();
        }

        internal void MonsterTurn()
        {
            Console.WriteLine("Enemy turn to attack");
            Attack(monster, player);
            Console.ReadKey();
        }

        internal void BattleMenu()
        {
            
            bool hasAttacked = false;
            while (hasAttacked != true)
            {                
                Console.WriteLine("    Choose Action:    ");
                Console.WriteLine("======================");
                Console.WriteLine("1. Attack      3. Item");
                Console.WriteLine("2. Skills      4. Run ");
                Console.WriteLine("======================");
                var result = Console.ReadLine();
                switch (result)
                {
                    case "1":
                        Attack(player, monster);
                        Console.WriteLine("Press any key to end your turn");
                        Console.ReadKey();
                        hasAttacked = true;
                        break;

                    case "2":
                        break;

                    case "3":
                        break;

                    case "4":
                        if (isFlee() == true)
                        {
                            hasAttacked = true;
                        }
                        else
                        {
                            Console.WriteLine("failed to escape!");                            
                        }
                        break;
                    default:
                        Console.WriteLine("Skipped 1 Turn");
                        hasAttacked = true;
                        break;
                }
            }
        }

        internal bool isFlee()
        {
            Random rng = new Random();
            int fleeChance = rng.Next(1, 100);
            if (fleeChance <= 50)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        internal int Critical(int damage)
        {
            int criticalDamage = damage * 2;
            return criticalDamage;
        }
    }
}

/*
BattleManager
│
├── BattleStart()
│      └── Battle Loop
│
├── PlayerTurn()
│   └── BattleMenu()
│       ├── Attack()
│       ├── Skill()
│       ├── Item()
│       └── Flee()
│
├── CheckBattleState()
│
├── MonsterTurn()
│   └── Monster Attack
│
└── CheckBattleState()
*/