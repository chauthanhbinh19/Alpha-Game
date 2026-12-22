using UnityEngine;

public class CardStatusBarPresenter
{
    private readonly CardStatusViewBindings _bindings;

    public CardStatusBarPresenter(CardStatusViewBindings bindings)
    {
        _bindings = bindings;
    }

    public void Render(CardBase cardData)
    {
        if (cardData == null || _bindings == null) return;

        float healthRatio = GetRatio(cardData.CurrentHealth, cardData.Health);
        float shieldRatio = GetRatio(cardData.CurrentShieldStrength, cardData.ShieldStrength);

        if (_bindings.HealthSlider != null)
        {
            _bindings.HealthSlider.maxValue = 1f;
            _bindings.HealthSlider.value = healthRatio;
        }

        if (_bindings.ManaSlider != null)
        {
            _bindings.ManaSlider.maxValue = 1f;
        }

        if (_bindings.ShieldSlider != null)
        {
            _bindings.ShieldSlider.maxValue = 1f;
            _bindings.ShieldSlider.value = shieldRatio;
        }

        if (_bindings.HealthRatioText != null)
        {
            _bindings.HealthRatioText.text = $"x{FormatMultiplier(cardData.CurrentHealth, cardData.Health)}";
        }

        if (_bindings.ShieldRatioText != null)
        {
            _bindings.ShieldRatioText.text = $"x{FormatMultiplier(cardData.CurrentShieldStrength, cardData.ShieldStrength)}";
        }
    }

    private static string FormatMultiplier(double current, double maximum)
        => maximum > 0.0 ? $"{(current / maximum):0.##}" : "0";

    private static float GetRatio(double current, double maximum)
    {
        if (maximum <= 0.0) return 0f;

        double ratio = current / maximum;
        return double.IsFinite(ratio) ? Mathf.Clamp01((float)ratio) : 0f;
    }
}
