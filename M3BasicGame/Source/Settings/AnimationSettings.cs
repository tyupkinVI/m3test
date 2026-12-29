// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

namespace M3BasicGame.Settings;

/// <summary>Настройки анимаций: animation.json. Длительности в секундах.</summary>
public sealed record AnimationSettings
{
    public required float SwapDuration { get; init; }
    public required float VanishDuration { get; init; }
    public required float OneCellFallDuration { get; init; }
    public required DestroyerAnimationSettings Destroyer { get; init; }
    public required ShatterAnimationSettings Shatter { get; init; }
    public required SelectionAnimationSettings Selection { get; init; }

    public void Validate()
    {
        SettingsException.Require(
            SwapDuration > 0 && VanishDuration > 0 && OneCellFallDuration > 0,
            "animation.json: все длительности должны быть больше 0.");
        Destroyer.Validate();
        Shatter.Validate();
    }
}

/// <summary>Полёт Разрушителя.</summary>
public sealed record DestroyerAnimationSettings
{
    /// <summary>Время полёта через одну клетку на полной скорости.</summary>
    public required float CellDuration { get; init; }

    /// <summary>Время разгона до полной скорости.</summary>
    public required float AccelerationDuration { get; init; }

    /// <summary>За сколько тает след.</summary>
    public required float TrailDuration { get; init; }

    public required float TrailOpacity { get; init; }

    public void Validate()
    {
        SettingsException.Require(CellDuration > 0 && TrailDuration > 0,
            "animation.json: cellDuration и trailDuration в destroyer должны быть больше 0.");
        SettingsException.Require(AccelerationDuration >= 0,
            "animation.json: accelerationDuration не может быть отрицательным.");
        SettingsException.Require(TrailOpacity is >= 0 and <= 1,
            "animation.json: trailOpacity должен быть от 0 до 1.");
    }
}

/// <summary>Раскалывание уничтоженного элемента на осколки. Расстояния в клетках.</summary>
public sealed record ShatterAnimationSettings
{
    public required float FlashDuration { get; init; }

    /// <summary>На сколько осколков делится сторона картинки.</summary>
    public required int PartsPerSide { get; init; }

    /// <summary>Наибольшая начальная скорость осколка, клеток в секунду.</summary>
    public required float PartSpeed { get; init; }

    /// <summary>Наибольшая скорость вращения осколка, радиан в секунду.</summary>
    public required float PartSpin { get; init; }

    public required float PartGravity { get; init; }

    /// <summary>Наибольшее время жизни осколка.</summary>
    public required float PartDuration { get; init; }

    public required float GlowOpacity { get; init; }

    public void Validate()
    {
        SettingsException.Require(FlashDuration > 0 && PartDuration > 0,
            "animation.json: flashDuration и partDuration в shatter должны быть больше 0.");
        SettingsException.Require(PartsPerSide is >= 1 and <= 8,
            "animation.json: partsPerSide должен быть от 1 до 8.");
        SettingsException.Require(PartSpeed >= 0 && PartSpin >= 0 && PartGravity >= 0,
            "animation.json: partSpeed, partSpin и partGravity не могут быть отрицательными.");
        SettingsException.Require(GlowOpacity is >= 0 and <= 1,
            "animation.json: glowOpacity должен быть от 0 до 1.");
    }
}

/// <summary>Анимация выделенного элемента.</summary>
public sealed record SelectionAnimationSettings
{
    public required float SwingAngle { get; init; }
    public required float SwingSpeed { get; init; }
    public required float PulseAmount { get; init; }
    public required float PulseSpeed { get; init; }
}
