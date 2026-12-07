using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherStation;

namespace CET2007_Assignment_BattleSystem_bj07yw
{
    internal class BattleSystem
    {
        private Logger logger;
        public Character Player { get; set; }
        public Character Enemy { get; set; }
        public List<Character> Units { get; set; }
        public int TurnCounter { get; set; }
        public int Input { get; set; }
        public bool Defending { get; set; }
        public bool BattleActive { get; set; }
        public bool Acted { get; set; }

        public BattleSystem(List<Character> units)
        {
            logger = Logger.GetInstance();
        }

        public void BattleStart(List<Character> units) // initialises values for the battle (the player's chosen character and an enemy to fight)
        {
            Units = units;
            logger.Log("Battle Started");
            Player = null;
            Input = 0;


            while(Player == null)
            {
                try
                {
                    Console.WriteLine("Select a character:"); // Character selection
                    for (int i = 0; i < Units.Count; i++)
                    {
                        Console.WriteLine("[" + (i + 1) + "]" + Units[i].Name + " - " + Units[i].Type); // displays options
                    }

                    Input = Convert.ToInt16(Console.ReadLine());

                    if (Input > 0 && Input < Units.Count + 1)
                        Player = Units[Input - 1];
                    else
                        Console.WriteLine("Input out of range, please enter a value 1 to " + Units.Count); // loop to prompt again
                }
                catch(Exception)
                {
                    Console.WriteLine("Invalid input, please enter a value 1 to " + Units.Count);
                }
            }


            Enemy = new Character("Goblin", 30, 12, 12);
            BattleActive = true;
            TurnCounter = 1;

            BattleTurn();
        }

        public void BattleTurn()
        {
            while (BattleActive)
            {
                Input = 0;
                Acted = false;
                Defending = false;

                Console.WriteLine("=== Turn: " + TurnCounter + " ===");
                Console.WriteLine("Player Health: " + Player.Health + " Enemy Health: " + Enemy.Health);

                logger.Log("Turn: " + TurnCounter);
                while(Input <= 0 || Input > 5)
                {
                    try
                    {
                        Console.WriteLine("Choose your action:");
                        Console.WriteLine("[1] - Attack");
                        Console.WriteLine("[2] - Defend");
                        Console.WriteLine("[3] - Special"); // consider changing "special" to the class specific name
                        Console.WriteLine("[4] - Information");
                        Console.WriteLine("[5] - Quit");

                        Input = Convert.ToInt16(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("Invalid input, please enter a value 1 - 5");
                    }
                    if (Input <= 0 || Input > 5)
                    {
                        Console.WriteLine("Input out of range, please enter a value 1 - 5");
                    }
                }


                if (Input == 1)
                {
                    logger.Log("Player attacks");
                    Enemy.Health = Attack(Player.Attack, Enemy.Defence, Enemy.Health, false);
                }
                else if (Input == 2)
                {
                    logger.Log("Player defends");
                    Defending = Defend();
                }
                else if (Input == 3)
                {
                    logger.Log("Player uses a special");
                    Special(Player, Enemy);
                }
                else if (Input == 4)
                {
                    Info(Player, Enemy);
                }
                else if (Input == 5)
                {
                    Console.WriteLine("Exiting Battle...");
                    BattleActive = false;
                }

                else
                {
                    Console.WriteLine("Invalid input");
                }

                if (Enemy.Health <= 0)
                {
                    BattleActive = false;
                }


                if (Acted == true && BattleActive)
                {
                    Acted = false;

                    logger.Log("Enemy attacks");

                    Console.WriteLine("=== Enemy turn ===");
                    Console.WriteLine("The enemy attacks!");
                    Player.Health = Attack(Enemy.Attack, Player.Defence, Player.Health, Defending);
                    if (Player.Health <= 0)
                    {
                        BattleActive = false;
                    }
                    TurnCounter++;
                }
            }

            if (Player.Health <= 0)
            {
                Console.WriteLine("=== YOU LOSE ===");
                Console.WriteLine("Returning to main menu");
                logger.Log("Player lost");
            }
            else if (Enemy.Health <= 0)
            {
                Console.WriteLine("=== YOU WIN ===");
                Console.WriteLine("Returning to main menu");
                logger.Log("Player won");
            }
            else
            {
                logger.Log("Battle quit");
            }
        }

        public int Attack(int attack, int defence, int health, bool defending) // has input variables to work for both player and enemy attacks
        {

            int damage = (attack / defence) * attack; // damage = attack if attack = defence, double the defence means half the damage, half the defence doubles the damage

            if (defending) // using a variable within the function incase the enemy gets the ability to defend + code clarity
                damage = damage / 2;

            if (damage <= 0) // ensures at least 1 damage is dealt
                damage = 1;

            health = health - damage;
            Console.WriteLine("Dealt " + damage + " damage!");
            Acted = true;
            logger.Log(damage + " damage dealt");
            return health;
        }

        public bool Defend()
        {
            Console.WriteLine("You defend for the next attack!");
            Acted = true;
            return true;
        }

        public void Special(Character Player, Character Enemy)
        {
            if (Player.Type == "Knight")
            {
                Console.WriteLine("Shield Bash!");
                logger.Log("Shield Bash used");
                Enemy.Health = Attack(Player.Attack + 5, Enemy.Defence, Enemy.Health, false); // Shield bash, increased attack to deal more damage
            }
            else if (Player.Type == "Archer")
            {
                Console.WriteLine("Power Shot!");
                logger.Log("Power Shot used");
                Enemy.Health = Attack(Player.Attack + 5, Enemy.Defence, Enemy.Health, false); // Power shot, increased attack to deal more damage - consider changing to be unique
            }
            else if (Player.Type == "Mage")
            {
                Console.WriteLine("Cure Wounds!");
                Player.Health =+ 10; // Recovers the player's health
                Console.WriteLine("Healed 10 damage!");
                logger.Log("Cure Wounds used");
                logger.Log("Player healed 10 damage");
            }
            else
                Console.WriteLine("No valid class found");

            Acted = true;
        }

        public void Info(Character Player, Character Enemy)
        {
            Console.WriteLine("Who do you want to inspect?");
            Console.WriteLine("[1] - " + Player.Name + " (You)");
            Console.WriteLine("[2] - Enemy");

            try
            {
                int Input = Convert.ToInt16(Console.ReadLine());

                if (Input == 1)
                    Console.WriteLine(Player.ToString());
                else if (Input == 2)
                    Console.WriteLine(Enemy.ToString());
                else
                {
                    Console.WriteLine("Input not recognised, please either 1 or 2");
                    Info(Player, Enemy);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input, please enter either 1 or 2");
                Info(Player, Enemy);
            }
        }
    }
}
