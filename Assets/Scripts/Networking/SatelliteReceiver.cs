using UnityEngine;
using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class SatelliteReceiver : MonoBehaviour
{
    [Header("Python Server Connection")]
    public string host = "127.0.0.1";
    public int port = 8100;

    [Header("Connection Settings")]
    public float reconnectDelay = 3f;

    [Header("Satellite Data")]
    public SatelliteData currentData;
    public bool pauseLiveUpdates = false;

    [Header("Connection Status")]
    public bool isConnected;
    public bool handshakeReceived;
    public int lastSequence;
    public int receivedFrames;
    public int rejectedFrames;

    public string serverSchema;
    public string connectionStatus = "Disconnected";

    private TcpClient client;
    private NetworkStream stream;
    private Thread receiveThread;

    private volatile bool running;

    private readonly object dataLock = new object();
    private readonly object networkLock = new object();

    private string latestJson;
    private string latestHello;

    private float lastStatusSend;

    [Serializable]
    private class MessageHeader
    {
        public string type;
        public string schema;
        public int seq;
    }

    void Start()
    {
        running = true;

        receiveThread = new Thread(ConnectToPython);
        receiveThread.IsBackground = true;
        receiveThread.Name = "EOSAT-1 TCP Receiver";
        receiveThread.Start();
    }

    void ConnectToPython()
    {
        while (running)
        {
            TcpClient localClient = null;

            try
            {
                localClient = new TcpClient();
                localClient.NoDelay = true;

                lock (networkLock)
                {
                    client = localClient;
                }

                localClient.Connect(host, port);

                NetworkStream localStream = localClient.GetStream();

                lock (networkLock)
                {
                    stream = localStream;
                }

                lock (dataLock)
                {
                    latestJson = null;
                    latestHello = null;
                }

                Debug.Log("CONNECTED TO EOSAT-1 PYTHON SERVER!");

                using (StreamReader reader = new StreamReader(
                    localStream, Encoding.UTF8))
                {
                    while (running && localClient.Connected)
                    {
                        string json = reader.ReadLine();

                        if (json == null)
                            break;

                        if (string.IsNullOrWhiteSpace(json))
                            continue;

                        ProcessIncomingMessage(json);
                    }
                }
            }
            catch (Exception e)
            {
                if (running)
                {
                    Debug.LogWarning(
                        "EOSAT-1 TCP Connection Error: " + e.Message);
                }
            }
            finally
            {
                lock (networkLock)
                {
                    if (client == localClient)
                    {
                        stream = null;
                        client = null;
                    }
                }

                if (localClient != null)
                {
                    try { localClient.Close(); }
                    catch { }
                }

                lock (dataLock)
                {
                    latestJson = null;
                }

                if (running)
                {
                    Debug.LogWarning(
                        "Disconnected. Attempting reconnection...");
                    Thread.Sleep(
                        Mathf.Max(1, Mathf.RoundToInt(reconnectDelay * 1000f)));
                }
            }
        }
    }

    void ProcessIncomingMessage(string json)
    {
        try
        {
            MessageHeader header =
                JsonUtility.FromJson<MessageHeader>(json);

            if (header == null)
                return;

            if (header.type == "hello")
            {
                lock (dataLock)
                {
                    latestHello = json;
                }

                return;
            }

            if (header.type == "state")
            {
                if (header.schema != "smo-vr/1")
                    return;

                lock (dataLock)
                {
                    latestJson = json;
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                "Incoming message error: " + e.Message);
        }
    }

    void Update()
    {
        string hello = null;
        string json = null;

        lock (dataLock)
        {
            hello = latestHello;
            latestHello = null;

            json = latestJson;
            latestJson = null;
        }

        if (!string.IsNullOrEmpty(hello))
        {
            try
            {
                MessageHeader header =
                    JsonUtility.FromJson<MessageHeader>(hello);

                if (header != null)
                {
                    serverSchema = header.schema;
                    handshakeReceived = true;
                    isConnected = true;
                    connectionStatus = "Connected";

                    Debug.Log(
                        "EOSAT-1 handshake received. Schema: " +
                        serverSchema);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("Handshake error: " + e.Message);
            }
        }

        if (string.IsNullOrEmpty(json))
            return;

        try
        {
            SatelliteData data =
                JsonUtility.FromJson<SatelliteData>(json);

            if (data == null || !data.IsValid)
            {
                rejectedFrames++;
                return;
            }

            if (data.orbit.pos_eci_km == null ||
                data.orbit.pos_eci_km.Length != 3 ||
                data.orbit.vel_eci_km_s == null ||
                data.orbit.vel_eci_km_s.Length != 3 ||
                data.attitude.q_body_to_eci == null ||
                data.attitude.q_body_to_eci.Length != 4)
            {
                rejectedFrames++;
                return;
            }

            if (data.seq <= lastSequence)
                return;

            if (!pauseLiveUpdates)
                currentData = data;

            lastSequence = data.seq;
            receivedFrames++;

            isConnected = true;
            connectionStatus = "Receiving Data";

            SendClientStatus(data.seq);
        }
        catch (Exception e)
        {
            rejectedFrames++;

            Debug.LogError(
                "EOSAT-1 JSON Parsing Error: " + e.Message);
        }
    }

    void SendClientStatus(int sequence)
    {
        // Bits 0-5: RX_OK, PARSE_OK, RENDERING,
        // DATA_FRESH, DEPLOY_SHOWN, FRAMERATE_OK.
        int statusWord = 0x003F;

        string message =
            "{\"type\":\"status\"," +
            "\"status_word\":" + statusWord + "," +
            "\"state\":\"OK\"," +
            "\"team\":\"Unity VR\"," +
            "\"seq_ack\":" + sequence + "}";

        byte[] bytes = Encoding.UTF8.GetBytes(message + "\n");

        lock (networkLock)
        {
            if (stream == null || !stream.CanWrite)
                return;

            try
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush();
            }
            catch (Exception e)
            {
                Debug.LogWarning(
                    "Could not send client status: " + e.Message);
            }
        }
    }

    void OnDestroy()
    {
        running = false;

        lock (networkLock)
        {
            if (client != null)
            {
                try { client.Close(); }
                catch { }

                client = null;
                stream = null;
            }
        }

        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Join(1000);
        }

        isConnected = false;
        connectionStatus = "Disconnected";

        Debug.Log("EOSAT-1 receiver stopped.");
    }
}