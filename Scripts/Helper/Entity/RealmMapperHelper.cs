
public static class RealmMapperHelper
{
    // =========================================================
    // 1. REALM PATH
    // =========================================================

    public static RealmPath ToEntity(RealmPathCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmPath entity = new RealmPath();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmPath UpdateEntity(RealmPath entity, RealmPathUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmPath ApplyToEntity(RealmPath entity, RealmPathCreateDTO dto)
    {
        entity.CodeName = dto.CodeName;
        entity.DisplayName = dto.DisplayName;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
        return entity;
    }

    // =========================================================
    // 2. REALM BRANCH
    // =========================================================

    public static RealmBranch ToEntity(RealmBranchCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmBranch entity = new RealmBranch();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmBranch UpdateEntity(RealmBranch entity, RealmBranchUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmBranch ApplyToEntity(RealmBranch entity, RealmBranchCreateDTO dto)
    {
        entity.CodeName = dto.CodeName;
        entity.DisplayName = dto.DisplayName;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
        return entity;
    }

    // =========================================================
    // 3. REALM STEP
    // =========================================================

    public static RealmStep ToEntity(RealmStepCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmStep entity = new RealmStep();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmStep UpdateEntity(RealmStep entity, RealmStepUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmStep ApplyToEntity(RealmStep entity, RealmStepCreateDTO dto)
    {
        entity.CodeName = dto.CodeName;
        entity.DisplayName = dto.DisplayName;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        entity.Description = dto.Description;
        return entity;
    }

    // =========================================================
    // 4. REALM ASCENSION
    // =========================================================

    public static RealmAscension ToEntity(RealmAscensionCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmAscension entity = new RealmAscension();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmAscension UpdateEntity(RealmAscension entity, RealmAscensionUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmAscension ApplyToEntity(RealmAscension entity, RealmAscensionCreateDTO dto)
    {
        entity.CodeName = dto.CodeName;
        entity.DisplayName = dto.DisplayName;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        entity.Description = dto.Description;
        return entity;
    }

    // =========================================================
    // 5. REALM MAJOR
    // =========================================================

    public static RealmMajor ToEntity(RealmMajorCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmMajor entity = new RealmMajor();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmMajor UpdateEntity(RealmMajor entity, RealmMajorUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmMajor ApplyToEntity(RealmMajor entity, RealmMajorCreateDTO dto)
    {
        entity.CodeName = dto.CodeName;
        entity.DisplayName = dto.DisplayName;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        entity.Description = dto.Description;
        return entity;
    }

    // =========================================================
    // 6. REALM PATH BRANCH
    // =========================================================

    public static RealmPathBranch ToEntity(RealmPathBranchCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmPathBranch entity = new RealmPathBranch();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmPathBranch UpdateEntity(RealmPathBranch entity, RealmPathBranchUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmPathBranch ApplyToEntity(RealmPathBranch entity, RealmPathBranchCreateDTO dto)
    {
        entity.RealmPathId = dto.RealmPathId;
        entity.RealmBranchId = dto.RealmBranchId;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        return entity;
    }

    // =========================================================
    // 7. REALM STEP ASCENSION
    // =========================================================

    public static RealmStepAscension ToEntity(RealmStepAscensionCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmStepAscension entity = new RealmStepAscension();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmStepAscension UpdateEntity(RealmStepAscension entity, RealmStepAscensionUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmStepAscension ApplyToEntity(RealmStepAscension entity, RealmStepAscensionCreateDTO dto)
    {
        entity.RealmStepId = dto.RealmStepId;
        entity.RealmAscensionId = dto.RealmAscensionId;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        return entity;
    }

    // =========================================================
    // 8. REALM ASCENSION MAJOR
    // =========================================================

    public static RealmAscensionMajor ToEntity(RealmAscensionMajorCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmAscensionMajor entity = new RealmAscensionMajor();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmAscensionMajor UpdateEntity(RealmAscensionMajor entity, RealmAscensionMajorUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmAscensionMajor ApplyToEntity(RealmAscensionMajor entity, RealmAscensionMajorCreateDTO dto)
    {
        entity.RealmAscensionId = dto.RealmAscensionId;
        entity.RealmMajorId = dto.RealmMajorId;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        return entity;
    }

    // =========================================================
    // 9. REALM BRANCH STEP
    // =========================================================

    public static RealmBranchStep ToEntity(RealmBranchStepCreateDTO dto)
    {
        if (dto == null) return null!;

        RealmBranchStep entity = new RealmBranchStep();
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    public static RealmBranchStep UpdateEntity(RealmBranchStep entity, RealmBranchStepUpdateDTO dto)
    {
        if (entity == null || dto == null) return null!;

        entity.Id = dto.Id;
        entity = ApplyToEntity(entity, dto);
        return entity;
    }

    private static RealmBranchStep ApplyToEntity(RealmBranchStep entity, RealmBranchStepCreateDTO dto)
    {
        entity.RealmBranchId = dto.RealmBranchId;
        entity.RealmStepId = dto.RealmStepId;
        entity.OrderIndex = dto.OrderIndex;
        entity.StatMultiplier = dto.StatMultiplier;
        entity.ExpMultiplier = dto.ExpMultiplier;
        return entity;
    }
}
