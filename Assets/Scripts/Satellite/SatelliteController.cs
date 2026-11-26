
using UnityEngine;
using System;

public class SatelliteController : MonoBehaviour
{
    [Header("Satellite Connection")]
    public SatelliteReceiver receiver;

    [Header("Earth Reference")]
    public Transform earth;
    public float earthRadius = 5f;
    public float altitudeScale = 1f;

    [Header("Orbit Visualization")]
    public float positionSmoothness = 5f;

    [Header("Attitude")]
    public bool updateAttitude = true;
    public float rotationSmoothness = 8f;

    [Header("Solar Wing References")]
    public Transform positiveYWing;
    public Transform negativeYWing;

    [Header("Solar Wing Deployment")]
    public Vector3 positiveYHingeAxis = Vector3.forward;
    public Vector3 negativeYHingeAxis = Vector3.forward;

    public float positiveYDeployAngle = 90f;
    public float negativeYDeployAngle = -90f;

    public float deploymentSmoothness = 5f;

    [Header("Solar Array Drive")]
    public Transform sadaPivot;
    public Vector3 sadaAxis = Vector3.up;

    [Header("Antenna References")]
    public Transform[] antennaElements;

    [Header("Antenna Deployment")]
    public Vector3 antennaHingeAxis = Vector3.right;
    public float antennaDeployAngle = 90f;

    [Header("Eclipse")]
    public Light sunLight;
    public float normalSunIntensity = 1f;
    public float eclipseSunIntensity = 0.15f;
    public float lightingSmoothness = 2f;

    [Header("Runtime Telemetry")]
    public float altitudeKm;
    public float latitude;
    public float longitude;

    public string missionPhase;
    public string spacecraftMode;
    public string aocsMode;
    public string pointingMode;

    public bool inEclipse;
    public bool inGroundContact;

    public float positiveWingFraction;
    public float negativeWingFraction;
    public float sadaAngle;

    public bool antennaDeployed;

    // Internal position and rotation
    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private bool positionInitialized;
    private bool rotationInitialized;

    // Original local rotations
    private Quaternion positiveWingStart;
    private Quaternion negativeWingStart;

    private Quaternion sadaStart;

    private Quaternion[] antennaStartRotations;

    private bool animationInitialized;

    private Quaternion eciToUnity;

    void Start()
    {
        // ECI -> Unity coordinate conversion.
        eciToUnity = Quaternion.Euler(-90f, 0f, 0f);

        InitializeAnimations();

        Debug.Log("EOSAT-1 Satellite Controller Started.");
    }

    void InitializeAnimations()
    {
        if (positiveYWing != null)
            positiveWingStart = positiveYWing.localRotation;

        if (negativeYWing != null)
            negativeWingStart = negativeYWing.localRotation;

        if (sadaPivot != null)
            sadaStart = sadaPivot.localRotation;

        if (antennaElements != null)
        {
            antennaStartRotations =
                new Quaternion[antennaElements.Length];

            for (int i = 0; i < antennaElements.Length; i++)
            {
                if (antennaElements[i] != null)
                {
                    antennaStartRotations[i] =
                        antennaElements[i].localRotation;
                }
            }
        }

        animationInitialized = true;
    }

    void Update()
    {
        if (receiver == null)
            return;

        SatelliteData data = receiver.currentData;

        if (data == null)
            return;

        if (data.orbit == null)
            return;

        if (earth == null)
            return;

        // Update telemetry information.
        UpdateTelemetry(data);

        // Update orbital position.
        UpdateSatellitePosition(data);

        // Update spacecraft attitude.
        if (updateAttitude && data.attitude != null
            && data.earth != null)
        {
            UpdateSatelliteRotation(data);
        }

        // Update deployment animations.
        if (data.deploy != null)
        {
            UpdateDeployment(data);
        }

        // Update eclipse lighting.
        if (data.sun != null)
        {
            UpdateEclipse(data);
        }
    }

    // ==========================================
    // TELEMETRY
    // ==========================================

