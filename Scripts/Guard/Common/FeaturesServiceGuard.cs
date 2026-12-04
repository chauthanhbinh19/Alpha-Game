using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FeaturesServiceGuard : IFeaturesService
{
    private readonly FeaturesService _inner;
    private readonly ServiceGuard _guard;

    public FeaturesServiceGuard(FeaturesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Dictionary<string, Features>> GetFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureScienceFictionDTO>> GetScienceFictionFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getScienceFictionFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetScienceFictionFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureResearchDTO>> GetResearchFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getResearchFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetResearchFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureArchiveDTO>> GetArchiveFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getArchiveFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetArchiveFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureUniverseDTO>> GetUniverseFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getUniverseFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetUniverseFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHIINDTO>> GetHIINFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHIINFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHIINFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureSSWNDTO>> GetSSWNFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getSSWNFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetSSWNFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHITNDTO>> GetHITNFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHITNFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHITNFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHIHNDTO>> GetHIHNFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHIHNFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHIHNFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHIENDTO>> GetHIENFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHIENFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHIENFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHICADTO>> GetHICAFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHICAFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHICAFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHIRNDTO>> GetHIRNFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHIRNFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHIRNFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHIDCDTO>> GetHIDCFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHIDCFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHIDCFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHICBDTO>> GetHICBFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHICBFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHICBFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureHISNDTO>> GetHISNFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getHISNFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetHISNFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureModuleDTO>> GetModuleFeaturesByTypeAsync(string type, IStats stat)
    {
        return _guard.RunAsync(
            "features.view.getModuleFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetModuleFeaturesByTypeAsync(type, stat),
            null);
    }

    public Task<Dictionary<string, FeatureUpgradeDTO>> GetUpgradeFeaturesByTypeAsync(string type, IStats stat)
    {
        return _guard.RunAsync(
            "features.view.getUpgradeFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetUpgradeFeaturesByTypeAsync(type, stat),
            null);
    }

    public Task<Dictionary<string, FeatureAnimeDTO>> GetAnimeFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getAnimeFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetAnimeFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeatureMasterDTO>> GetMasterFeaturesByTypeAsync(string type, IStats stat)
    {
        return _guard.RunAsync(
            "features.view.getMasterFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetMasterFeaturesByTypeAsync(type, stat),
            null);
    }

    public Task<Dictionary<string, FeatureRankDTO>> GetRankFeaturesByTypeAsync(string type, IStats stat)
    {
        return _guard.RunAsync(
            "features.view.getRankFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetRankFeaturesByTypeAsync(type, stat),
            null);
    }

    public Task<Dictionary<string, FeatureCosmicImprintDTO>> GetCosmicImprintFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getCosmicImprintFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetCosmicImprintFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeaturePrimordialImprintDTO>> GetPrimordialImprintFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getPrimordialImprintFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetPrimordialImprintFeaturesByTypeAsync(type),
            null);
    }

    public Task<Dictionary<string, FeaturePathOfLordImprintDTO>> GetPathOfLordImprintFeaturesByTypeAsync(string type)
    {
        return _guard.RunAsync(
            "features.view.getPathOfLordImprintFeaturesByTypeAsync",
            Perm.Of(Module.FEATURES, Action.VIEW),
            () => _inner.GetPathOfLordImprintFeaturesByTypeAsync(type),
            null);
    }

}
