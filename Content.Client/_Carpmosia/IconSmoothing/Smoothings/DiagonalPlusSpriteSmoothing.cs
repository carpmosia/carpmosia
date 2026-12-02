using Robust.Client.GameObjects;
using Robust.Shared.Utility;

namespace Content.Client.IconSmoothing.Smoothings;

/// <summary>
/// Calculates a sprite state from Cardinal Direction flags.
/// Different from DiagonalSpriteSmoothing in that it provides information on which entities are connected, rather than a strict binary.
/// </summary>
public sealed partial class DiagonalPlusSpriteSmoothing : CornerSpriteSmoothing
{
    public override void InitializeStates(Entity<SpriteComponent> entity, SpriteSystem sprite)
    {
        sprite.LayerMapSet(entity.AsNullable(), LayerKey, sprite.AddRsiLayer(entity.AsNullable(), Base + 0, index: Index));
    }

    public override IEnumerable<SpriteLayer> EnumerateStates(HashSet<string>?[] layers, Entity<SpriteComponent> entity, SpriteSystem sprite)
    {
        if (!GetCorners(2, out var mask))
        {
            DebugTools.Assert($"Hardcoded check in {nameof(DiagonalSpriteSmoothing)} failed to return a mask!");
            yield break;
        }

        var match = Direction8Flag.None;
        for (byte i = 0; i <= (byte)Direction.East; i++)
        {
            if (layers[i] is { } keys && keys.Overlaps(Mask))
                match |= (Direction8Flag)(1 << i);
        }

        yield return new SpriteLayer(LayerKey, GetState((byte)(match & mask)));
    }

    private string GetState(byte match)
    {
        return Base + match;
    }
}
