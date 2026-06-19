using UnityEngine;
using UnityEngine.Tilemaps;

public class MapWorldBuilder : MonoBehaviour
{
    [SerializeField] private Tilemap WorldTileMap;
    [SerializeField] private TileBase GrassTile;
    void Start()
    {
        GameEventBus.OnMapFinishBuild += BuildWorldMap;
    }

    private void BuildWorldMap(Tile[,] WorldMapData, int width, int length)
    {
        for (int y = 0; y < length; y++)
            for (int x = 0; x < width; x++)
            {
                switch (WorldMapData[x, y].tileType)
                {
                    case TileType.Air:
                        continue;

                    default:
                        BuildOnTileMap(WorldMapData[x, y].tileType, x - width / 2, y - length / 2);
                        break;
                }
            }
    }

    private void BuildOnTileMap(TileType tileType, int x, int y)
    {
        switch (tileType)
        {
            case TileType.Grass:
                WorldTileMap.BoxFill(new(x, y), GrassTile, x, y, x, y);
                break;
        }

    }
}
