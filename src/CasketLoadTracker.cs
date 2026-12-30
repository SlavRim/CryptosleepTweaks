namespace CryptosleepTweaks;

/// <summary>Remembers which casket each thing designated with a casket's "Load" gizmo goes into.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public sealed class CasketLoadTracker : MapComponent
{
    private const int CleanupInterval = 250;

    private Dictionary<Thing, Building_CryptosleepCasket> assigned = [];
    private List<Building_CryptosleepCasket>? tmpCaskets;
    private List<Thing>? tmpThings;

    public CasketLoadTracker(Map map) : base(map)
    {
    }

    public bool Any => map.designationManager.AnySpawnedDesignationOfDef(Defs.CryptosleepTweaks_LoadIntoCasket);

    public List<Thing> DesignatedThings =>
    [
        .. map.designationManager.SpawnedDesignationsOfDef(Defs.CryptosleepTweaks_LoadIntoCasket)
            .Select(designation => designation.target.Thing)
            .Where(thing => thing != null)
    ];

    public static CasketLoadTracker For(Map map) => map.GetComponent<CasketLoadTracker>();

    public bool IsDesignated(Thing thing) =>
        map.designationManager.DesignationOn(thing, Defs.CryptosleepTweaks_LoadIntoCasket) != null;

    /// <summary>
    ///     Designates <paramref name="thing" /> to be carried into <paramref name="casket" />, replacing the casket's
    ///     earlier designation.
    /// </summary>
    public void Designate(Thing thing, Building_CryptosleepCasket casket)
    {
        foreach (var other in assigned.Where(pair => pair.Value == casket && pair.Key != thing).Select(pair => pair.Key)
                     .ToList())
            Undesignate(other);

        assigned[thing] = casket;
        if (!IsDesignated(thing))
            map.designationManager.AddDesignation(new Designation(thing, Defs.CryptosleepTweaks_LoadIntoCasket));
    }

    /// <summary>The casket <paramref name="hauler" /> should carry the designated <paramref name="thing" /> into, if any.</summary>
    public Building_CryptosleepCasket? CasketFor(Pawn hauler, Thing thing, bool forced) =>
        IsDesignated(thing)
        && CasketLoading.NeedsCarrying(thing)
        && assigned.TryGetValue(thing, out var casket)
        && IsUsable(casket)
        && !casket.IsForbidden(hauler)
        && hauler.CanReserveAndReach(casket, PathEndMode.InteractionCell, Danger.Deadly, 1, -1, null, forced)
            ? casket
            : null;

    public override void MapComponentTick()
    {
        if (Find.TickManager.TicksGame % CleanupInterval != 0) return;

        foreach (var thing in assigned.Where(pair => !IsDesignated(pair.Key) || !IsUsable(pair.Value))
                     .Select(pair => pair.Key).ToList())
            Undesignate(thing);

        foreach (var thing in DesignatedThings
                     .Where(thing => !assigned.ContainsKey(thing) || !CasketLoading.NeedsCarrying(thing)).ToList())
            Undesignate(thing);
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref assigned, nameof(assigned), LookMode.Reference, LookMode.Reference, ref tmpThings,
                                ref tmpCaskets);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            assigned ??= [];
            assigned.RemoveAll(pair => pair.Key == null || pair.Value == null);
        }
    }

    private bool IsUsable(Building_CryptosleepCasket casket) =>
        casket is { Destroyed: false } && casket.Map == map && CasketLoading.CanUseOn(casket);

    private void Undesignate(Thing thing)
    {
        assigned.Remove(thing);
        if (thing is { Destroyed: false } && thing.MapHeld == map)
            map.designationManager.TryRemoveDesignationOn(thing, Defs.CryptosleepTweaks_LoadIntoCasket);
    }
}
