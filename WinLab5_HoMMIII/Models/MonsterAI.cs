using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinLab5_HoMMIII.ViewModels;

namespace WinLab5_HoMMIII.Models
{
    public class MonsterAI
    {
        public async void TakeTurn(Unit monster, BattleViewModel battleViewModel)
        {
            var target = FindNearestEnemy(monster, battleViewModel.BattleField);
            if (target == null) return;

            int distance = CalculateDistance(monster, target);

            if (distance == 1)
            {
                var targetUnit = battleViewModel.BattleField.GetCell(target.X, target.Y)?.Occupant;
                if (targetUnit != null)
                {
                    battleViewModel.OnAttack(targetUnit);
                    await Task.Delay(1000);
                    monster.ImageEffect = "Transparent";
                }
            }
            else
            {
                MoveTowards(monster, target, battleViewModel.BattleField);
            }
        }

        private Unit FindNearestEnemy(Unit monster, BattleField field)
        {
            Unit nearest = null;
            int minDistance = int.MaxValue;

            foreach (var cell in field.Cells)
            {
                if (cell.Occupant != null && cell.Occupant.IsAlive && cell.Occupant.BelongsToPlayer)
                {
                    int distance = CalculateDistance(monster, cell.Occupant);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearest = cell.Occupant;
                    }
                }
            }

            return nearest;
        }

        private int CalculateDistance(Unit from, Unit to)
        {
            return Math.Abs(from.X - to.X) + Math.Abs(from.Y - to.Y);
        }

        private void MoveTowards(Unit monster, Unit target, BattleField field)
        {
            int remainingMovement = monster.MovementPoints;

            while (remainingMovement > 0)
            {
                int dx = Math.Sign(target.X - monster.X);
                int dy = Math.Sign(target.Y - monster.Y);
                if (dx != 0 && TryMove(monster, dx, 0, field))
                {
                    remainingMovement--;
                }
                else if (dy != 0 && TryMove(monster, 0, dy, field))
                {
                    remainingMovement--;
                }
                else
                {
                    if (dy != 0 && TryMove(monster, 0, Math.Sign(dy), field))
                    {
                        remainingMovement--;
                    }
                    else if (dx != 0 && TryMove(monster, Math.Sign(dx), 0, field))
                    {
                        remainingMovement--;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        private bool TryMove(Unit monster, int dx, int dy, BattleField field)
        {
            var newX = monster.X + dx;
            var newY = monster.Y + dy;

            var targetCell = field.GetCell(newX, newY);
            if (targetCell != null && targetCell.Occupant == null)
            {
                field.GetCell(monster.X, monster.Y).Occupant = null; 
                targetCell.Occupant = monster; 
                monster.X = newX;
                monster.Y = newY;
                return true;
            }

            return false; 
        }
    }
}

