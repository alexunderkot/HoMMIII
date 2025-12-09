using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WinLab5_HoMMIII.Models;

namespace WinLab5_HoMMIII.Models
{
    public class BattleField 
    {
        public int Width { get; } 
        public int Height { get; } 
        public BattleCell[,] Cells { get; } 
        public ObservableCollection<BattleCell> FlattenedCells { get; }

        public BattleField(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new BattleCell[width, height];

            var flattenedList = new List<BattleCell>();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var cell = new BattleCell(x, y);
                    Cells[x, y] = cell;
                    flattenedList.Add(cell);
                }
            }

            FlattenedCells = new ObservableCollection<BattleCell>(flattenedList);
        }

        public string CheckBattleResult(BattleField field)
        {
            bool playerAlive = false;
            bool monstersAlive = false;

            foreach (var cell in field.Cells)
            {
                if (cell.Occupant != null)
                {
                    if (cell.Occupant.IsAlive)
                    {
                        if (cell.Occupant.BelongsToPlayer) playerAlive = true;
                        else monstersAlive = true;
                    }
                }
            }

            if (!playerAlive) return "Monsters win!";
            if (!monstersAlive) return "Player wins!";
            return "Battle continues.";
        }

        public void UpdateCellOccupant(int x, int y, Unit occupant)
        {
            var cell = GetCell(x, y);
            if (cell != null)
            {
                cell.Occupant = occupant;
            }
        }

        public BattleCell GetCell(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return Cells[x, y];
            }
            return null;
        }

        public bool CanMoveToCell(int x, int y)
        {
            var cell = GetCell(x, y);
            return cell != null && cell.Occupant == null;
        }

        public void UpdateHealth(Unit unit)
        {
            if (unit.Health <= 0)
            {
                RemoveUnit(unit);
            }
        }

        public void RemoveUnit(Unit unit)
        {
            var cell = GetCell(unit.X, unit.Y);
            if (cell != null)
            {
                cell.Occupant = null;
            }
        }
    }

    public class BattleCell : ObservableObject
    {
        public int X { get; }
        public int Y { get; }

        private Unit _occupant;
        public Unit Occupant
        {
            get => _occupant;
            set
            {
                if (_occupant != value)
                {
                    _occupant = value;
                    OnPropertyChanged(nameof(Occupant));
                }
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
        public BattleCell(int x, int y)
        {
            X = x;
            Y = y;
            Occupant = null;
            IsSelected = false;
        }
    }
}

