namespace GIK299_L2_Labbgrupp39;

public static class UtilExtensions
{
    /*
     Generisk extension method som gör det möjligt att iterera över
     en samling med tillgång till både element och index, utan att
     behöva upprepa en traditionell for-loop.
     */
    public static void ForEachIndexed<T>(
        this IEnumerable<T> collection, Action<int, T> action)
    {
        var index = 0;

        foreach (var item in collection)
        {
            action(index++, item);
        }
    }
}