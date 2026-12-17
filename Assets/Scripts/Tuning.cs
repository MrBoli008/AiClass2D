namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 2.2f;   // units per second
        public const float RunSpeed = 4.4f;    // units per second, while E is held
        public const float Gravity = 18f;      // units per second, per second
        public const float JumpSpeed = 5.88f;  // units per second, upwards

        // The walkable lane: the front sidewalk. W / S move the feet between these heights.
        public const float DepthSpeedFactor = 0.6f; // up/down speed as a share of left/right speed
        public const float LaneTop = -4.35f;        // highest feet position (back edge of the front sidewalk)
        public const float LaneBottom = -4.9f;      // lowest feet position (bottom of the screen)
        public const float LevelHalfWidth = 8.5f;   // feet stay between -LevelHalfWidth and +LevelHalfWidth

        // The car on the road. Lane heights are where the wheels touch the road.
        public const float CarLaneLeftY = -3.07f;     // W: far lane (the car's left side)
        public const float CarLaneRightY = -3.77f;    // S: near lane (the car's right side)
        public const float CarLaneChangeSpeed = 3f;   // units per second while sliding between lanes, at the start speed
        public const float CarEnterDistance = 2f;     // player gets in when this close (left/right) to the car's centre

        // Difficulty ramp: every "Start" value slides to its "End"/"Max" value over RampDuration
        // seconds of driving, then stays there. Lane changes speed up by the same factor as the road.
        public const float RampDuration = 60f;           // seconds of driving to reach full difficulty
        public const float DriveScrollSpeedStart = 8f;   // units per second the scenery slides left
        public const float DriveScrollSpeedMax = 22f;    // units per second at full difficulty
        public const float SpawnIntervalStart = 1.2f;    // seconds between two road items
        public const float SpawnIntervalEnd = 0.55f;     // seconds between two road items at full difficulty
        public const float NosChanceStart = 0.6f;        // share of items that are Nos (the rest are spikes)
        public const float NosChanceEnd = 0.2f;          // share of Nos at full difficulty

        // Nos bottles and spike strips that come down the road while driving.
        public const int NosPoints = 10;              // points for each Nos caught
        public const float FirstSpawnDelay = 1f;      // seconds after getting in before the first item
        public const float ScreenRightX = 8.89f;      // right edge of the camera view
        public const float SpawnMargin = 2f;          // items spawn at least this far past the right edge

        // Warning icons: from WarningScore points on, each item shows its icon at the right edge,
        // in its lane, until it comes on screen. Items spawn far enough out to give WarningLeadTime.
        public const int WarningScore = 100;
        public const float WarningLeadTime = 0.8f;    // seconds the icon shows before its item appears
        public const float WarningX = 8.45f;          // icon centre, just inside the right edge

        // "+10" popup above the car when a Nos is caught.
        public const float PopupHeight = 1.3f;        // starts this far above the car's wheels
        public const float PopupRiseDistance = 0.8f;  // units it floats up while fading
        public const float PopupDuration = 0.8f;      // seconds from appearing to gone

        // Background music.
        public const float MusicDefaultVolume = 0.5f; // 0 = silent, 1 = full volume
        public const float DespawnX = -11f;           // items are removed here, just off the left
    }
}
