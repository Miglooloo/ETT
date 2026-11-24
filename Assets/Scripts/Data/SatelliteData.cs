using UnityEngine;
using System;

[Serializable]
public class SatelliteData
{
    public string type;
    public int seq;
    public string sim_time;

    public OrbitData orbit;
}

[Serializable]
public class OrbitData
{
    public float alt_km;
    public float lat_deg;
    public float lon_deg;
}
