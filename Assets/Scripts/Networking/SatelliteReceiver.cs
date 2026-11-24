
using UnityEngine;
using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

public class SatelliteReceiver : MonoBehaviour
{
    [Header("Python Server Connection")]
    public string host = "127.0.0.1";
    public int port = 8100;

    [Header("Satellite Data")]
    public SatelliteData currentData;

    private TcpClient client;
    private Thread receiveThread;

    private volatile bool running = false;

    private string latestJson;
    private readonly object dataLock = new object();

    void Start()
    {
        running = true;

        receiveThread = new Thread(ConnectToPython);
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    void ConnectToPython()
    {
        try
        {
            client = new TcpClient();
            client.Connect(host, port);

            Debug.Log("CONNECTED TO EOSAT-1 PYTHON SERVER!");

            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                while (running && client.Connected)
                {
                    string json = reader.ReadLine();

                    if (json == null)
                        break;

                    if (string.IsNullOrWhiteSpace(json))
                        continue;

                    lock (dataLock)
                    {
                        latestJson = json;
                    }
                }
            }
        }
        catch (Exception e)
        {
            if (running)
                Debug.LogError("TCP Connection Error: " + e.Message);
        }
        finally
        {
            if (running)
                Debug.LogWarning("Disconnected from Python server.");
        }
    }

    void Update()
    {
        string json = null;

        lock (dataLock)
        {
            json = latestJson;
            latestJson = null;
        }

        if (string.IsNullOrEmpty(json))
            return;

        try
        {
            // Identify incoming message type
            MessageHeader header =
                JsonUtility.FromJson<MessageHeader>(json);

            if (header == null)
                return;

            // Initial handshake message
            if (header.type == "hello")
            {
                Debug.Log("EOSAT-1 smo-vr/1 handshake received.");
                Debug.Log("Schema: " + header.schema);
                return;
            }

            // Satellite state message
            if (header.type == "state")
            {
                SatelliteData data =
                    JsonUtility.FromJson<SatelliteData>(json);

                if (data == null || data.orbit == null)
                    return;

                currentData = data;

                Debug.Log(
                    "EOSAT-1 | Altitude: " +
                    data.orbit.alt_km + " km"
                );

                Debug.Log(
                    "Latitude: " +
                    data.orbit.lat_deg
                );

                Debug.Log(
                    "Longitude: " +
                    data.orbit.lon_deg
                );

                Debug.Log(
                    "Mission Phase: " +
                    data.mission.phase
                );

                Debug.Log(
                    "AOCS Mode: " +
                    data.attitude.aocs_mode
                );

                Debug.Log(
                    "Eclipse: " +
                    data.sun.in_eclipse
                );
            }
        }
        catch (Exception e)
        {
            Debug.LogError("JSON Parsing Error: " + e.Message);
        }
    }

    void OnDestroy()
    {
        running = false;

        // Closing the socket releases the blocking ReadLine()
        if (client != null)
        {
            client.Close();
            client = null;
        }

        if (receiveThread != null &&
            receiveThread.IsAlive)
        {
            receiveThread.Join(1000);
        }

        Debug.Log("Satellite receiver stopped.");
    }
}

[Serializable]
public class MessageHeader
{
    public string type;
    public string schema;
}
