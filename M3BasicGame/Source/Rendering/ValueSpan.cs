namespace M3BasicGame.Rendering;

public readonly record struct ValueSpan(float From, float To)
{
    public float At(float part) => From + (To - From) * part;
}
