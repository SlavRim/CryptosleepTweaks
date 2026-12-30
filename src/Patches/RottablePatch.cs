namespace CryptosleepTweaks.Patches;

/// <summary>
///     Stops rotting inside cryptosleep caskets. Before 1.6 caskets tick their contents, so corpses
///     would otherwise rot in them; from 1.6 on the contents are not ticked, and this only guards it.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
#if RW_1_6_OR_GREATER
[HarmonyPatch(typeof(CompRottable), nameof(CompRottable.TickInterval))]
#else
[HarmonyPatch(typeof(CompRottable), nameof(CompRottable.Tick))]
#endif
public static class RottablePatch
{
    public static bool Prefix(CompRottable __instance) =>
        __instance.parent.ParentHolder is not Building_CryptosleepCasket;
}
