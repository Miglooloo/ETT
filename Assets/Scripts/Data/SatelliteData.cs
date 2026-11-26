
using UnityEngine;
using System;

[Serializable]
public class SatelliteData
{
    public string type;
    public string schema;
    public int seq;

    public string sim_time;
    public float met_s;
    public int tick;
    public float speed;

    public OrbitData orbit;
    public AttitudeData attitude;
    public SunData sun;
    public EarthData earth;
    public DeployData deploy;
    public MissionData mission;

    public bool IsValid
    {
        get
        {
            return type == "state"
                && schema == "smo-vr/1"
                && orbit != null
                && attitude != null
                && sun != null
                && earth != null
                && deploy != null
                && mission != null;
        }
    }
}

[Serializable]
public class OrbitData
{
    public float[] pos_eci_km;
    public float[] vel_eci_km_s;

    public float alt_km;
    public float lat_deg;
    public float lon_deg;
}

[Serializable]
public class AttitudeData
{
    // Python quaternion format: [x, y, z, w]
    public float[] q_body_to_eci;
    public float[] rate_body_deg_s;

    public string aocs_mode;
    public string pointing;
}

[Serializable]
public class SunData
{
    public float[] dir_eci;
    public float[] dir_body;

    public bool in_eclipse;
    public float sun_fraction;
}

[Serializable]
public class EarthData
{
    public float[] dir_body;
    public float gmst_deg;
    public float radius_km;
}

[Serializable]
public class DeployData
{
    public WingData wing_py;
    public WingData wing_my;

    public float sada_angle_deg;
    public AntennaData antenna;
}

[Serializable]
public class WingData
{
    public string state;
    public float fraction;
}

[Serializable]
public class AntennaData
{
    public string state;
    public bool deployed;
    public string sensor;
}

[Serializable]
public class MissionData
{
    public string sc_mode;
    public string phase;

    public bool in_contact;
    public string ground_station;
}
