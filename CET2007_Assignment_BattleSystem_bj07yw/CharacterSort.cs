using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherStation;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class CharacterSort
    {
        private Logger logger;
        public List<Character> Units { get; set; }

        public int Input { get; set; }


        public Character TempChar { get; set; }

        public CharacterSort(List<Character> units)
        {
            logger = Logger.GetInstance();
            Units = units;
        }

        public List<Character> Sort()
        {
            Input = 0;
            while(Input <= 0 || Input > 6)
            {
                try
                {
                    Console.WriteLine("What do you want to sort by?");

                    Console.WriteLine("Select an action:");
                    Console.WriteLine("[1] - ID");
                    Console.WriteLine("[2] - Name");
                    Console.WriteLine("[3] - Class");
                    Console.WriteLine("[4] - Health");
                    Console.WriteLine("[5] - Attack");
                    Console.WriteLine("[6] - Defence");

                    Input = Convert.ToInt16(Console.ReadLine());
                }
                catch(Exception)
                {
                    Console.WriteLine("Invalid input, please enter a value 1 - 6");
                }

                if (Input <= 0 || Input > 6)
                {
                    Console.WriteLine("Input out of range, please enter a value 1 - 6");
                }
            }

            // maybe make these into individual functions, clean the main Sort() function

            if (Input == 1) // ID sort
            {
                for (int i = 1; i < Units.Count(); i++)
                {
                    int key = Units[i].ID;
                    TempChar = Units[i]; // Holds the full character of the key
                    int j = i - 1;

                    while (j >= 0 && Units[j].ID > key)
                    {
                        Units[j + 1] = Units[j];
                        j--;
                    }
                    Units[j + 1] = TempChar; // Modified to work with a class
                }
            }

            else if (Input == 2) // Name Sort
            {
                for (int i = 1; i < Units.Count(); i++)
                {
                    string key = Units[i].Name;
                    TempChar = Units[i];
                    int j = i - 1;

                    while (j >= 0 && Units[j].Name.CompareTo(key) > 0) // modified to operate with a string
                    {
                        Units[j + 1].Name = Units[j].Name;
                        j--;
                    }
                    Units[j + 1] = TempChar;
                }
            }

            else if (Input == 3) // Type / Class Sort
            {
                for (int i = 1; i < Units.Count(); i++)
                {
                    string key = Units[i].Type;
                    TempChar = Units[i];
                    int j = i - 1;

                    while (j >= 0 && Units[j].Type.CompareTo(key) > 0) // modified to operate with a string
                    {
                        Units[j + 1].Type = Units[j].Type;
                        j--;
                    }
                    Units[j + 1] = TempChar;
                }
            }

            else if (Input == 4) // Health Sort
            {
                for (int i = 1; i < Units.Count(); i++)
                {
                    int key = Units[i].Health;
                    TempChar = Units[i];
                    int j = i - 1;

                    while (j >= 0 && Units[j].Health < key) // flips the comparitor to make the sorted list highest first
                    {
                        Units[j + 1].Health = Units[j].Health;
                        j--;
                    }
                    Units[j + 1] = TempChar;
                }
            }

            else if (Input == 5) // Attack Sort
            {
                for (int i = 1; i < Units.Count(); i++)
                {
                    int key = Units[i].Attack;
                    TempChar = Units[i];
                    int j = i - 1;

                    while (j >= 0 && Units[j].Attack < key)
                    {
                        Units[j + 1].Attack = Units[j].Attack;
                        j--;
                    }
                    Units[j + 1] = TempChar;
                }
            }

            else if (Input == 6) // Defence Sort
            {
                for (int i = 1; i < Units.Count(); i++)
                {
                    int key = Units[i].Defence;
                    TempChar = Units[i];
                    int j = i - 1;

                    while (j >= 0 && Units[j].Defence < key)
                    {
                        Units[j + 1].Defence = Units[j].Defence;
                        j--;
                    }
                    Units[j + 1] = TempChar;
                }
            }

            else
            {
                Console.WriteLine("Invalid input"); // Loop back
            }


            Console.WriteLine("Sorted List:");
            foreach(Character c in Units)
            {
                Console.WriteLine(c.ToString());
            }

            return Units;

        }
    }
}
