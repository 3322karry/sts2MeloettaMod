namespace MeloettaMod;

/// <summary>Mod identity constants shared by the manifest, Harmony id and logs.</summary>
public static class ModInfo
{
    public const string ModId = "MeloettaMod";
#if GAME_111
    public const string ModName = "Meloetta Mod";
#else
    public const string ModName = "Meloetta Mod (Beta)";
#endif
    public const string Author = "LampyStar_灯星兰";

#if GAME_115
    public const string GameVersion = "0.115.0";
    public const string Version = "v1.0.02.115.0";
#elif GAME_114
    public const string GameVersion = "0.114.0";
    public const string Version = "v1.0.00.114.0";
#elif GAME_113
    public const string GameVersion = "0.113.0";
    public const string Version = "v0.9.00.113.0devbeta";
#elif GAME_111
    public const string GameVersion = "0.111.1";
    public const string Version = "v1.0.00.111.1";
#else
    public const string GameVersion = "0.107.1";
    public const string Version = "v0.9.00.107.1dev";
#endif
}

