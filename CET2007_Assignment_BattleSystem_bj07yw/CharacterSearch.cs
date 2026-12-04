using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class CharacterSearch
    {
        public List<Character> Units { get; set; }
        public string SearchType { get; set; }
        public CharacterSearch(List<Character> units)
        {
            Units = units;
        }

        public void Search()
        {
            Console.WriteLine("What do you want to search by?");

            Console.WriteLine("Select an action:");
            Console.WriteLine("[1] - ID");
            Console.WriteLine("[2] - Name");
            Console.WriteLine("[3] - Class");
            Console.WriteLine("[4] - Health");
            Console.WriteLine("[5] - Attack");
            Console.WriteLine("[6] - Defence");

            int Input = Convert.ToInt16(Console.ReadLine());

            if (Input == 1)
                SearchType = "ID";
            else if (Input == 2)
                SearchType = "Name";
            else if (Input == 3)
                SearchType = "Type";
            else if (Input == 4)
                SearchType = "Health";
            else if (Input == 5)
                SearchType = "Attack";
            else if (Input == 6)
                SearchType = "Defence"; // unsure if this is necessary, depends how you would get a property out of a class



            for (int i = 0; i < Units.Count(); i++)
            {
                // if (Units[i] contains SearchItem) | consider implementation method
            }


        }
    }
}
