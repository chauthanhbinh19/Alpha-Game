using System.Collections.Generic;

public static class UserGameDataCache
{
    public static UserPowers UserPower { get; set; } = new UserPowers();
    public static List<RealmPath> RealmPath { get; set; } = new List<RealmPath>();
    public static List<RealmBranch> RealmBranch { get; set; } = new List<RealmBranch>();
    public static List<RealmStep> RealmStep { get; set; } = new List<RealmStep>();
    public static List<RealmAscension> RealmAscension { get; set; } = new List<RealmAscension>();
    public static List<RealmMajor> RealmMajor { get; set; } = new List<RealmMajor>();
    public static List<RealmPathBranch> RealmPathBranch { get; set; } = new List<RealmPathBranch>();
    public static List<RealmStepAscension> RealmStepAscension { get; set; } = new List<RealmStepAscension>();
    public static List<RealmAscensionMajor> RealmAscensionMajor { get; set; } = new List<RealmAscensionMajor>();
    public static List<RealmBranchStep> RealmBranchStep { get; set; } = new List<RealmBranchStep>();
    public static List<Stats> AllStats { get; set; } = new List<Stats>();
    public static List<CardAdmirals> BaseCardAdmirals { get; set; } = new List<CardAdmirals>();
    public static List<CardCaptains> BaseCardCaptains { get; set; } = new List<CardCaptains>();
    public static List<CardColonels> BaseCardColonels { get; set; } = new List<CardColonels>();
    public static List<CardGenerals> BaseCardGenerals { get; set; } = new List<CardGenerals>();
    public static List<CardHeroes> BaseCardHeroes { get; set; } = new List<CardHeroes>();
    public static List<CardMonsters> BaseCardMonsters { get; set; } = new List<CardMonsters>();
    public static List<CardMilitaries> BaseCardMilitaries { get; set; } = new List<CardMilitaries>();
    public static List<CardSoldiers> BaseCardSoldiers { get; set; } = new List<CardSoldiers>();
    public static List<CardSpells> BaseCardSpells { get; set; } = new List<CardSpells>();
    public static List<CardAdmirals> CardAdmirals { get; set; } = new List<CardAdmirals>();
    public static List<CardCaptains> CardCaptains { get; set; } = new List<CardCaptains>();
    public static List<CardColonels> CardColonels { get; set; } = new List<CardColonels>();
    public static List<CardGenerals> CardGenerals { get; set; } = new List<CardGenerals>();
    public static List<CardHeroes> CardHeroes { get; set; } = new List<CardHeroes>();
    public static List<CardMonsters> CardMonsters { get; set; } = new List<CardMonsters>();
    public static List<CardMilitaries> CardMilitaries { get; set; } = new List<CardMilitaries>();
    public static List<CardSoldiers> CardSoldiers { get; set; } = new List<CardSoldiers>();
    public static List<CardSpells> CardSpells { get; set; } = new List<CardSpells>();
}
