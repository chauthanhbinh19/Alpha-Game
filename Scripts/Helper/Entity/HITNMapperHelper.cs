
public static class HITNMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HITNs ToEntity(HITNCreateDTO dto)
    {
        if (dto == null) return null;

        HITNs entity = new HITNs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HITNs UpdateEntity(HITNs entity, HITNUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HITNs ApplyToEntity(HITNs entity, HITNCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HITNs ApplyToEntity(HITNs entity, HITNUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
