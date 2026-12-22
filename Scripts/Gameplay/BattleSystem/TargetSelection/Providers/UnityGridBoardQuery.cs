public class UnityGridBoardQuery : IGridBoardQuery
{
    public bool IsAvailable => GridManager.Instance != null;

    public GridCell GetCellAt(int x, int y)
    {
        return GridManager.Instance != null ? GridManager.Instance.GetCellAt(x, y) : null;
    }
}
