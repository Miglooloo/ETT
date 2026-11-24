using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;
using System.Linq;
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
            string[] values = lines[i].Split(',').Select(v => v.Trim()).ToArray();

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

            moment.orbit_lat_deg = float.Parse(values[11]);
            moment.orbit_lon_deg = float.Parse(values[12]);
            moment.orbit_alt_km = float.Parse(values[13]);

            moment.attitude_q_body_to_eci_x = float.Parse(values[14]);
            moment.attitude_q_body_to_eci_y = float.Parse(values[15]); 
            moment.attitude_q_body_to_eci_z = float.Parse(values[16]);
            moment.attitude_q_body_to_eci_w = float.Parse(values[17]);

            moment.attitude_rate_body_deg_s_x = float.Parse(values[18]);
            moment.attitude_rate_body_deg_s_y = float.Parse(values[19]);
            moment.attitude_rate_body_deg_s_z = float.Parse(values[20]);

            moment.attitude_acos_mode = values[21];
            moment.attitude_pointing = values[22];

            moment.sun_dir_eci_x = float.Parse(values[23]);
            moment.sun_dir_eci_y = float.Parse(values[24]);
            moment.sun_dir_eci_z = float.Parse(values[25]);

            moment.sun_dir_body_x = float.Parse(values[26]);
            moment.sun_dir_body_y = float.Parse(values[27]);
            moment.sun_dir_body_z = float.Parse(values[28]);

            moment.sun_in_eclipse = Convert.ToBoolean(int.Parse(values[29]));
            moment.sun_sun_fraction = Convert.ToBoolean(int.Parse(values[30]));

            moment.earth_dir_body_x = float.Parse(values[31]);
            moment.earth_dir_body_y = float.Parse(values[32]);
            moment.earth_dir_body_z = float.Parse(values[33]);

            moment.earth_gmst_deg = float.Parse(values[34]);
            moment.earth_radius_km = int.Parse(values[35]);

            moment.deploy_wing_py_state = values[36];
            moment.deploy_wing_py_fraction = float.Parse(values[37]);
            moment.deploy_wing_my_state = values[38];
            moment.deploy_wing_my_fraction = float.Parse(values[39]);
            moment.deploy_sada_angle_deg = float.Parse(values[40]);

            if (values[41].Trim() == "DEPLOYED")
            {
                moment.deploy_antenna_state = MomentData.antennaState.DEPLOYED;
            }
            moment.deploy_antenna_deployed = Convert.ToBoolean(int.Parse(values[42]));
            if (values[43].Trim() == "DEPLOYED")
            {
                moment.deploy_antenna_sensor = MomentData.antennaState.DEPLOYED;
            }

            moment.mission_sc_mode = values[44];
            moment.mission_phase = values[45];
            moment.mission_in_contact = Convert.ToBoolean(int.Parse(values[46]));
            moment.mission_ground_station = values[47];



            

            momentDatas.Add(moment);

        }
    }
}
