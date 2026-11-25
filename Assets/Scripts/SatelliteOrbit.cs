using UnityEngine;

public class SatelliteOrbit : MonoBehaviour
{
    public Transform earth;
    public CSVReader csvReader;

    [Header("Playback Settings")]
    public float framesPerSecond = 10f;
    [Header("Earth Rotation Settings")]
    public float earthRotationOffset = 0f;
    
    [Header("Sun Settings")]
    public Transform sun;
    public Light sunlight;
    public float sunDistance = 30f;

    [Header("Solar Panel Settings")]
    public Transform leftSolarPanel;
    public Transform rightSolarPanel;
    public float deploymentAngle = 90f;
    private float frameIndex = 0f;

    void Update()
    {
        if (earth == null || csvReader == null)
            return;

        if (csvReader.momentDatas.Count == 0)
            return;

        int count = csvReader.momentDatas.Count;

        frameIndex += framesPerSecond * Time.deltaTime;
        frameIndex = Mathf.Min(frameIndex, count - 1);

        int currentIndex = Mathf.FloorToInt(frameIndex);
        int nextIndex = Mathf.Min(currentIndex + 1, count - 1);

        float t = frameIndex - currentIndex;

        Vector3 currentPosition =
            GetPosition(csvReader.momentDatas[currentIndex]);

        Vector3 nextPosition =
            GetPosition(csvReader.momentDatas[nextIndex]);
            
        transform.position = earth.position +
            Vector3.Lerp(currentPosition, nextPosition, t);

        float currentGMST =
            csvReader.momentDatas[currentIndex].earth_gmst_deg;

        float nextGMST =
            csvReader.momentDatas[nextIndex].earth_gmst_deg;

        float gmst = Mathf.LerpAngle(
            currentGMST,
            nextGMST,
            t
        );

        earth.rotation = Quaternion.Euler(
            0f,
            -gmst + earthRotationOffset,
            0f
        );
        Quaternion currentAttitude =
    GetAttitude(csvReader.momentDatas[currentIndex]);
    
    Quaternion nextAttitude =
    GetAttitude(csvReader.momentDatas[nextIndex]);
    
    transform.rotation = Quaternion.Slerp(
    currentAttitude,
    nextAttitude,
    t
);

Vector3 currentSunDirection =
    GetSunDirection(csvReader.momentDatas[currentIndex]);

Vector3 nextSunDirection =
    GetSunDirection(csvReader.momentDatas[nextIndex]);

Vector3 sunDirection = Vector3.Lerp(
    currentSunDirection,
    nextSunDirection,
    t
).normalized;

if (sunDirection.sqrMagnitude > 0f)
{
    if (sun != null)
    {
        sun.position = earth.position +
            sunDirection * sunDistance;
    }

    if (sunlight != null)
    {
        sunlight.transform.rotation =
            Quaternion.LookRotation(-sunDirection);
    }
}

    // Solar panel deployment
    float leftFraction = Mathf.Lerp(
        csvReader.momentDatas[currentIndex].deploy_wing_py_fraction,
        csvReader.momentDatas[nextIndex].deploy_wing_py_fraction,
        t
    );

    float rightFraction = Mathf.Lerp(
        csvReader.momentDatas[currentIndex].deploy_wing_my_fraction,
        csvReader.momentDatas[nextIndex].deploy_wing_my_fraction,
        t
    );
    if (currentIndex >= 250 && currentIndex <= 300)
    {
}
    if (leftSolarPanel != null)
    {
        leftSolarPanel.localRotation = Quaternion.Euler(
            0f,
            0f,
            -deploymentAngle * (1f - Mathf.Clamp01(leftFraction))
        );
    }
        if (rightSolarPanel != null)
    {
        rightSolarPanel.localRotation = Quaternion.Euler(
            0f,
            0f,
            deploymentAngle * (1f - Mathf.Clamp01(rightFraction))
        );
    }

    }

     Vector3 GetPosition(MomentData data)
    {
        float earthRadiusUnity = earth.lossyScale.x / 2f;
        float scale = earthRadiusUnity / 6371f;

        return new Vector3(
            data.orbit_pos_eci_km_x,
            data.orbit_pos_eci_km_z,
            data.orbit_pos_eci_km_y
        ) * scale;
    }

    Quaternion GetAttitude(MomentData data)
    {
        return new Quaternion(
            -data.attitude_q_body_to_eci_x,
            -data.attitude_q_body_to_eci_z,
            -data.attitude_q_body_to_eci_y,
            data.attitude_q_body_to_eci_w
        ).normalized;
    }

    Vector3 GetSunDirection(MomentData data)
    {
        return new Vector3(
            data.sun_dir_eci_x,
            data.sun_dir_eci_z,
            data.sun_dir_eci_y
        ).normalized;
    }
}

