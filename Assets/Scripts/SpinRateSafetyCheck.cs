using UnityEngine;

public class SpinRateSafetyCheck : MonoBehaviour
{
    public Transform satellite;
    public MonoBehaviour cameraSwitcher; // Drag Main Camera here
    public int earthViewIndex = 0;       // Element 0 = View_(Earth_Facing)
    public float maxSpinRateDegPerSec = 45f;
    public float currentSpinRate;        // Live readout in Inspector

    private Quaternion lastRotation;
    private bool initialized = false;

    void LateUpdate()
    {
        if (satellite == null || Time.deltaTime <= 0f) return;

        if (!initialized)
        {
            lastRotation = satellite.rotation;
            initialized = true;
            return;
        }

        currentSpinRate = Quaternion.Angle(lastRotation, satellite.rotation) / Time.deltaTime;
        lastRotation = satellite.rotation;

        if (currentSpinRate > maxSpinRateDegPerSec && cameraSwitcher != null)
        {
            cameraSwitcher.SendMessage("SwitchToView", earthViewIndex, SendMessageOptions.DontRequireReceiver);
        }
    }
}