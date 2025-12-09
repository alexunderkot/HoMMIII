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
using System.Windows.Resources;
using System.IO;
using WinLab5_HoMMIII.Models;

namespace WinLab5_HoMMIII.Views
{
    public partial class SettingsWindow : Window
    {
        private bool easterEgg = true;
        MenuWindow MenuWindow { get; set; }

        public SettingsWindow(MenuWindow menuWindow)
        {
            InitializeComponent();
            MenuWindow = menuWindow;
            MusicToggleCheckbox.IsChecked = !MenuWindow.musicPlayer.IsMusicPlaying;
        }

        private void MusicToggleCheckbox_Checked(object sender, RoutedEventArgs e)
        {
            MenuWindow.musicPlayer.TurnOffMusic();
            SoundManager.IsSoundEnabled = false;
        }

        private void MusicToggleCheckbox_Unchecked(object sender, RoutedEventArgs e)
        {
            SoundManager.IsSoundEnabled = true;
            MenuWindow.musicPlayer.TurnOnMusic();
        }

        private void ChangeMusicButton_Click(object sender, RoutedEventArgs e)
        {
            if (easterEgg)
            {
                if (SoundManager.IsSoundEnabled)
                    MenuWindow.musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/easterEgg.mp3", "easterEgg.mp3");
                easterEgg = false;
            }
            else
            {
                if (SoundManager.IsSoundEnabled)
                    MenuWindow.musicPlayer.LoadAndPlayAudio("pack://application:,,,/Resources/Music/mainTheme.mp3", "mainTheme.mp3");
                easterEgg = true;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

