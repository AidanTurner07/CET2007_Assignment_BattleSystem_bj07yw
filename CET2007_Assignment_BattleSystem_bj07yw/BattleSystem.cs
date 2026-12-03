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

        public BattleSystem(List<Character> units)
        {
            Units = units;
        }

        public void BattleStart()
        {
            Console.WriteLine("Select a character:");
            for (int i = 1; i < Units.Count + 1; i++)
            {
                Console.WriteLine("[" + i + "]" +  Units[i].ToString()); //displays options
            }
            
        }
    }
}
