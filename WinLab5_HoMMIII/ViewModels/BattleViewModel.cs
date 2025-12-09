using CommunityToolkit.Mvvm.ComponentModel;
using WinLab5_HoMMIII.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Threading;
using WinLab5_HoMMIII.Views;
using System.Diagnostics;
using System.Windows.Media;

namespace WinLab5_HoMMIII.ViewModels
{
    public class BattleViewModel : ObservableObject
    {
        private MainViewModel MainViewModel;
        public BattleField BattleField { get; set; }
        public IEnumerable<Unit> InitiativeOrder => GetInitiativeOrder();
        public MusicPlayer musicPlayer { get; set; }
        private MusicPlayer _attackSoundPlayer;

        public RelayCommand<BattleCell> TileClickCommand { get; }
        public RelayCommand<BattleCell> MoveUnitCommand { get; }
        public RelayCommand<Unit> AttackCommand { get; }
        public RelayCommand NextTurnCommand { get; }
        public RelayCommand EndBattleCommand { get; }
        public RelayCommand win { get; }
        public RelayCommand lose { get; }

        private Unit _selectedUnit;

        public Unit SelectedUnit
        {
            get => _selectedUnit;
            set
            {
                if (_selectedUnit != value) 
                {
                    SetProperty(ref _selectedUnit, value);
                }
            }
        }

        public Unit SelectedEnemy
        {
            get => _selectedEnemy;
            set => SetProperty(ref _selectedEnemy, value);
        }

        private bool _isInBattle;
        public bool IsInBattle
        {
            get => _isInBattle;
            set => SetProperty(ref _isInBattle, value);
        }

        private BattleCell _selectedTile;
        public BattleCell SelectedTile
        {
            get => _selectedTile;
            set => SetProperty(ref _selectedTile, value);
        }

        private Unit _selectedEnemy;
        private int _currentInitiativeIndex = 0;
        public int width;
        public int height;
        private bool isWin;
        private bool _isPerformingAttack;

        public BattleViewModel(BattleField battleField, Hero hero, Monster monster, MainViewModel mainViewModel)
        {
            musicPlayer = new MusicPlayer();
            if (SoundManager.IsSoundEnabled)
                musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/combat.mp3", "combat.mp3");

            BattleField = battleField;

            //var heroUnit = hero.HeroUnit;
            var friendlyUnit1 = new Unit("Лучник", 15, 2, 35, 5, true, 1, 1, 3, 4)
            {
                UnitImage = "pack://application:,,,/Resources/Images/archer.png",
            };
            var friendlyUnit2 = new Unit("Воин", 10, 5, 65, 7, true, 2, 2, 1, 3)
            {
                UnitImage = "pack://application:,,,/Resources/Images/knight.png",
            };

            var monsterUnit1 = new Unit("Гоблин", 35, 0, 20, 6, false, 5, 5, 1, 6)
            {
                UnitImage = "pack://application:,,,/Resources/Images/goblin.png",
            };
            var monsterUnit2 = new Unit("Орк", 50, 3, 40, 3, false, 1, 6, 1, 4)
            {
                UnitImage = "pack://application:,,,/Resources/Images/orc.png",
            };

            //battleField.GetCell(0, 0).Occupant = heroUnit;
            battleField.GetCell(1, 1).Occupant = friendlyUnit1;
            battleField.GetCell(2, 2).Occupant = friendlyUnit2;

            battleField.GetCell(5, 5).Occupant = monsterUnit1;
            battleField.GetCell(1, 6).Occupant = monsterUnit2;

            width=battleField.Width;
            height=battleField.Height;

            IsInBattle = true;
            TileClickCommand = new RelayCommand<BattleCell>(OnTileClick);
            MoveUnitCommand = new RelayCommand<BattleCell>(MoveUnitToTile);
            AttackCommand = new RelayCommand<Unit>(OnAttack);
            NextTurnCommand = new RelayCommand(OnNextTurn);
            EndBattleCommand = new RelayCommand(EndBattle);
            win = new RelayCommand(winbattle);
            lose = new RelayCommand(losebattle);

            if (InitiativeOrder.Any())
            {
                SelectedUnit = InitiativeOrder.First();
                SelectedTile = SelectedUnit.CurrentTile;
                UpdateCellSelection(SelectedTile);
            }

            MainViewModel = mainViewModel;
        }

        private void winbattle()
        { isWin = true; EndBattle(); }
        private void losebattle()
        { isWin = false; EndBattle(); }

