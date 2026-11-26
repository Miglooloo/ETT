
using UnityEngine;
using TMPro;
using System.Text;

public class TelemetryDashboard : MonoBehaviour
{
    public SatelliteReceiver receiver;
    public TMP_Text telemetryText;

    void Update()
    {
        if (receiver == null || telemetryText == null)
            return;

        SatelliteData d = receiver.currentData;

        if (d == null)
        {
            telemetryText.text = "EOSAT-1\n\nWaiting for telemetry...";
            return;
        }

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("EOSAT-1 | FLIGHT TELEMETRY");
        sb.AppendLine("==============================");

        sb.AppendLine("\nCONNECTION");
        sb.AppendLine(receiver.connectionStatus);
        sb.AppendLine("Sequence: " + d.seq);
        sb.AppendLine("Simulation Time: " + d.sim_time);
        sb.AppendLine("MET: " + d.met_s.ToString("F1") + " s");

        sb.AppendLine("\nORBIT");
        sb.AppendLine("Altitude: " + d.orbit.alt_km.ToString("F2") + " km");
        sb.AppendLine("Latitude: " + d.orbit.lat_deg.ToString("F3"));
        sb.AppendLine("Longitude: " + d.orbit.lon_deg.ToString("F3"));

        sb.AppendLine("\nATTITUDE");
        sb.AppendLine("AOCS: " + d.attitude.aocs_mode);
        sb.AppendLine("Pointing: " + d.attitude.pointing);

        sb.AppendLine("\nENVIRONMENT");
        sb.AppendLine("Eclipse: " + d.sun.in_eclipse);
        sb.AppendLine("Sun Fraction: " + d.sun.sun_fraction.ToString("P1"));

        sb.AppendLine("\nDEPLOYMENT");
        sb.AppendLine("Positive Wing: " + d.deploy.wing_py.fraction.ToString("P0"));
        sb.AppendLine("Negative Wing: " + d.deploy.wing_my.fraction.ToString("P0"));
        sb.AppendLine("SADA: " + d.deploy.sada_angle_deg.ToString("F1") + " deg");
        sb.AppendLine("Antenna: " + d.deploy.antenna.state);

        sb.AppendLine("\nMISSION");
        sb.AppendLine("Mode: " + d.mission.sc_mode);
        sb.AppendLine("Phase: " + d.mission.phase);
        sb.AppendLine("Contact: " + d.mission.in_contact);
        sb.AppendLine("Station: " + d.mission.ground_station);

        telemetryText.text = sb.ToString();
    }
}
