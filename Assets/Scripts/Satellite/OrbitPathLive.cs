
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class OrbitPathLive : MonoBehaviour
{
    [Header("Satellite Connection")]
    public SatelliteReceiver receiver;

    [Header("Earth Reference")]
    public Transform earth;
    public float earthRadius = 5f;
    public float altitudeScale = 1f;

    [Header("Orbit Trail")]
    public int maxPoints = 1500;
    public float lineWidth = 0.03f;

    private LineRenderer line;
    private readonly List<Vector3> orbitPoints =
        new List<Vector3>();

    private int lastSequence = -1;

    void Start()
    {
        line = GetComponent<LineRenderer>();

        line.positionCount = 0;
        line.loop = false;
        line.useWorldSpace = true;

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.material = new Material(
            Shader.Find("Sprites/Default")
        );

        line.startColor = Color.cyan;
        line.endColor = Color.cyan;
    }

    void Update()
    {
        if (receiver == null || earth == null)
            return;

        SatelliteData data = receiver.currentData;

        if (data == null || data.orbit == null ||
            data.earth == null)
            return;

        if (data.seq <= lastSequence)
            return;

        lastSequence = data.seq;

        DrawOrbitPoint(data);
    }

    void DrawOrbitPoint(SatelliteData data)
    {
        Vector3 position =
            SatelliteCoordinateUtility.GetWorldPosition(
                data,
                earth,
                earthRadius,
                altitudeScale
            );

        orbitPoints.Add(position);

        if (orbitPoints.Count > maxPoints)
            orbitPoints.RemoveAt(0);

        line.positionCount = orbitPoints.Count;
        line.SetPositions(orbitPoints.ToArray());
    }

    public void ClearOrbit()
    {
        orbitPoints.Clear();
        line.positionCount = 0;
        lastSequence = -1;
    }
}
