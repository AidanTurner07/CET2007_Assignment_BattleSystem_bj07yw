using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherStation;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class CharacterInformation
    {
        private Logger logger;
        public List<Character> Units { get; set; }
        public int Input { get; set; }
        public CharacterInformation(List<Character> units)
        {
            logger = Logger.GetInstance();
            Units = units;
        }

        public void Info(List<Character> units)
        {
            Units = units;
            while (Input <= 0 || Input > Units.Count)
            {
                try
                {
                    Console.WriteLine("Select a character:");
                    for (int i = 0; i < Units.Count; i++)
                    {
                        Console.WriteLine("[" + (i + 1) + "]" + Units[i].Name + " - " + Units[i].Type);
                    }

                    Input = Convert.ToInt16(Console.ReadLine());
                    
                }
                catch(Exception)
                {
                    Console.WriteLine("Invalid input, please enter a value 1 - " + Units.Count);
                }
                if(Input <= 0 || Input > Units.Count)
                {
                    Console.WriteLine("Input out of range, please enter a value 1 - " + Units.Count);
                }
            }

            if (Input > 0 && Input < Units.Count + 1)
            {
                Console.WriteLine(Units[Input - 1].ToString());
            }
        }
    }
}
