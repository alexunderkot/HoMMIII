using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using WinLab5_HoMMIII.Models;

namespace WinLab5_HoMMIII.Models
{

    public class GameState
    {
        public GameMap Map { get; set; }
        public Hero Hero { get; set; }
        public Player Player { get; set; }

        public static void Save(GameState state, string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(state, options);
            File.WriteAllText(filePath, json);
        }

        public static GameState Load(string filePath)
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<GameState>(json);
        }
    }
}
