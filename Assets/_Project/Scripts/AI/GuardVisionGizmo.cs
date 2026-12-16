using UnityEngine;

public static class GuardVisionGizmo
{
    private const int SegmentCount = 24;

    public static void Draw(Transform observer, float eyeHeight, float visionAngle, float visionRange)
    {
        Gizmos.color = Color.yellow;
        Vector3 eyes = observer.position + Vector3.up * eyeHeight;
        Vector3 forward = observer.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude <= Mathf.Epsilon)
            forward = Vector3.forward;
        forward.Normalize();

        float halfAngle = visionAngle * 0.5f;
        Vector3 previousPoint = eyes +
            Quaternion.AngleAxis(-halfAngle, Vector3.up) * forward * visionRange;
        Gizmos.DrawLine(eyes, previousPoint);

        for (int i = 1; i <= SegmentCount; i++)
        {
            float angle = Mathf.Lerp(-halfAngle, halfAngle, i / (float)SegmentCount);
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * forward;
            Vector3 point = eyes + direction * visionRange;
            Gizmos.DrawLine(previousPoint, point);
            previousPoint = point;
        }

        Gizmos.DrawLine(eyes, previousPoint);
    }
}
