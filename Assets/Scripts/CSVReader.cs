using UnityEngine;
using System.Collections.Generic;
public class CSVReader : MonoBehaviour
{
    public TextAsset csvFile;

    public List<MomentData> momentDatas = new List<MomentData>();

    void Start()
    {
        LoadCSV();
    }

    void LoadCSV()
    {
        string[] lines = csvFile.text.Split('\n');

        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Trim().Split(',');

            if (values.Length < 48)
                continue;

            MomentData moment = new MomentData();

            moment.seq = int.Parse(values[0]);
            moment.sim_time = values[1];
            moment.met_s = int.Parse(values[2]);
            moment.tick = int.Parse(values[3]);
            moment.speed = int.Parse(values[4]);

            moment.orbit_pos_eci_km_x = float.Parse(values[5]);
            moment.orbit_pos_eci_km_y = float.Parse(values[6]);
            moment.orbit_pos_eci_km_z = float.Parse(values[7]);

            moment.orbit_vel_eci_km_s_x = float.Parse(values[8]);
            moment.orbit_vel_eci_km_s_y = float.Parse(values[9]);
            moment.orbit_vel_eci_km_s_z = float.Parse(values[10]);

            //do the rest of the other variables following the same format


            momentDatas.Add(moment);

        }
    }
}
