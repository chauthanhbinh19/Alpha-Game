
public static class UpgradeMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Upgrades ToEntity(UpgradeCreateDTO dto)
    {
        if (dto == null) return null;

        Upgrades entity = new Upgrades
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Upgrades UpdateEntity(Upgrades entity, UpgradeUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Upgrades ApplyToEntity(Upgrades entity, UpgradeCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Upgrades ApplyToEntity(Upgrades entity, UpgradeUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
