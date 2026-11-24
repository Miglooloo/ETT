using UnityEngine;
using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

public class SatelliteReceiver : MonoBehaviour
{
    public string host = "127.0.0.1";
    public int port = 8100;

    private TcpClient client;
    private Thread receiveThread;
    public SatelliteData currentData;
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

            Debug.Log("CONNECTED TO PYTHON SERVER!");

            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                while (running)
                {
                    string json = reader.ReadLine();

                    if (json == null)
                        break;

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
                Debug.LogError("Connection error: " + e.Message);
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

        if (!string.IsNullOrEmpty(json))
        {
            SatelliteData data =
                JsonUtility.FromJson<SatelliteData>(json);

            currentData = data;

            Debug.Log("Satellite altitude: " +
                      currentData.orbit.alt_km + " km");

            Debug.Log("Latitude: " +
                      currentData.orbit.lat_deg);

            Debug.Log("Longitude: " +
                      currentData.orbit.lon_deg);
        }
    }

    void OnDestroy()
    {
        running = false;

        if (client != null)
            client.Close();

        if (receiveThread != null &&
            receiveThread.IsAlive)
        {
            receiveThread.Join(500);
        }
    }
}