        private async void EndBattle()
        {
            if (isWin)
            {
                MessageBox.Show("Поздравляю Вас, Милорд! Вы выйграли битву!");
                if (SoundManager.IsSoundEnabled)
                {
                    musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/win.mp3", "win.mp3");
                    await Task.Delay(7000);
                    musicPlayer.TurnOffMusic();
                    MainViewModel.musicPlayer.TurnOnMusic();
                }
                IsInBattle = false;
            }
            else 
            { 
            MessageBox.Show("Последнее, что вы видете, как ваша голова отделяется от тела...");
                if (SoundManager.IsSoundEnabled)
                {
                    musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/lost.mp3", "lost.mp3");
                    await Task.Delay(11000);
                    musicPlayer.TurnOffMusic();
                }
                ExitToMenu();
            }
        }

        private async void ExitToMenu()
        {
            MenuWindow menuWindow = new MenuWindow();
            menuWindow.Show();
            Process.Start(Application.ResourceAssembly.Location);
            await Task.Delay(500);
            Application.Current.Shutdown();
        }

        private void OnNextTurn()
        {
            if (_isPerformingAttack) return;

            if (!HasUnitsOnField(false)) //НЕ МЕНЯЙ НИЧЕГО ТУТ ДВОЙНОЕ ОТРИЦАНИЕ!
            {
                isWin = true;
                EndBattle();
            }
                if (!HasUnitsOnField(true))
            {
                isWin = false; 
                EndBattle();
            }
            _currentInitiativeIndex++;
            if (_currentInitiativeIndex >= InitiativeOrder.Count())
            {
                _currentInitiativeIndex = 0;
            }
            SelectedUnit = InitiativeOrder.ElementAt(_currentInitiativeIndex);

            if (SelectedUnit.BelongsToPlayer)
            {
               MessageBox.Show("Ваш ход!");
            }
            else
            {
                PerformMonsterTurn(SelectedUnit);
                OnNextTurn();
            }

            RefreshBattleField();
        }

        private void PerformMonsterTurn(Unit monster)
        {
            if (!monster.IsAlive) return;

            var monsterAI = new MonsterAI();
            monsterAI.TakeTurn(monster, this);
        }

        private void OnTileClick(BattleCell tile)
        {
            if (tile.Occupant != null && tile.Occupant.BelongsToPlayer)
            {
                SelectedTile = tile; 
                UpdateCellSelection(tile); 
            }

            else if (tile.Occupant != null)
            {
                SelectedTile = tile;
                SelectedEnemy = tile.Occupant;
                UpdateCellSelection(tile);
            }

            else if (tile != null)
            {
                SelectedTile = tile;
                SelectedEnemy = null;
                UpdateCellSelection(tile);
            }

            else
            {
                SelectedTile = null;
                SelectedEnemy = null;
                UpdateCellSelection(tile);
            }

            OnPropertyChanged(nameof(SelectedUnit));
            OnPropertyChanged(nameof(SelectedTile)); 
        }

        private void RefreshBattleField()
        {
            foreach (var cell in BattleField.FlattenedCells)
            {
                if (cell.Occupant != null)
                {
                    cell.Occupant.CurrentTile = cell;
                }
                cell.IsSelected = false;
            }

            OnPropertyChanged(nameof(BattleField));
            OnPropertyChanged(nameof(InitiativeOrder));
            OnPropertyChanged(nameof(SelectedUnit));
            OnPropertyChanged(nameof(SelectedTile));
            OnPropertyChanged(nameof(SelectedEnemy));
        }


        private void UpdateCellSelection(BattleCell selectedTile)
        {
            foreach (var cell in BattleField.FlattenedCells)
            {
                cell.IsSelected = (cell == selectedTile); 
            }

            OnPropertyChanged(nameof(BattleField)); 
        }

        private int GetDistance(BattleCell tile1, BattleCell tile2)
        {
            return Math.Abs(tile1.X - tile2.X) + Math.Abs(tile1.Y - tile2.Y);
        }

        public void OnAttack(Unit targetUnit)
        {
            if (targetUnit != null && CanAttackTarget(targetUnit))
            {
                PerformAttack(targetUnit);
            }
        }

        private bool CanAttackTarget(Unit targetUnit)
        {
            return GetDistance(SelectedUnit.CurrentTile, targetUnit.CurrentTile) <= SelectedUnit.Range;
        }

