
public static class HISNMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HISNs ToEntity(HISNCreateDTO dto)
    {
        if (dto == null) return null;

        HISNs entity = new HISNs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HISNs UpdateEntity(HISNs entity, HISNUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HISNs ApplyToEntity(HISNs entity, HISNCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HISNs ApplyToEntity(HISNs entity, HISNUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
