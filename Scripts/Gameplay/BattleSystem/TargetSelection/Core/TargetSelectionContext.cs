public class TargetSelectionContext
{
    public GridCell CasterCell { get; }
    public GridCell CastTargetCell { get; }
    public Patterns SkillPattern { get; }
    public IGridBoardQuery Board { get; }
    public ICardRosterQuery Roster { get; }

    public TargetSelectionContext(
        GridCell casterCell,
        GridCell castTargetCell,
        Patterns skillPattern,
        IGridBoardQuery board,
        ICardRosterQuery roster)
    {
        CasterCell = casterCell;
        CastTargetCell = castTargetCell;
        SkillPattern = skillPattern;
        Board = board;
        Roster = roster;
    }
}
