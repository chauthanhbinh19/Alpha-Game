public interface IGridBoardQuery
{
    bool IsAvailable { get; }
    GridCell GetCellAt(int x, int y);
}
