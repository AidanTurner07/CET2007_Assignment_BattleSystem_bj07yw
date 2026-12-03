using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class BattleSystem
    {
        public Character Player { get; set; }
        public Character Enemy { get; set; }
        public List<Character> Units { get; set; }
        public bool Defending { get; set; }

        public BattleSystem(List<Character> units)
        {
            Units = units;
        }

        public void BattleStart() // initialises values for the battle (the player's chosen character and an enemy to fight)
        {
            Console.WriteLine("Select a character:");
            for (int i = 1; i < Units.Count + 1; i++)
            {
                Console.WriteLine("[" + i + "]" +  Units[i].ToString()); //displays options
            }

            int UnitInput = Convert.ToInt16(Console.ReadLine());

            if (UnitInput > 0 && UnitInput < Units.Count)
                Player = Units[UnitInput];
            else
                Console.WriteLine("Input out of range");

            Enemy = new Character(30, 12, 12);

            BattleTurn();
        }

        public void BattleTurn()
        {

        }

        public int Attack(int health, int attack, int defence, bool defending)
        {

            int damage = (attack / defence) * attack; // damage = attack if attack = defence, twice as much defence means half the damage, half the defence doubles the damage

            if (defending) // using a variable within the function incase the enemy gets the ability to defend later in development
                damage = damage / 2;

            if (damage <= 0)
                damage = 1;

            health = health - damage;
            return health;
        }

        public void Defend()
        {
            Defending = true;
        }
    }
}
