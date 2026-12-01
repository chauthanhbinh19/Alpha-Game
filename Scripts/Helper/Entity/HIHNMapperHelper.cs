
public static class HIHNMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HIHNs ToEntity(HIHNCreateDTO dto)
    {
        if (dto == null) return null;

        HIHNs entity = new HIHNs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HIHNs UpdateEntity(HIHNs entity, HIHNUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HIHNs ApplyToEntity(HIHNs entity, HIHNCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HIHNs ApplyToEntity(HIHNs entity, HIHNUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
