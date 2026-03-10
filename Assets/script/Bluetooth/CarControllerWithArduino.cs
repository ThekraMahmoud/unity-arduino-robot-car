using UnityEngine;
using System.IO.Ports;

public class CarControllerWithArduino : MonoBehaviour
{
#if !UNITY_EDITOR
    SerialPort serial = new SerialPort("COM9", 9600); // غيّري COM9 إذا بورتك مختلف
#endif

    void Start()
    {
#if !UNITY_EDITOR
        try
        {
            if (!serial.IsOpen)
            {
                serial.Open();
                serial.ReadTimeout = 50;
                Debug.Log("✅ COM9 Opened successfully");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ Failed to open COM9: " + e.Message);
        }
#endif
    }

    void Update()
    {
#if !UNITY_EDITOR
        if (serial.IsOpen)
        {
            if (Input.GetKey(KeyCode.W))
                serial.Write("w");
            else if (Input.GetKey(KeyCode.S))
                serial.Write("s");
            else if (Input.GetKey(KeyCode.A))
                serial.Write("a");
            else if (Input.GetKey(KeyCode.D))
                serial.Write("d");
            else
                serial.Write("x"); // للتوقف
        }
#endif
    }

    void OnApplicationQuit()
    {
#if !UNITY_EDITOR
        if (serial != null && serial.IsOpen)
        {
            serial.Close();
            Debug.Log("✅ Serial port closed.");
        }
#endif
    }
}
