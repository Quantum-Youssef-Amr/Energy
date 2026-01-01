using Unity.Mathematics;
using UnityEngine;

public class TileMapController : MonoBehaviour
{
    [SerializeField] private int width = 5, length = 5;
    [Space(8), Header("Noise settings")]
    [SerializeField] private float noiseZoom, LandThreshold;
    public Tile[,] Map { get; private set; }

    void Awake()
    {
        // for testing: the map will be from the stored data
        // generating for the first time

        // if(Map){
        // this.Map = loadedMap
        // return
        // }

        InitMap(width, length);
    }

    private void InitMap(int width, int length)
    {
        for (int y = 0; y < length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Map[x, y] = new();
            }
        }
    }

    void Start()
    {
        BuildMap();
        GameEventBus.OnMapFinishBuild?.Invoke(Map, width, length);
    }

    private void BuildMap()
    {
        for (int y = 0; y < length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float m_noiseValue = noise.cnoise(new float2(x, y) * noiseZoom);
                if (m_noiseValue > LandThreshold)
                    Map[x, y].tileType = TileType.Grass;
            }
        }
    }
}

public struct Tile
{
    public TileType tileType;
    public bool is_empty;

    public Tile(TileType tileType = TileType.Air, bool is_empty = true)
    {
        this.tileType = tileType;
        this.is_empty = is_empty;
    }
}

public enum TileType
{
    Air,
    Grass
}
