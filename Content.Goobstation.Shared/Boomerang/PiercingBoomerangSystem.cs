using Content.Shared.Throwing;
using Content.Trauma.Common.Throwing;

namespace Content.Goobstation.Shared.Boomerang;

public sealed partial class PiercingBoomerangSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<PiercingBoomerangComponent, ThrownEvent>(OnThrown);
        SubscribeLocalEvent<PiercingBoomerangComponent, BeforeDamageOtherOnHitEvent>(OnBeforeDamage,
            after: new[] { typeof(BoomerangSystem) });
    }

    private void OnThrown(Entity<PiercingBoomerangComponent> ent, ref ThrownEvent args)
    {
        ent.Comp.HitCount = 0;
        Dirty(ent);
    }

    private void OnBeforeDamage(Entity<PiercingBoomerangComponent> ent, ref BeforeDamageOtherOnHitEvent args)
    {
        if (args.Cancelled)
        {
            if (!TryComp(ent, out BoomerangComponent? boomerang) || !boomerang.IsReturning)
                return;

            args.Cancelled = false;
        }

        var falloff = Math.Clamp(ent.Comp.DamageFalloff, 0f, 1f);
        args.BaseDamage *= MathF.Pow(falloff, ent.Comp.HitCount);
        ent.Comp.HitCount++;
        Dirty(ent);
    }
}