        private async void PerformAttack(Unit targetUnit)
        {
            if (_isPerformingAttack) return;
            _isPerformingAttack = true;

            if (SelectedUnit.Name is "Воин")
            {
                if (SoundManager.IsSoundEnabled)
                {
                    _attackSoundPlayer = new MusicPlayer();
                    _attackSoundPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/knightAttack.mp3", "knightAttack.mp3");
                }
                SelectedUnit.ImageEffect = "White";
                targetUnit.ImageEffect = "Red";
                await Task.Delay(900);
            }
            else if (SelectedUnit.Name is "Лучник")
            {
                if (SoundManager.IsSoundEnabled)
                {
                    _attackSoundPlayer = new MusicPlayer();
                    _attackSoundPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/archerAttack.mp3", "atcherAttack.mp3");
                }
                SelectedUnit.ImageEffect = "White";
                targetUnit.ImageEffect = "Red";
                await Task.Delay(1500);
            }
            else if (SelectedUnit.Name is "Гоблин")
            {
                if (SoundManager.IsSoundEnabled)
                {
                    _attackSoundPlayer = new MusicPlayer();
                    _attackSoundPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/goblinAttack.mp3", "goblinAttack.mp3");
                }
                SelectedUnit.ImageEffect = "White";
                targetUnit.ImageEffect = "Red";
                await Task.Delay(1250);
            }
            else if (SelectedUnit.Name is "Орк")
            {
                if (SoundManager.IsSoundEnabled)
                {
                    _attackSoundPlayer = new MusicPlayer();
                    _attackSoundPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/orcAttack.mp3", "orcAttack.mp3");
                }
                SelectedUnit.ImageEffect = "White";
                targetUnit.ImageEffect = "Red";
                await Task.Delay(1800);
            }

            if (SoundManager.IsSoundEnabled)
                _attackSoundPlayer.TurnOffMusic();

            OnPropertyChanged(nameof(BattleField));

            SelectedUnit.ImageEffect = "Transparent";
            targetUnit.ImageEffect = "Transparent";

            int damage = CalculateDamage(SelectedUnit, targetUnit); 
            targetUnit.TakeDamage(damage); 

            OnPropertyChanged(nameof(BattleField));  

            if (!targetUnit.IsAlive)
            {
                RemoveUnit(targetUnit);
                if (SoundManager.IsSoundEnabled)
                {
                    if (targetUnit.BelongsToPlayer)
                    {
                        _attackSoundPlayer = new MusicPlayer();
                        _attackSoundPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/humanDeath.mp3", "humanDeath.mp3");
                        await Task.Delay(1200);
                        _attackSoundPlayer.TurnOffMusic();
                    }
                    else
                    {
                        _attackSoundPlayer = new MusicPlayer();
                        _attackSoundPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/monsterDeath.mp3", "monsterDeath.mp3");
                        await Task.Delay(500);
                        _attackSoundPlayer.TurnOffMusic();
                    }
                }
            }

            _isPerformingAttack = false;
            OnNextTurn();
        }

        private void RemoveUnit(Unit unit)
        {
            foreach (BattleCell cell in BattleField.FlattenedCells)
            {
                if (unit.X == cell.X && unit.Y == cell.Y)
                {
                    unit.CurrentTile = null;
                    cell.Occupant = null;
                }
            }

            if (SelectedEnemy == unit)
            {
                SelectedEnemy = null;
            }
            OnPropertyChanged(nameof(SelectedUnit));
            OnPropertyChanged(nameof(SelectedTile));
            UpdateCellSelection(SelectedTile);
        }

        private int CalculateDamage(Unit attacker, Unit target)
        {
            return attacker.Damage - target.Defense;
        }

        private bool CanMoveToTile(BattleCell tile)
        {
            return tile.Occupant == null && GetDistance(SelectedUnit.CurrentTile, tile) <= SelectedUnit.MovementPoints;
        }

        private void MoveUnitToTile(BattleCell tile)
        {
            if (!CanMoveToTile(SelectedTile)) { MessageBox.Show("Юнит не может туда переместиться"); return; }

            var currentTile = SelectedUnit.CurrentTile;

            SelectedTile.Occupant = SelectedUnit;
            SelectedUnit.CurrentTile = SelectedTile;
            SelectedUnit.X = SelectedTile.X;
            SelectedUnit.Y = SelectedTile.Y;

            foreach (BattleCell cell in BattleField.FlattenedCells) {
                if (currentTile.X == cell.X && currentTile.Y == cell.Y)
                {
                    cell.Occupant = null;
                    cell.IsSelected = false;
                }
            }

            OnPropertyChanged(nameof(SelectedUnit));
            OnPropertyChanged(nameof(SelectedTile));
            UpdateCellSelection(SelectedTile);
            OnNextTurn();
        }

        private IEnumerable<Unit> GetInitiativeOrder()
        {
            return BattleField.FlattenedCells
                .Where(cell => cell.Occupant != null)  
                .Select(cell => cell.Occupant)       
                .OrderByDescending(unit => unit.Initiative); 
        }

        public bool HasUnitsOnField(bool isFriendly)
        {
            return BattleField.FlattenedCells
                .Any(cell => cell.Occupant != null && cell.Occupant.BelongsToPlayer == isFriendly);
        }
    }
}