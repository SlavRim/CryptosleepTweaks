namespace CryptosleepTweaks.Patches;

#if RW_1_6_OR_GREATER
/// <summary>Hides the game's "Carry to cryptosleep casket" option for animals larger than a human.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(FloatMenuOptionProvider_CarryToCryptosleepCasket), nameof(FloatMenuOptionProvider_CarryToCryptosleepCasket.GetSingleOptionFor), typeof(Pawn), typeof(FloatMenuContext))]
public static class FloatMenuPatch
{
    public static void Postfix(Pawn clickedPawn, ref FloatMenuOption? __result)
    {
        if (CasketLoading.IsTooLarge(clickedPawn)) __result = null;
    }
}
#else
/// <summary>
///     Adds "Carry to cryptosleep casket" for corpses to the right-click menu, and hides the game's option for animals
///     larger than a human.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
[HarmonyPatch(typeof(FloatMenuMakerMap), nameof(FloatMenuMakerMap.AddHumanlikeOrders))]
public static class FloatMenuPatch
{
    public static void Postfix(Vector3 clickPos, Pawn pawn, List<FloatMenuOption> opts)
    {
        var cell = IntVec3.FromVector3(clickPos);
        if (!cell.InBounds(pawn.Map)) return;

        foreach (var thing in cell.GetThingList(pawn.Map).ToList())
        {
            if (CasketLoading.IsTooLarge(thing) && thing is Pawn)
            {
                string label = Translations.CarryToCryptosleepCasket.Translate(thing.LabelCap, thing);
                opts.RemoveAll(option => option.Label.StartsWith(label));
            }

            if (pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)
                && CarryToCasketMenu.OptionFor(pawn, thing) is { } option)
                opts.Add(option);
        }
    }
}
#endif
