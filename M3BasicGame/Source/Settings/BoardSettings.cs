using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

public sealed record BoardSettings
{
    private const int MinKindCount = 3;

    public required int Size { get; init; }
    public required int MinMatchLength { get; init; }
    public required IReadOnlyList<PieceSettings> Pieces { get; init; }
    public required int CellSize { get; init; }
    public required int CellGap { get; init; }
    public required float PieceScale { get; init; }
    public required Color CellColor { get; init; }
    public required Color SelectedCellColor { get; init; }

    public int KindCount => Pieces.Count;

    public int PixelSize => Size * CellSize;

    public void Validate()
    {
        SettingsException.Require(Size > 0, "board.json: size должен быть больше 0.");
        SettingsException.Require(MinMatchLength >= 2, "board.json: minMatchLength должен быть не меньше 2.");
        SettingsException.Require(KindCount >= MinKindCount,
            $"board.json: в pieces должно быть не меньше {MinKindCount} разновидностей.");
        SettingsException.Require(Pieces.All(piece => !string.IsNullOrWhiteSpace(piece?.Texture)),
            "board.json: в pieces есть строка без имени файла.");
        SettingsException.Require(CellSize > 0, "board.json: cellSize должен быть больше 0.");
        SettingsException.Require(CellGap >= 0 && CellGap * 2 < CellSize,
            "board.json: cellGap должен быть не меньше 0 и меньше половины cellSize.");
        SettingsException.Require(PieceScale > 0, "board.json: pieceScale должен быть больше 0.");
    }
}

public sealed record PieceSettings
{
    public required string Texture { get; init; }

    public required Color Color { get; init; }
}
