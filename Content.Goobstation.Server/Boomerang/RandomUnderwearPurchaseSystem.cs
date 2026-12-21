using Content.Goobstation.Shared.Boomerang;
using Content.Shared.Hands.EntitySystems;
using Robust.Shared.Random;

namespace Content.Goobstation.Server.Boomerang;

public sealed partial class RandomUnderwearPurchaseSystem : EntitySystem
{
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly SharedHandsSystem _hands = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<MetaDataComponent, RandomUnderwearPurchaseEvent>(OnPurchased);
    }

    private void OnPurchased(EntityUid uid, MetaDataComponent _, ref RandomUnderwearPurchaseEvent args)
    {
        if (args.Variants.Count == 0)
            return;

        var product = Spawn(_random.Pick(args.Variants), Transform(uid).Coordinates);

        EntityManager.AddComponents(product, args.Mechanics, removeExisting: false);
        _hands.PickupOrDrop(uid, product);
    }
}
