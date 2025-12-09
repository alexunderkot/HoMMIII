using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WinLab5_HoMMIII.Models;

namespace WinLab5_HoMMIII.Models
{
    public class Hero : ObservableObject, MapObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Name { get; set; }
        public int Health { get; set; }
        private int _movementPoints;
        public int MaxMovementPoints { get; private set; } 
        public int Level { get; set; }
        public int Experience { get; set; }
        public List<string> Artifacts { get; set; } 
        public Army Army { get; set; } 
        public Unit HeroUnit { get; set; }
        public bool Impassable { get; set; }

        public int MovementPoints
        {
            get => _movementPoints;
            set => SetProperty(ref _movementPoints, value);
        }

        public Hero(string name, int x, int y)
        {
            Name = name;
            X = x;
            Y = y;
            Health = 100;
            MaxMovementPoints = 100;
            MovementPoints = MaxMovementPoints;
            Level = 1;
            Experience = 0;
            Artifacts = new List<string>();
            HeroUnit = new Unit(name, 1000, 40, 10000, 10, true, x, y, 10000, 10000); 
            Army = new Army();
            Impassable = true;
        }

        public void Move(GameMap map, int targetX, int targetY)
        {
            if (map.CanMoveToTile(targetX, targetY, this))
            {
                int distance = Math.Abs(X - targetX) + Math.Abs(Y - targetY);
                if (MovementPoints >= distance)
                {
                    X = targetX;
                    Y = targetY;
                    MovementPoints -= distance;
                }
            }
            else
            {
                MessageBox.Show($"Невохможно дойти до клетки ({targetX},{targetY})");
            }
        }

        public void ResetMovementPoints()
        {
            MovementPoints = MaxMovementPoints;
        }
    }

    public class Army
    {
        public List<Unit> Units { get; set; }

        public Army()
        {
            Units = new List<Unit>();
        }
    }

    public class Unit : ObservableObject, MapObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Name { get; set; }
        public int Damage { get; set; }
        public int Defense { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; private set; }
        public int Initiative { get; set; } //чем больше - тем быстрее ходит
        public bool BelongsToPlayer { get; set; }
        public bool Impassable { get; set; }
        public BattleCell CurrentTile { get; set; }
        public int Range { get; set; }
        public int MovementPoints { get; set; }
        public string UnitImage { get; set; }

        private string _imageEffect = "Transparent";
        public string ImageEffect
        {
            get => _imageEffect;
            set => SetProperty(ref _imageEffect, value);
        }

        public Unit(string name, int attack, int defense, int health, int initiative, bool belongsToPlayer, int x, int y, int range, int movementPoints)
        {
            Name = name;
            Damage = attack;
            Defense = defense;
            MaxHealth = health;
            Health = health;
            Initiative = initiative;
            BelongsToPlayer = belongsToPlayer;
            X = x;
            Y = y;
            Impassable = true;
            CurrentTile = null;
            Range = range;
            MovementPoints = movementPoints;
            BattleCell startTile = new BattleCell(x, y)
            {
                Occupant = this
            };
            CurrentTile = startTile;
        }

        public bool IsAlive => Health > 0;

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }
    }

    public class MonsterUnit : Unit
    {
        public int Strength { get; set; }

        public MonsterUnit(int x, int y, string name, int strength)
        : base(name, strength, 0, 100, 10, false, x, y, 1, 4)
        {
            Strength = strength;
            Impassable = true;
        }

    }
}


