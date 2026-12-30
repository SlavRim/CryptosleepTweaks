namespace CryptosleepTweaks.Patches;

/// <summary>Adds the "Load" gizmo to the colony's and unowned (ancient) cryptosleep caskets.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Building_CryptosleepCasket), nameof(Building_CryptosleepCasket.GetGizmos))]
public static class CasketGizmoPatch
{
    public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Building_CryptosleepCasket __instance)
    {
        foreach (var gizmo in __result) yield return gizmo;

        if (__instance.Faction == null || __instance.Faction == Faction.OfPlayer)
            yield return CasketLoading.MakeGizmo(__instance);
    }
}
