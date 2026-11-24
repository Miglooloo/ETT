using UnityEngine;

public class SatelliteController : MonoBehaviour
{
    public SatelliteReceiver receiver;

    public Transform earth;

    public float earthRadius = 5f;

    void Update()
    {
        if (receiver == null)
            return;

        if (receiver.currentData == null)
            return;

        OrbitData orbit = receiver.currentData.orbit;

        float latitude =
            orbit.lat_deg * Mathf.Deg2Rad;

        float longitude =
            orbit.lon_deg * Mathf.Deg2Rad;

        float altitude =
            orbit.alt_km / 6371f * earthRadius;

        float radius = earthRadius + altitude;

        float x = radius *
                  Mathf.Cos(latitude) *
                  Mathf.Cos(longitude);

        float y = radius *
                  Mathf.Sin(latitude);

        float z = radius *
                  Mathf.Cos(latitude) *
                  Mathf.Sin(longitude);

        transform.position = earth.position +
                             new Vector3(x, y, z);
    }
}
