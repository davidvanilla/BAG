using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class MissionPathDrawer : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform objective;
    public LineRenderer lineRenderer;

    [Header("Path Settings")]
    public float heightOffset = 0.5f;   // lift the line above ground to avoid clipping
    public float updateInterval = 0.5f; // how often to recalculate (seconds)

    private NavMeshPath navPath;
    private float nextUpdateTime;

    private void Awake()
    {
        navPath = new NavMeshPath();
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if (Time.time < nextUpdateTime) return;
        nextUpdateTime = Time.time + updateInterval;

        DrawPath();
    }

    private void DrawPath()
    {
        if (player == null || objective == null)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        // Calculate the path on the NavMesh
        if (NavMesh.CalculatePath(player.position, objective.position, NavMesh.AllAreas, navPath))
        {
            if (navPath.status == NavMeshPathStatus.PathComplete || navPath.status == NavMeshPathStatus.PathPartial)
            {
                Vector3[] corners = navPath.corners;
                lineRenderer.positionCount = corners.Length;

                for (int i = 0; i < corners.Length; i++)
                {
                    // Lift slightly above ground so it appears on the minimap
                    Vector3 lifted = corners[i] + Vector3.up * heightOffset;
                    lineRenderer.SetPosition(i, lifted);
                }
            }
            else
            {
                // No valid path – clear the line
                lineRenderer.positionCount = 0;
            }
        }
        else
        {
            lineRenderer.positionCount = 0;
        }
    }
}