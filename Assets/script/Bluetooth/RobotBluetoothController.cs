using UnityEngine;
using System.IO;

public class RobotBluetoothController : MonoBehaviour
{
    string lastCommand = "";
    string filePath;

    public bool paused = false; // نستخدمه لإيقاف السيارة مؤقتًا

    void Start()
    {
        filePath = Path.Combine(Application.persistentDataPath, "command.txt");
        Debug.Log("📄 Writing to: " + filePath);

        WriteToFile("x"); // أول أمر عند التشغيل: توقف
    }

    void Update()
    {
        if (paused)
        {
            // السيارة موقفه مؤقتًا، ما نرسل أوامر
            return;
        }

        string command = "x";

        if (Input.GetKey(KeyCode.W))
            command = "w";
        else if (Input.GetKey(KeyCode.S))
            command = "s";
        else if (Input.GetKey(KeyCode.A))
            command = "a";
        else if (Input.GetKey(KeyCode.D))
            command = "d";

        if (command != lastCommand)
        {
            WriteToFile(command);
            lastCommand = command;
        }
    }

    void WriteToFile(string command)
    {
        try
        {
            File.WriteAllText(filePath, command);
            Debug.Log("📤 كتبنا في الملف: " + command);
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ فشل في كتابة الملف: " + e.Message);
        }
    }
}
