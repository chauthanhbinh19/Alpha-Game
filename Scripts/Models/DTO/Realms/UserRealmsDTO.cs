public sealed class UserRealmsDTO
{
    public string UserId { get; set; } = string.Empty;
    public string ObjectType { get; set; } = string.Empty;

    public double SumVStatMultiplier { get; set; } = 1;
    public double SumSStatMultiplier { get; set; } = 1;
    public double SumAStatMultiplier { get; set; } = 1;

    public double SumVWeightedExp { get; set; }
    public double SumSWeightedExp { get; set; }
    public double SumAWeightedExp { get; set; }

    public double TotalStatMultiplier => SumVStatMultiplier + SumSStatMultiplier + SumAStatMultiplier;
    public double TotalWeightedExp => SumVWeightedExp + SumSWeightedExp + SumAWeightedExp;
}