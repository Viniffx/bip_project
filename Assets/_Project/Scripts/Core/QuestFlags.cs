using UnityEngine;

public static class QuestFlags
{
    public static bool HasLightPulse;
    public static bool BossDefeated;
    public static bool HasAuroraCore;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForNewPlaySession()
    {
        HasLightPulse = false;
        BossDefeated = false;
        HasAuroraCore = false;
    }
}
