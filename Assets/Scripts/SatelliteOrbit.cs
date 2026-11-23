using UnityEngine;

public class SatelliteOrbit : MonoBehaviour
{
    public Transform earth;

    [Header("Orbit Settings")]
    public float orbitRadius = 6f;
    public float orbitSpeed = 20f;
    public float inclination = 97.6f;

    private float orbitAngle = 0f;

    void Update()
    {
        if (earth == null) return;

        orbitAngle += orbitSpeed * Time.deltaTime;

        float radians = orbitAngle * Mathf.Deg2Rad;

        Vector3 position = new Vector3(
            Mathf.Cos(radians) * orbitRadius,
            0f,
            Mathf.Sin(radians) * orbitRadius
        );

        Quaternion tilt = Quaternion.Euler(0f, 0f, inclination);

        transform.position = earth.position + tilt * position;
    }
}