using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Drag your View_ anchor objects here")]
    public Transform[] cameraViews;

    [Header("Spin Rate Safety")]
    public Transform satelliteTransform;
    public float maxSafeSpinRateDegPerSec = 15f;
    [Tooltip("Check the boxes for views that are fixed to the satellite. If left empty, any view without 'Earth' in its name is treated as satellite-fixed.")]
    public bool[] isSatelliteFixed;

    [Header("Transition Settings")]
    public float smoothSpeed = 8f;
    public bool instantSnap = false;

    private int currentIndex = 0;
    private Quaternion lastSatRot;
    private float currentSpinRate = 0f;

    void Start()
    {
        if (cameraViews.Length == 0)
            cameraViews = new Transform[] { GameObject.Find("View_(Earth_Facing)").transform };

        if (satelliteTransform == null)
        {
            GameObject sat = GameObject.Find("EOSAT-1 Satellite");
            if (sat != null) satelliteTransform = sat.transform;
        }

        if (satelliteTransform != null)
            lastSatRot = satelliteTransform.rotation;

        if (cameraViews.Length > 0 && cameraViews[0] != null)
        {
            transform.position = cameraViews[0].position;
            transform.rotation = cameraViews[0].rotation;
        }
    }

    void LateUpdate()
    {
        // Track live spin rate in deg/s
        if (satelliteTransform != null && Time.deltaTime > 0f)
        {
            float instantRate = Quaternion.Angle(lastSatRot, satelliteTransform.rotation) / Time.deltaTime;
            currentSpinRate = Mathf.Lerp(currentSpinRate, instantRate, Time.deltaTime * 5f);
            lastSatRot = satelliteTransform.rotation;
        }

        if (cameraViews.Length == 0 || Keyboard.current == null) return;

        if (Keyboard.current.cKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            SwitchToView((currentIndex + 1) % cameraViews.Length);

        if (Keyboard.current.digit1Key.wasPressedThisFrame && cameraViews.Length >= 1) SwitchToView(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame && cameraViews.Length >= 2) SwitchToView(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame && cameraViews.Length >= 3) SwitchToView(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame && cameraViews.Length >= 4) SwitchToView(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame && cameraViews.Length >= 5) SwitchToView(4);

        Transform target = cameraViews[currentIndex];
        if (target == null) return;

        if (instantSnap)
        {
            transform.position = target.position;
            transform.rotation = target.rotation;
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * smoothSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, Time.deltaTime * smoothSpeed);
        }
    }

    public void SwitchToView(int index)
    {
        if (index < 0 || index >= cameraViews.Length) return;

        if (IsFixedView(index) && currentSpinRate > maxSafeSpinRateDegPerSec)
        {
            HolographicHUDBuilder.ShowWarning($"CANNOT SWITCH: SPIN RATE TOO HIGH ({currentSpinRate:F1}°/s)");
            return;
        }

        currentIndex = index;
    }

    private bool IsFixedView(int index)
    {
        if (isSatelliteFixed != null && index < isSatelliteFixed.Length)
            return isSatelliteFixed[index];

        Transform view = cameraViews[index];
        return view != null && !view.name.ToLower().Contains("earth");
    }
}