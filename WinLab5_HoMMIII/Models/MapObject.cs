using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using WinLab5_HoMMIII.Models;

namespace WinLab5_HoMMIII.Models
{
    public interface MapObject
    {
        int X { get; set; }
        int Y { get; set; }
        bool Impassable { get; set; }
    }

    public class CapturePoint : MapObject
    {
        Random random = new Random();
        public int X { get; set; }
        public int Y { get; set; }
        public string Name { get; set; } 
        public int Income { get; set; } 
        public bool IsCaptured { get; set; } 
        public Player Owner { get; private set; } 
        public bool Impassable { get; set; }
        public string ResourceType { get; set; }

        public CapturePoint(int x, int y, string name, string resourceType)
        {
            X = x;
            Y = y;
            Name = name;
            Income = random.Next(50,500);
            ResourceType = resourceType;
            IsCaptured = false;

            if (Name == "Grass")
            {
                Impassable = false;
            }
            else if (Name == "Water" || Name == "Mountain")
            {
                Impassable = true;
            }
            else
            {
                Impassable = false;
            }
        }

        public void Capture(Player player)
        {
            if (!IsCaptured || Owner != player)
            {
                IsCaptured = true;
                Owner = player;

                switch (ResourceType)
                {
                    case "Gold":
                        player.AddGoldIncome(Income);
                        break;
                    case "Wood":
                        player.AddWoodIncome(Income);
                        break;
                    case "Ore":
                        player.AddOreIncome(Income);
                        break;
                    default:
                        break;
                }

                player.CollectIncome();
            }
        }
    }


    #region Capture Points themselves


    public class Mine : CapturePoint
    {
        public Mine(int x, int y) : base(x, y, "Mine", "Ore")
        {
        }
    }

    public class Village : CapturePoint
    {
        public Village(int x, int y) : base(x, y, "Village", "Gold")
        {
        }
    }

    public class Sawmill : CapturePoint
    {
        public Sawmill(int x, int y) : base(x, y, "Sawmill", "Wood")
        {
        }
    }

    #endregion

    public class Monster : MapObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Name { get; set; }   
        public int Strength { get; set; } 
        public bool Impassable { get; set; }

        public Monster(int x, int y, string name, int strength)
        {
            X = x;
            Y = y;
            Name = name;
            Strength = strength;
            Impassable = true;
        }
    }
}

