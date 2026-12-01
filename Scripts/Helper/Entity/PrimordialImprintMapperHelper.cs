
public static class PrimordialImprintMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static PrimordialImprints ToEntity(PrimordialImprintCreateDTO dto)
    {
        if (dto == null) return null;

        PrimordialImprints entity = new PrimordialImprints
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static PrimordialImprints UpdateEntity(PrimordialImprints entity, PrimordialImprintUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static PrimordialImprints ApplyToEntity(PrimordialImprints entity, PrimordialImprintCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static PrimordialImprints ApplyToEntity(PrimordialImprints entity, PrimordialImprintUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
