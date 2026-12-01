
public static class HICBMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HICBs ToEntity(HICBCreateDTO dto)
    {
        if (dto == null) return null;

        HICBs entity = new HICBs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HICBs UpdateEntity(HICBs entity, HICBUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HICBs ApplyToEntity(HICBs entity, HICBCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HICBs ApplyToEntity(HICBs entity, HICBUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
