using UnityEngine;

namespace LanternHollow
{
    // How hard the drive is after a number of seconds behind the wheel.
    // Everything ramps in a straight line from its Tuning start value to its end value
    // over Tuning.RampDuration seconds, then stays at the end value.
    public static class Difficulty
    {
        public static float Progress(float driveTime)
        {
            return Mathf.Clamp01(driveTime / Tuning.RampDuration);
        }

        public static float ScrollSpeed(float driveTime)
        {
            return Mathf.Lerp(Tuning.DriveScrollSpeedStart, Tuning.DriveScrollSpeedMax, Progress(driveTime));
        }

        // How many times faster than the start speed things move now (1 at the start).
        public static float SpeedFactor(float driveTime)
        {
            return ScrollSpeed(driveTime) / Tuning.DriveScrollSpeedStart;
        }

        public static float SpawnInterval(float driveTime)
        {
            return Mathf.Lerp(Tuning.SpawnIntervalStart, Tuning.SpawnIntervalEnd, Progress(driveTime));
        }

        public static float NosChance(float driveTime)
        {
            return Mathf.Lerp(Tuning.NosChanceStart, Tuning.NosChanceEnd, Progress(driveTime));
        }
    }
}
