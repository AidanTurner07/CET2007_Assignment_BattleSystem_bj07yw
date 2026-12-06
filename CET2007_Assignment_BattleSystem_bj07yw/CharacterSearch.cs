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
        public List<Character> MatchList { get; set; }
        public string StringSearch { get; set; }
        public int IntSearch { get; set; }
        public bool Matched { get; set; }

        public CharacterSearch(List<Character> units)
        {
            Units = units;
        }

        public void Search()
        {

            Console.WriteLine("Would you like to search for a string or an integer"); // could be optimised by taking the search term as a var then checking the type received

            Console.WriteLine("Select an action:");
            Console.WriteLine("[1] - String");
            Console.WriteLine("[2] - Integer");

            int Input = Convert.ToInt16(Console.ReadLine());

            if (Input == 1) // string
            {
                Console.WriteLine("Enter your search term:");
                StringSearch = Console.ReadLine();

                for (int i = 0; i < Units.Count(); i++) // string search
                {
                    if (Units[i].Name == StringSearch)
                        Matched = true;
                    else if (Units[i].Type == StringSearch)
                        Matched = true;

                    if (Matched) // used to prevent duplicate entries
                        MatchList.Add(Units[i]);
                }

            }

            else if (Input == 2) // int
            {
                Console.WriteLine("Enter your search value:");
                IntSearch = Convert.ToInt16(Console.ReadLine());

                for (int i = 0; i < Units.Count(); i++) // int search
                {
                    if (Units[i].ID == IntSearch)
                        Matched = true;
                    else if (Units[i].Health == IntSearch)
                        Matched = true;
                    else if (Units[i].Attack == IntSearch)
                        Matched = true;
                    else if (Units[i].Defence == IntSearch)
                        Matched = true;

                    if (Matched) // used to prevent duplicate entries
                        MatchList.Add(Units[i]);
                }
            }

            else
            {
                Console.WriteLine("Invalid input");
            }


            if (MatchList.Count > 0) // Results
            {
                Console.WriteLine("Found characters:");

                foreach (var Unit in MatchList)
                {
                    Unit.ToString();
                }
            }
            else
                Console.WriteLine("No matches found");

            MatchList.Clear();


        }
    }
}
