using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinLab5_HoMMIII.Models
{
    public class Player
    {
        public string Name { get; set; } 
        public int Gold { get; private set; }
        private int _incomeGold; 
        public int Wood {  get; set; }
        private int _incomeWood; 
        public int Ore { get; set; }
        private int _incomeOre; 

        public Player(string name)
        {
            Name = name;
            Gold = 300; 
            Wood = 0; 
            Ore = 0;
            _incomeGold = 0;
            _incomeWood = 0;
            _incomeOre = 0;
        }

        public void AddGoldIncome(int amount)
        {
            _incomeGold += amount;
        }
        public void AddWoodIncome(int amount)
        {
            _incomeWood += amount;
        }

        public void AddOreIncome(int amount)
        {
            _incomeOre += amount;
        }

        public void CollectIncome()
        {
            Gold += _incomeGold;
            Wood += _incomeWood;
            Ore += _incomeOre;
        }
    }
}

