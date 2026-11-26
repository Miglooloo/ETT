using UnityEngine;

public class EarthFacingView : MonoBehaviour
{
    public Transform satellite;
    public Transform earth;
    public float distanceAboveSatellite = 3.0f;

    void LateUpdate()
    {
        if (satellite == null || earth == null) return;

        // Line from Earth out through the satellite
        Vector3 outwardDir = (satellite.position - earth.position).normalized;

        // Stay directly above the satellite along that line (ignores satellite rotation)
        transform.position = satellite.position + outwardDir * distanceAboveSatellite;

        // Safe "up" vector so LookAt never breaks over the poles
        Vector3 upDir = Mathf.Abs(Vector3.Dot(outwardDir, Vector3.up)) > 0.99f
            ? Vector3.forward
            : Vector3.up;

        // Look straight through the satellite at Earth
        transform.LookAt(earth.position, upDir);
    }
}