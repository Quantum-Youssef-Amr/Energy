using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapWorldBuilder : MonoBehaviour
{
    [SerializeField] private Tilemap WorldTileMap;
    void Start()
    {
        GameEventBus.OnMapFinishBuild += BuildWorldMap;
    }

    private void BuildWorldMap(Tile[,] WorldMapData, int width, int length)
    {
        for (int y = 0; y < length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                switch (WorldMapData[x, y].tileType)
                {
                    case TileType.Air:
                        continue;

                    default:
                        BuildOnTileMap(WorldMapData[x, y].tileType, x, y);
                        break;
                }
            }
        }
    }

    private void BuildOnTileMap(TileType tileType, int x, int y)
    {


    }
}
