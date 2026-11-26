using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Drag your View_ anchor objects here")]
    public Transform[] cameraViews;

    [Header("Transition Settings")]
    public float smoothSpeed = 8f;
    public bool instantSnap = false;

    private int currentIndex = 0;

    void Start()
    {
        if (cameraViews.Length == 0) cameraViews = new Transform[] { GameObject.Find("View_(Earth_Facing)").transform };
        if (cameraViews.Length > 0 && cameraViews[0] != null)
        {
            transform.position = cameraViews[0].position;
            transform.rotation = cameraViews[0].rotation;
        }
    }

    void LateUpdate()
    {
        if (cameraViews.Length == 0 || Keyboard.current == null) return;

        // Press C or Space to cycle to the next view
        if (Keyboard.current.cKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex + 1) % cameraViews.Length;
        }

        // Or press number keys 1-9 to jump directly to a specific view
        if (Keyboard.current.digit1Key.wasPressedThisFrame && cameraViews.Length >= 1) currentIndex = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame && cameraViews.Length >= 2) currentIndex = 1;
        if (Keyboard.current.digit3Key.wasPressedThisFrame && cameraViews.Length >= 3) currentIndex = 2;
        if (Keyboard.current.digit4Key.wasPressedThisFrame && cameraViews.Length >= 4) currentIndex = 3;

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
        if (index >= 0 && index < cameraViews.Length)
        {
            currentIndex = index;
        }
    }
}