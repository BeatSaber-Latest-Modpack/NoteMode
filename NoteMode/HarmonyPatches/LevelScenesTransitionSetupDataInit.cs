using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace NoteMode.HarmonyPatches
{
    /// <summary>
    /// Tracks whether the level currently being started is a multiplayer level.
    /// NoteMode is disabled in multiplayer, so every patch checks <see cref="IsMultiplayer"/>.
    /// </summary>
    internal static class GameModeState
    {
        internal static volatile bool IsMultiplayer;
    }

    /// <summary>
    /// The transition setup data Init runs before the beatmap is transformed (which happens on a worker thread),
    /// so this is the earliest reliable point to know whether we're entering multiplayer.
    /// </summary>
    [HarmonyPatch]
    internal static class LevelScenesTransitionSetupDataInit
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            return new[]
            {
                typeof(StandardLevelScenesTransitionSetupData),
                typeof(MissionLevelScenesTransitionSetupData),
                typeof(TutorialScenesTransitionSetupData),
                typeof(MultiplayerLevelScenesTransitionSetupData),
            }
            .SelectMany(t => AccessTools.GetDeclaredMethods(t))
            .Where(m => m.Name == "Init")
            .Cast<MethodBase>();
        }

        private static void Prefix(object __instance)
        {
            GameModeState.IsMultiplayer = __instance is MultiplayerLevelScenesTransitionSetupData;
        }
    }
}
