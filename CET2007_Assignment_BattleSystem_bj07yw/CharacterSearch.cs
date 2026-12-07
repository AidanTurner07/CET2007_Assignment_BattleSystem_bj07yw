using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherStation;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class CharacterSearch
    {
        private Logger logger;
        public List<Character> Units { get; set; }
        public int Input { get; set; }
        public string StringSearch { get; set; }
        public int IntSearch { get; set; }
        public bool Matched { get; set; }

        public CharacterSearch(List<Character> units)
        {
            logger = Logger.GetInstance();
            Units = units;
        }

        public void Search()
        {
            List<Character> MatchList = new List<Character>();
            Input = 0;

            while(Input != 1 && Input != 2)
            {
                try
                {
                    Console.WriteLine("Would you like to search for a word or a number"); // could be optimised by taking the search term as a var then checking the type received

                    Console.WriteLine("Select an action:");
                    Console.WriteLine("[1] - Word");
                    Console.WriteLine("[2] - Number");

                    Input = Convert.ToInt16(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input, please enter [1] or [2]");
                }

                if(Input != 1 && Input != 2)
                {
                    Console.WriteLine("Input out of range, please enter [1] or [2]");
                }
            }


            if (Input == 1) // string search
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
                    {
                        MatchList.Add(Units[i]);
                        Matched = false;
                    }
                }

            }


            else if (Input == 2) // int search
            {
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Enter your search value:");
                        IntSearch = Convert.ToInt16(Console.ReadLine());
                        break;
                    }
                    catch
                    {
                        Console.WriteLine("Invalid input, please enter an integer");
                    }
                }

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
                    {
                        MatchList.Add(Units[i]);
                        Matched = false;
                    }
                }
            }


            if (MatchList.Count > 0) // Results
            {
                Console.WriteLine("Found characters:");

                foreach (var Unit in MatchList)
                {
                    Console.WriteLine(Unit.ToString());
                }
            }
            else
                Console.WriteLine("No matches found");

            MatchList.Clear();
        }
    }
}
