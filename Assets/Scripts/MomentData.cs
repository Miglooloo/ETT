using UnityEngine;
[System.Serializable]
public class MomentData
{
    public int seq;
    public string sim_time; //Doesn't have to be a char time, we can split it into a couple of int
    public int met_s;
    public int tick;
    public int speed;

    public float orbit_pos_eci_km_x;
    public float orbit_pos_eci_km_y;
    public float orbit_pos_eci_km_z;

    public float orbit_vel_eci_km_s_x;
    public float orbit_vel_eci_km_s_y;
    public float orbit_vel_eci_km_s_z;

    public float orbit_lat_deg;
    public float orbit_lon_deg;
    public float orbit_alt_km;

    public float attitude_q_body_to_eci_x;
    public float attitude_q_body_to_eci_y;
    public float attitude_q_body_to_eci_z;
    public float attitude_q_body_to_eci_w;

    public float attitude_rate_body_deg_s_x;
    public float attitude_rate_body_deg_s_y;
    public float attitude_rate_body_deg_s_z;

    public string attitude_acos_mode; //OFF, DETUMBLE, NOMINAL, SLEW
    public string attitude_pointing; //NADIR, TARGET_TRACK

    public float sun_dir_eci_x;
    public float sun_dir_eci_y;
    public float sun_dir_eci_z;

    public float sun_dir_body_x;
    public float sun_dir_body_y;
    public float sun_dir_body_z;

    public bool sun_in_eclipse;
    public bool sun_sun_fraction;

    public float earth_dir_body_x;
    public float earth_dir_body_y;
    public float earth_dir_body_z;

    public float earth_gmst_deg;
    public int earth_radius_km = 6371;

    public static class wingState
    {
        public const string STOWED = "STOWED";
        public const string DEPLOYING = "DEPLOYING";
        public const string DEPLOYED = "DEPLOYED";
    }
    public string deploy_wing_py_state = wingState.STOWED; //STOWED, DEPLOYING, DEPLOYED
    public float deploy_wing_py_fraction;
    public string deploy_wing_my_state = wingState.STOWED; //STOWED, DEPLOYING, DEPLOYED
    public float deploy_wing_my_fraction;
    public float deploy_sada_angle_deg;

    public static class antennaState
    {
        public const bool STOWED = false;
        public const bool DEPLOYED = true;
    }
    public bool deploy_antenna_state = antennaState.STOWED; //STOWED==False, DEPLOYED==True
    public bool deploy_antenna_deployed;
    public bool deploy_antenna_sensor = antennaState.STOWED; //STOWED==False, DEPLOYED==True

    public string mission_sc_mode; //SAFE, NOMINAL, SCIENCE
    public string mission_phase; //SEPARATION, BOOTLOADER_OPS, LEOP, COMMISSIONING, NOMINAL
    public bool mission_in_contact;
    public string mission_ground_station; //Iqaluit, Inuvik, Troll, O'Higgins



}
