using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WinLab5_HoMMIII.Views
{
    /// <summary>
    /// Логика взаимодействия для EasterEgg.xaml
    /// </summary>
    public partial class EasterEgg : Window
    {
        private const string VideoResourcePath = "pack://application:,,,/Resources/Images/rickRoll.mp4";

        public EasterEgg()
        {
            InitializeComponent();
            LoadAndPlayVideo();
        }

        private void LoadAndPlayVideo()
        {
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceStream = Application.GetResourceStream(new Uri(VideoResourcePath));
                if (resourceStream == null)
                {
                    MessageBox.Show("Не удалось найти видео в ресурсах.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string tempFilePath = Path.Combine(Path.GetTempPath(), "rickRoll.mp4");
                using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                {
                    resourceStream.Stream.CopyTo(fileStream);
                }

                VideoPlayer.Source = new Uri(tempFilePath, UriKind.Absolute);
                VideoPlayer.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки видео: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenVideo_Click(object sender, RoutedEventArgs e)
        {
                VideoPlayer.Source = new Uri("pack://application:,,,/Resources/Images/rickRoll.mp4");
                VideoPlayer.Play();
        }

        private void PlayVideo_Click(object sender, RoutedEventArgs e)
        {
            VideoPlayer.Play();
        }

    }
}
