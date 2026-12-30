namespace CryptosleepTweaks;

/// <summary>
///     Keyed translation strings. Each key is declared once here and its text lives in
///     Assets/Languages/Language_Name/Keyed/Language_Name.xml, one file per language.
/// </summary>
public static class Translations
{
    /// <summary>The game's own "Carry {0} to cryptosleep casket" float menu label.</summary>
    public const string CarryToCryptosleepCasket = nameof(CarryToCryptosleepCasket);

    /// <summary>{0} cannot reach the casket.</summary>
    public const string CryptosleepTweaks_CannotReach = nameof(CryptosleepTweaks_CannotReach);

    /// <summary>The game's own "Cannot carry to cryptosleep casket" message.</summary>
    public static TaggedString CannotCarryToCryptosleepCasket => nameof(CannotCarryToCryptosleepCasket).Translate();

    /// <summary>The game's own "No cryptosleep casket" reason.</summary>
    public static TaggedString NoCryptosleepCasket => nameof(NoCryptosleepCasket).Translate();

    /// <summary>Label of the casket's "Load" gizmo.</summary>
    public static TaggedString CryptosleepTweaks_LoadCasket => nameof(CryptosleepTweaks_LoadCasket).Translate();

    /// <summary>Description of the casket's "Load" gizmo.</summary>
    public static TaggedString CryptosleepTweaks_LoadCasketDesc => nameof(CryptosleepTweaks_LoadCasketDesc).Translate();

    /// <summary>Reason the "Load" gizmo is disabled: the casket is not empty.</summary>
    public static TaggedString CryptosleepTweaks_CasketOccupied => nameof(CryptosleepTweaks_CasketOccupied).Translate();
}
