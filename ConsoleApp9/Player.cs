using System;

namespace ConsoleApp9
{
    enum PlayerRank { Novice, Adept, Expert, Master }

    public class Player
    {
        public string Name;
        public int Experience;

        public Player(string name, int exp)
        {
            Name = name;
            Experience = exp;
        }

        public PlayerRank Rank
        {
            get
            {
                if (Experience < 1000) return PlayerRank.Novice;
                if (Experience < 5000) return PlayerRank.Adept;
                if (Experience < 10000) return PlayerRank.Expert;
                return PlayerRank.Master;
            }
        }

        public void GainExperience(int amount)
        {
            Experience += amount;
        }
    }

}
