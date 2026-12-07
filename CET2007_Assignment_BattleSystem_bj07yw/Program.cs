using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherStation;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Logger logger = Logger.GetInstance();
            //string filePath = "readings.json";

            bool Active = true;
            int Input;

            List<Character> Units = new List<Character>();
            Units.Add(new Character(1, "Chuck", "Knight", 30, 15, 10));
            Units.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));
            Units.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            BattleSystem battleSystem = new BattleSystem(Units);
            CharacterSearch charSearcher = new CharacterSearch(Units);
            CharacterSort charSorter = new CharacterSort(Units);
            CharacterInformation charInfo = new CharacterInformation(Units);

            logger.Log("Game Started");

            while (Active)
            {
                try
                {
                    Console.WriteLine("Select an action:");
                    Console.WriteLine("[1] - Start a battle");
                    Console.WriteLine("[2] - Search a character");
                    Console.WriteLine("[3] - Sort characters");
                    Console.WriteLine("[4] - View available characters");
                    Console.WriteLine("[5] - Quit");

                    Input = Convert.ToInt16(Console.ReadLine());

                    if (Input == 1) // Battle
                    {
                        battleSystem.BattleStart(Units);
                    }
                    else if (Input == 2) // Search
                        charSearcher.Search(Units);
                    else if (Input == 3) // Sort
                        Units = charSorter.Sort(Units);
                    else if (Input == 4) // Info
                    {
                        charInfo.Info(Units);
                    }
                    else if (Input == 5)
                    {
                        Console.WriteLine("Exiting Game...");
                        Active = false;
                    }
                    else
                        Console.WriteLine("Input not recognised, please enter a value 1-5"); // Add a loop back to the prompt
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input, please enter a value 1-5");
                }
            }
        }
    }
}
