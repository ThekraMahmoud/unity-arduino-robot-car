#include <SoftwareSerial.h>

// Bluetooth HC-05 on pins 7 (RX), 8 (TX)
SoftwareSerial bluetooth(7, 8);  // RX, TX

int AIN1 = 1;
int AIN2 = 2;
int PWMA = 11;

int BIN1 = 3;
int BIN2 = 4;
int PWMB = 10;

void setup() {
  pinMode(AIN1, OUTPUT);
  pinMode(AIN2, OUTPUT);
  pinMode(PWMA, OUTPUT);

  pinMode(BIN1, OUTPUT);
  pinMode(BIN2, OUTPUT);
  pinMode(PWMB, OUTPUT);

  Serial.begin(9600);       // USB Serial (optional for debug)
  bluetooth.begin(9600);    // Bluetooth Serial

  Serial.println("✅ Robot is ready. Use w/s/a/d/x.");
}

void loop() {
  char command = 0;

  // Bluetooth control
  if (bluetooth.available()) {
    command = bluetooth.read();
    Serial.print("🔵 Bluetooth: ");
    Serial.println(command);
    runCommand(command);
  }

  // (Optional) USB Serial Monitor control
  if (Serial.available()) {
    command = Serial.read();
    bluetooth.write(command); // optional echo
    Serial.print("🟢 Serial: ");
    Serial.println(command);
    runCommand(command);
  }
}

void runCommand(char command) {
 if (command == 'w') {
  // Forward
  digitalWrite(AIN1, HIGH);
  digitalWrite(AIN2, LOW);
  analogWrite(PWMA, 200);

  digitalWrite(BIN1, HIGH);
  digitalWrite(BIN2, LOW);
  analogWrite(PWMB, 200);
}

else if (command == 's') {
  // Backward
  digitalWrite(AIN1, LOW);
  digitalWrite(AIN2, HIGH);
  analogWrite(PWMA, 200);

  digitalWrite(BIN1, LOW);
  digitalWrite(BIN2, HIGH);
  analogWrite(PWMB, 200);
}

else if (command == 'a') {
  // Turn Left (Right motor only)
  digitalWrite(AIN1, LOW);
  digitalWrite(AIN2, LOW);
  analogWrite(PWMA, 0);  // Stop left motor

  digitalWrite(BIN1, HIGH);
  digitalWrite(BIN2, LOW);
  analogWrite(PWMB, 200);  // Right motor forward
}

else if (command == 'd') {
  // Turn Right (Left motor only)
  digitalWrite(AIN1, HIGH);
  digitalWrite(AIN2, LOW);
  analogWrite(PWMA, 200);  // Left motor forward

  digitalWrite(BIN1, LOW);
  digitalWrite(BIN2, LOW);
  analogWrite(PWMB, 0);  // Stop right motor
}


  else if (command == 'x') {
    // Stop
    digitalWrite(AIN1, LOW);
    digitalWrite(AIN2, LOW);
    analogWrite(PWMA, 0);

    digitalWrite(BIN1, LOW);
    digitalWrite(BIN2, LOW);
    analogWrite(PWMB, 0);
  }
}
