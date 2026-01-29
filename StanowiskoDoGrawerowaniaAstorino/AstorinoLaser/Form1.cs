using astorino_lib;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using static System.Windows.Forms.AxHost;

namespace AstorinoLaser
{
    public partial class Form1 : Form
    {
        // Zmienne globalne
        astorino r = new astorino();
        byte status = 0xFF;
        private CancellationTokenSource ctsTrajektoria = new CancellationTokenSource();

        // Œcie¿ka do wybranego obrazu
        private string selectedImagePath = "";

        //Moc lasera - binarnie
        private int laserPowerValue = 0;

        // Prêdkoœæ robota w ms miêdzy punktami
        private byte robotSpeedValueMs = 10;

        // Wysokoœæ sto³u bez materia³u
        private const double BASE_Z = 105;

        // Trajektoria i jej punkty
        private List<(double x, double y, int tag)> currentTrajectoryPoints = new List<(double, double, int)>();
        private string generatedCsvPath = "";
        private (double x, double y) currentRobotPoint;
        private double scaleX, scaleY, minX, minY, offsetX, offsetY;
        private Bitmap trajectoryBitmap;
        private int completedPointsCount = 0;

        // Pauza
        private ManualResetEventSlim _pauseEvent = new ManualResetEventSlim(true);

        // Stan lasera
        private bool _isLaserCurrentlyOn = false;

        // Zadanie trajektorii
        private Task trajectoryTask = null;

        // Dojazd Home
        private bool isHomeDone = false;



        public Form1()
        {
            // Inicjalizacja komponentów formularza
            InitializeComponent();

            // Ustawienie obs³ugi zdarzenia zmiany stanu przycisków
            foreach (var btn in this.Controls.OfType<Button>())
            {
                btn.EnabledChanged += (s, e) => ActualizeButtonBorder(btn);
                ActualizeButtonBorder(btn); // Ustawienie pocz¹tkowe
            }

            // Pocz¹tkowa dezaktywacja kontrolek
            SetControlsEnabled(false);
            GenerujTrajektorie.Enabled = true;
            TrybPracy.Text = "Niepo³¹czono";
        }





        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicjalizacja suwaka mocy lasera
            SetLaserPowerBinary(0);
            MocLasera.Text = "0 %";
        }

