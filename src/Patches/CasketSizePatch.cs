namespace CryptosleepTweaks.Patches;

/// <summary>Keeps animals larger than a human, alive or dead, out of cryptosleep caskets.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(Building_Casket), nameof(Building_Casket.Accepts))]
public static class CasketSizePatch
{
    public static void Postfix(Building_Casket __instance, Thing thing, ref bool __result)
    {
        if (__result && __instance is Building_CryptosleepCasket && CasketLoading.IsTooLarge(thing)) __result = false;
    }
}
