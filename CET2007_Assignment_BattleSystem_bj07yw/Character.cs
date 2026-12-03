using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class Character
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defence { get; set; }

        public Character()
        {
            ID = 0;
            Name = string.Empty;
            Type = string.Empty;
            Health = 0;
            Attack = 0;
            Defence = 0;
        }

        public Character(int health, int attack, int defence) // enemy
        {
            Health = health;
            Attack = attack;
            Defence = defence;
        }

        public Character(int id, string name, string type, int health, int attack, int defence)
        {
            ID = id;
            Name = name;
            Type = type;
            Health = health;
            Attack = attack; 
            Defence = defence;
        }

        public override string ToString()
        {
            return "ID: " + ID + ", Name: " + Name + ", Class: " + Type + ", Health: " + Health + ", Attack: " + Attack + ", Defence: " + Defence;
        }
    }
}
