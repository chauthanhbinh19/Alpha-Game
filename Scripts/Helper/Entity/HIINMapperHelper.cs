
public static class HIINMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HIINs ToEntity(HIINCreateDTO dto)
    {
        if (dto == null) return null;

        HIINs entity = new HIINs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HIINs UpdateEntity(HIINs entity, HIINUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HIINs ApplyToEntity(HIINs entity, HIINCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HIINs ApplyToEntity(HIINs entity, HIINUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
