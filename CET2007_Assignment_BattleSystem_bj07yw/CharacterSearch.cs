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
        public string stringSearch { get; set; }
        public int intSearch { get; set; }
        public bool Matched { get; set; }

        public CharacterSearch(List<Character> units)
        {
            logger = Logger.GetInstance();
            Units = units;
        }

        public void Search(List<Character> Units)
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
                stringSearch = Console.ReadLine();
                MatchList = StringSearch(stringSearch, Units);
            }


            else if (Input == 2) // int search
            {
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Enter your search value:");
                        intSearch = Convert.ToInt16(Console.ReadLine());
                        break;
                    }
                    catch
                    {
                        Console.WriteLine("Invalid input, please enter an integer");
                    }
                }
                MatchList = IntSearch(intSearch, Units);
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

        public List<Character> StringSearch(string Search, List<Character> SearchList)
        {
            List<Character> matchList = new List<Character>();

            for (int i = 0; i < SearchList.Count(); i++) // string search
            {
                if (SearchList[i].Name == Search)
                    Matched = true;
                else if (SearchList[i].Type == Search)
                    Matched = true;

                if (Matched) // used to prevent duplicate entries
                {
                    matchList.Add(SearchList[i]);
                    Matched = false;
                }
            }
            return matchList;
        }

        public List<Character> IntSearch(int Search, List<Character> SearchList)
        {
            List<Character> matchList = new List<Character>();

            for (int i = 0; i < SearchList.Count(); i++) // int search
            {
                if (SearchList[i].ID == Search)
                    Matched = true;
                else if (SearchList[i].Health == Search)
                    Matched = true;
                else if (SearchList[i].Attack == Search)
                    Matched = true;
                else if (SearchList[i].Defence == Search)
                    Matched = true;

                if (Matched) // used to prevent duplicate entries
                {
                    matchList.Add(SearchList[i]);
                    Matched = false;
                }
            }
            return matchList;
        }
    }
}
