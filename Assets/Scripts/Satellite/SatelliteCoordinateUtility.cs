
using UnityEngine;

public static class SatelliteCoordinateUtility
{
    private static readonly Quaternion EciToUnity =
        Quaternion.Euler(-90f, 0f, 0f);

    // Converts the ECI position into the Unity world position.
    public static Vector3 GetWorldPosition(
        SatelliteData data,
        Transform earth,
        float earthRadiusUnity,
        float altitudeScale)
    {
        if (data == null || earth == null ||
            data.orbit == null || data.earth == null)
            return Vector3.zero;

        float[] p = data.orbit.pos_eci_km;

        if (p == null || p.Length != 3)
            return Vector3.zero;

        float earthRadiusKm = data.earth.radius_km > 0f
            ? data.earth.radius_km
            : 6371f;

        // Original inertial position.
        Vector3 positionEci = new Vector3(p[0], p[1], p[2]);

        // ECI -> ECEF using the server's GMST.
        Quaternion eciToEcef = Quaternion.AngleAxis(
            -data.earth.gmst_deg,
            Vector3.forward
        );

        Vector3 positionEcef = eciToEcef * positionEci;

        // ECEF -> Unity axes:
        // ECEF X -> Unity X
        // ECEF Y -> Unity -Z
        // ECEF Z -> Unity Y
        Vector3 unityDirection = EciToUnity * positionEcef;

        if (unityDirection.sqrMagnitude < 0.000001f)
            return earth.position;

        unityDirection.Normalize();

        // Preserve the existing Unity Earth radius and altitude scaling.
        float altitudeKm = positionEci.magnitude - earthRadiusKm;

        float altitudeUnity =
            (altitudeKm / earthRadiusKm)
            * earthRadiusUnity
            * altitudeScale;

        float radiusUnity = earthRadiusUnity + altitudeUnity;

        Vector3 localPosition = unityDirection * radiusUnity;

        return earth.position + earth.rotation * localPosition;
    }

    // Converts the spacecraft body-to-ECI quaternion into Unity world rotation.
    public static Quaternion GetWorldRotation(
        SatelliteData data,
        Transform earth)
    {
        if (data == null || earth == null ||
            data.attitude == null || data.earth == null)
            return Quaternion.identity;

        float[] q = data.attitude.q_body_to_eci;

        if (q == null || q.Length != 4)
            return Quaternion.identity;

        Quaternion bodyToEci = new Quaternion(
            q[0], q[1], q[2], q[3]
        );

        float magnitude = Mathf.Sqrt(
            bodyToEci.x * bodyToEci.x +
            bodyToEci.y * bodyToEci.y +
            bodyToEci.z * bodyToEci.z +
            bodyToEci.w * bodyToEci.w
        );

        if (magnitude < 0.000001f ||
            float.IsNaN(magnitude) ||
            float.IsInfinity(magnitude))
            return Quaternion.identity;

        bodyToEci = new Quaternion(
            bodyToEci.x / magnitude,
            bodyToEci.y / magnitude,
            bodyToEci.z / magnitude,
            bodyToEci.w / magnitude
        );

        Quaternion eciToEcef = Quaternion.AngleAxis(
            -data.earth.gmst_deg,
            Vector3.forward
        );

        Quaternion bodyToUnity =
            EciToUnity * eciToEcef * bodyToEci;

        return earth.rotation * bodyToUnity;
    }
}
