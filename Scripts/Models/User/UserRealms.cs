public class UserRealms
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string ObjectId { get; set; }
    public uint VRealmPathId { get; set; }
    public uint VRealmBranchId { get; set; }
    public uint VRealmStepId { get; set; }
    public uint VRealmAscensionId { get; set; }
    public uint VRealmMajorId { get; set; }
    public uint SRealmPathId { get; set; }
    public uint SRealmBranchId { get; set; }
    public uint SRealmStepId { get; set; }
    public uint SRealmAscensionId { get; set; }
    public uint SRealmMajorId { get; set; }
    public uint ARealmPathId { get; set; }
    public uint ARealmBranchId { get; set; }
    public uint ARealmStepId { get; set; }
    public uint ARealmAscensionId { get; set; }
    public uint ARealmMajorId { get; set; }
    public long VCurrentExperience { get; set; }
    public long SCurrentExperience { get; set; }
    public long ACurrentExperience { get; set; }
    public UserRealms()
    {

    }
}
