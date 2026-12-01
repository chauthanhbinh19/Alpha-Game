
public static class HIDCMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HIDCs ToEntity(HIDCCreateDTO dto)
    {
        if (dto == null) return null;

        HIDCs entity = new HIDCs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HIDCs UpdateEntity(HIDCs entity, HIDCUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HIDCs ApplyToEntity(HIDCs entity, HIDCCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HIDCs ApplyToEntity(HIDCs entity, HIDCUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
