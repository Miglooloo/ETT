using UnityEngine;

public class RuntimeAxis : MonoBehaviour
{
    public float axisLength = 1.5f;
    public float lineWidth = 0.05f;

    void Start()
    {
        CreateAxisLine("X_Axis", Vector3.right, Color.red);
        CreateAxisLine("Y_Axis", Vector3.up, Color.green);
        CreateAxisLine("Z_Axis", Vector3.forward, Color.blue);
    }

    void CreateAxisLine(string name, Vector3 direction, Color color)
    {
        GameObject lineObj = new GameObject(name);
        lineObj.transform.SetParent(transform, false);

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.useWorldSpace = false; // Follows the object's rotation and position
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;

        // Uses a basic built-in shader that supports vertex colors
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;

        lr.positionCount = 2;
        lr.SetPosition(0, Vector3.zero);
        lr.SetPosition(1, direction * axisLength);
    }
}
