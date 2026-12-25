public class UserRealms
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string ObjectId { get; set; }
    public int VRealmPathId { get; set; }
    public int VRealmBranchId { get; set; }
    public int VRealmStepId { get; set; }
    public int VRealmAscensionId { get; set; }
    public int VRealmMajorId { get; set; }
    public int SRealmPathId { get; set; }
    public int SRealmBranchId { get; set; }
    public int SRealmStepId { get; set; }
    public int SRealmAscensionId { get; set; }
    public int SRealmMajorId { get; set; }
    public int ARealmPathId { get; set; }
    public int ARealmBranchId { get; set; }
    public int ARealmStepId { get; set; }
    public int ARealmAscensionId { get; set; }
    public int ARealmMajorId { get; set; }
    public long VCurrentExperience { get; set; }
    public long SCurrentExperience { get; set; }
    public long ACurrentExperience { get; set; }
    public UserRealms()
    {

    }
}
