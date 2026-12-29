using System.Linq;
using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

/// <summary>Настройки бонусов: bonuses.json.</summary>
public sealed record BonusSettings
{
    public required LineBonusSettings Line { get; init; }
    public required BombBonusSettings Bomb { get; init; }

    public void Validate(BoardSettings board)
    {
        SettingsException.Require(Line.MatchLength >= board.MinMatchLength,
            $"bonuses.json: matchLength бонуса line должен быть не меньше minMatchLength ({board.MinMatchLength}).");
        SettingsException.Require(Bomb.MatchLength > Line.MatchLength,
            $"bonuses.json: matchLength бонуса bomb должен быть больше, чем у line ({Line.MatchLength}).");
        SettingsException.Require(Line.Scale > 0 && Line.DestroyerScale > 0 && Bomb.Scale > 0,
            "bonuses.json: scale и destroyerScale должны быть больше 0.");
        SettingsException.Require(
            !string.IsNullOrWhiteSpace(Line.Texture)
            && !string.IsNullOrWhiteSpace(Line.DestroyerTexture)
            && !string.IsNullOrWhiteSpace(Bomb.Texture),
            "bonuses.json: не указано имя файла картинки.");
        SettingsException.Require(Bomb.ExplosionRadius >= 1, "bonuses.json: explosionRadius должен быть не меньше 1.");
        SettingsException.Require(Bomb.ExplosionDelay > 0, "bonuses.json: explosionDelay должен быть больше 0.");
        Bomb.Effect.Validate();
    }
}

public sealed record LineBonusSettings
{
    /// <summary>Длина ряда, который создаёт бонус.</summary>
    public required int MatchLength { get; init; }

    public required string Texture { get; init; }
    public required float Scale { get; init; }
    public required string DestroyerTexture { get; init; }
    public required float DestroyerScale { get; init; }
}

public sealed record BombBonusSettings
{
    /// <summary>Наименьшая длина ряда, который создаёт бонус.</summary>
    public required int MatchLength { get; init; }

    public required string Texture { get; init; }
    public required float Scale { get; init; }

    /// <summary>Сколько клеток вокруг бонуса разрушает взрыв: 1 — квадрат 3x3.</summary>
    public required int ExplosionRadius { get; init; }

    /// <summary>Время от срабатывания до взрыва в секундах.</summary>
    public required float ExplosionDelay { get; init; }

    public required ExplosionEffectSettings Effect { get; init; }
}

/// <summary>Вид взрыва. Время в секундах, размеры и расстояния в клетках.</summary>
public sealed record ExplosionEffectSettings
{
    /// <summary>Насколько бомба раздувается перед взрывом: 0.3 — на 30 %.</summary>
    public required float SwellAmount { get; init; }

    public required float TrembleDistance { get; init; }
    public required int ChargeSparkCount { get; init; }

    public required float FlashDuration { get; init; }
    public required float BallDuration { get; init; }
    public required Color CoreColor { get; init; }

    public required float WaveDuration { get; init; }
    public required float WaveOpacity { get; init; }

    public required float LightDuration { get; init; }
    public required float LightOpacity { get; init; }

    public required int SparkCount { get; init; }

    /// <summary>Наибольшая начальная скорость искры, клеток в секунду.</summary>
    public required float SparkSpeed { get; init; }

    public required float SparkDuration { get; init; }
    public required Color SparkColor { get; init; }

    public required float ThrowDistance { get; init; }

    /// <summary>Поворот отброшенного элемента в радианах.</summary>
    public required float ThrowAngle { get; init; }

    /// <summary>Размах тряски поля в пикселях.</summary>
    public required float ShakeAmplitude { get; init; }

    public required float ShakeDuration { get; init; }

    /// <summary>Сколько длится самая долгая часть эффекта после взрыва.</summary>
    public float TotalDuration =>
        new[] { FlashDuration, BallDuration, WaveDuration, LightDuration, SparkDuration, ShakeDuration }.Max();

    public void Validate()
    {
        SettingsException.Require(
            FlashDuration > 0 && BallDuration > 0 && WaveDuration > 0
            && LightDuration > 0 && SparkDuration > 0 && ShakeDuration > 0,
            "bonuses.json: длительности в effect должны быть больше 0.");
        SettingsException.Require(WaveOpacity is >= 0 and <= 1 && LightOpacity is >= 0 and <= 1,
            "bonuses.json: waveOpacity и lightOpacity должны быть от 0 до 1.");
        SettingsException.Require(ChargeSparkCount is >= 0 and <= 1000 && SparkCount is >= 0 and <= 1000,
            "bonuses.json: chargeSparkCount и sparkCount должны быть от 0 до 1000.");
        SettingsException.Require(
            SwellAmount >= 0 && TrembleDistance >= 0 && SparkSpeed >= 0 && ThrowDistance >= 0 && ShakeAmplitude >= 0,
            "bonuses.json: swellAmount, trembleDistance, sparkSpeed, throwDistance и shakeAmplitude " +
            "не могут быть отрицательными.");
    }
}
