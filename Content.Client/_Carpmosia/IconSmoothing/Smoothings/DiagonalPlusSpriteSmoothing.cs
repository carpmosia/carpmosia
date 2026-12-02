using Robust.Client.GameObjects;
using Robust.Shared.Utility;

namespace Content.Client.IconSmoothing.Smoothings;

/// <summary>
/// Calculates a sprite state from Cardinal Direction flags.
/// Shrimple as that.
/// </summary>
public sealed partial class DiagonalPlusSpriteSmoothing : CornerSpriteSmoothing
{
    public override void InitializeStates(Entity<SpriteComponent> entity, SpriteSystem sprite)
    {
        sprite.LayerMapSet(entity.AsNullable(), LayerKey, sprite.AddRsiLayer(entity.AsNullable(), Base + 0, index: Index));
    }

    public override IEnumerable<SpriteLayer> EnumerateStates(HashSet<string>?[] layers, Entity<SpriteComponent> entity, SpriteSystem sprite)
    {
        // Skip hardcoded check since I'm not using the value

        var match = Direction8Flag.None;
        for (byte i = 0; i <= (byte)Direction.East; i++)
        {
            if (layers[i] is { } keys && keys.Overlaps(Mask))
                match |= (Direction8Flag)(1 << i);
        }

        yield return new SpriteLayer(LayerKey, GetState(match));
    }

    private string GetState(Direction8Flag match)
    {
        const Direction8Flag fullCorner = Direction8Flag.South | Direction8Flag.SouthEast | Direction8Flag.East;
        DebugTools.Assert((match & ~fullCorner) == 0, "Extra flags in match");

        return (match & fullCorner) switch
        {
            fullCorner
                => Base + 4,
            Direction8Flag.South | Direction8Flag.East // Missing corner
                => Base + 3,
            Direction8Flag.East or (Direction8Flag.East | Direction8Flag.SouthEast) // Added corner doesn't matter
                => Base + 2,
            Direction8Flag.South or (Direction8Flag.South | Direction8Flag.SouthEast) // Added corner doesn't matter
                => Base + 1,
            _ => Base + 0,
        };
    }
}
