
public static class SSWNMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static SSWNs ToEntity(SSWNCreateDTO dto)
    {
        if (dto == null) return null;

        SSWNs entity = new SSWNs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static SSWNs UpdateEntity(SSWNs entity, SSWNUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static SSWNs ApplyToEntity(SSWNs entity, SSWNCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static SSWNs ApplyToEntity(SSWNs entity, SSWNUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
