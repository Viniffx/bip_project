internal sealed class PlayerControlLock
{
    private bool movementWasEnabled;
    private bool combatWasEnabled;
    private bool isLocked;

    internal void Lock(PlayerMovement movement, PlayerCombat combat)
    {
        if (isLocked)
            return;

        movementWasEnabled = movement.enabled;
        combatWasEnabled = combat != null && combat.enabled;
        isLocked = true;

        movement.enabled = false;
        if (combat != null)
            combat.enabled = false;
    }

    internal void Restore(PlayerMovement movement, PlayerCombat combat)
    {
        if (!isLocked)
            return;

        isLocked = false;
        if (movement != null)
            movement.enabled = movementWasEnabled;
        if (combat != null)
            combat.enabled = combatWasEnabled;
    }
}
