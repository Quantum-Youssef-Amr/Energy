using System;
public static class GameEventBus
{
    public static Action<Tile[,]> OnMapFinishBuild;

    public static void CutOldConnection()
    {
        OnMapFinishBuild = null;
    }
}