    void UpdateTelemetry(SatelliteData data)
    {
        altitudeKm = data.orbit.alt_km;
        latitude = data.orbit.lat_deg;
        longitude = data.orbit.lon_deg;

        if (data.mission != null)
        {
            missionPhase = data.mission.phase;
            spacecraftMode = data.mission.sc_mode;

            inGroundContact = data.mission.in_contact;
        }

        if (data.attitude != null)
        {
            aocsMode = data.attitude.aocs_mode;
            pointingMode = data.attitude.pointing;
        }

        if (data.sun != null)
        {
            inEclipse = data.sun.in_eclipse;
        }
    }

    // ==========================================
    // SATELLITE POSITION
    // ==========================================

    void UpdateSatellitePosition(SatelliteData data)
    {
        float lat = data.orbit.lat_deg * Mathf.Deg2Rad;
        float lon = data.orbit.lon_deg * Mathf.Deg2Rad;

        // Convert altitude from kilometres to Unity units.
        float altitude =
            (data.orbit.alt_km / 6371f)
            * earthRadius
            * altitudeScale;

        float radius = earthRadius + altitude;

        // ECEF position.
        float x = radius * Mathf.Cos(lat) * Mathf.Cos(lon);
        float y = radius * Mathf.Sin(lat);
        float z = -radius * Mathf.Cos(lat) * Mathf.Sin(lon);

        Vector3 localPosition = new Vector3(x, y, z);

        // Convert into Unity world coordinates.
        targetPosition = earth.position +
                         earth.rotation * localPosition;

        if (!positionInitialized)
        {
            transform.position = targetPosition;
            positionInitialized = true;
        }
        else
        {
            float blend = 1f - Mathf.Exp(
                -positionSmoothness * Time.deltaTime
            );

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                blend
            );
        }
    }

    // ==========================================
    // SATELLITE ROTATION
    // ==========================================

    void UpdateSatelliteRotation(SatelliteData data)
    {
        float[] q = data.attitude.q_body_to_eci;

        if (q == null || q.Length != 4)
            return;

        // Python quaternion format: [x, y, z, w].
        Quaternion bodyToECI = new Quaternion(
            q[0],
            q[1],
            q[2],
            q[3]
        );

        // Validate quaternion.
        float magnitude =
            bodyToECI.x * bodyToECI.x +
            bodyToECI.y * bodyToECI.y +
            bodyToECI.z * bodyToECI.z +
            bodyToECI.w * bodyToECI.w;

        if (float.IsNaN(magnitude) ||
            float.IsInfinity(magnitude) ||
            magnitude < 0.000001f)
            return;

        bodyToECI = NormalizeQuaternion(bodyToECI);

        // ECI -> ECEF.
        Quaternion eciToECEF = Quaternion.AngleAxis(
            -data.earth.gmst_deg,
            Vector3.forward
        );

        // ECI -> Unity.
        Quaternion bodyToUnity =
            eciToUnity *
            eciToECEF *
            bodyToECI;

        // Earth reference orientation.
        targetRotation = earth.rotation * bodyToUnity;

        if (!rotationInitialized)
        {
            transform.rotation = targetRotation;
            rotationInitialized = true;
        }
        else
        {
            float blend = 1f - Mathf.Exp(
                -rotationSmoothness * Time.deltaTime
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                blend
            );
        }
    }

    Quaternion NormalizeQuaternion(Quaternion q)
    {
        float magnitude = Mathf.Sqrt(
            q.x * q.x +
            q.y * q.y +
            q.z * q.z +
            q.w * q.w
        );

        if (magnitude < 0.000001f)
            return Quaternion.identity;

        return new Quaternion(
            q.x / magnitude,
            q.y / magnitude,
            q.z / magnitude,
            q.w / magnitude
        );
    }

    // ==========================================
    // SOLAR WING DEPLOYMENT
    // ==========================================

    void UpdateDeployment(SatelliteData data)
    {
        if (!animationInitialized)
            return;

        if (data.deploy.wing_py != null)
        {
            positiveWingFraction =
                Mathf.Clamp01(data.deploy.wing_py.fraction);

            AnimateWing(
                positiveYWing,
                positiveWingStart,
                positiveYHingeAxis,
                positiveYDeployAngle,
                positiveWingFraction
            );
        }

        if (data.deploy.wing_my != null)
        {
            negativeWingFraction =
                Mathf.Clamp01(data.deploy.wing_my.fraction);

            AnimateWing(
                negativeYWing,
                negativeWingStart,
                negativeYHingeAxis,
                negativeYDeployAngle,
                negativeWingFraction
            );
        }

        // Antenna deployment.
        if (data.deploy.antenna != null)
        {
            antennaDeployed =
                data.deploy.antenna.deployed;

            float fraction = antennaDeployed ? 1f : 0f;

            AnimateAntennas(fraction);
        }

        // Solar Array Drive.
        sadaAngle = data.deploy.sada_angle_deg;

        AnimateSADA(sadaAngle);
    }

    void AnimateWing(
        Transform wing,
        Quaternion startRotation,
        Vector3 hingeAxis,
        float deployAngle,
        float fraction)
    {
        if (wing == null)
            return;

        Quaternion deployedRotation =
            startRotation *
            Quaternion.AngleAxis(
                deployAngle * fraction,
                hingeAxis.normalized
            );

        float blend = 1f - Mathf.Exp(
            -deploymentSmoothness * Time.deltaTime
        );

        wing.localRotation = Quaternion.Slerp(
            wing.localRotation,
            deployedRotation,
            blend
        );
    }

    // ==========================================
    // ANTENNA DEPLOYMENT
    // ==========================================

    void AnimateAntennas(float fraction)
    {
        if (antennaElements == null ||
            antennaStartRotations == null)
            return;

        float blend = 1f - Mathf.Exp(
            -deploymentSmoothness * Time.deltaTime
        );

        for (int i = 0; i < antennaElements.Length; i++)
        {
            Transform antenna = antennaElements[i];

            if (antenna == null)
                continue;

            Quaternion startRotation =
                antennaStartRotations[i];

            Quaternion deployedRotation =
                startRotation *
                Quaternion.AngleAxis(
                    antennaDeployAngle * fraction,
                    antennaHingeAxis.normalized
                );

            antenna.localRotation = Quaternion.Slerp(
                antenna.localRotation,
                deployedRotation,
                blend
            );
        }
    }

    // ==========================================
    // SOLAR ARRAY DRIVE
    // ==========================================

    void AnimateSADA(float angle)
    {
        if (sadaPivot == null)
            return;

        Quaternion targetSADA =
            sadaStart *
            Quaternion.AngleAxis(
                angle,
                sadaAxis.normalized
            );

        float blend = 1f - Mathf.Exp(
            -deploymentSmoothness * Time.deltaTime
        );

        sadaPivot.localRotation = Quaternion.Slerp(
            sadaPivot.localRotation,
            targetSADA,
            blend
        );
    }

    // ==========================================
    // ECLIPSE LIGHTING
    // ==========================================

    void UpdateEclipse(SatelliteData data)
    {
        if (sunLight == null)
            return;

        float targetIntensity = data.sun.in_eclipse
            ? eclipseSunIntensity
            : normalSunIntensity;

        float blend = 1f - Mathf.Exp(
            -lightingSmoothness * Time.deltaTime
        );

        sunLight.intensity = Mathf.Lerp(
            sunLight.intensity,
            targetIntensity,
            blend
        );
    }

    // ==========================================
    // DEBUGGING
    // ==========================================

    void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;

        // Spacecraft +X.
        Gizmos.color = Color.red;

        Gizmos.DrawRay(
            transform.position,
            transform.right * 2f
        );

        // Spacecraft +Y.
        Gizmos.color = Color.green;

        Gizmos.DrawRay(
            transform.position,
            transform.up * 2f
        );

        // Spacecraft +Z.
        Gizmos.color = Color.blue;

        Gizmos.DrawRay(
            transform.position,
            transform.forward * 2f
        );
    }
}
