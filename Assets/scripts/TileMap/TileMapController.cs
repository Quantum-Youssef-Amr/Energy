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
        Map = new Tile[width, length];
    }

    void Start()
    {
        BuildMap();
    }

    private void BuildMap()
    {
        UnityEngine.Random.InitState(Mathf.RoundToInt(UnityEngine.Random.value * 1000));
        for (float y = 0.0F; y < length; y++)
        {
            for (float x = 0.0F; x < width; x++)
            {
                float xCoord = x / width * noiseZoom;
                float yCoord = y / length * noiseZoom;
                float sample = noise.srnoise(new float2(xCoord, yCoord), 2);
                Map[(int)x, (int)y] = new(
                  sample > LandThreshold ? TileType.Grass : TileType.Air
                );
            }
        }
        GameEventBus.OnMapFinishBuild?.Invoke(Map, width, length);
    }
}

public struct Tile
{
    public TileType tileType;
    public bool is_empty;

    public Tile(TileType tileType = TileType.Grass,
                bool is_empty = true)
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
