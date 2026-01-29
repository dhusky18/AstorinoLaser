using astorino_lib;
using System.Drawing;

namespace AstorinoLaser
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PrzyciskPolacz = new Button();
            PrzyciskRozlacz = new Button();
            Stop = new Button();
            RealizujTrajektorie = new Button();
            PunktyTrajektorii = new ListBox();
            GenerujTrajektorie = new Button();
            WidokTrajektorii = new PictureBox();
            panelStatus = new Panel();
            StatusPolaczenia = new Label();
            SciezkaObrazu = new TextBox();
            groupBoxLaser = new GroupBox();
            panelLaserPower = new Panel();
            SuwakMocLasera = new TrackBar();
            MocLasera = new Label();
            WlaczLaser = new CheckBox();
            groupBoxRobot = new GroupBox();
            panel1 = new Panel();
            CzasRTC = new Label();
            SuwakCzasRTC = new TrackBar();
            groupBoxMaterial = new GroupBox();
            label1 = new Label();
            label5 = new Label();
            txtMaterialZ = new TextBox();
            label4 = new Label();
            label3 = new Label();
            labelX = new Label();
            txtMaterialX = new TextBox();
            labelY = new Label();
            txtMaterialY = new TextBox();
            Wstrzymaj = new Button();
            Wznow = new Button();
            label2 = new Label();
            TrybPracy = new TextBox();
            DojazdHome = new Button();
            PasekPostepu = new ProgressBar();
            DostosujDoMaterialu = new Button();
            ((System.ComponentModel.ISupportInitialize)WidokTrajektorii).BeginInit();
            panelStatus.SuspendLayout();
            groupBoxLaser.SuspendLayout();
            panelLaserPower.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SuwakMocLasera).BeginInit();
            groupBoxRobot.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SuwakCzasRTC).BeginInit();
            groupBoxMaterial.SuspendLayout();
            SuspendLayout();
            // 
            // PrzyciskPolacz
            // 
            PrzyciskPolacz.FlatAppearance.BorderColor = Color.Black;
            PrzyciskPolacz.FlatAppearance.BorderSize = 2;
            PrzyciskPolacz.FlatStyle = FlatStyle.Flat;
            PrzyciskPolacz.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            PrzyciskPolacz.ForeColor = Color.White;
            PrzyciskPolacz.Location = new Point(330, 65);
            PrzyciskPolacz.Margin = new Padding(3, 1, 3, 1);
            PrzyciskPolacz.Name = "PrzyciskPolacz";
            PrzyciskPolacz.Size = new Size(240, 53);
            PrzyciskPolacz.TabIndex = 0;
            PrzyciskPolacz.Text = "POŁĄCZ";
            PrzyciskPolacz.UseVisualStyleBackColor = true;
            PrzyciskPolacz.Click += PrzyciskPolacz_Click;
            // 
            // PrzyciskRozlacz
            // 
            PrzyciskRozlacz.FlatAppearance.BorderColor = Color.Black;
            PrzyciskRozlacz.FlatAppearance.BorderSize = 2;
            PrzyciskRozlacz.FlatStyle = FlatStyle.Flat;
            PrzyciskRozlacz.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            PrzyciskRozlacz.ForeColor = Color.White;
            PrzyciskRozlacz.Location = new Point(330, 120);
            PrzyciskRozlacz.Margin = new Padding(3, 1, 3, 1);
            PrzyciskRozlacz.Name = "PrzyciskRozlacz";
            PrzyciskRozlacz.Size = new Size(240, 53);
            PrzyciskRozlacz.TabIndex = 1;
            PrzyciskRozlacz.Text = "ROZŁĄCZ";
            PrzyciskRozlacz.UseVisualStyleBackColor = true;
            PrzyciskRozlacz.Click += PrzyciskRozlacz_Click;
            // 
            // Stop
            // 
            Stop.BackColor = Color.Red;
            Stop.FlatAppearance.BorderColor = Color.Black;
            Stop.FlatAppearance.BorderSize = 2;
            Stop.FlatStyle = FlatStyle.Flat;
            Stop.Font = new Font("Calibri", 26.25F, FontStyle.Regular, GraphicsUnit.Point);
            Stop.Location = new Point(85, 783);
            Stop.Margin = new Padding(1);
            Stop.Name = "Stop";
            Stop.Size = new Size(485, 120);
            Stop.TabIndex = 2;
            Stop.Text = "STOP";
            Stop.UseVisualStyleBackColor = false;
            Stop.Click += Stop_Click;
            // 
            // RealizujTrajektorie
            // 
            RealizujTrajektorie.FlatAppearance.BorderColor = Color.Black;
            RealizujTrajektorie.FlatAppearance.BorderSize = 2;
            RealizujTrajektorie.FlatStyle = FlatStyle.Flat;
            RealizujTrajektorie.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            RealizujTrajektorie.Location = new Point(85, 659);
            RealizujTrajektorie.Margin = new Padding(3, 4, 3, 4);
            RealizujTrajektorie.Name = "RealizujTrajektorie";
            RealizujTrajektorie.Size = new Size(485, 53);
            RealizujTrajektorie.TabIndex = 3;
            RealizujTrajektorie.Text = "REALIZUJ TRAJEKTORIE";
            RealizujTrajektorie.UseVisualStyleBackColor = true;
            RealizujTrajektorie.Click += RealizujTrajektorie_Click;
            // 
            // PunktyTrajektorii
            // 
            PunktyTrajektorii.BackColor = Color.FromArgb(55, 55, 55);
            PunktyTrajektorii.Font = new Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point);
            PunktyTrajektorii.ForeColor = Color.White;
            PunktyTrajektorii.FormattingEnabled = true;
            PunktyTrajektorii.ItemHeight = 18;
            PunktyTrajektorii.Location = new Point(644, 755);
            PunktyTrajektorii.Margin = new Padding(3, 4, 3, 4);
            PunktyTrajektorii.Name = "PunktyTrajektorii";
            PunktyTrajektorii.Size = new Size(660, 166);
            PunktyTrajektorii.TabIndex = 4;
            // 
            // GenerujTrajektorie
            // 
            GenerujTrajektorie.FlatAppearance.BorderColor = Color.Black;
            GenerujTrajektorie.FlatAppearance.BorderSize = 2;
            GenerujTrajektorie.FlatStyle = FlatStyle.Flat;
            GenerujTrajektorie.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            GenerujTrajektorie.ForeColor = Color.White;
            GenerujTrajektorie.Location = new Point(85, 563);
            GenerujTrajektorie.Margin = new Padding(3, 4, 3, 4);
            GenerujTrajektorie.Name = "GenerujTrajektorie";
            GenerujTrajektorie.Size = new Size(485, 53);
            GenerujTrajektorie.TabIndex = 5;
            GenerujTrajektorie.Text = "GENERUJ TRAJEKTORIĘ";
            GenerujTrajektorie.UseVisualStyleBackColor = true;
            GenerujTrajektorie.Click += GenerujTrajektorie_Click;
            // 
            // WidokTrajektorii
            // 
            WidokTrajektorii.BackColor = Color.FromArgb(55, 55, 55);
            WidokTrajektorii.Location = new Point(644, 46);
            WidokTrajektorii.Margin = new Padding(3, 4, 3, 4);
            WidokTrajektorii.Name = "WidokTrajektorii";
            WidokTrajektorii.Size = new Size(660, 660);
            WidokTrajektorii.TabIndex = 6;
            WidokTrajektorii.TabStop = false;
            WidokTrajektorii.Paint += pictureBoxTrajectory_Paint;
            // 
            // panelStatus
            // 
            panelStatus.BackColor = Color.FromArgb(192, 0, 0);
            panelStatus.Controls.Add(StatusPolaczenia);
            panelStatus.Location = new Point(85, 64);
            panelStatus.Margin = new Padding(3, 4, 3, 4);
            panelStatus.Name = "panelStatus";
            panelStatus.Size = new Size(239, 109);
            panelStatus.TabIndex = 7;
            // 
            // StatusPolaczenia
            // 
            StatusPolaczenia.BorderStyle = BorderStyle.FixedSingle;
            StatusPolaczenia.FlatStyle = FlatStyle.Popup;
            StatusPolaczenia.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            StatusPolaczenia.Location = new Point(0, -1);
            StatusPolaczenia.Name = "StatusPolaczenia";
            StatusPolaczenia.Size = new Size(239, 110);
            StatusPolaczenia.TabIndex = 0;
            StatusPolaczenia.Text = "ROZŁĄCZONO";
            StatusPolaczenia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SciezkaObrazu
            // 
            SciezkaObrazu.BackColor = Color.FromArgb(64, 64, 64);
            SciezkaObrazu.BorderStyle = BorderStyle.FixedSingle;
            SciezkaObrazu.Font = new Font("Calibri", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            SciezkaObrazu.ForeColor = Color.White;
            SciezkaObrazu.Location = new Point(85, 624);
            SciezkaObrazu.Margin = new Padding(3, 4, 3, 4);
            SciezkaObrazu.Name = "SciezkaObrazu";
            SciezkaObrazu.ReadOnly = true;
            SciezkaObrazu.Size = new Size(485, 27);
            SciezkaObrazu.TabIndex = 8;
            SciezkaObrazu.TextAlign = HorizontalAlignment.Center;
            // 
            // groupBoxLaser
            // 
            groupBoxLaser.Controls.Add(panelLaserPower);
            groupBoxLaser.Controls.Add(WlaczLaser);
            groupBoxLaser.Font = new Font("Calibri", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxLaser.ForeColor = Color.White;
            groupBoxLaser.Location = new Point(85, 292);
            groupBoxLaser.Margin = new Padding(3, 4, 3, 4);
            groupBoxLaser.Name = "groupBoxLaser";
            groupBoxLaser.Padding = new Padding(3, 4, 3, 4);
            groupBoxLaser.Size = new Size(300, 84);
            groupBoxLaser.TabIndex = 9;
            groupBoxLaser.TabStop = false;
            groupBoxLaser.Text = "Ustawienia mocy Lasera";
            // 
            // panelLaserPower
            // 
            panelLaserPower.Controls.Add(SuwakMocLasera);
            panelLaserPower.Controls.Add(MocLasera);
            panelLaserPower.Location = new Point(7, 29);
            panelLaserPower.Margin = new Padding(3, 4, 3, 4);
            panelLaserPower.Name = "panelLaserPower";
            panelLaserPower.Size = new Size(280, 44);
            panelLaserPower.TabIndex = 1;
            // 
            // SuwakMocLasera
            // 
            SuwakMocLasera.Location = new Point(9, 10);
            SuwakMocLasera.Margin = new Padding(3, 4, 3, 4);
            SuwakMocLasera.Maximum = 100;
            SuwakMocLasera.Name = "SuwakMocLasera";
            SuwakMocLasera.Size = new Size(199, 56);
            SuwakMocLasera.SmallChange = 5;
            SuwakMocLasera.TabIndex = 0;
            SuwakMocLasera.TickFrequency = 5;
            SuwakMocLasera.TickStyle = TickStyle.None;
            SuwakMocLasera.Scroll += SuwakMocLasera_Scroll;
            // 
            // MocLasera
            // 
            MocLasera.AutoSize = true;
            MocLasera.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            MocLasera.Location = new Point(216, 9);
            MocLasera.Name = "MocLasera";
            MocLasera.Size = new Size(42, 29);
            MocLasera.TabIndex = 19;
            MocLasera.Text = "0%";
            // 
            // WlaczLaser
            // 
            WlaczLaser.AutoSize = true;
            WlaczLaser.Location = new Point(183, 0);
            WlaczLaser.Margin = new Padding(3, 4, 3, 4);
            WlaczLaser.Name = "WlaczLaser";
            WlaczLaser.Size = new Size(110, 25);
            WlaczLaser.TabIndex = 0;
            WlaczLaser.Text = "Włącz laser";
            WlaczLaser.UseVisualStyleBackColor = true;
            WlaczLaser.CheckedChanged += WlaczLaser_CheckedChanged;
            // 
            // groupBoxRobot
            // 
            groupBoxRobot.Controls.Add(panel1);
            groupBoxRobot.ForeColor = Color.White;
            groupBoxRobot.Location = new Point(85, 384);
            groupBoxRobot.Name = "groupBoxRobot";
            groupBoxRobot.Size = new Size(300, 76);
            groupBoxRobot.TabIndex = 20;
            groupBoxRobot.TabStop = false;
            groupBoxRobot.Text = "Prędkość - czas na wykonanie ruchu (ms)";
            // 
            // panel1
            // 
            panel1.Controls.Add(CzasRTC);
            panel1.Controls.Add(SuwakCzasRTC);
            panel1.Location = new Point(6, 25);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 44);
            panel1.TabIndex = 22;
            // 
            // CzasRTC
            // 
            CzasRTC.AutoSize = true;
            CzasRTC.Font = new Font("Calibri", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            CzasRTC.Location = new Point(217, 7);
            CzasRTC.Name = "CzasRTC";
            CzasRTC.Size = new Size(63, 28);
            CzasRTC.TabIndex = 1;
            CzasRTC.Text = "10ms";
            // 
            // SuwakCzasRTC
            // 
            SuwakCzasRTC.Location = new Point(5, 8);
            SuwakCzasRTC.Maximum = 255;
            SuwakCzasRTC.Minimum = 10;
            SuwakCzasRTC.Name = "SuwakCzasRTC";
            SuwakCzasRTC.RightToLeft = RightToLeft.Yes;
            SuwakCzasRTC.Size = new Size(202, 56);
            SuwakCzasRTC.TabIndex = 2;
            SuwakCzasRTC.TickStyle = TickStyle.None;
            SuwakCzasRTC.Value = 10;
            SuwakCzasRTC.Scroll += SuwakCzasRTC_Scroll;
            // 
            // groupBoxMaterial
            // 
            groupBoxMaterial.Controls.Add(label1);
            groupBoxMaterial.Controls.Add(label5);
            groupBoxMaterial.Controls.Add(txtMaterialZ);
            groupBoxMaterial.Controls.Add(label4);
            groupBoxMaterial.Controls.Add(label3);
            groupBoxMaterial.Controls.Add(labelX);
            groupBoxMaterial.Controls.Add(txtMaterialX);
            groupBoxMaterial.Controls.Add(labelY);
            groupBoxMaterial.Controls.Add(txtMaterialY);
            groupBoxMaterial.ForeColor = Color.White;
            groupBoxMaterial.Location = new Point(391, 292);
            groupBoxMaterial.Name = "groupBoxMaterial";
            groupBoxMaterial.Size = new Size(179, 218);
            groupBoxMaterial.TabIndex = 21;
            groupBoxMaterial.TabStop = false;
            groupBoxMaterial.Text = "Wymiary materiału (mm)";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(114, 163);
            label1.Name = "label1";
            label1.Size = new Size(56, 34);
            label1.TabIndex = 8;
            label1.Text = "mm";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(10, 160);
            label5.Name = "label5";
            label5.Size = new Size(37, 38);
            label5.TabIndex = 6;
            label5.Text = "Z:";
            // 
            // txtMaterialZ
            // 
            txtMaterialZ.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            txtMaterialZ.Location = new Point(47, 160);
            txtMaterialZ.Name = "txtMaterialZ";
            txtMaterialZ.Size = new Size(60, 38);
            txtMaterialZ.TabIndex = 7;
            txtMaterialZ.Text = "30";
            txtMaterialZ.TextAlign = HorizontalAlignment.Right;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(114, 113);
            label4.Name = "label4";
            label4.Size = new Size(56, 34);
            label4.TabIndex = 5;
            label4.Text = "mm";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(112, 55);
            label3.Name = "label3";
            label3.Size = new Size(58, 34);
            label3.TabIndex = 4;
            label3.Text = "mm";
            // 
            // labelX
            // 
            labelX.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            labelX.Location = new Point(10, 55);
            labelX.Name = "labelX";
            labelX.Size = new Size(37, 34);
            labelX.TabIndex = 0;
            labelX.Text = "X:";
            // 
            // txtMaterialX
            // 
            txtMaterialX.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            txtMaterialX.Location = new Point(47, 52);
            txtMaterialX.Name = "txtMaterialX";
            txtMaterialX.Size = new Size(60, 38);
            txtMaterialX.TabIndex = 1;
            txtMaterialX.Text = "200";
            txtMaterialX.TextAlign = HorizontalAlignment.Right;
            // 
            // labelY
            // 
            labelY.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            labelY.Location = new Point(10, 110);
            labelY.Name = "labelY";
            labelY.Size = new Size(37, 38);
            labelY.TabIndex = 2;
            labelY.Text = "Y:";
            // 
            // txtMaterialY
            // 
            txtMaterialY.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            txtMaterialY.Location = new Point(47, 110);
            txtMaterialY.Name = "txtMaterialY";
            txtMaterialY.Size = new Size(60, 38);
            txtMaterialY.TabIndex = 3;
            txtMaterialY.Text = "200";
            txtMaterialY.TextAlign = HorizontalAlignment.Right;
            // 
            // Wstrzymaj
            // 
            Wstrzymaj.FlatAppearance.BorderColor = Color.Black;
            Wstrzymaj.FlatAppearance.BorderSize = 2;
            Wstrzymaj.FlatStyle = FlatStyle.Flat;
            Wstrzymaj.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Wstrzymaj.Location = new Point(85, 720);
            Wstrzymaj.Margin = new Padding(3, 4, 3, 4);
            Wstrzymaj.Name = "Wstrzymaj";
            Wstrzymaj.Size = new Size(236, 53);
            Wstrzymaj.TabIndex = 10;
            Wstrzymaj.Text = "WSTRZYMAJ TRAJEKTORIE";
            Wstrzymaj.UseVisualStyleBackColor = true;
            Wstrzymaj.Click += Wstrzymaj_Click;
            // 
            // Wznow
            // 
            Wznow.FlatAppearance.BorderColor = Color.Black;
            Wznow.FlatAppearance.BorderSize = 2;
            Wznow.FlatStyle = FlatStyle.Flat;
            Wznow.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Wznow.Location = new Point(334, 720);
            Wznow.Margin = new Padding(3, 4, 3, 4);
            Wznow.Name = "Wznow";
            Wznow.Size = new Size(236, 53);
            Wznow.TabIndex = 11;
            Wznow.Text = "WZNÓW TRAJEKTORIE";
            Wznow.UseVisualStyleBackColor = true;
            Wznow.Click += Wznow_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(14, 12);
            label2.Name = "label2";
            label2.Size = new Size(70, 17);
            label2.TabIndex = 15;
            label2.Text = "Tryb pracy:";
            // 
            // TrybPracy
            // 
            TrybPracy.BackColor = Color.FromArgb(64, 64, 64);
            TrybPracy.BorderStyle = BorderStyle.None;
            TrybPracy.Font = new Font("Calibri", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            TrybPracy.ForeColor = Color.White;
            TrybPracy.Location = new Point(85, 12);
            TrybPracy.Margin = new Padding(3, 4, 3, 4);
            TrybPracy.Name = "TrybPracy";
            TrybPracy.ReadOnly = true;
            TrybPracy.Size = new Size(91, 17);
            TrybPracy.TabIndex = 16;
            TrybPracy.Text = "Niepolaczono";
            TrybPracy.TextAlign = HorizontalAlignment.Center;
            // 
            // DojazdHome
            // 
            DojazdHome.FlatAppearance.BorderColor = Color.Black;
            DojazdHome.FlatAppearance.BorderSize = 2;
            DojazdHome.FlatStyle = FlatStyle.Flat;
            DojazdHome.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            DojazdHome.ForeColor = Color.White;
            DojazdHome.Location = new Point(85, 181);
            DojazdHome.Margin = new Padding(3, 4, 3, 4);
            DojazdHome.Name = "DojazdHome";
            DojazdHome.Size = new Size(485, 52);
            DojazdHome.TabIndex = 17;
            DojazdHome.Text = "HOME";
            DojazdHome.UseVisualStyleBackColor = true;
            DojazdHome.Click += DojazdHome_Click;
            // 
            // PasekPostepu
            // 
            PasekPostepu.Enabled = false;
            PasekPostepu.ForeColor = Color.FromArgb(128, 255, 128);
            PasekPostepu.Location = new Point(644, 714);
            PasekPostepu.Margin = new Padding(3, 4, 3, 4);
            PasekPostepu.Name = "PasekPostepu";
            PasekPostepu.Size = new Size(660, 32);
            PasekPostepu.TabIndex = 18;
            // 
            // DostosujDoMaterialu
            // 
            DostosujDoMaterialu.FlatAppearance.BorderColor = Color.Black;
            DostosujDoMaterialu.FlatAppearance.BorderSize = 2;
            DostosujDoMaterialu.FlatStyle = FlatStyle.Flat;
            DostosujDoMaterialu.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point);
            DostosujDoMaterialu.ForeColor = Color.White;
            DostosujDoMaterialu.Location = new Point(85, 467);
            DostosujDoMaterialu.Margin = new Padding(3, 4, 3, 4);
            DostosujDoMaterialu.Name = "DostosujDoMaterialu";
            DostosujDoMaterialu.Size = new Size(300, 43);
            DostosujDoMaterialu.TabIndex = 22;
            DostosujDoMaterialu.Text = "Dostosuj do materiału";
            DostosujDoMaterialu.UseVisualStyleBackColor = true;
            DostosujDoMaterialu.Click += DostosujDoMaterialu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1382, 953);
            Controls.Add(DostosujDoMaterialu);
            Controls.Add(groupBoxRobot);
            Controls.Add(PasekPostepu);
            Controls.Add(DojazdHome);
            Controls.Add(label2);
            Controls.Add(TrybPracy);
            Controls.Add(Wznow);
            Controls.Add(Wstrzymaj);
            Controls.Add(groupBoxLaser);
            Controls.Add(SciezkaObrazu);
            Controls.Add(panelStatus);
            Controls.Add(WidokTrajektorii);
            Controls.Add(GenerujTrajektorie);
            Controls.Add(PunktyTrajektorii);
            Controls.Add(RealizujTrajektorie);
            Controls.Add(Stop);
            Controls.Add(PrzyciskRozlacz);
            Controls.Add(PrzyciskPolacz);
            Controls.Add(groupBoxMaterial);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Stanowisko Do Grawerowania Astorino";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)WidokTrajektorii).EndInit();
            panelStatus.ResumeLayout(false);
            groupBoxLaser.ResumeLayout(false);
            groupBoxLaser.PerformLayout();
            panelLaserPower.ResumeLayout(false);
            panelLaserPower.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SuwakMocLasera).EndInit();
            groupBoxRobot.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SuwakCzasRTC).EndInit();
            groupBoxMaterial.ResumeLayout(false);
            groupBoxMaterial.PerformLayout();
            ResumeLayout(false);
            PerformLayout();



        }

        #endregion

        private Button PrzyciskPolacz;
        private Button PrzyciskRozlacz;
        private Button Stop;
        private Button RealizujTrajektorie;
        private ListBox PunktyTrajektorii;
        private Button GenerujTrajektorie;
        private PictureBox WidokTrajektorii;
        private Panel panelStatus;
        private Label StatusPolaczenia;
        private TextBox SciezkaObrazu;
        private GroupBox groupBoxLaser;
        private CheckBox WlaczLaser;
        private Button Wstrzymaj;
        private Button Wznow;
        private Label label2;
        private TextBox TrybPracy;
        private Button DojazdHome;
        private ProgressBar PasekPostepu;
        private Panel panelLaserPower;
        private Label MocLasera;
        private TrackBar SuwakMocLasera;
        private GroupBox groupBoxRobot;
        private TrackBar SuwakCzasRTC;
        private Label CzasRTC;
        private GroupBox groupBoxMaterial;
        private TextBox txtMaterialX;
        private TextBox txtMaterialY;
        private Label labelX;
        private Label labelY;
        private Label label4;
        private Label label3;
        private Panel panel1;
        private Button DostosujDoMaterialu;
        private Label label1;
        private Label label5;
        private TextBox txtMaterialZ;
    }
}