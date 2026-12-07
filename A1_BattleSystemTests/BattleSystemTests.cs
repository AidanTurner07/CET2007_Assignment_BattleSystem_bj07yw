using CET2007_Assignment_BattleSystem_bj07yw;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
namespace A1_BattleSystemTests
{
    [TestClass]
    public class BattleSystemTests
    {
        [TestMethod]
        public void Attack_ReturnsExpected_Equal() // test for equal attack and defence
        {
            var BattleSystem = new BattleSystem();
            var Health = BattleSystem.Attack(10, 10, 20, false);
            Assert.AreEqual(10, Health);
        }

        [TestMethod]
        public void Attack_ReturnsExpected_Double() // test for attack being double the defence
        {
            var BattleSystem = new BattleSystem();
            var Health = BattleSystem.Attack(10, 5, 20, false);
            Assert.AreEqual(0, Health);
        }

        [TestMethod]
        public void Attack_ReturnsExpected_Half() // test for attack being half the defence
        {
            var BattleSystem = new BattleSystem();
            var Health = BattleSystem.Attack(10, 20, 20, false);
            Assert.AreEqual(15, Health);
        }

        [TestMethod]
        public void Defending_HalvesDamage() // tests that defending halves damage taken
        {
            var BattleSystem = new BattleSystem();
            var Health = BattleSystem.Attack(10, 10, 20, true);
            Assert.AreEqual(15, Health);
        }

        [TestMethod]
        public void Valid_StringSearch() // tests that matched character are expected
        {
            var Searcher = new CharacterSearch();
            List<Character> Units = new List<Character>();
            Units.Add(new Character(1, "Chuck", "Knight", 30, 15, 10));
            Units.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));
            Units.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            List<Character> Result = new List<Character>();
            Result.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            List<Character> MatchList = new List<Character>();
            MatchList = Searcher.StringSearch("Mage", Units);
            Assert.AreEqual(Result, MatchList);
        }

        [TestMethod]
        public void Invalid_StringSearch() // tests that no matching characters returns nothing
        {
            var Searcher = new CharacterSearch();
            List<Character> Units = new List<Character>();
            Units.Add(new Character(1, "Chuck", "Knight", 30, 15, 10));
            Units.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));
            Units.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            List<Character> Result = new List<Character>();

            List<Character> MatchList = new List<Character>();
            MatchList = Searcher.StringSearch("Harry", Units);

            Assert.AreEqual(Result, MatchList);
        }

        [TestMethod]
        public void Valid_IntSearch() // tests that matched character are expected
        {
            var Searcher = new CharacterSearch();
            List<Character> Units = new List<Character>();
            Units.Add(new Character(1, "Chuck", "Knight", 30, 15, 10));
            Units.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));
            Units.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            List<Character> Result = new List<Character>();
            Result.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));

            List<Character> MatchList = new List<Character>();
            MatchList = Searcher.IntSearch(18, Units);
            Assert.AreEqual(Result, MatchList);
        }

        [TestMethod]
        public void Invalid_IntSearch() // tests that no matching characters returns nothing
        {
            var Searcher = new CharacterSearch();
            List<Character> Units = new List<Character>();
            Units.Add(new Character(1, "Chuck", "Knight", 30, 15, 10));
            Units.Add(new Character(2, "Evelyn", "Archer", 20, 18, 8));
            Units.Add(new Character(3, "Jade", "Mage", 25, 12, 12));

            List<Character> Result = new List<Character>();

            List<Character> MatchList = new List<Character>();
            MatchList = Searcher.IntSearch(16, Units);
            Assert.AreEqual(Result, MatchList);
        }
    }
}
