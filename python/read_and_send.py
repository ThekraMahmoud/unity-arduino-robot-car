import serial
import time
import os

# مسار سجل Unity
log_path = r"C:\Users\hcosh\AppData\LocalLow\DefaultCompany\OK\Player.log"
bluetooth_port = "COM9"
baud_rate = 9600

try:
    bt = serial.Serial(bluetooth_port, baud_rate, timeout=1)
    print(f"✅ Connected to {bluetooth_port}")
except Exception as e:
    print(f"❌ Bluetooth Error: {e}")
    exit()

last_command = ""

try:
    if os.path.exists(log_path):
        with open(log_path, "r", encoding="utf-8") as log_file:
            log_file.seek(0, os.SEEK_END)  # نروح لنهاية الملف
            while True:
                line = log_file.readline()
                if not line:
                    time.sleep(0.1)
                    continue

                print(f"🔍 Log line: {line.strip()}")

                if "كتبنا في" in line:
                    command = line.strip().split(":")[-1].strip()

                    if command == "stop1sec":
                        bt.write("x".encode())  # توقف لحظة
                        print("🛑 Sent: x (pause for 1 second)")
                        time.sleep(1)
                        last_command = ""
                    elif command != last_command:
                        bt.write(command.encode())
                        print(f"📤 Sent: {command}")
                        last_command = command

except KeyboardInterrupt:
    print("\n🛑 Stopped by user.")
finally:
    bt.close()
    print("✅ Bluetooth connection closed.")
