using System.Collections.Generic;
using System.Linq;

public class RealmProgressNode
{
    public RealmStep Step { get; set; }
    public RealmAscension Ascension { get; set; }
    public RealmMajor Major { get; set; }
}

public static class RealmProgressHelper
{
    // Key = Step (1-2 chữ số) + Ascension (2 chữ số) + Major (3 chữ số)
    // Ví dụ: 1-1-1 => 101001, 1-26-1 => 126001, 20-26-100 => 2026100
    public static int MakeKey(int stepOrder, int ascensionOrder, int majorOrder)
        => stepOrder * 100000 + ascensionOrder * 1000 + majorOrder;

    public static SortedDictionary<int, RealmProgressNode> GetByBranchId(uint branchId)
    {
        var result = new SortedDictionary<int, RealmProgressNode>();

        var steps = UserGameDataCache.RealmStep.ToDictionary(x => x.Id);
        var ascensions = UserGameDataCache.RealmAscension.ToDictionary(x => x.Id);
        var majors = UserGameDataCache.RealmMajor.ToDictionary(x => x.Id);

        var ascensionsByStep = UserGameDataCache.RealmStepAscension
            .ToLookup(x => x.RealmStepId, x => x.RealmAscensionId);
        var majorsByAscension = UserGameDataCache.RealmAscensionMajor
            .ToLookup(x => x.RealmAscensionId, x => x.RealmMajorId);

        foreach (var branchStep in UserGameDataCache.RealmBranchStep.Where(x => x.RealmBranchId == branchId))
        {
            if (!steps.TryGetValue(branchStep.RealmStepId, out var step)) continue;

            foreach (var ascensionId in ascensionsByStep[step.Id])
            {
                if (!ascensions.TryGetValue(ascensionId, out var ascension)) continue;

                foreach (var majorId in majorsByAscension[ascension.Id])
                {
                    if (!majors.TryGetValue(majorId, out var major)) continue;

                    int key = MakeKey(step.OrderIndex, ascension.OrderIndex, major.OrderIndex);
                    result[key] = new RealmProgressNode
                    {
                        Step = step,
                        Ascension = ascension,
                        Major = major
                    };
                }
            }
        }

        return result;
    }
}