        // Zamykanie formularza
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Zabezpieczenie przed zamkniêciem podczas pracy
            ctsTrajektoria?.Cancel();
            if (status == 0x00)
            {
                SetLaserPowerBinary(0);
                r.RTC_OFF();
                r.Disconnect();
            }
            base.OnFormClosing(e);
        }

        private void ActualizeButtonBorder(Button btn)
        {
            if (btn.Enabled)
            {
                btn.FlatAppearance.BorderColor = Color.White; // Bia³a ramka
                btn.ForeColor = Color.White;                 // Bia³y napis
            }
            else
            {
                btn.FlatAppearance.BorderColor = Color.Black; // Czarna ramka
                btn.ForeColor = Color.DimGray;               // Szary tekst
            }
        }













        // ---------------- FUNKCJE PROGRAMU  ------------------
        private void SetControlsEnabled(bool state)
        {
            RealizujTrajektorie.Enabled = state;
            Wstrzymaj.Enabled = state;
            Wznow.Enabled = state;
            DojazdHome.Enabled = state;
            WlaczLaser.Enabled = state;
            SuwakMocLasera.Enabled = state;
            DostosujDoMaterialu.Enabled = state;
            SuwakCzasRTC.Enabled = state;
            txtMaterialX.Enabled = state;
            txtMaterialY.Enabled = state;
            txtMaterialZ.Enabled = state;
        }

        private void SetSettingsLock(bool locked)
        {
            SuwakMocLasera.Enabled = !locked && WlaczLaser.Checked;
            SuwakCzasRTC.Enabled = !locked;
            txtMaterialX.Enabled = !locked;
            txtMaterialY.Enabled = !locked;
            txtMaterialZ.Enabled = !locked;
            DostosujDoMaterialu.Enabled = !locked;

            GenerujTrajektorie.Enabled = !locked;
        }


        private void UpdateOperatingMode()
        {
            if (status != 0x00) return;
            try
            {
                // SprawdŸ E-Stop
                if (r.isEstopOn().iVal == 1)
                {
                    TrybPracy.Text = "STOP (E-Stop)";
                    TrybPracy.BackColor = Color.Red;
                    return;
                }

                // SprawdŸ Silniki
                if (r.isMotorOn().iVal != 1)
                {
                    TrybPracy.Text = "MOTORS OFF";
                    TrybPracy.BackColor = Color.Gray;
                    return;
                }

                // SprawdŸ Tryb
                astorino.retVal res = r.isRepeatModeOn();
                if (res.ReturnCode == 0x00)
                {
                    TrybPracy.Text = res.iVal == 1 ? "AUTO (Repeat)" : "MANUAL (Teach)";
                    TrybPracy.BackColor = res.iVal == 1 ? Color.LimeGreen : Color.Orange;
                }
            }
            catch { }
        }

        private async Task WykonajZerowanieAsync()
        {
            var result = MessageBox.Show("Robot wymaga zerowania. Czy chcesz aby dokonaæ automatycznego zerowania? W innym przypadku musisz to zrobiæ rêcznie.",
                                       "Wymagane Zerowanie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Blokada UI poza STOPem
                SetControlsEnabled(false);
                Stop.Enabled = true;

                r.Zero(); // Start zerowania

                var ctsZero = new CancellationTokenSource();
                // Animacja w ListBoxie
                var animTask = Task.Run(async () =>
                {
                    string msg = "Trwa zerowanie osi robota";
                    int dots = 0;
                    while (!ctsZero.Token.IsCancellationRequested)
                    {
                        dots = (dots % 3) + 1;
                        Invoke(() =>
                        {
                            PunktyTrajektorii.Items.Clear();
                            PunktyTrajektorii.Items.Add(msg + new string('.', dots));
                        });
                        await Task.Delay(500);
                    }
                });

                // Czekanie na zakoñczenie zerowania
                while (r.isZeroingDone().iVal != 1)
                {
                    await Task.Delay(200);
                }

                ctsZero.Cancel();
                await animTask;

                //  Aktualizacja UI po zerowaniu
                PunktyTrajektorii.Items.Clear();
                PunktyTrajektorii.Items.Add("[SYSTEM] Zerowanie zakoñczone pomyœlnie.");
                MessageBox.Show("Robot zosta³ wyzerowany.");

                SetControlsEnabled(true);
            }
        }

        private async Task<bool> WlaczSilnikiAsync()
        {
            // Sprawdzenie stanu silników
            astorino.retVal motorStatus = r.isMotorOn();

            if (motorStatus.iVal != 1) // Jeœli silniki s¹ wy³¹czone (-1)
            {
                var result = MessageBox.Show("Silniki robota s¹ wy³¹czone. Czy chcesz je w³¹czyæ automatycznie?",
                                           "Silniki wy³¹czone", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    PunktyTrajektorii.Items.Add("[SYSTEM] W³¹czanie silników...");
                    byte res = r.setMotorOn(); // W³¹czanie silników

                    if (res == 0x00)
                    {
                        // Krótka pauza na ustabilizowanie sterowników
                        await Task.Delay(1000);
                        PunktyTrajektorii.Items.Add("[SYSTEM] Silniki w³¹czone.");
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("B³¹d podczas w³¹czania silników!");
                        return false;
                    }
                }
                else
                {
                    PunktyTrajektorii.Items.Add("[UWAGA] Silniki pozosta³y wy³¹czone. Zerowanie mo¿e siê nie udaæ.");
                    return false;
                }
            }
            return true; // Silniki by³y ju¿ w³¹czone
        }

        private void SetLaserPowerBinary(int value)
        {

            if (status != 0x00) return;

            // Pin 4 = Bit 0, Pin 5 = Bit 1, Pin 6 = Bit 2, Pin 7 = Bit 3, Pin 8 = Bit 4
            r.setOutput(4, (value & 1) != 0 ? 1 : -1);
            r.setOutput(5, (value & 2) != 0 ? 1 : -1);
            r.setOutput(6, (value & 4) != 0 ? 1 : -1);
            r.setOutput(7, (value & 8) != 0 ? 1 : -1);
            r.setOutput(8, (value & 16) != 0 ? 1 : -1);
        }

        private List<(double x, double y, int tag)> LoadPointsFromCsv(string filePath) // Wczytywanie punktów z pliku CSV
        {

            // Inicjalizacja listy punktów
            var list = new List<(double, double, int)>();
            var lines = File.ReadAllLines(filePath);


            // Zczytanie i parsowanie ka¿dej linii
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                // Sprawdzenie poprawnoœci i dodanie punktu do listy
                if (parts.Length >= 2 &&
                    double.TryParse(parts[0], NumberStyles.Any, CultureInfo.InvariantCulture, out double x) &&
                    double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double y) &&
                    int.TryParse(parts[2], out int tag))
                {
                    list.Add((x, y, tag));
                }
            }

            return list;
        }


        private void DrawTrajectory()
        {
            if (currentTrajectoryPoints == null || currentTrajectoryPoints.Count < 2) return; // Sprawdzenie czy s¹ punkty

            // Wyznaczanie granic obaszaru rysowania 
            minX = currentTrajectoryPoints.Min(p => p.x);
            double maxX = currentTrajectoryPoints.Max(p => p.x);
            minY = currentTrajectoryPoints.Min(p => p.y);
            double maxY = currentTrajectoryPoints.Max(p => p.y);

            double rangeX = maxX - minX;
            double rangeY = maxY - minY;

            if (rangeX == 0 || rangeY == 0) return; // Sprawdzenie poprawnoœci zakresu


            // Marginesy
            int padding = 10;
            int canvasWidth = WidokTrajektorii.Width - 2 * padding;
            int canvasHeight = WidokTrajektorii.Height - 2 * padding;


            // Skalowanie
            double scale = Math.Min(canvasWidth / 200, canvasHeight / 200);

            this.scaleX = scale;
            this.scaleY = -scale;

            double scaledDrawingWidth = rangeX * this.scaleX;
            double scaledDrawingHeight = rangeY * scale;

            double slackX = canvasWidth - scaledDrawingWidth;
            double slackY = canvasHeight - scaledDrawingHeight;


            // Offsety do centrowania
            this.offsetX = padding + (slackX / 2) - (minX * this.scaleX);
            this.offsetY = padding + canvasHeight - (slackY / 2) - (minY * this.scaleY);


            // Rysowanie trajektorii na bitmapie
            trajectoryBitmap = new Bitmap(WidokTrajektorii.Width, WidokTrajektorii.Height);
            using (Graphics g = Graphics.FromImage(trajectoryBitmap))
            {
                g.Clear(Color.FromArgb(55, 55, 55));
                PointF[] screenPoints = currentTrajectoryPoints.Select(p => new PointF(
                    (float)(p.x * this.scaleX + this.offsetX),
                    (float)(p.y * this.scaleY + this.offsetY)
                )).ToArray();

                g.DrawLines(Pens.Gray, screenPoints); // T³o trajektorii
            }

            WidokTrajektorii.Image = trajectoryBitmap;
            WidokTrajektorii.Refresh();
        }

        private void pictureBoxTrajectory_Paint(object sender, PaintEventArgs e)
        {
            if (currentTrajectoryPoints == null || currentTrajectoryPoints.Count < 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Rysowanie wykonanej czêœci trajektorii
            if (completedPointsCount > 0)
            {
                // Wizualizacja odzwierciedlaj¹ca stan lasera
                bool laserOnInSim = true;
                for (int i = 1; i <= completedPointsCount; i++)
                {
                    Color segmentColor = laserOnInSim ? Color.Red : Color.DodgerBlue;

                    using (Pen p = new Pen(segmentColor, 2.0f))
                    {
                        // Rysowanie segmentu
                        var p1 = currentTrajectoryPoints[i - 1];
                        var p2 = currentTrajectoryPoints[i];
                        g.DrawLine(p,
                            (float)(p1.x * scaleX + offsetX), (float)(p1.y * scaleY + offsetY),
                            (float)(p2.x * scaleX + offsetX), (float)(p2.y * scaleY + offsetY));
                    }
                    if (currentTrajectoryPoints[i].tag == 3 || currentTrajectoryPoints[i].tag == 1) laserOnInSim = true;
                    else if (currentTrajectoryPoints[i].tag == 4 || currentTrajectoryPoints[i].tag == 2) laserOnInSim = false;
                }
            }

            // Rysowanie aktualnej pozycji robota
            if (currentRobotPoint != default)
            {
                float ux = (float)(currentRobotPoint.x * this.scaleX + this.offsetX);
                float vy = (float)(currentRobotPoint.y * this.scaleY + this.offsetY);
                g.FillEllipse(Brushes.Yellow, ux - 4, vy - 4, 8, 8);
            }
        }

















        // ---------------- PRZYCISKI PO£¥CZ/ROZ£¥CZ ------------------
        private async void PrzyciskPolacz_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> ports = r.findUSB(); // Szukanie portów COM
                if (ports != null && ports.Any()) // Jeœli znaleziono porty
                {
                    status = r.Connect(ports.FirstOrDefault()); // Próba ³¹czenia

                    if (status == 0x00)
                    {
                        StatusPolaczenia.Text = "PO£¥CZONO";
                        panelStatus.BackColor = Color.LimeGreen;
                        UpdateOperatingMode();

                        // 1. SILNIKI
                        bool silnikiGotowe = await WlaczSilnikiAsync();

                        // 2. ZEROWANIE 
                        astorino.retVal zeroCheck = r.isZeroingDone();
                        if (zeroCheck.iVal != 1)
                        {
                            await WykonajZerowanieAsync();
                        }
                        else
                        {
                            // Jeœli silniki s¹ ON i jest wyzerowany, odblokuj resztê
                            if (silnikiGotowe || r.isMotorOn().iVal == 1)
                                SetControlsEnabled(true);
                        }
                    }
                    else // Jesli nie po³¹czono
                    {
                        StatusPolaczenia.Text = "B³¹d po³¹czenia";
                        panelStatus.BackColor = Color.Red;
                    }
                }
                else
                {
                    throw new Exception("Nie znaleziono robota.");
                }
            }
            catch (Exception ex) // Obs³uga b³êdów
            {
                StatusPolaczenia.Text = "Nie znaleziono robota";
                panelStatus.BackColor = Color.DarkRed;
                MessageBox.Show(ex.Message);
            }
        }




        private void PrzyciskRozlacz_Click(object sender, EventArgs e)
        {
            status = r.Disconnect(); // Roz³¹czenie
            if (status == 0x00)
            {
                StatusPolaczenia.Text = "ROZ£¥CZONO";
                panelStatus.BackColor = Color.Red;
                TrybPracy.Text = "Niepo³¹czono";
                TrybPracy.BackColor = Color.LightGray;
                MessageBox.Show("Roz³¹czono");
                UpdateOperatingMode();

                //Wylaczenie przycisków
                RealizujTrajektorie.Enabled = false;
                Wstrzymaj.Enabled = false;
                Wznow.Enabled = false;
                DojazdHome.Enabled = false;
                WlaczLaser.Enabled = false;
                SuwakMocLasera.Enabled = false;
                DostosujDoMaterialu.Enabled = false;
                SuwakCzasRTC.Enabled = false;
                txtMaterialX.Enabled = false;
                txtMaterialY.Enabled = false;
                txtMaterialZ.Enabled = false;
            }
        }













        // ---------------- PRZYCISK STOP ------------------
        private void Stop_Click(object sender, EventArgs e)
        {
            // Anulowanie trajektorii
            if (ctsTrajektoria != null && !ctsTrajektoria.IsCancellationRequested)
            {
                ctsTrajektoria?.Cancel();
            }

            if (status == 0x00) // tylko, gdy pod³¹czony
            {
                r.emergencyStop(); // awaryjne zatrzymanie 
                SetLaserPowerBinary(0); // wy³¹czenie lasera
                UpdateOperatingMode();

                PunktyTrajektorii.Items.Add("[ALARM] Zatrzymanie awaryjne (Hardware E-Stop)!");
                PunktyTrajektorii.SelectedIndex = PunktyTrajektorii.Items.Count - 1;
            }
        }










        // ---------------- PRZYCISKI TRAJEKTORII ------------------
        private async void GenerujTrajektorie_Click(object sender, EventArgs e)
        {

            // Sprawdzenie, czy robot jest w trakcie pracy
            if (trajectoryTask != null && !trajectoryTask.IsCompleted)
            {
                var result = MessageBox.Show("Robot jest w trakcie realizacji zadania. Wygenerowanie nowej trajektorii przerwie obecny proces. Kontynuowaæ?",
                                             "Zmiana zadania", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                // Wybór u¿ytkownika
                if (result == DialogResult.Yes)
                {
                    ctsTrajektoria?.Cancel();
                    _pauseEvent.Set();
                    await trajectoryTask;
                }
                else return;
            }

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Pliki obrazów|*.png;*.jpg;*.jpeg;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;
                    SciezkaObrazu.Text = System.IO.Path.GetFileName(selectedImagePath);
                    RealizujTrajektorie.Enabled = false;
                    Wznow.Enabled = false;
                    Wstrzymaj.Enabled = false;

                    // --- SEKCJA ANIMACJI ---
                    PunktyTrajektorii.Items.Clear();
                    var ctsAnimacja = new CancellationTokenSource();

                    // Uruchomienie animacji trzech kropek w osobnym w¹tku
                    var animacjaTask = Task.Run(async () =>
                    {
                        string baza = "Trwa generowanie trajektorii";
                        int kropki = 0;
                        while (!ctsAnimacja.Token.IsCancellationRequested)
                        {
                            kropki = (kropki % 3) + 1; // Cykl 1, 2, 3
                            string tekst = baza + new string('.', kropki);

                            Invoke(() =>
                            {
                                PunktyTrajektorii.Items.Clear();
                                PunktyTrajektorii.Items.Add(tekst);
                            });

                            await Task.Delay(500); // Prêdkoœæ animacji
                        }
                    });

                    try
                    {
                        // Uruchomienie skryptu Pythona do generowania trajektorii
                        var psi = new System.Diagnostics.ProcessStartInfo();
                        psi.WorkingDirectory = @"../../../../Python";
                        psi.FileName = "python";
                        psi.Arguments = $"generate_path.py \"{selectedImagePath}\"";
                        psi.UseShellExecute = false; // Wymagane do przekierowania strumieni
                        psi.RedirectStandardOutput = true; // Przekierowanie wyjœcia
                        psi.RedirectStandardError = true; // Przekierowanie b³êdów
                        psi.CreateNoWindow = true; // Ukrycie okna konsoli

                        var process = System.Diagnostics.Process.Start(psi);

                        // Czekanie na zakoñczenie procesu Pythona
                        string output = await process.StandardOutput.ReadToEndAsync();
                        string error = await process.StandardError.ReadToEndAsync();
                        process.WaitForExit();

                        // Zatrzymanie animacji
                        ctsAnimacja.Cancel();
                        await animacjaTask;
                        Invoke(() => PunktyTrajektorii.Items.Clear());

                        // Obs³uga b³êdów z Pythona
                        if (!string.IsNullOrWhiteSpace(error))
                        {
                            MessageBox.Show("B³¹d Pythona:\n" + error);
                            return;
                        }

                        this.generatedCsvPath = Path.Combine(psi.WorkingDirectory, "points.csv");
                        this.currentTrajectoryPoints = LoadPointsFromCsv(this.generatedCsvPath);

                        
                        // Rysowanie trajektorii
                        completedPointsCount = 0;
                        DrawTrajectory();

                        // W³¹czenie przycisków do realizacji
                        WlaczLaser.Enabled = true;

                        MessageBox.Show("Nowa trajektoria gotowa do realizacji.");
                        MessageBox.Show($"Liczba punktów trajektorii: {currentTrajectoryPoints.Count}");
                        RealizujTrajektorie.Enabled = true;
                    }
                    catch (Exception ex)
                    {
                        ctsAnimacja.Cancel();
                        MessageBox.Show("B³¹d podczas generowania:\n" + ex.Message);
                    }
                }
            }
        }




        private async void RealizujTrajektorie_Click(object sender, EventArgs e)
        {
            UpdateOperatingMode(); // Sprawdzenie trybu przed startem


            // 1. Sprawdzenie czy bazowanie HOME zosta³o wykonane
            astorino.retVal homeStatus = r.isInHome();
            if (!isHomeDone && homeStatus.iVal != 1)
            {
                MessageBox.Show("Wymagane bazowanie HOME przed startem.");
                return;
            }

            // 2. Sprawdzenie, czy robot jest w trakcie pracy (Restart)
            if (trajectoryTask != null && !trajectoryTask.IsCompleted)
            {
                var result = MessageBox.Show("Czy przerwaæ i zacz¹æ od nowa?", "Restart", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    ctsTrajektoria?.Cancel();
                    _pauseEvent.Set();
                    PunktyTrajektorii.Items.Clear();
                    await trajectoryTask;
                }
                else return;
            }

            try
            {
                // 3. Pobranie punktów i walidacja danych wejœciowych
                List<(double x, double y, int tag)> points = this.currentTrajectoryPoints;
                if (points == null || points.Count < 2) return;

                // Pobranie wymiarów materia³u z pól tekstowych
                if (!double.TryParse(txtMaterialX.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double matSizeX)) matSizeX = 200.0;
                if (!double.TryParse(txtMaterialY.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double matSizeY)) matSizeY = 200.0;
                if (!double.TryParse(txtMaterialZ.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double matSizeZ)) matSizeZ = 30.0;

                // Ograniczenie obszaru roboczego do max 300 mm
                matSizeX = Math.Clamp(matSizeX, 1.0, 300.0);
                matSizeY = Math.Clamp(matSizeY, 1.0, 300.0);
                matSizeZ = Math.Clamp(matSizeZ, 0.1, 100.0);

                // Opcjonalna aktualizacja pól tekstowych, aby u¿ytkownik widzia³, ¿e przyciêto do 300
                txtMaterialX.Text = matSizeX.ToString("F1", CultureInfo.InvariantCulture);
                txtMaterialY.Text = matSizeY.ToString("F1", CultureInfo.InvariantCulture);


                // 2. Sztywny wspó³czynnik skalowania wzglêdem wirtualnej przestrzeni 200x200 z Pythona
                double rigidScaleX = matSizeX / 200.0;
                double rigidScaleY = matSizeY / 200.0;

                // 4. Przygotowanie interfejsu
                SetSettingsLock(true); // Blokada suwaków i pól tekstowych
                RealizujTrajektorie.Enabled = false;
                GenerujTrajektorie.Enabled = false;
                DojazdHome.Enabled = false;
                Wstrzymaj.Enabled = true;
                Stop.Enabled = true;
                DostosujDoMaterialu.Enabled = false;

                PasekPostepu.Maximum = points.Count;
                PasekPostepu.Value = 0;
                completedPointsCount = 0;
                _pauseEvent.Set();
                _isLaserCurrentlyOn = false;

                // Ustawienia pozycjonowania i wysokoœci
                double[] orientation = { 90.00, 87.63, -0.76 };
                double x_offset = -100.0; //punkt startowy sto³u X
                double y_offset = 424.0;  //punkt startowy sto³u Y

                double tool_height = BASE_Z + matSizeZ;
                double safe_height = tool_height + 30.0;

                // 5. Realizacja trajektorii w osobnym w¹tku
                ctsTrajektoria = new CancellationTokenSource();
                var token = ctsTrajektoria.Token;

                trajectoryTask = Task.Run(async () =>
                {
                    try
                    {
                        // Najazd na pierwszy punkt (zeskalowany)
                        var p0 = points[0];
                        double sX0 = p0.x * rigidScaleX;
                        double sY0 = p0.y * rigidScaleX;

                        double[] pSafe = { sX0 + x_offset, sY0 + y_offset, safe_height, orientation[0], orientation[1], orientation[2] };
                        r.LMOVE(1, 100, 0, 0, pSafe);

                        double[] pWork = { sX0 + x_offset, sY0 + y_offset, tool_height, orientation[0], orientation[1], orientation[2] };
                        r.LMOVE(1, 50, 0, 0, pWork);

                        Invoke(() => PunktyTrajektorii.Items.Add($"[SYSTEM] Start RTC (Skala: {rigidScaleX:F3})..."));
                        Thread.Sleep(500);
                        r.RTC_ON();

                        for (int i = 1; i < points.Count; i++)
                        {
                            // Obs³uga pauzy
                            if (!_pauseEvent.IsSet)
                            {
                                if (_isLaserCurrentlyOn) SetLaserPowerBinary(0);
                                Invoke(() => SetSettingsLock(false)); // Odblokuj ustawienia na czas pauzy
                                _pauseEvent.Wait();
                                Invoke(() => SetSettingsLock(true));  // Zablokuj ponownie przy wznowieniu
                                if (_isLaserCurrentlyOn) SetLaserPowerBinary(laserPowerValue);
                            }

                            if (token.IsCancellationRequested) throw new OperationCanceledException();

                            if (r.isEstopOn().iVal == 1)
                            {
                                Invoke(() => UpdateOperatingMode());
                                throw new Exception("E-STOP!");
                            }



                            // Skalowanie bie¿¹cego punktu
                            var pt = points[i];
                            double scaledX = pt.x * rigidScaleX;
                            double scaledY = pt.y * rigidScaleX;
                            currentRobotPoint = (pt.x, pt.y); // Do wizualizacji u¿ywamy orygina³u

                            double[] target = { scaledX + x_offset, scaledY + y_offset, tool_height, orientation[0], orientation[1], orientation[2] };


                            // Sterowanie laserem (Tagi 1/3 - ON, Inne - OFF)
                            if (pt.tag == 3 || pt.tag == 1)
                            {
                                if (WlaczLaser.Checked)
                                {
                                    SetLaserPowerBinary(laserPowerValue);
                                    _isLaserCurrentlyOn = true;
                                }
                                else
                                {
                                    SetLaserPowerBinary(0);
                                    _isLaserCurrentlyOn = false;
                                }
                            }
                            else
                            {
                                SetLaserPowerBinary(0);
                                _isLaserCurrentlyOn = false;
                            }



                            System.Diagnostics.Debug.WriteLine($"[RTC] Pkt: {i} | Czas kroku: {robotSpeedValueMs} ms");
                            r.RTC_move(0x01, robotSpeedValueMs, target);

                            // Aktualizacja UI (co 10 punktów)
                            completedPointsCount = i;
                            Invoke(() =>
                            {
                                WidokTrajektorii.Invalidate();
                                PasekPostepu.Value = i;
                                if (i % 10 == 0)
                                {
                                    PunktyTrajektorii.Items.Add($"Pkt {i}: X={scaledX:F1} Y={scaledY:F1}");
                                    PunktyTrajektorii.SelectedIndex = PunktyTrajektorii.Items.Count - 1;
                                }
                            });

                            
                        }

                        SetLaserPowerBinary(0);
                        r.RTC_OFF();
                        Invoke(() => PunktyTrajektorii.Items.Add("[SYSTEM] Koniec. Powrót HOME..."));
                        await r.HOMEAsync(90, 90, 90);
                    }
                    catch (Exception ex)
                    {
                        Invoke(() => PunktyTrajektorii.Items.Add("B³¹d: " + ex.Message));
                    }
                    finally
                    {
                        SetLaserPowerBinary(0);
                        r.RTC_OFF();
                        Invoke(() =>
                        {
                            SetSettingsLock(false); // Odblokowanie interfejsu
                            RealizujTrajektorie.Enabled = true;
                            GenerujTrajektorie.Enabled = true;
                            DojazdHome.Enabled = true;
                            Wstrzymaj.Enabled = false;
                            Wznow.Enabled = false;
                            DostosujDoMaterialu.Enabled = true;
                        });
                    }
                });
                await trajectoryTask;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }


        // ---------------- PRZYCISKI PAUZA/WZNÓW ------------------
        private void Wstrzymaj_Click(object sender, EventArgs e)
        {
            _pauseEvent.Reset();

            // Aktualizacja stanu przycisków
            Wstrzymaj.Enabled = false;
            Wznow.Enabled = true;
            GenerujTrajektorie.Enabled = true;
            RealizujTrajektorie.Enabled = true;
            DostosujDoMaterialu.Enabled = true;
            DojazdHome.Enabled = true;
            UpdateOperatingMode();

            PunktyTrajektorii.Items.Add("--- PAUZA ---");
            PunktyTrajektorii.SelectedIndex = PunktyTrajektorii.Items.Count - 1;
        }

        private void Wznow_Click(object sender, EventArgs e)
        {
            _pauseEvent.Set();

            // Aktualizacja stanu przycisków
            UpdateOperatingMode();
            Wstrzymaj.Enabled = true;
            Wznow.Enabled = false;
            RealizujTrajektorie.Enabled = false;
            DostosujDoMaterialu.Enabled = false;
        }















        // ---------------- STEROWANIE LASEREM ------------------
        private void SuwakMocLasera_Scroll(object sender, EventArgs e)
        {
            if (!WlaczLaser.Checked) return; // Zabezpieczenie dodatkowe

            int snappedValue = (SuwakMocLasera.Value / 5) * 5;
            SuwakMocLasera.Value = snappedValue;

            laserPowerValue = SuwakMocLasera.Value / 5;
            MocLasera.Text = $"{SuwakMocLasera.Value} %";
        }

        private void WlaczLaser_CheckedChanged(object sender, EventArgs e)
        {
            // Aktywacja/Dezaktywacja suwaka
            SuwakMocLasera.Enabled = WlaczLaser.Checked;

            // Zerowanie pinów po wy³¹czeniu
            if (!WlaczLaser.Checked)
            {
                SetLaserPowerBinary(0);
                _isLaserCurrentlyOn = false;
                MocLasera.Text = "0 %";
                SuwakMocLasera.Value = 0;
                laserPowerValue = 0;
            }
        }










        // ---------------- STEROWANIE PRÊDKOŒCI ROBOTA ------------------
        private void SuwakCzasRTC_Scroll(object sender, EventArgs e)
        {
            robotSpeedValueMs = (byte)SuwakCzasRTC.Value; 
            CzasRTC.Text = $"{robotSpeedValueMs} ms";
        }









        // ---------------- PRZYCISK DOJAZD HOME ------------------
        private async void DojazdHome_Click(object sender, EventArgs e)
        {
            if (status != 0x00) return; // Brak po³¹czenia

            try
            {
                UpdateOperatingMode();
                DojazdHome.Enabled = false;
                PunktyTrajektorii.Items.Add("[SYSTEM] Inicjalizacja procedury HOME...");

                // Wywo³anie asynchronicznej metody HOME
                byte result = await r.HOMEAsync(90, 90, 90);

                if (result == 0x00) // Sukces 
                {
                    isHomeDone = true;
                    PunktyTrajektorii.Items.Add("[SYSTEM] Pozycja HOME osi¹gniêta pomyœlnie.");
                }
                else
                {
                    MessageBox.Show($"B³¹d bazowania! Kod b³êdu: {result:X2}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("B³¹d komunikacji podczas bazowania: " + ex.Message);
            }
            finally
            {
                DojazdHome.Enabled = true;
            }
        }







        // ---------------- PRZYCISK DOSTOSUJ DO MATERIA£U ------------------
        private void DostosujDoMaterialu_Click(object sender, EventArgs e)
        {
            using (MaterialForm mf = new MaterialForm())
            {
                if (mf.ShowDialog() == DialogResult.OK)
                {
                    var mat = mf.WybranyMaterial;

                    // 1. Aktualizacja suwaka mocy
                    SuwakMocLasera.Value = mat.Moc;
                    laserPowerValue = mat.Moc / 5; // Twoje przeliczenie binarne
                    MocLasera.Text = $"{mat.Moc} %";

                    // 2. Aktualizacja suwaka prêdkoœci
                    SuwakCzasRTC.Value = mat.CzasMs;
                    robotSpeedValueMs = (byte)mat.CzasMs;
                    CzasRTC.Text = $"{mat.CzasMs} ms";

                    // 3. Logowanie
                    PunktyTrajektorii.Items.Add($"[SYSTEM] Wczytano materia³: {mat.Nazwa}");
                }
            }
        }

    }
}