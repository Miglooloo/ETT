
using UnityEngine;

public class SatelliteController : MonoBehaviour
{
    [Header("Satellite Connection")]
    public SatelliteReceiver receiver;

    [Header("Earth Reference")]
    public Transform earth;

    [Header("Orbit Visualization")]
    private float earthRadius = 5f;
    public float altitudeScale = 1f;
    public float positionSmoothness = 5f;

    [Header("Attitude")]
    public bool updateAttitude = true;

    private Vector3 targetPosition;
    private bool positionInitialized = false;

    void Update()
    {
        if (receiver == null || receiver.currentData == null)
            return;

        SatelliteData data = receiver.currentData;

        if (data.orbit == null || earth == null)
            return;

        UpdateSatellitePosition(data);

        if (updateAttitude && data.attitude != null)
        {
            UpdateSatelliteRotation(data);
        }
    }

    void UpdateSatellitePosition(SatelliteData data)
    {
        OrbitData orbit = data.orbit;

        float latitude = orbit.lat_deg * Mathf.Deg2Rad;
        float longitude = orbit.lon_deg * Mathf.Deg2Rad;

        // Convert altitude from kilometers into Unity scale.
        float altitude = (orbit.alt_km / 6371f)
                        * earthRadius
                        * altitudeScale;

        float radius = earthRadius + altitude;

        // Convert latitude and longitude into Cartesian coordinates.
        float x = radius *
                  Mathf.Cos(latitude) *
                  Mathf.Cos(longitude);

        float y = radius *
                  Mathf.Sin(latitude);

        float z = radius *
                  Mathf.Cos(latitude) *
                  Mathf.Sin(longitude);

        targetPosition = earth.position +
                         new Vector3(x, y, z);

        if (!positionInitialized)
        {
            transform.position = targetPosition;
            positionInitialized = true;
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                positionSmoothness * Time.deltaTime
            );
        }
    }

    void UpdateSatelliteRotation(SatelliteData data)
    {
        float[] q = data.attitude.q_body_to_eci;

        if (q == null || q.Length != 4)
            return;

        // Python quaternion format: [x, y, z, w]
        Quaternion satelliteRotation = new Quaternion(
            q[0],
            q[1],
            q[2],
            q[3]
        );

        transform.rotation = satelliteRotation;
    }
}
