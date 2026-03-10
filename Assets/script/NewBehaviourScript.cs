using UnityEngine;
using System.IO.Ports;

public class RobotControllerWithDebug : MonoBehaviour
{
    SerialPort serial = new SerialPort("COM9", 9600);  // غيّري COM9 حسب المنفذ عندك
    string lastCommand = "";
    string statusMessage = "🔄 Connecting...";
    public float speed = 5f;

    void Start()
    {
        try
        {
            serial.Open();
            serial.ReadTimeout = 50;
            statusMessage = "✅ COM9 Opened";
        }
        catch (System.Exception e)
        {
            statusMessage = "❌ Failed to open COM9: " + e.Message;
        }
    }

    void Update()
    {
        string command = "x";  // الوضع الافتراضي: توقف
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(h, 0, v).normalized;
        transform.Translate(move * speed * Time.deltaTime);

        if (v > 0) command = "w"; // أمام
        else if (v < 0) command = "s"; // خلف
        else if (h > 0) command = "d"; // يمين
        else if (h < 0) command = "a"; // يسار

        if (command != lastCommand && serial != null && serial.IsOpen)
        {
            try
            {
                serial.Write(command);
                lastCommand = command;
                statusMessage = "📤 Sent: " + command;
            }
            catch (System.Exception e)
            {
                statusMessage = "❌ Write error: " + e.Message;
            }
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 24;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 20, 800, 40), statusMessage, style);
    }

    void OnApplicationQuit()
    {
        if (serial != null && serial.IsOpen)
        {
            serial.Close();
        }
    }
}
