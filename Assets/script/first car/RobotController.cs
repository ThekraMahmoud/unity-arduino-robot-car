using UnityEngine;
using System.IO.Ports;

public class RobotController : MonoBehaviour
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    SerialPort serial = null;
#endif

    string lastCommand = "";

    void Start()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        try
        {
            serial = new SerialPort("COM9", 9600);
            serial.Open();
            serial.ReadTimeout = 50;
            Debug.Log("✅ COM9 Opened successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ Failed to open COM9: " + e.Message);
        }
#else
        Debug.LogWarning("⚠️ Serial communication only works in Windows EXE builds.");
#endif
    }

    void Update()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if (serial == null || !serial.IsOpen) return;

        string command = "x";
        float v = Input.GetAxisRaw("Vertical");
        float h = Input.GetAxisRaw("Horizontal");

        if (v > 0) command = "w";
        else if (v < 0) command = "s";
        else if (h < 0) command = "a";
        else if (h > 0) command = "d";

        if (command != lastCommand)
        {
            try
            {
                serial.Write(command);
                lastCommand = command;
                Debug.Log("📤 Sent: " + command);
            }
            catch (System.Exception e)
            {
                Debug.LogError("❌ Write error: " + e.Message);
            }
        }
#endif
    }

    void OnApplicationQuit()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if (serial != null && serial.IsOpen)
        {
            serial.Close();
            Debug.Log("🛑 COM Closed");
        }
#endif
    }
}
