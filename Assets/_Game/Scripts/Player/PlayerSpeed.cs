namespace DontFeedTheBeast.Player
{
    internal static class PlayerSpeed
    {
        public static float Resolve(float walkSpeed, float sprintMultiplier, float speedScale,
            bool sprintHeld, bool sprintAllowed)
        {
            return walkSpeed * speedScale * (sprintHeld && sprintAllowed ? sprintMultiplier : 1f);
        }
    }
}
