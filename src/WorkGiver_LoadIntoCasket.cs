namespace CryptosleepTweaks;

/// <summary>Carries things designated for loading into a cryptosleep casket.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class WorkGiver_LoadIntoCasket : WorkGiver_Scanner
{
    public override PathEndMode PathEndMode => PathEndMode.OnCell;

    public override Danger MaxPathDanger(Pawn pawn) => Danger.Deadly;

    public override bool ShouldSkip(Pawn pawn, bool forced = false) => !CasketLoadTracker.For(pawn.Map).Any;

    public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn) =>
        CasketLoadTracker.For(pawn.Map).DesignatedThings;

    public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false) =>
        t != pawn
        && !t.IsForbidden(pawn)
        && pawn.CanReserve(t, 1, -1, null, forced)
        && CasketLoadTracker.For(pawn.Map).CasketFor(pawn, t, forced) != null;

    public override Job? JobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
        var casket = CasketLoadTracker.For(pawn.Map).CasketFor(pawn, t, forced);
        return casket == null ? null : CasketLoading.MakeCarryJob(t, casket);
    }
}
