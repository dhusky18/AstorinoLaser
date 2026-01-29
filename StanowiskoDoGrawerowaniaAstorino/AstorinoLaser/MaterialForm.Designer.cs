namespace AstorinoLaser
{
    partial class MaterialForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lstMaterialy = new System.Windows.Forms.ListBox();
            this.groupBoxNowy = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.txtCzas = new System.Windows.Forms.TextBox();
            this.txtMoc = new System.Windows.Forms.TextBox();
            this.txtNazwa = new System.Windows.Forms.TextBox();
            this.btnWybierz = new System.Windows.Forms.Button();
            this.btnUsun = new System.Windows.Forms.Button();
            this.btnAnuluj = new System.Windows.Forms.Button();
            this.groupBoxNowy.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstMaterialy
            // 
            this.lstMaterialy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lstMaterialy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstMaterialy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstMaterialy.ForeColor = System.Drawing.Color.White;
            this.lstMaterialy.FormattingEnabled = true;
            this.lstMaterialy.ItemHeight = 17;
            this.lstMaterialy.Location = new System.Drawing.Point(12, 12);
            this.lstMaterialy.Name = "lstMaterialy";
            this.lstMaterialy.Size = new System.Drawing.Size(260, 291);
            this.lstMaterialy.TabIndex = 0;
            // 
            // groupBoxNowy
            // 
            this.groupBoxNowy.Controls.Add(this.label3);
            this.groupBoxNowy.Controls.Add(this.label2);
            this.groupBoxNowy.Controls.Add(this.label1);
            this.groupBoxNowy.Controls.Add(this.btnDodaj);
            this.groupBoxNowy.Controls.Add(this.txtCzas);
            this.groupBoxNowy.Controls.Add(this.txtMoc);
            this.groupBoxNowy.Controls.Add(this.txtNazwa);
            this.groupBoxNowy.ForeColor = System.Drawing.Color.White;
            this.groupBoxNowy.Location = new System.Drawing.Point(285, 12);
            this.groupBoxNowy.Name = "groupBoxNowy";
            this.groupBoxNowy.Size = new System.Drawing.Size(200, 205);
            this.groupBoxNowy.TabIndex = 1;
            this.groupBoxNowy.TabStop = false;
            this.groupBoxNowy.Text = "Dodaj nowy materiał";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Czas (ms):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "Moc (%):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nazwa:";
            // 
            // btnDodaj
            // 
            this.btnDodaj.BackColor = System.Drawing.Color.DimGray;
            this.btnDodaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodaj.Location = new System.Drawing.Point(10, 165);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Size = new System.Drawing.Size(180, 30);
            this.btnDodaj.TabIndex = 3;
            this.btnDodaj.Text = "Dodaj do listy";
            this.btnDodaj.UseVisualStyleBackColor = false;
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            // 
            // txtCzas
            // 
            this.txtCzas.Location = new System.Drawing.Point(10, 133);
            this.txtCzas.Name = "txtCzas";
            this.txtCzas.Size = new System.Drawing.Size(180, 23);
            this.txtCzas.TabIndex = 2;
            // 
            // txtMoc
            // 
            this.txtMoc.Location = new System.Drawing.Point(10, 88);
            this.txtMoc.Name = "txtMoc";
            this.txtMoc.Size = new System.Drawing.Size(180, 23);
            this.txtMoc.TabIndex = 1;
            // 
            // txtNazwa
            // 
            this.txtNazwa.Location = new System.Drawing.Point(10, 43);
            this.txtNazwa.Name = "txtNazwa";
            this.txtNazwa.Size = new System.Drawing.Size(180, 23);
            this.txtNazwa.TabIndex = 0;
            // 
            // btnWybierz
            // 
            this.btnWybierz.BackColor = System.Drawing.Color.ForestGreen;
            this.btnWybierz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWybierz.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnWybierz.ForeColor = System.Drawing.Color.White;
            this.btnWybierz.Location = new System.Drawing.Point(285, 223);
            this.btnWybierz.Name = "btnWybierz";
            this.btnWybierz.Size = new System.Drawing.Size(200, 35);
            this.btnWybierz.TabIndex = 2;
            this.btnWybierz.Text = "ZASTOSUJ WYBRANY";
            this.btnWybierz.UseVisualStyleBackColor = false;
            this.btnWybierz.Click += new System.EventHandler(this.btnWybierz_Click);
            // 
            // btnUsun
            // 
            this.btnUsun.BackColor = System.Drawing.Color.Maroon;
            this.btnUsun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsun.ForeColor = System.Drawing.Color.White;
            this.btnUsun.Location = new System.Drawing.Point(285, 264);
            this.btnUsun.Name = "btnUsun";
            this.btnUsun.Size = new System.Drawing.Size(95, 30);
            this.btnUsun.TabIndex = 3;
            this.btnUsun.Text = "Usuń";
            this.btnUsun.UseVisualStyleBackColor = false;
            this.btnUsun.Click += new System.EventHandler(this.btnUsun_Click);
            // 
            // btnAnuluj
            // 
            this.btnAnuluj.BackColor = System.Drawing.Color.Gray;
            this.btnAnuluj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnuluj.ForeColor = System.Drawing.Color.White;
            this.btnAnuluj.Location = new System.Drawing.Point(390, 264);
            this.btnAnuluj.Name = "btnAnuluj";
            this.btnAnuluj.Size = new System.Drawing.Size(95, 30);
            this.btnAnuluj.TabIndex = 4;
            this.btnAnuluj.Text = "Anuluj";
            this.btnAnuluj.UseVisualStyleBackColor = false;
            // 
            // MaterialForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(502, 320);
            this.Controls.Add(this.btnAnuluj);
            this.Controls.Add(this.btnUsun);
            this.Controls.Add(this.btnWybierz);
            this.Controls.Add(this.groupBoxNowy);
            this.Controls.Add(this.lstMaterialy);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MaterialForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Baza Danych Materiałów";
            this.groupBoxNowy.ResumeLayout(false);
            this.groupBoxNowy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstMaterialy;
        private System.Windows.Forms.GroupBox groupBoxNowy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.TextBox txtCzas;
        private System.Windows.Forms.TextBox txtMoc;
        private System.Windows.Forms.TextBox txtNazwa;
        private System.Windows.Forms.Button btnWybierz;
        private System.Windows.Forms.Button btnUsun;
        private System.Windows.Forms.Button btnAnuluj;
    }
}