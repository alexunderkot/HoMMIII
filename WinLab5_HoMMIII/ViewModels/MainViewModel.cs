using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using WinLab5_HoMMIII.Models;
using CommunityToolkit.Mvvm.Input;
using System.Linq;
using System.Windows.Input;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Threading;
using System.Windows.Shapes;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WinLab5_HoMMIII.Views;
using System.Diagnostics;
using System.Security.Cryptography;

namespace WinLab5_HoMMIII.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private string _title = "Heroes of Might and Magic III";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public GameMap Map { get; set; }
        public List<TileViewModel> TileViewModels { get; set; }
        public Player Player { get; set; }
        public Hero Hero { get; set; }
        public BattleField CurrentBattleField { get; set; }

        public IRelayCommand NextTurnCommand { get; }
        public IRelayCommand MoveHeroCommand { get; }
        public IRelayCommand EnterBattleCommand { get; }
        public IRelayCommand SaveGameCommand { get; }
        public IRelayCommand LoadGameCommand { get; }
        public IRelayCommand<TileViewModel> TileClickCommand { get; }
        public IRelayCommand BattlefieldMoveHeroCommand { get; }
        public IRelayCommand AttackCommand { get; }
        public IRelayCommand ExitToMenuCommand { get; }

        private int _playerGold;
        public int PlayerGold
        {
            get => _playerGold;
            set => SetProperty(ref _playerGold, value);
        }
        private int _playerWood;

        public int PlayerWood
        {
            get => _playerWood;
            set => SetProperty(ref _playerWood, value);
        }
        private int _playerOre;
        public int PlayerOre
        {
            get => _playerOre;
            set => SetProperty(ref _playerOre, value);
        }

        private int _mapWidth;
        public int MapWidth
        {
            get => _mapWidth;
            set => SetProperty(ref _mapWidth, value);
        }

        private int _mapHeight;
        public int MapHeight
        {
            get => _mapHeight;
            set => SetProperty(ref _mapHeight, value);
        }

        private BattleViewModel _battleViewModel;
        public BattleViewModel BattleViewModel
        {
            get => _battleViewModel;
            set
            {
                if (_battleViewModel != value)
                {
                    _battleViewModel = value;
                    OnPropertyChanged(nameof(BattleViewModel));

                    if (_battleViewModel == null)
                    {
                        musicPlayer.TurnOnMusic();
                    }
                    else
                    {
                        musicPlayer.TurnOffMusic();
                    }
                }
            }
        }

        private TileViewModel _selectedTile;
        public TileViewModel SelectedTile
        {
            get => _selectedTile;
            set => SetProperty(ref _selectedTile, value);
        }

        public bool IsInBattle => BattleViewModel != null;

        TileViewModel lastFinalTile = null;
        MapObject lastTileObject = null;
        bool monsterDefited = false;
        public MusicPlayer musicPlayer;


        public MainViewModel()
        {
            musicPlayer = new MusicPlayer();
            if (SoundManager.IsSoundEnabled)
                musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/globalMap.mp3", "globalMap.mp3");

            NextTurnCommand = new RelayCommand(NextTurn);

            Player = new Player("Player1");
            PlayerGold = Player.Gold;
            PlayerWood = Player.Wood;
            PlayerOre = Player.Ore;

            Hero = new Hero("Hero", 15, 11);

            Map = new GameMap(20, 20);
            MapWidth = 800;
            MapHeight = 600;
            UpdateMapDimensions(Map.Width, Map.Height);
            InitializeTestMap();
            InitializeMapInteracts();
            LoadTiles();

            EnterBattleCommand = new RelayCommand(EnterBattle);
            SaveGameCommand = new RelayCommand(() => SaveGame("savegame.json"));
            LoadGameCommand = new RelayCommand(() => LoadGame("savegame.json"));
            TileClickCommand = new RelayCommand<TileViewModel>(HandleTileClick);
            ExitToMenuCommand = new RelayCommand(ExitToMenu);
        }

        private void ExitToMenu()
        {
            var menuWindow = new MenuWindow(); 
            menuWindow.Show(); 
            Process.Start(Application.ResourceAssembly.Location);
            CloseGame();
        }

        private void CloseGame()
        {
            musicPlayer?.TurnOffMusic();
            Application.Current.Shutdown();
        }

        public void UpdateMapDimensions(int width, int height)
        {
            MapWidth = width * 40;
            MapHeight = height * 40;

            OnPropertyChanged(nameof(MapWidth));
            OnPropertyChanged(nameof(MapHeight));
        }

        private void InitializeTestMap()
        {
            Map.Tiles[6, 0] = new Tile("Mountain", true, 6, 0);
            Map.Tiles[6, 1] = new Tile("Mountain", true, 6, 1);
            Map.Tiles[6, 2] = new Tile("Mountain", true, 6, 2);
            Map.Tiles[6, 3] = new Tile("Mountain", true, 6, 3);
            Map.Tiles[6, 4] = new Tile("Mountain", true, 6, 4);
            Map.Tiles[6, 5] = new Tile("Mountain", true, 6, 5);
            Map.Tiles[7, 5] = new Tile("Mountain", true, 7, 5);
            Map.Tiles[7, 4] = new Tile("Mountain", true, 7, 4);
            Map.Tiles[7, 3] = new Tile("Mountain", true, 7, 3);
            Map.Tiles[7, 2] = new Tile("Mountain", true, 7, 2);
            Map.Tiles[7, 1] = new Tile("Mountain", true, 7, 1);
            Map.Tiles[7, 0] = new Tile("Mountain", true, 7, 0);
            Map.Tiles[8, 5] = new Tile("Mountain", true, 8, 5);
            Map.Tiles[8, 4] = new Tile("Mountain", true, 8, 4);
            Map.Tiles[8, 3] = new Tile("Mountain", true, 8, 3);
            Map.Tiles[8, 2] = new Tile("Mountain", true, 8, 2);
            Map.Tiles[8, 1] = new Tile("Mountain", true, 8, 1);
            Map.Tiles[8, 0] = new Tile("Mountain", true, 8, 0);
            Map.Tiles[9, 5] = new Tile("Mountain", true, 9, 5);
            Map.Tiles[9, 4] = new Tile("Mountain", true, 9, 4);
            Map.Tiles[9, 3] = new Tile("Mountain", true, 9, 3);
            Map.Tiles[9, 2] = new Tile("Mountain", true, 9, 2);
            Map.Tiles[9, 1] = new Tile("Mountain", true, 9, 1);
            Map.Tiles[9, 0] = new Tile("Mountain", true, 9, 0);
            Map.Tiles[10, 5] = new Tile("Mountain", true, 10, 5);
            Map.Tiles[10, 4] = new Tile("Mountain", true, 10, 4);
            Map.Tiles[10, 3] = new Tile("Mountain", true, 10, 3);
            Map.Tiles[10, 2] = new Tile("Mountain", true, 10, 2);
            Map.Tiles[10, 1] = new Tile("Mountain", true, 10, 1);
            Map.Tiles[10, 0] = new Tile("Mountain", true, 10, 0);
            Map.Tiles[11, 4] = new Tile("Mountain", true, 11, 4);
            Map.Tiles[11, 2] = new Tile("Mountain", true, 11, 2);
            Map.Tiles[11, 1] = new Tile("Mountain", true, 11, 1);
            Map.Tiles[11, 0] = new Tile("Mountain", true, 11, 0);
            Map.Tiles[12, 5] = new Tile("Mountain", true, 12, 5);
            Map.Tiles[12, 4] = new Tile("Mountain", true, 12, 4);
            Map.Tiles[12, 2] = new Tile("Mountain", true, 12, 2);
            Map.Tiles[12, 1] = new Tile("Mountain", true, 12, 1);
            Map.Tiles[12, 0] = new Tile("Mountain", true, 12, 0);
            Map.Tiles[13, 2] = new Tile("Mountain", true, 13, 2);
            Map.Tiles[13, 1] = new Tile("Mountain", true, 13, 1);
            Map.Tiles[13, 0] = new Tile("Mountain", true, 13, 0);
            Map.Tiles[14, 0] = new Tile("Mountain", true, 14, 0);
            Map.Tiles[14, 4] = new Tile("Mountain", true, 14, 4);
            Map.Tiles[15, 4] = new Tile("Mountain", true, 15, 4);
            Map.Tiles[15, 5] = new Tile("Mountain", true, 15, 5);
            Map.Tiles[16, 4] = new Tile("Mountain", true, 16, 4);
            Map.Tiles[16, 5] = new Tile("Mountain", true, 16, 5);
            Map.Tiles[17, 0] = new Tile("Mountain", true, 17, 0);
            Map.Tiles[18, 0] = new Tile("Mountain", true, 18, 0);
            Map.Tiles[18, 1] = new Tile("Mountain", true, 18, 1);
            Map.Tiles[19, 0] = new Tile("Mountain", true, 19, 0);
            Map.Tiles[19, 1] = new Tile("Mountain", true, 19, 1);
            Map.Tiles[19, 2] = new Tile("Mountain", true, 19, 2);
            Map.Tiles[19, 4] = new Tile("Mountain", true, 19, 4);
            Map.Tiles[19, 5] = new Tile("Mountain", true, 19, 5);
            Map.Tiles[19, 6] = new Tile("Mountain", true, 19, 6);
            Map.Tiles[19, 7] = new Tile("Mountain", true, 19, 7);
            Map.Tiles[19, 8] = new Tile("Mountain", true, 19, 8);
            Map.Tiles[18, 7] = new Tile("Mountain", true, 18, 7);
            Map.Tiles[18, 6] = new Tile("Mountain", true, 18, 6);
            Map.Tiles[18, 5] = new Tile("Mountain", true, 18, 5);
            Map.Tiles[18, 4] = new Tile("Mountain", true, 18, 4);
            Map.Tiles[10, 7] = new Tile("Mountain", true, 10, 7);
            Map.Tiles[12, 8] = new Tile("Mountain", true, 12, 8);
            Map.Tiles[13, 8] = new Tile("Mountain", true, 13, 8);
            Map.Tiles[14, 8] = new Tile("Mountain", true, 14, 8);
            Map.Tiles[15, 8] = new Tile("Mountain", true, 15, 8);
            Map.Tiles[16, 8] = new Tile("Mountain", true, 16, 8);
            Map.Tiles[16, 9] = new Tile("Mountain", true, 16, 9);
            Map.Tiles[15, 9] = new Tile("Mountain", true, 15, 9);
            Map.Tiles[14, 9] = new Tile("Mountain", true, 14, 9);
            Map.Tiles[13, 9] = new Tile("Mountain", true, 13, 9);
            Map.Tiles[12, 9] = new Tile("Mountain", true, 12, 9);
            Map.Tiles[11, 10] = new Tile("Mountain", true, 11, 10);
            Map.Tiles[12, 10] = new Tile("Mountain", true, 12, 10);
            Map.Tiles[13, 10] = new Tile("Mountain", true, 13, 10);
            Map.Tiles[14, 10] = new Tile("Mountain", true, 14, 10);
            Map.Tiles[15, 10] = new Tile("Mountain", true, 15, 10);
            Map.Tiles[16, 10] = new Tile("Mountain", true, 16, 10);
            Map.Tiles[17, 10] = new Tile("Mountain", true, 17, 10);
            Map.Tiles[17, 11] = new Tile("Mountain", true, 17, 11);
            Map.Tiles[16, 11] = new Tile("Mountain", true, 16, 11);
            Map.Tiles[14, 11] = new Tile("Mountain", true, 14, 11);
            Map.Tiles[13, 11] = new Tile("Mountain", true, 13, 11);
            Map.Tiles[12, 11] = new Tile("Mountain", true, 12, 11);
            Map.Tiles[11, 11] = new Tile("Mountain", true, 11, 11);
            Map.Tiles[11, 12] = new Tile("Mountain", true, 11, 12);
            Map.Tiles[12, 12] = new Tile("Mountain", true, 12, 12);
            Map.Tiles[13, 12] = new Tile("Mountain", true, 13, 12);
            Map.Tiles[16, 12] = new Tile("Mountain", true, 16, 12);
            Map.Tiles[17, 12] = new Tile("Mountain", true, 17, 12);
            Map.Tiles[19, 14] = new Tile("Mountain", true, 19, 14);
            Map.Tiles[19, 15] = new Tile("Mountain", true, 19, 15);
            Map.Tiles[19, 16] = new Tile("Mountain", true, 19, 16);
            Map.Tiles[19, 17] = new Tile("Mountain", true, 19, 17);
            Map.Tiles[19, 18] = new Tile("Mountain", true, 19, 18);
            Map.Tiles[19, 19] = new Tile("Mountain", true, 19, 19);
            Map.Tiles[18, 15] = new Tile("Mountain", true, 18, 15);
            Map.Tiles[18, 16] = new Tile("Mountain", true, 18, 16);
            Map.Tiles[18, 17] = new Tile("Mountain", true, 18, 17);
            Map.Tiles[18, 18] = new Tile("Mountain", true, 18, 18);
            Map.Tiles[18, 19] = new Tile("Mountain", true, 18, 19);
            Map.Tiles[17, 18] = new Tile("Mountain", true, 17, 18);
            Map.Tiles[17, 15] = new Tile("Mountain", true, 17, 15);
            Map.Tiles[17, 16] = new Tile("Mountain", true, 17, 16);
            Map.Tiles[17, 19] = new Tile("Mountain", true, 17, 19);
            Map.Tiles[16, 15] = new Tile("Mountain", true, 16, 15);
            Map.Tiles[16, 16] = new Tile("Mountain", true, 16, 16);
            Map.Tiles[16, 17] = new Tile("Mountain", true, 16, 17);
            Map.Tiles[16, 18] = new Tile("Mountain", true, 16, 18);
            Map.Tiles[16, 19] = new Tile("Mountain", true, 16, 19);
            Map.Tiles[15, 15] = new Tile("Mountain", true, 15, 15);
            Map.Tiles[15, 16] = new Tile("Mountain", true, 15, 16);
            Map.Tiles[15, 17] = new Tile("Mountain", true, 15, 17);
            Map.Tiles[15, 18] = new Tile("Mountain", true, 15, 18);
            Map.Tiles[15, 19] = new Tile("Mountain", true, 15, 19);
            Map.Tiles[14, 15] = new Tile("Mountain", true, 14, 15);
            Map.Tiles[14, 16] = new Tile("Mountain", true, 14, 16);
            Map.Tiles[14, 17] = new Tile("Mountain", true, 14, 17);
            Map.Tiles[14, 18] = new Tile("Mountain", true, 14, 18);
            Map.Tiles[14, 19] = new Tile("Mountain", true, 14, 19);
            Map.Tiles[13, 16] = new Tile("Mountain", true, 13, 16);
            Map.Tiles[13, 17] = new Tile("Mountain", true, 13, 17);
            Map.Tiles[13, 18] = new Tile("Mountain", true, 13, 18);
            Map.Tiles[13, 19] = new Tile("Mountain", true, 13, 19);
            Map.Tiles[12, 18] = new Tile("Mountain", true, 12, 18);
            Map.Tiles[12, 19] = new Tile("Mountain", true, 12, 19);
            Map.Tiles[11, 18] = new Tile("Mountain", true, 11, 18);
            Map.Tiles[11, 19] = new Tile("Mountain", true, 11, 19);
            Map.Tiles[10, 15] = new Tile("Mountain", true, 10, 15);
            Map.Tiles[10, 17] = new Tile("Mountain", true, 10, 17);
            Map.Tiles[10, 18] = new Tile("Mountain", true, 10, 18);
            Map.Tiles[10, 19] = new Tile("Mountain", true, 10, 19);
            Map.Tiles[9, 15] = new Tile("Mountain", true, 9, 15);
            Map.Tiles[9, 16] = new Tile("Mountain", true, 9, 16);
            Map.Tiles[9, 17] = new Tile("Mountain", true, 9, 17);
            Map.Tiles[9, 18] = new Tile("Mountain", true, 9, 18);
            Map.Tiles[9, 19] = new Tile("Mountain", true, 9, 19);
            Map.Tiles[8, 16] = new Tile("Mountain", true, 8, 16);
            Map.Tiles[8, 17] = new Tile("Mountain", true, 8, 17);
            Map.Tiles[8, 18] = new Tile("Mountain", true, 8, 18);
            Map.Tiles[8, 19] = new Tile("Mountain", true, 8, 19);
            Map.Tiles[7, 16] = new Tile("Mountain", true, 7, 16);
            Map.Tiles[7, 17] = new Tile("Mountain", true, 7, 17);
            Map.Tiles[7, 18] = new Tile("Mountain", true, 7, 18);
            Map.Tiles[7, 19] = new Tile("Mountain", true, 7, 19);
            Map.Tiles[6, 16] = new Tile("Mountain", true, 6, 16);
            Map.Tiles[0, 19] = new Tile("Mountain", true, 0, 19);
            Map.Tiles[1, 19] = new Tile("Mountain", true, 1, 19);
            Map.Tiles[2, 19] = new Tile("Mountain", true, 2, 19);
            Map.Tiles[3, 19] = new Tile("Mountain", true, 3, 19);
            Map.Tiles[0, 14] = new Tile("Mountain", true, 0, 14);
            Map.Tiles[1, 14] = new Tile("Mountain", true, 1, 14);
            Map.Tiles[2, 14] = new Tile("Mountain", true, 2, 14);
            Map.Tiles[0, 13] = new Tile("Mountain", true, 0, 13);
            Map.Tiles[1, 13] = new Tile("Mountain", true, 1, 13);
            Map.Tiles[2, 13] = new Tile("Mountain", true, 2, 13);
            Map.Tiles[4, 13] = new Tile("Mountain", true, 4, 13);
            Map.Tiles[5, 13] = new Tile("Mountain", true, 5, 13);
            Map.Tiles[4, 12] = new Tile("Mountain", true, 4, 12);
            Map.Tiles[3, 12] = new Tile("Mountain", true, 3, 12);
            Map.Tiles[2, 12] = new Tile("Mountain", true, 2, 12);
            Map.Tiles[1, 12] = new Tile("Mountain", true, 1, 12);
            Map.Tiles[0, 12] = new Tile("Mountain", true, 0, 12);
            Map.Tiles[0, 10] = new Tile("Mountain", true, 0, 10);
            Map.Tiles[1, 10] = new Tile("Mountain", true, 1, 10);
            Map.Tiles[2, 10] = new Tile("Mountain", true, 2, 10);
            Map.Tiles[3, 10] = new Tile("Mountain", true, 3, 10);
            Map.Tiles[2, 9] = new Tile("Mountain", true, 2, 9);
            Map.Tiles[1, 9] = new Tile("Mountain", true, 1, 9);
            Map.Tiles[0, 9] = new Tile("Mountain", true, 0, 9);
            Map.Tiles[0, 8] = new Tile("Mountain", true, 0, 8);
            Map.Tiles[0, 7] = new Tile("Mountain", true, 0, 7);
            Map.Tiles[0, 6] = new Tile("Mountain", true, 0, 6);
            Map.Tiles[0, 5] = new Tile("Mountain", true, 0, 5);
            Map.Tiles[0, 4] = new Tile("Mountain", true, 0, 4);
            Map.Tiles[0, 3] = new Tile("Mountain", true, 0, 3);
            Map.Tiles[0, 2] = new Tile("Mountain", true, 0, 2);
            Map.Tiles[0, 1] = new Tile("Mountain", true, 0, 1);
            Map.Tiles[0, 0] = new Tile("Mountain", true, 0, 0);
            Map.Tiles[1, 9] = new Tile("Mountain", true, 1, 9);
            Map.Tiles[1, 8] = new Tile("Mountain", true, 1, 8);
            Map.Tiles[1, 7] = new Tile("Mountain", true, 1, 7);
            Map.Tiles[1, 6] = new Tile("Mountain", true, 1, 6);
            Map.Tiles[1, 5] = new Tile("Mountain", true, 1, 5);
            Map.Tiles[1, 4] = new Tile("Mountain", true, 1, 4);
            Map.Tiles[1, 3] = new Tile("Mountain", true, 1, 3);
            Map.Tiles[1, 2] = new Tile("Mountain", true, 1, 2);
            Map.Tiles[1, 1] = new Tile("Mountain", true, 1, 1);
            Map.Tiles[1, 0] = new Tile("Mountain", true, 1, 0);
            Map.Tiles[2, 9] = new Tile("Mountain", true, 2, 9);
            Map.Tiles[2, 8] = new Tile("Mountain", true, 2, 8);
            Map.Tiles[2, 7] = new Tile("Mountain", true, 2, 7);
            Map.Tiles[2, 6] = new Tile("Mountain", true, 2, 6);
            Map.Tiles[2, 5] = new Tile("Mountain", true, 2, 5);
            Map.Tiles[2, 4] = new Tile("Mountain", true, 2, 4);
            Map.Tiles[2, 3] = new Tile("Mountain", true, 2, 3);
            Map.Tiles[2, 2] = new Tile("Mountain", true, 2, 2);
            Map.Tiles[2, 1] = new Tile("Mountain", true, 2, 1);
            Map.Tiles[2, 0] = new Tile("Mountain", true, 2, 0);
            Map.Tiles[3, 8] = new Tile("Mountain", true, 3, 8);
            Map.Tiles[3, 7] = new Tile("Mountain", true, 3, 7);
            Map.Tiles[3, 6] = new Tile("Mountain", true, 3, 6);
            Map.Tiles[3, 5] = new Tile("Mountain", true, 3, 5);
            Map.Tiles[3, 4] = new Tile("Mountain", true, 3, 4);
            Map.Tiles[3, 3] = new Tile("Mountain", true, 3, 3);
            Map.Tiles[3, 2] = new Tile("Mountain", true, 3, 2);
            Map.Tiles[3, 1] = new Tile("Mountain", true, 3, 1);
            Map.Tiles[3, 0] = new Tile("Mountain", true, 3, 0);
            Map.Tiles[4, 5] = new Tile("Mountain", true, 4, 5);
            Map.Tiles[4, 4] = new Tile("Mountain", true, 4, 4);
            Map.Tiles[4, 3] = new Tile("Mountain", true, 4, 3);
            Map.Tiles[4, 2] = new Tile("Mountain", true, 4, 2);
            Map.Tiles[4, 1] = new Tile("Mountain", true, 4, 1);
            Map.Tiles[4, 0] = new Tile("Mountain", true, 4, 0);
            Map.Tiles[5, 5] = new Tile("Mountain", true, 5, 5);
            Map.Tiles[5, 4] = new Tile("Mountain", true, 5, 4);
            Map.Tiles[5, 3] = new Tile("Mountain", true, 5, 3);
            Map.Tiles[5, 2] = new Tile("Mountain", true, 5, 2);
            Map.Tiles[5, 1] = new Tile("Mountain", true, 5, 1);
            Map.Tiles[5, 0] = new Tile("Mountain", true, 5, 0);
            Map.Tiles[8, 6] = new Tile("Mountain", true, 8, 6);
            Map.Tiles[8, 7] = new Tile("Mountain", true, 8, 7);
            Map.Tiles[8, 8] = new Tile("Mountain", true, 8, 8);
            Map.Tiles[8, 9] = new Tile("Mountain", true, 8, 9);
            Map.Tiles[4, 8] = new Tile("Mountain", true, 4, 8);
            Map.Tiles[5, 9] = new Tile("Mountain", true, 5, 9);
            Map.Tiles[3, 10] = new Tile("Mountain", true, 3, 10);
            Map.Tiles[5, 8] = new Tile("Mountain", true, 5, 8);
            Map.Tiles[6, 8] = new Tile("Mountain", true, 6, 8);
            Map.Tiles[7, 11] = new Tile("Mountain", true, 7, 11);
            Map.Tiles[7, 12] = new Tile("Mountain", true, 7, 12);
            Map.Tiles[7, 13] = new Tile("Mountain", true, 7, 13);
            Map.Tiles[8, 13] = new Tile("Mountain", true, 8, 13);
    }

        private void InitializeMapInteracts()
        {
            Map.Tiles[15, 11] = new Tile("Grass", false, 15, 11) { MapObject = Hero };

            Map.Tiles[9, 14] = new Tile("Grass", false, 9, 14) { MapObject = new Monster(9, 14, "Goblin", 10) };

            var village1 = new Village(6, 6);
            var village2 = new Village(3, 9);
            var sawmill = new Sawmill(3, 13);
            var mine = new Mine(13, 4);

            Map.Tiles[6, 6] = new Tile("Village", false, 6, 6) { MapObject = village1 };
            Map.Tiles[3, 9] = new Tile("Village", false, 3, 9) { MapObject = village2 };
            Map.Tiles[3, 13] = new Tile("Sawmill", false, 3, 13) { MapObject = sawmill };
            Map.Tiles[13, 4] = new Tile("Mine", false, 13, 4) { MapObject = mine };
        }

        public void NextTurn()
        {
            Hero.ResetMovementPoints();
            Player.CollectIncome();
            PlayerGold = Player.Gold;
            PlayerWood = Player.Wood;
            PlayerOre = Player.Ore;
        }

        private void LoadTiles()
        {
            TileViewModels = new List<TileViewModel>();

            for (int x = 0; x < Map.Width; x++)
            {
                for (int y = 0; y < Map.Height; y++)
                {
                    var tile = Map.Tiles[x, y];
                    TileViewModels.Add(new TileViewModel
                    {
                        X = x,
                        Y = y,
                        TerrainType = Map.Tiles[x, y].TerrainType,
                        MapObject = tile.MapObject
                    });
                }
            }
        }

        private async void HandleTileClick(TileViewModel tile)
        {
            if (tile == null) return;

            SelectedTile = tile;

            var targetTile = Map.GetTileAt(tile.X, tile.Y);
            if (targetTile == null) return;

            if (targetTile.Impassable)
            {
                MessageBox.Show($"Сюда невозможно переместиться");
                return;
            }

            var mapObject = targetTile.MapObject;

            if (Hero != null && !targetTile.Impassable && Map.CanMoveToTile(targetTile.X, targetTile.Y, Hero))
            {
                var path = CalculatePath(Hero.X, Hero.Y, tile.X, tile.Y);
                if (path.Any())
                {
                    Hero.Move(Map, tile.X, tile.Y);
                    await UpdateHeroPositionOnMap(path);
                }
            }
            else
            {
                MessageBox.Show("Выбранная клетка недостижима");
            }

            if (mapObject is CapturePoint capturePoint && !capturePoint.IsCaptured && Map.CanMoveToTile(targetTile.X, targetTile.Y, Hero))
            {
                capturePoint.Capture(Player);
                MessageBox.Show($"{capturePoint.Name} захвачена! Доход увеличен!");
                Map.UpdateTile(tile.X, tile.Y, capturePoint);
                OnPropertyChanged(nameof(TileViewModels));
            }
            else if (mapObject is Monster monster && Map.CanMoveToTile(targetTile.X, targetTile.Y, Hero))
            {
                StartBattle(Hero, monster);
            }

            OnPropertyChanged(nameof(TileViewModels));
            OnPropertyChanged(nameof(Hero.MovementPoints));
        }

        private async Task UpdateHeroPositionOnMap(IEnumerable<TileViewModel> path)
        {
            var originalObjects = new Dictionary<TileViewModel, MapObject>();

            foreach (var tile in path)
            {
                if (!originalObjects.ContainsKey(tile) && tile.MapObject != Hero)
                {
                    originalObjects[tile] = tile.MapObject;
                }
                foreach (var t in TileViewModels)
                {
                    if (t.MapObject is Hero)
                    {
                        if (originalObjects.ContainsKey(t))
                        {
                            t.MapObject = originalObjects[t];
                            originalObjects.Remove(t);
                        }
                        else
                        {
                            t.MapObject = null;
                            Map.UpdateTile(t.X, t.Y, null);
                        }
                        break;
                    }
                }

                tile.MapObject = Hero;
                Hero.X = tile.X;
                Hero.Y = tile.Y;

                TileViewModels = new List<TileViewModel>(TileViewModels);
                OnPropertyChanged(nameof(TileViewModels));
                await Task.Delay(200);
            }

            if (lastFinalTile != null)
            {
                var mapTile = Map.GetTileAt(lastFinalTile.X, lastFinalTile.Y);
                if (mapTile != null)
                {
                    if (lastTileObject == null || lastTileObject is Monster)
                        mapTile.MapObject = null;
                    else
                    {
                        mapTile.MapObject = lastTileObject;
                        lastTileObject = null;
                    }
                }
            }
            var finalTile = path.LastOrDefault();
            if (finalTile != null)
            {
                var mapTile = Map.GetTileAt(finalTile.X, finalTile.Y);
                if (mapTile != null)
                {
                    if (mapTile.MapObject == null || mapTile.MapObject is Monster)
                        mapTile.MapObject = Hero;
                    else
                    {
                        lastTileObject = mapTile.MapObject;
                    }
                }
            }
            lastFinalTile = finalTile;
            Map.UpdateTile(finalTile.X, finalTile.Y, Hero);

            UpdateMap();
            OnPropertyChanged(nameof(Hero.MovementPoints));
            OnPropertyChanged(nameof(Hero.Health));
            OnPropertyChanged(nameof(Hero.Experience));
        }

        private IEnumerable<TileViewModel> CalculatePath(int startX, int startY, int endX, int endY)
        {
            var startTile = TileViewModels.FirstOrDefault(t => t.X == startX && t.Y == startY);
            var endTile = TileViewModels.FirstOrDefault(t => t.X == endX && t.Y == endY);

            if (startTile == null || endTile == null || !endTile.IsPassable && !(endTile.MapObject is Monster))
            {
                MessageBox.Show("Путь недостижим");
                return Enumerable.Empty<TileViewModel>();
            }

            var queue = new Queue<(TileViewModel Tile, int RemainingMovement)>();
            queue.Enqueue((startTile, Hero.MovementPoints));

            var cameFrom = new Dictionary<TileViewModel, TileViewModel>
    {
        { startTile, null }
    };

            var visited = new HashSet<TileViewModel> { startTile };

            while (queue.Count > 0)
            {
                var (current, remainingMovement) = queue.Dequeue();

                if (current == endTile)
                    return ReconstructPath(cameFrom, current);

                if (remainingMovement <= 0)
                    continue;

                foreach (var neighbor in GetNeighbors(current))
                {
                    if (visited.Contains(neighbor) || (!neighbor.IsPassable && neighbor != endTile))
                        continue;

                    visited.Add(neighbor);
                    cameFrom[neighbor] = current;

                    if (neighbor == endTile && neighbor.MapObject is Monster)
                    {
                        return ReconstructPath(cameFrom, neighbor);
                    }

                    queue.Enqueue((neighbor, remainingMovement - 1));
                }
            }

            MessageBox.Show("Невозможно построить путь");
            return Enumerable.Empty<TileViewModel>();
        }
        private IEnumerable<TileViewModel> GetNeighbors(TileViewModel tile)
        {
            var neighbors = new List<TileViewModel>();

            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nx = tile.X + dx[i];
                int ny = tile.Y + dy[i];

                var neighbor = TileViewModels.FirstOrDefault(t => t.X == nx && t.Y == ny);
                if (neighbor != null && (neighbor.MapObject == null || (!neighbor.MapObject.Impassable || neighbor.MapObject is Monster)))
                    neighbors.Add(neighbor);
            }

            return neighbors;
        }
        private IEnumerable<TileViewModel> ReconstructPath(Dictionary<TileViewModel, TileViewModel> cameFrom, TileViewModel current)
        {
            var totalPath = new List<TileViewModel> { current };
            while (cameFrom[current] != null)
            {
                current = cameFrom[current];
                totalPath.Insert(0, current); 
            }
            return totalPath;
        }

        public void UpdateMap()
        {
            LoadTiles();
            TileViewModels[311] =
                    (new TileViewModel
                    {
                        X = 15,
                        Y = 11,
                        MapObject = null
                    });
            if (monsterDefited)
            {
                Map.UpdateTile(9, 14, null);
                TileViewModels[195] =
                    (new TileViewModel
                    {
                        X = 9,
                        Y = 14,
                        MapObject = null,
                        TerrainType = "Grass"
                    });
            }

            OnPropertyChanged(nameof(TileViewModels));
        }

        #region Save logic
        public class GameState
        {
            public int PlayerGold { get; set; }
            public int PlayerWood { get; set; }
            public int PlayerOre { get; set; }
            public int HeroMovement { get; set; }
            public int HeroLevel { get; set; }
            public int HeroExperience { get; set; }
            public int HeroX { get; set; }
            public int HeroY { get; set; }
            public List<MapObjectState> MapObjects { get; set; } = new List<MapObjectState>();
        }

        public class MapObjectState
        {
            public string Type { get; set; }
            public int X { get; set; }
            public int Y { get; set; }
            public bool IsCaptured { get; set; }
        }

        public void SaveGame(string filePath)
        {
            var gameState = new GameState
            {
                PlayerGold = PlayerGold,
                PlayerWood = PlayerWood,
                PlayerOre = PlayerOre,
                HeroX = Hero.X,
                HeroY = Hero.Y,
                HeroMovement = Hero.MovementPoints,
                HeroLevel = Hero.Level,
                HeroExperience = Hero.Experience,
                MapObjects = Map.Tiles
                    .Cast<Tile>()
                    .Where(tile => tile.MapObject != null)
                    .Select(tile => new MapObjectState
                    {
                        Type = tile.MapObject.GetType().Name,
                        X = tile.X,
                        Y = tile.Y,
                        IsCaptured = tile.MapObject is CapturePoint capturePoint && capturePoint.IsCaptured
                    })
                    .ToList()
            };

            var json = System.Text.Json.JsonSerializer.Serialize(gameState, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
            MessageBox.Show("Игра сохранена!");
        }


        public void LoadGame(string filePath)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Сохранение не найдено!");
                return;
            }

            var json = File.ReadAllText(filePath);
            var gameState = System.Text.Json.JsonSerializer.Deserialize<GameState>(json);

            PlayerGold = gameState.PlayerGold;
            PlayerWood = gameState.PlayerWood;
            PlayerOre = gameState.PlayerOre;
            Hero.MovementPoints = gameState.HeroMovement;
            Hero.Level = gameState.HeroLevel;
            Hero.Experience = gameState.HeroExperience;
            Hero.X = gameState.HeroX;
            Hero.Y = gameState.HeroY;

            foreach (var tile in Map.Tiles)
            {
                tile.MapObject = null;
            }

            foreach (var mapObjectState in gameState.MapObjects)
            {
                Tile tile = Map.GetTileAt(mapObjectState.X, mapObjectState.Y);
                if (tile == null) continue;

                switch (mapObjectState.Type)
                {
                    case "Hero":
                        tile.MapObject = Hero;
                        break;

                    case "Monster":
                        tile.MapObject = new Monster(mapObjectState.X, mapObjectState.Y, "Goblin", 10);
                        break;

                    case "Village":
                        tile.MapObject = new Village(mapObjectState.X, mapObjectState.Y);
                        break;

                    case "Mine":
                        tile.MapObject = new Mine(mapObjectState.X, mapObjectState.Y);
                        break;

                    case "Sawmill":
                        tile.MapObject = new Sawmill(mapObjectState.X, mapObjectState.Y);
                        break;

                    default:
                        tile.MapObject = null;
                        break;
                }

                if (tile.MapObject is CapturePoint capturePoint)
                {
                    capturePoint.IsCaptured = mapObjectState.IsCaptured;
                }
            }
                                    
            UpdateMap();
            OnPropertyChanged(nameof(TileViewModels));
            OnPropertyChanged(nameof(PlayerGold));
            OnPropertyChanged(nameof(PlayerWood));
            OnPropertyChanged(nameof(PlayerOre));

            MessageBox.Show("Игра загружена!");
        }


        #endregion

        #region Hero actions


        private void EnterBattle()
        {
            if (Map.GetTileAt(Hero.X + 1, Hero.Y)?.MapObject is Monster monsterUnit)
            {
                StartBattle(Hero, monsterUnit);
            }
        }

        private void StartBattle(Hero hero, Monster monster)
        {
            var battleField = new BattleField(7, 7);

            BattleViewModel = new BattleViewModel(battleField, hero, monster, this);

            OnPropertyChanged(nameof(BattleViewModel));
            OnPropertyChanged(nameof(IsInBattle));
            RemoveMonsterFromMap(monster);
        }

        #endregion

        public void RemoveMonsterFromMap(Monster monster)
        {
            monsterDefited = true;
            if (monster == null) return;

            var monsterTile = Map.GetTileAt(monster.X, monster.Y);
            if (monsterTile != null)
            {
                monsterTile.MapObject = null; 
            }

            var heroTile = Map.GetTileAt(Hero.X, Hero.Y);
            if (heroTile != null)
            {
                heroTile.MapObject = null; 
            }

            if (monsterTile != null)
            {
                monsterTile.MapObject = Hero;
                Hero.X = monster.X;
                Hero.Y = monster.Y;
            }

            UpdateMap();
        }


    }

    public class TileViewModel : INotifyPropertyChanged
    {

        public int X { get; set; }
        public int Y { get; set; }
        public string TerrainType { get; set; }
        public MapObject MapObject { get; set; }

        public bool IsPassable
        {
            get
            {
                if (TerrainType == "Mountain" || TerrainType == "Water" ||
                    MapObject is Hero || MapObject is Monster)
                {
                    return false;
                }
                return true;
            }
        }

        public static int operator +(TileViewModel a, TileViewModel b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Both TileViewModels must be non-null");

            return int.Parse($"{a.X}{b.Y}");
        }

        public bool IsMapUnitPresented
        {
            get
            {
                return MapObject is Hero || MapObject is Monster;
            }
        }

        public bool IsHighlighted
        {
            get
            {
                return MapObject is CapturePoint;
            }
        }

        public bool IsCaptured
        {
            get
            {
                if (MapObject is CapturePoint capturePoint)
                    return capturePoint.IsCaptured;
                return false;
            }
        }

        public Brush HighlightBorderBrush
        {
            get
            {
                if (IsHighlighted)
                {
                    return IsCaptured ? Brushes.Blue : Brushes.Gold;
                }
                return Brushes.Black;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ImageSource ImageSource
        {
            get
            {
                if (MapObject is Hero)
                    return new BitmapImage(new Uri("pack://application:,,,/Resources/Images/hero.png"));
                if (MapObject is Monster)
                    return new BitmapImage(new Uri("pack://application:,,,/Resources/Images/monster.png"));

                return null;
            }
        }


    }
}

