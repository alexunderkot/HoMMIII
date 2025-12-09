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

namespace WinLab5_HoMMIII.Models
{ 
    public class MusicPlayer
    {
        private MediaPlayer mediaPlayer;
        private string currentAudioPath;
        private bool isMusicPlaying;
        private string tempFilePath;
        public bool IsMusicPlaying => isMusicPlaying;

        public MusicPlayer()
        {
            mediaPlayer = new MediaPlayer();
            currentAudioPath = "pack://application:,,,/Resources/Music/mainTheme.mp3";
            tempFilePath = Path.Combine(Path.GetTempPath(), "mainTheme.mp3");
            isMusicPlaying = true;
            mediaPlayer.MediaEnded += (s, e) => ReplayMusic();
        }

        public void LoadAndPlayAudio(string audioPath, string musicFile)
        {
            if (isMusicPlaying)
            {
                try
                {
                    tempFilePath = Path.Combine(Path.GetTempPath(), musicFile);
                    var resourceStream = Application.GetResourceStream(new Uri(audioPath));
                    if (resourceStream == null)
                    {
                        throw new Exception("Не удалось найти аудио в ресурсах.");
                    }

                    if (File.Exists(tempFilePath))
                    {
                        File.Delete(tempFilePath);
                    }

                    using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                    {
                        resourceStream.Stream.CopyTo(fileStream);
                    }

                    mediaPlayer.Open(new Uri(tempFilePath, UriKind.Absolute));
                    mediaPlayer.Play();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка загрузки аудио: {ex.Message}");
                }
            }
            else return;
        }

        public void TurnOffMusic()
        {
            if (isMusicPlaying)
            {
                mediaPlayer.Close();
                isMusicPlaying = false;
            }
        }

        public void TurnOnMusic()
        {
            if (!isMusicPlaying)
            {
                mediaPlayer.Open(new Uri(tempFilePath, UriKind.Absolute));
                mediaPlayer.Play();
                isMusicPlaying = true;
            }
        }

        private void ReplayMusic()
        {
            mediaPlayer.Position = TimeSpan.Zero;
            mediaPlayer.Play();
        }
    }
}