using System.Collections.Generic;
using UnityEngine;

public class GridTargetingService
{
    private static readonly Vector2Int[] CardinalDirs =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public void ShowAttackRange(
        IReadOnlyDictionary<Vector2Int, GridCell> grid,
        Vector2Int origin, int range, bool isPlayerAttacking, Material rangeMaterial)
    {
        if (range <= 0) return;

        var queue = new Queue<(Vector2Int pos, int rem)>();
        var visited = new HashSet<Vector2Int> { origin };
        queue.Enqueue((origin, range));

        while (queue.Count > 0)
        {
            var (pos, rem) = queue.Dequeue();
            if (rem <= 0) continue;

            foreach (var dir in CardinalDirs)
            {
                Vector2Int next = pos + dir;
                if (!grid.TryGetValue(next, out GridCell cell) || visited.Contains(next)) continue;
                if (!cell.IsWalkable) continue;
                if (cell.OccupiedCard != null && cell.IsPlayerSpawnCell == isPlayerAttacking) continue;

                visited.Add(next);
                queue.Enqueue((next, rem - 1));

                if (next != origin) cell.ShowAttackRange(rangeMaterial);
            }
        }
    }

    public void ShowSkillRange(
        IReadOnlyDictionary<Vector2Int, GridCell> grid,
        Vector2Int origin, int range, string subType, CardBase caster, Material rangeMaterial)
    {
        if (range <= 0 || caster == null) return;

        bool targetEnemy = subType is AppConstants.SkillType.DAMAGE or AppConstants.SkillType.DEBUFF or AppConstants.SkillType.CONTROL;
        bool targetAlly = subType is AppConstants.SkillType.HEAL or AppConstants.SkillType.BUFF or AppConstants.SkillType.CLEANSE;

        var queue = new Queue<(Vector2Int pos, int rem)>();
        var visited = new HashSet<Vector2Int> { origin };
        queue.Enqueue((origin, range));

        while (queue.Count > 0)
        {
            var (pos, rem) = queue.Dequeue();
            if (rem <= 0) continue;

            foreach (var dir in CardinalDirs)
            {
                Vector2Int next = pos + dir;
                if (!grid.TryGetValue(next, out GridCell cell) || visited.Contains(next) || !cell.IsWalkable) continue;

                visited.Add(next);
                queue.Enqueue((next, rem - 1));
                if (next == origin) continue;

                cell.ShowAttackRange(rangeMaterial);
                var ui = cell.GetComponent<TargetUI>();
                if (ui == null) continue;

                if (cell.OccupiedCard != null)
                {
                    bool sameTeam = cell.OccupiedCard.Team == caster.Team;
                    if ((targetEnemy && !sameTeam) || (targetAlly && sameTeam))
                        TriggerTargetUI(ui, subType);
                }
                else if (subType == AppConstants.SkillType.SUMMON)
                {
                    ui.ShowSummonTargetPanelUI();
                }
            }
        }
    }

    public static bool IsValidSkillTarget(string subType, CardBase caster, CardBase target)
    {
        if (caster == null || target == null) return false;
        return subType switch
        {
            AppConstants.SkillType.DAMAGE or AppConstants.SkillType.DEBUFF or AppConstants.SkillType.CONTROL => target.Team != caster.Team,
            AppConstants.SkillType.HEAL or AppConstants.SkillType.BUFF or AppConstants.SkillType.CLEANSE => target.Team == caster.Team,
            _ => true
        };
    }

    private static void TriggerTargetUI(TargetUI ui, string subType)
    {
        switch (subType)
        {
            case AppConstants.SkillType.DAMAGE: ui.ShowDamageTargetPanelUI(); break;
            case AppConstants.SkillType.HEAL: ui.ShowHealTargetPanelUI(); break;
            case AppConstants.SkillType.BUFF: ui.ShowBuffTargetPanelUI(); break;
            case AppConstants.SkillType.DEBUFF: ui.ShowDebuffTargetPanelUI(); break;
            case AppConstants.SkillType.CLEANSE: ui.ShowCleanseTargetPanelUI(); break;
            case AppConstants.SkillType.CONTROL: ui.ShowControlTargetPanelUI(); break;
            case AppConstants.SkillType.SUMMON: ui.ShowSummonTargetPanelUI(); break;
        }
    }
}
