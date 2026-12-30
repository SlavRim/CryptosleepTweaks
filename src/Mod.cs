global using Mod = CryptosleepTweaks.Mod;

namespace CryptosleepTweaks;

public sealed class Mod : Verse.Mod
{
    public Mod(ModContentPack content) : base(content)
    {
        Instance = this;
        HarmonyPatcher.Apply();
        Log.Message($"[{BuildMetadata.ModName}] {BuildMetadata.Summary}".Colorize(Color.cyan));
    }

    public static Mod Instance { get; private set; }
}
