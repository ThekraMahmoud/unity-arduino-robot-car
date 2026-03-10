using UnityEngine;
using System.IO.Ports;

public class ArduinoTest : MonoBehaviour
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    SerialPort serial = new SerialPort("COM9", 9600);
#endif

    void Start()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        try
        {
            serial.Open();
            Debug.Log("✅ تم فتح المنفذ COM9");
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ خطأ في فتح المنفذ: " + e.Message);
        }
#endif
    }

    void Update()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space))
        {
            serial.Write("1"); // يرسل 1 إذا ضغطت Space
            Debug.Log("📤 أُرسلت 1 إلى الأردوينو");
        }
#endif
    }

    void OnApplicationQuit()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if (serial.IsOpen)
            serial.Close();
#endif
    }
}
