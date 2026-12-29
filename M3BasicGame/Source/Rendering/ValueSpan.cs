namespace M3BasicGame.Rendering;

/// <summary>Величина, которая меняется от From до To.</summary>
public readonly record struct ValueSpan(float From, float To)
{
    /// <param name="part">Доля пути: 0 — From, 1 — To.</param>
    public float At(float part) => From + (To - From) * part;
}
