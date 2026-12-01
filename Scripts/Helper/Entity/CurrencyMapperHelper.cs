
public static class CurrencyMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Currencies ToEntity(CurrencyCreateDTO dto)
    {
        if (dto == null) return null;

        Currencies entity = new Currencies
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Currencies UpdateEntity(Currencies entity, CurrencyUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Currencies ApplyToEntity(Currencies entity, CurrencyCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.CodeName = dto.CodeName;
        entity.Image = dto.Image;

        return entity;
    }

    private static Currencies ApplyToEntity(Currencies entity, CurrencyUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.CodeName = dto.CodeName;
        entity.Image = dto.Image;

        return entity;
    }
}
