using CustomJSONData.CustomBeatmap;
using IPA.Loader;
using System.Runtime.CompilerServices;

namespace NoteMode.Utilities
{
    /// <summary>
    /// CustomJSONData and the mods that use it (Chroma, Noodle Extensions) need its own type for everything in a map, else the level doesn't load.
    /// </summary>
    internal static class CustomJsonDataUtil
    {
        private static readonly bool s_isInstalled = PluginManager.GetPluginFromId("CustomJSONData") != null;

        internal static void AddSlider(BeatmapData beatmapData, SliderData slider)
        {
            beatmapData.AddBeatmapObjectDataInOrder(s_isInstalled ? ToCustom(beatmapData, slider) : slider);
        }

        // Separate, so that the types of CustomJSONData are only loaded when it's installed
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static SliderData ToCustom(BeatmapData beatmapData, SliderData s)
        {
            if (!(beatmapData is CustomBeatmapData customBeatmapData))
            {
                return s;
            }

            return new CustomSliderData(
                s.sliderType, s.colorType,
                s.hasHeadNote, s.time, s.beat, s.rotation, s.headLineIndex, s.headLineLayer, s.headBeforeJumpLineLayer,
                s.headControlPointLengthMultiplier, s.headCutDirection, s.headCutDirectionAngleOffset,
                s.hasTailNote, s.tailTime, s.tailRotation, s.tailLineIndex, s.tailLineLayer, s.tailBeforeJumpLineLayer,
                s.tailControlPointLengthMultiplier, s.tailCutDirection, s.tailCutDirectionAngleOffset,
                s.midAnchorMode, s.sliceCount, s.squishAmount,
                new CustomData(), customBeatmapData.version);
        }
    }
}
