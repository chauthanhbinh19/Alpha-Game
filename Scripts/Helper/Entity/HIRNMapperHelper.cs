
public static class HIRNMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HIRNs ToEntity(HIRNCreateDTO dto)
    {
        if (dto == null) return null;

        HIRNs entity = new HIRNs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HIRNs UpdateEntity(HIRNs entity, HIRNUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HIRNs ApplyToEntity(HIRNs entity, HIRNCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HIRNs ApplyToEntity(HIRNs entity, HIRNUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
