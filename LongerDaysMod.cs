using MelonLoader;
using HarmonyLib;
using Il2Cpp;

[assembly: MelonInfo(typeof(LongerDays.LongerDaysMod), "LongerDays", "1.0.0", "YourName")]
[assembly: MelonGame("Studio Drydock", "WyldeFlowers")]

namespace LongerDays
{
    public class LongerDaysMod : MelonMod
    {
        internal static MelonPreferences_Entry<float> DayLengthMultiplier = null!;

        public override void OnInitializeMelon()
        {
            var category = MelonPreferences.CreateCategory("LongerDays");
            DayLengthMultiplier = category.CreateEntry("DayLengthMultiplier", 2.0f,
                description: "Multiplier for day length. 2.0 = twice as long, 3.0 = three times, etc.");

            LoggerInstance.Msg($"LongerDays loaded! Day length multiplier: {DayLengthMultiplier.Value}x");
        }
    }

    // TimeState.OnUpdate accumulates real time in realTimeSecondsSinceLastTimeUpdate
    // and fires a tick when it exceeds realTimeSecondsPerTimeIncrement (12 seconds base).
    // We add scaled deltaTime instead of letting the game add it, then reset it
    // in a Prefix so the game adds nothing itself that frame.
    [HarmonyPatch(typeof(TimeState), nameof(TimeState.OnUpdate))]
    public static class TimeState_OnUpdate_Patch
    {
        private static float _scaledAccumulator = 0f;
        private static float _lastRealTime = -1f;

        public static bool Prefix(TimeState __instance)
        {
            float now = UnityEngine.Time.realtimeSinceStartup;

            if (_lastRealTime < 0f)
            {
                _lastRealTime = now;
                return false; // skip first frame
            }

            float realDelta = now - _lastRealTime;
            _lastRealTime = now;

            // Add scaled delta - divide by multiplier so it takes longer to fill up
            _scaledAccumulator += realDelta / LongerDaysMod.DayLengthMultiplier.Value;

            // Only let OnUpdate run when our scaled accumulator matches
            // what the game's unscaled accumulator would have been
            __instance.realTimeSecondsSinceLastTimeUpdate = _scaledAccumulator;

            // Check if a tick should fire (threshold is 12 seconds base)
            var tuning = GameTuning.instance;
            if (tuning == null) return false;

            float threshold = tuning.realTimeSecondsPerTimeIncrement;

            if (_scaledAccumulator >= threshold)
            {
                _scaledAccumulator -= threshold;
                __instance.realTimeSecondsSinceLastTimeUpdate = threshold; // trigger tick
                return true; // let OnUpdate run to fire the tick
            }

            return false; // not time yet, skip
        }
    }
}
