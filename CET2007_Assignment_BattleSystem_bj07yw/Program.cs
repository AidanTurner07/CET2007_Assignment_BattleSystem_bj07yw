using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Character> Units = new List<Character>();
            Units.Add(new Character(1, "Chuck", "Knight", 30, 15, 10));
            Units.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));
            Units.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            BattleSystem battleSystem = new BattleSystem(Units);
            CharacterSearch charSearcher = new CharacterSearch(Units);
            CharacterSort charSorter = new CharacterSort(Units);
            CharacterInformation charInfo = new CharacterInformation(Units);

            Console.WriteLine("Select an action:");
            Console.WriteLine("[1] - Start a battle");
            Console.WriteLine("[2] - Search a character");
            Console.WriteLine("[3] - Sort characters");
            Console.WriteLine("[4] - View available characters");
            Console.WriteLine("[5] - Quit");

            int Input = Convert.ToInt16(Console.ReadLine());

            if (Input == 1)
            {
                battleSystem.Units = Units; // Loads Units again incase it got sorted
                battleSystem.BattleStart();
            }
            else if (Input == 2)
                charSearcher.Search();
            else if (Input == 3)
                Units = charSorter.Sort();
            else if (Input == 4)
            {
                charInfo.Units = Units;
                charInfo.Info();
            }
            else if (Input == 5)
                Console.WriteLine("Temp for exit system");
            else
                Console.WriteLine("Input not recognised, please enter a value 1-5"); // Add a loop back to the prompt
        }
    }
}
