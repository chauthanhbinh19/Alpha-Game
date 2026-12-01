
public static class ModuleMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Modules ToEntity(ModuleCreateDTO dto)
    {
        if (dto == null) return null;

        Modules entity = new Modules
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Modules UpdateEntity(Modules entity, ModuleUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Modules ApplyToEntity(Modules entity, ModuleCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Modules ApplyToEntity(Modules entity, ModuleUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
