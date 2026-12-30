namespace CryptosleepTweaks.Patches;

/// <summary>
///     Lets the game's "carry to cryptosleep casket" job carry corpses too. Its driver casts the carried thing to
///     <see cref="Pawn" />, so for a corpse these prefixes run the same steps with the corpse instead.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch]
public static class CarryToCasketJobPatch
{
    private static Thing Takee(JobDriver driver) => driver.job.GetTarget(TargetIndex.A).Thing;

    private static Building_CryptosleepCasket Casket(JobDriver driver) =>
        (Building_CryptosleepCasket)driver.job.GetTarget(TargetIndex.B).Thing;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(JobDriver_CarryToCryptosleepCasket),
                  nameof(JobDriver_CarryToCryptosleepCasket.TryMakePreToilReservations))]
    public static bool TryMakePreToilReservations(JobDriver_CarryToCryptosleepCasket __instance, bool errorOnFailed,
                                                  ref bool __result)
    {
        if (Takee(__instance) is not Corpse corpse) return true;

        __result = __instance.pawn.Reserve(corpse, __instance.job, 1, -1, null, errorOnFailed)
                   && __instance.pawn.Reserve(Casket(__instance), __instance.job, 1, -1, null, errorOnFailed);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(JobDriver_CarryToCryptosleepCasket), nameof(JobDriver_CarryToCryptosleepCasket.MakeNewToils))]
    public static bool MakeNewToils(JobDriver_CarryToCryptosleepCasket __instance, ref IEnumerable<Toil> __result)
    {
        if (Takee(__instance) is not Corpse) return true;

        __result = CorpseToils(__instance);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(JobDriver_CarryToCryptosleepCasket),
                  nameof(JobDriver_CarryToCryptosleepCasket.TaleParameters))]
    public static bool TaleParameters(JobDriver_CarryToCryptosleepCasket __instance, ref object[] __result)
    {
        if (Takee(__instance) is not Corpse corpse) return true;

        __result = [__instance.pawn, corpse.InnerPawn];
        return false;
    }

    /// <summary>The game's toils for the job, with the carried thing not cast to a pawn.</summary>
    private static IEnumerable<Toil> CorpseToils(JobDriver driver)
    {
        const TargetIndex takeeInd = TargetIndex.A;
        const TargetIndex casketInd = TargetIndex.B;
        var pawn = driver.pawn;

        driver.FailOnDestroyedOrNull(takeeInd);
        driver.FailOnDestroyedOrNull(casketInd);
        driver.FailOn(() => !Casket(driver).Accepts(Takee(driver)));

        var goToTakee = Toils_Goto.GotoThing(takeeInd, PathEndMode.OnCell)
            .FailOnDestroyedNullOrForbidden(takeeInd)
            .FailOnDespawnedNullOrForbidden(casketInd)
            .FailOn(() => Casket(driver).GetDirectlyHeldThings().Count > 0)
            .FailOn(() => !pawn.CanReach(Takee(driver), PathEndMode.OnCell, Danger.Deadly));
        var startCarrying = Toils_Haul.StartCarryThing(takeeInd);
        var goToCasket = Toils_Goto.GotoThing(casketInd, PathEndMode.InteractionCell);

        yield return Toils_Jump.JumpIf(goToCasket, () => pawn.carryTracker.CarriedThing == Takee(driver));
        yield return goToTakee;
        yield return startCarrying;
        yield return goToCasket;

        var wait = Toils_General.Wait(500, casketInd);
        wait.FailOnCannotTouch(casketInd, PathEndMode.InteractionCell);
        wait.WithProgressBarToilDelay(casketInd);
        yield return wait;

#if RW_1_4_OR_GREATER
        var put = ToilMaker.MakeToil(nameof(CorpseToils));
#else
        var put = new Toil();
#endif
        put.initAction = () => Casket(driver).TryAcceptThing(Takee(driver));
        put.defaultCompleteMode = ToilCompleteMode.Instant;
        yield return put;
    }
}
