public static class SelectedFigura
{
    public static FiguraData Data;     // untuk scene detail
    public static int PrefabIndex;     // untuk scene AR

    public static void Set(FiguraData d)
    {
        Data = d;
        PrefabIndex = d != null ? d.prefabIndex : 0;
    }

    public static void Reset()
    {
        Data = null;
        PrefabIndex = 0;
    }
}