using Content.Shared.Hands.EntitySystems;
using Content.Shared.Pointing.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared.Pointing;

public abstract partial class SharedPointingSystem
{
    [Dependency] private SharedHandsSystem _hands = default!;

    [Dependency] private EntityQuery<PointingModifierComponent> _modifierQuery;

    private static readonly EntProtoId DefaultPointer = "PointingArrow";
    private static readonly PointerData DefaultData = new(DefaultPointer, "pointing-phrase-point-self", "pointing-phrase-point-other");

    protected PointerData GetPointerData(EntityUid pointer)
    {
        if (!_hands.TryGetActiveItem(pointer, out var heldItem)
            || !_modifierQuery.TryComp(heldItem, out var modifier))
            return DefaultData;

        return new PointerData(modifier.Pointer, modifier.PhraseSelf, modifier.PhraseOther);
    }
}

public readonly record struct PointerData(EntProtoId Pointer, LocId PhraseSelf, LocId PhraseOther);
