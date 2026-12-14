using HarmonyLib;

namespace NoteMode.HarmonyPatches
{
    /// <summary>
    /// The game keeps the notes of the last map for when it's played again, which would keep the changes made by this mod and ignore new settings.
    /// </summary>
    [HarmonyPatch(typeof(BeatmapDataLoader), nameof(BeatmapDataLoader.CreateOrGetTransformedBeatmapDataAsync))]
    internal static class BeatmapDataLoaderCreateOrGetTransformedBeatmapDataAsync
    {
        /// <summary>The notes that are kept were changed by this mod</summary>
        internal static bool NotesChanged { get; set; } = false;

        private static void Prefix(BeatmapDataLoader __instance)
        {
            var conf = Configuration.PluginConfig.Instance;
            if (NotesChanged || conf.arcMode || conf.restrictedArcMode || conf.changeChainNotes)
            {
                __instance.ClearLastUsedBeatmapCache();
                NotesChanged = conf.arcMode || conf.restrictedArcMode || conf.changeChainNotes;
            }
        }
    }
}
