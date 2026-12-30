global using Defs = CryptosleepTweaks.Definitions;

namespace CryptosleepTweaks;

[DefOf]
public static class Definitions
{
    public static DesignationDef CryptosleepTweaks_LoadIntoCasket = null!;

    static Definitions() => DefOfHelper.EnsureInitializedInCtor(typeof(Definitions));
}
