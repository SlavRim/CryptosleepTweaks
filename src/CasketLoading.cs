namespace CryptosleepTweaks;

/// <summary>Rules for what goes into a player cryptosleep casket, and the "Load" gizmo.</summary>
public static class CasketLoading
{
    /// <summary>The largest animal body that fits into a casket: human-sized.</summary>
    public const float MaxBodySize = 1f;

    public static readonly Texture2D LoadIcon = ContentFinder<Texture2D>.Get("UI/Commands/LoadTransporter");

    /// <summary>Whether the casket is empty and the colony's or unowned (ancient caskets).</summary>
    public static bool CanUseOn(Building_CryptosleepCasket casket) =>
        casket.Spawned
        && (casket.Faction == null || casket.Faction == Faction.OfPlayer)
        && !casket.HasAnyContents;

    /// <summary>Whether <paramref name="thing" /> can be loaded into a casket at all, by walking or being carried.</summary>
    public static bool IsLoadable(Thing thing) => NeedsCarrying(thing) || WalksInItself(thing);

    /// <summary>A corpse, or a downed human or animal, that a colonist has to carry in.</summary>
    public static bool NeedsCarrying(Thing thing) => thing switch
    {
        Corpse { Spawned: true } corpse => FitsBody(corpse.InnerPawn),
        Pawn { Spawned: true, Dead: false, Downed: true } pawn => FitsBody(pawn),
        _ => false
    };

    /// <summary>An awake colonist or tame animal of the colony, which walks into the casket by itself.</summary>
    public static bool WalksInItself(Thing thing) =>
        thing is Pawn { Spawned: true, Dead: false, Downed: false } pawn
        && pawn.Faction == Faction.OfPlayer
        && !pawn.InMentalState
        && (pawn.IsColonist || pawn.RaceProps.Animal)
        && FitsBody(pawn);

    private static bool FitsBody(Pawn? pawn) =>
        pawn != null && (pawn.RaceProps.Humanlike || pawn.RaceProps.Animal) && !IsTooLarge(pawn);

    /// <summary>Whether <paramref name="thing" /> is, or is the corpse of, a non-human body larger than a human.</summary>
    public static bool IsTooLarge(Thing thing) =>
        (thing as Pawn ?? (thing as Corpse)?.InnerPawn) is { } pawn
        && !pawn.RaceProps.Humanlike
        && pawn.BodySize > MaxBodySize;

    /// <summary>
    ///     Orders <paramref name="hauler" /> to carry <paramref name="thing" /> into <paramref name="casket" />, with the
    ///     game's
    ///     own "carry to cryptosleep casket" job.
    /// </summary>
    public static void OrderCarry(Pawn hauler, Thing thing, Building_CryptosleepCasket casket) =>
        hauler.jobs.TryTakeOrderedJob(MakeCarryJob(thing, casket));

    public static Job MakeCarryJob(Thing thing, Building_CryptosleepCasket casket)
    {
        var job = JobMaker.MakeJob(JobDefOf.CarryToCryptosleepCasket, thing, casket);
        job.count = 1;
        return job;
    }

    public static Command MakeGizmo(Building_CryptosleepCasket casket)
    {
        var command = new Command_Action
        {
            defaultLabel = Translations.CryptosleepTweaks_LoadCasket,
            defaultDesc = Translations.CryptosleepTweaks_LoadCasketDesc,
            icon = LoadIcon,
            action = () => Find.Targeter.BeginTargeting(TargetParameters(casket), target => Load(casket, target.Thing))
        };
        if (casket.HasAnyContents) command.Disable(Translations.CryptosleepTweaks_CasketOccupied);

        return command;
    }

    private static TargetingParameters TargetParameters(Building_CryptosleepCasket casket) => new()
    {
        canTargetPawns = true,
        canTargetAnimals = true,
        canTargetHumans = true,
        canTargetMechs = false,
        canTargetBuildings = false,
        canTargetItems = true,
#if RW_1_4_OR_GREATER
        canTargetCorpses = true,
#endif
        mapObjectTargetsMustBeAutoAttackable = false,
        validator = target => target.HasThing && target.Map == casket.Map && IsLoadable(target.Thing)
    };

    private static void Load(Building_CryptosleepCasket casket, Thing thing)
    {
        if (thing == null || !CanUseOn(casket)) return;

        if (WalksInItself(thing))
        {
            var pawn = (Pawn)thing;
            if (!pawn.CanReach(casket, PathEndMode.InteractionCell, Danger.Deadly))
            {
                Messages.Message(Translations.CryptosleepTweaks_CannotReach.Translate(pawn.LabelShort),
                                 pawn, MessageTypeDefOf.RejectInput, false);
                return;
            }

            pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.EnterCryptosleepCasket, casket));
            return;
        }

        if (NeedsCarrying(thing)) CasketLoadTracker.For(casket.Map).Designate(thing, casket);
    }
}
