using UnityEngine;
using UnityEngine.Tilemaps;

namespace Eshikivo.Tilemaps
{
    public class TilemapUtils
    {
        public static TileBase[][] CreateTileBaseMatrix(Tilemap tilemap)
        {
            var cellBounds = tilemap.cellBounds;
            var width = cellBounds.max.x - cellBounds.min.x;
            var height = cellBounds.max.y - cellBounds.min.y;

            if (width == 0 || height == 0)
            {
                Debug.LogWarning($"Invalid tilemap bounds for {tilemap.name}: width={width}, height={height}");
                return null;
            }

            var allPositionsWithin = cellBounds.allPositionsWithin;
            
            TileBase[][] tiles = new TileBase[width][];
            
            int index = 0;
            foreach (var position in allPositionsWithin)
            {
                int row = index % width;
                int col = index / width;

                if (col == 0)
                {
                    tiles[row] = new TileBase[height];
                }
                
                TileBase tile = tilemap.HasTile(position) ? tilemap.GetTile(position) : null;

                tiles[row][col] = tile;

                index++;
            }

            return tiles;
        }
    }
}