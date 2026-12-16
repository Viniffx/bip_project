internal static class DialogueProgression
{
    internal static void GrantLightPulse(bool shouldUnlock)
    {
        if (shouldUnlock)
            QuestFlags.HasLightPulse = true;
    }
}
