using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class OrbitPathRenderer : MonoBehaviour
{
    public Transform earth;

    [Header("Orbit Settings")]
    public float orbitRadius = 6f;
    public float inclination = 97.6f;
    public int segments = 200;

    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        DrawOrbit();
    }

    void DrawOrbit()
    {
        if (earth == null) return;

        int count = Mathf.Max(segments, 3);

        line.positionCount = count;
        line.loop = true;
        line.useWorldSpace = true;
        line.startWidth = 0.03f;
        line.endWidth = 0.03f;

        Quaternion tilt =
            Quaternion.Euler(0f, 0f, inclination);

        for (int i = 0; i < count; i++)
        {
            float angle =
                i * Mathf.PI * 2f / count;

            Vector3 position = new Vector3(
                Mathf.Cos(angle) * orbitRadius,
                0f,
                Mathf.Sin(angle) * orbitRadius
            );

            line.SetPosition(
                i,
                earth.position + tilt * position
            );
        }
    }
}