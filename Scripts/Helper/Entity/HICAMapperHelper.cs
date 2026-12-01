
public static class HICAMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static HICAs ToEntity(HICACreateDTO dto)
    {
        if (dto == null) return null;

        HICAs entity = new HICAs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static HICAs UpdateEntity(HICAs entity, HICAUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static HICAs ApplyToEntity(HICAs entity, HICACreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static HICAs ApplyToEntity(HICAs entity, HICAUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
