namespace CryptosleepTweaks;

/// <summary>The right-click "Carry to cryptosleep casket" option for corpses.</summary>
public static class CarryToCasketMenu
{
    /// <summary>
    ///     The option for <paramref name="hauler" /> to carry <paramref name="thing" /> (a corpse) into the nearest free casket, if
    ///     it applies.
    /// </summary>
    public static FloatMenuOption? OptionFor(Pawn hauler, Thing thing)
    {
        if (thing is not Corpse corpse
            || !CasketLoading.NeedsCarrying(corpse)
            || !hauler.CanReserveAndReach(corpse, PathEndMode.OnCell, Danger.Deadly, 1, -1, null, true)
            || Building_CryptosleepCasket.FindCryptosleepCasketFor(corpse.InnerPawn, hauler, true) == null)
            return null;

        void Action()
        {
            var casket = Building_CryptosleepCasket.FindCryptosleepCasketFor(corpse.InnerPawn, hauler)
                         ?? Building_CryptosleepCasket.FindCryptosleepCasketFor(corpse.InnerPawn, hauler, true);
            if (casket == null)
            {
                Messages.Message(Translations.CannotCarryToCryptosleepCasket + ": " + Translations.NoCryptosleepCasket,
                                 corpse, MessageTypeDefOf.RejectInput, false);
                return;
            }

            CasketLoading.OrderCarry(hauler, corpse, casket);
        }

        var label = Translations.CarryToCryptosleepCasket.Translate(corpse.LabelCap, corpse);
        return FloatMenuUtility.DecoratePrioritizedTask(
            new FloatMenuOption(label, Action, MenuOptionPriority.Default, null, corpse), hauler, corpse);
    }
}

#if RW_1_6_OR_GREATER
/// <summary>Adds the corpse option to the right-click menu; the game finds providers by reflection.</summary>
[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public class FloatMenuOptionProvider_CarryCorpseToCryptosleepCasket : FloatMenuOptionProvider
{
    public override bool Drafted => true;

    public override bool Undrafted => true;

    public override bool Multiselect => false;

    public override bool RequiresManipulation => true;

    public override FloatMenuOption? GetSingleOptionFor(Thing clickedThing, FloatMenuContext context) =>
        CarryToCasketMenu.OptionFor(context.FirstSelectedPawn, clickedThing);
}
#endif
