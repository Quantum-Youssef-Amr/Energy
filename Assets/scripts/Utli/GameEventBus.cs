using System;
public static class GameEventBus
{
    public static Action<Tile[,], int, int> OnMapFinishBuild;

    public static void CutOldConnection()
    {
        OnMapFinishBuild = null;
    }
}
