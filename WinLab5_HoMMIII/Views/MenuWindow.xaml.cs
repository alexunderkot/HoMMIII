using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WinLab5_HoMMIII.Models;
using WinLab5_HoMMIII.ViewModels;

namespace WinLab5_HoMMIII.Views
{
    /// <summary>
    /// Логика взаимодействия для MenuWindow.xaml
    /// </summary>
    public partial class MenuWindow : Window
    {
        public MusicPlayer musicPlayer;

        public MenuWindow()
        {
            InitializeComponent();
            musicPlayer = new MusicPlayer();
            if (SoundManager.IsSoundEnabled)
                musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/mainTheme.mp3", "mainTheme.mp3");
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            musicPlayer.TurnOffMusic();
            this.Close();
        }

        private void LoadGame_Click(object sender, RoutedEventArgs e)
        {
            var mainViewModel = new MainViewModel(); 
            var mainWindow = new MainWindow();
            mainWindow.DataContext = mainViewModel;

            mainViewModel.LoadGameCommand.Execute(null); mainWindow.Show();
            musicPlayer.TurnOffMusic();
            this.Close();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(this);
            settingsWindow.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        #region
        private void EasterEgg(object sender, RoutedEventArgs e)
        {
            var easterEgg = new EasterEgg();
            easterEgg.Show();
            musicPlayer.TurnOffMusic();
            this.Close();
        }
        #endregion
    }
}
