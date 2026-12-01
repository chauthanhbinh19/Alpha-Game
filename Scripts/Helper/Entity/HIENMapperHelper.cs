
public static class HIENMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HIENs ToEntity(HIENCreateDTO dto)
    {
        if (dto == null) return null;

        HIENs entity = new HIENs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HIENs UpdateEntity(HIENs entity, HIENUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HIENs ApplyToEntity(HIENs entity, HIENCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HIENs ApplyToEntity(HIENs entity, HIENUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
