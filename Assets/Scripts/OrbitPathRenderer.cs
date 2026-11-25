using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class OrbitPathRenderer : MonoBehaviour
{
    public Transform earth;
    public CSVReader csvReader;

    private LineRenderer line;
    private bool orbitDrawn = false;

    void Start()
    {
        line = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (orbitDrawn || earth == null || csvReader == null)
            return;

        if (csvReader.momentDatas.Count < 2)
            return;

        DrawOrbit();
        orbitDrawn = true;
    }

    void DrawOrbit()
    {
        int count = csvReader.momentDatas.Count;

        line.positionCount = count;
        line.loop = false;
        line.useWorldSpace = true;

        line.startWidth = 0.03f;
        line.endWidth = 0.03f;

        float earthRadiusUnity = earth.lossyScale.x / 2f;
        float scale = earthRadiusUnity / 6371f;

        for (int i = 0; i < count; i++)
        {
            MomentData data = csvReader.momentDatas[i];

            Vector3 position = new Vector3(
                data.orbit_pos_eci_km_x,
                data.orbit_pos_eci_km_z,
                data.orbit_pos_eci_km_y
            ) * scale;

            line.SetPosition(i, earth.position + position);
        }
    }
}