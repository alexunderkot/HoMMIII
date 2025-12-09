using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using WinLab5_HoMMIII.Models;

namespace WinLab5_HoMMIII.Models
{
    public class GameMap
    {
        public int Width { get; set; }  
        public int Height { get; set; } 
        public Tile[,] Tiles { get; set; } 

        public GameMap(int width, int height)
        {
            Width = width;
            Height = height;
            Tiles = new Tile[width, height];
            InitializeTiles();
        }

        private void InitializeTiles()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Tiles[x, y] = new Tile("Grass", false, x, y); 
                }
            }
        }

        public bool CanMoveToTile(int x, int y, Hero hero)
        {
            Tile targetTile = GetTileAt(x, y);

            if (targetTile == null || targetTile.Impassable)
                return false;

            return targetTile.IsTileWalkable(hero, targetTile);
        }

        public Tile GetTileAt(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return Tiles[x, y];
            }
            return null;
        }

        public void UpdateTile(int x, int y, MapObject mapObject)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                Tiles[x, y].MapObject = mapObject;
            }
        }

        public MapObject FindMapObjectAt(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height) 
            {
                return Tiles[x, y]?.MapObject;
            }
            return null; 
        }
    }

    public class Tile : MapObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string TerrainType { get; set; } 
        public bool Impassable { get; set; }   
        public MapObject MapObject { get; set; } 

        public Tile(string terrainType, bool impassable, int x, int y)
        {
            TerrainType = terrainType;
            Impassable = impassable;
            MapObject = null;
            X = x;
            Y = y;
        }

        public bool IsTileWalkable(Hero hero, Tile tile)
        {
            int distance = Math.Abs(hero.X - tile.X) + Math.Abs(hero.Y - tile.Y);

            if (tile.Impassable || (distance > hero.MovementPoints))
                return false;

            return true;
        }

    }

}
