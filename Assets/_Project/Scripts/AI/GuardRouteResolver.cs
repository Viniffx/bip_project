using System;
using System.Collections.Generic;
using UnityEngine;

public static class GuardRouteResolver
{
    private const string SentinelAName = "Sentinela_A";
    private const string SentinelBName = "Sentinela_B";
    private const string RouteAName = "Route_A";
    private const string RouteBName = "Route_B";
    private const string PatrolAreaName = "Zona2_Patio";
    private const string WaypointPrefix = "WP_";

    public static Transform FindPatrolRoute(string sentinelName)
    {
        string routeName = sentinelName == SentinelAName
            ? RouteAName
            : sentinelName == SentinelBName
                ? RouteBName
                : null;

        if (routeName == null)
            return null;

        GameObject patrolArea = GameObject.Find(PatrolAreaName);
        return patrolArea != null ? patrolArea.transform.Find(routeName) : null;
    }

    public static Transform[] CollectWaypoints(Transform patrolRoute)
    {
        List<Transform> routePoints = new List<Transform>();
        foreach (Transform child in patrolRoute)
        {
            if (child.name.StartsWith(WaypointPrefix, StringComparison.Ordinal))
                routePoints.Add(child);
        }

        routePoints.Sort((left, right) =>
            StringComparer.Ordinal.Compare(left.name, right.name));
        return routePoints.ToArray();
    }
}
