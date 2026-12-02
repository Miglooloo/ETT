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
            telemetryText.text = "<size=26><b><color=#00E5FF>EOSAT-1 // FLIGHT TELEMETRY</color></b></size>\n\n<color=#8FAEC7>WAITING FOR TELEMETRY...</color>";
            return;
        }

        bool isConnected = receiver.isConnected;
        string statusColor = isConnected ? "#00FF9C" : "#FF4C4C";
        string eclipseText = d.sun.in_eclipse ? "<color=#FFB800>TRUE</color>" : "<color=#FFFFFF>FALSE</color>";
        string contactText = d.mission.in_contact ? $"<color=#00FF9C>ACTIVE ({d.mission.ground_station})</color>" : "<color=#8FAEC7>NO SIGNAL</color>";

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("<size=26><b><color=#00E5FF>EOSAT-1 // FLIGHT TELEMETRY</color></b></size>");
        sb.AppendLine("<color=#00E5FF>━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━</color>");

        sb.AppendLine("\n<b><color=#00E5FF>[ CONNECTION ]</color></b>");
        sb.AppendLine($"<color=#8FAEC7>Status:</color>   <color={statusColor}>● {receiver.connectionStatus.ToUpper()}</color>");
        sb.AppendLine($"<color=#8FAEC7>Sequence:</color> <color=#FFFFFF>{d.seq}</color>   <color=#8FAEC7>MET:</color> <color=#FFFFFF>{d.met_s:F1} s</color>");
        sb.AppendLine($"<color=#8FAEC7>Sim Time:</color> <color=#FFFFFF>{d.sim_time}</color>");

        sb.AppendLine("\n<b><color=#00E5FF>[ ORBIT ]</color></b>");
        sb.AppendLine($"<color=#8FAEC7>Altitude:</color>  <color=#FFFFFF>{d.orbit.alt_km:F2} km</color>");
        sb.AppendLine($"<color=#8FAEC7>Latitude:</color>  <color=#FFFFFF>{d.orbit.lat_deg:F3}°</color>");
        sb.AppendLine($"<color=#8FAEC7>Longitude:</color> <color=#FFFFFF>{d.orbit.lon_deg:F3}°</color>");

        sb.AppendLine("\n<b><color=#00E5FF>[ ATTITUDE & ENVIRONMENT ]</color></b>");
        sb.AppendLine($"<color=#8FAEC7>AOCS:</color>     <color=#00FF9C>{d.attitude.aocs_mode}</color>   <color=#8FAEC7>Pointing:</color> <color=#FFFFFF>{d.attitude.pointing}</color>");
        sb.AppendLine($"<color=#8FAEC7>Eclipse:</color>  {eclipseText}     <color=#8FAEC7>Sun Flux:</color> <color=#FFFFFF>{d.sun.sun_fraction:P1}</color>");

        sb.AppendLine("\n<b><color=#00E5FF>[ DEPLOYMENT ]</color></b>");
        sb.AppendLine($"<color=#8FAEC7>Wings (+Y / -Y):</color> <color=#FFFFFF>{d.deploy.wing_py.fraction:P0} / {d.deploy.wing_my.fraction:P0}</color>");
        sb.AppendLine($"<color=#8FAEC7>SADA Angle:</color>      <color=#FFFFFF>{d.deploy.sada_angle_deg:F1} deg</color>");
        sb.AppendLine($"<color=#8FAEC7>Antenna:</color>         <color=#00FF9C>{d.deploy.antenna.state}</color>");

        sb.AppendLine("\n<b><color=#00E5FF>[ MISSION ]</color></b>");
        sb.AppendLine($"<color=#8FAEC7>Mode / Phase:</color> <color=#FFFFFF>{d.mission.sc_mode} / {d.mission.phase}</color>");
        sb.AppendLine($"<color=#8FAEC7>Ground Link:</color>  {contactText}");

        telemetryText.text = sb.ToString();
    }
}