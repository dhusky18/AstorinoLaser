const int pwmPin = 9;        // Pin PWM
const int input0 = 2;        // 0% duty cycle
const int input25 = 3;       // 25% duty cycle
const int input50 = 4;       // 50% duty cycle
const int input100 = 5;      // 100% duty cycle

int PWMsignal = 0;           // PWM

void setup() {
  pinMode(pwmPin, OUTPUT);

  pinMode(input0, INPUT_PULLUP);
  pinMode(input25, INPUT_PULLUP);
  pinMode(input50, INPUT_PULLUP);
  pinMode(input100, INPUT_PULLUP);


  Serial.begin(9600);        
}

void loop() {
  // Odczytujemy wszystkie wejścia
bool in0 = !digitalRead(input0);    
bool in25 = !digitalRead(input25);
bool in50 = !digitalRead(input50);
bool in100 = !digitalRead(input100);


  // Zliczamy liczbę aktywnych (HIGH) sygnałów
  int activeInputs = 4 - (in0 + in25 + in50 + in100);

  if (activeInputs == 1) {
    // Tylko jeden sygnał aktywny – ustawiamy PWM zgodnie z sygnałem
    if (1-in0) {
      PWMsignal = 64;
    } else if (1-in25) {
      PWMsignal = 128;
    } else if (1-in50) {
      PWMsignal = 192;  
    } else if (1-in100) {
      PWMsignal = 255;  
    }

    
  } else {
    // Brak lub wiele aktywnych sygnałów – bezpieczeństwo: PWM = 0
    PWMsignal = 0;
  }

  analogWrite(pwmPin, PWMsignal);
  
}
