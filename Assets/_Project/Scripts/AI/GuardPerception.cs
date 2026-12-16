using UnityEngine;

public static class GuardPerception
{
    public static bool CanSeePlayer(
        Transform observer,
        Transform player,
        float visionRange,
        float visionAngle,
        float eyeHeight,
        LayerMask obstacleMask)
    {
        if (player == null || !player.gameObject.activeInHierarchy)
            return false;

        Vector3 flatDirection = player.position - observer.position;
        flatDirection.y = 0f;
        float distance = flatDirection.magnitude;
        if (distance > visionRange || distance <= Mathf.Epsilon)
            return false;

        Vector3 flatForward = observer.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude <= Mathf.Epsilon)
            return false;

        float angle = Vector3.Angle(flatForward.normalized, flatDirection / distance);
        if (angle > visionAngle * 0.5f)
            return false;

        Vector3 eyes = observer.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * eyeHeight;
        int mask = obstacleMask.value;
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0)
            mask &= ~(1 << playerLayer);

        if (!Physics.Linecast(
                eyes,
                target,
                out RaycastHit hit,
                mask,
                QueryTriggerInteraction.Ignore))
            return true;

        Transform hitTransform = hit.transform;
        return hitTransform == player ||
               hitTransform.IsChildOf(player) ||
               player.IsChildOf(hitTransform);
    }
}
