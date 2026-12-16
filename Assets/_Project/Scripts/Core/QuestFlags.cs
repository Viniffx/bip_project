using UnityEngine;

public static class QuestFlags
{
    public static bool HasLightPulse { get; private set; }
    public static bool BossDefeated { get; private set; }
    public static bool HasAuroraCore { get; private set; }

    public static void UnlockLightPulse()
    {
        HasLightPulse = true;
    }

    public static void MarkBossDefeated()
    {
        BossDefeated = true;
    }

    public static void CollectAuroraCore()
    {
        HasAuroraCore = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForNewPlaySession()
    {
        ResetForNewRun();
    }

    public static void ResetForNewRun()
    {
        HasLightPulse = false;
        BossDefeated = false;
        HasAuroraCore = false;
    }
}
