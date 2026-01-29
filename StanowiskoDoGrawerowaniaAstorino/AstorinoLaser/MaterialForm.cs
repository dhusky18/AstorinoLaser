using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; 

namespace AstorinoLaser
{
    public partial class MaterialForm : Form
    {
        // Ścieżka do pliku CSV
        private string filePath = "materialy.csv";

        // Właściwość do przechowywania wybranego materiału
        public PamiecUstawienMaterial WybranyMaterial { get; private set; }


        // Konstruktor
        public MaterialForm()
        {
            InitializeComponent();
            WczytajPlik();

            btnAnuluj.Click += (s, e) => { this.Close(); };
        }


        // Metoda do wczytywania pliku CSV
        private void WczytajPlik()
        {
            lstMaterialy.Items.Clear();

            // plik nie istnieje - nic nie robi
            if (!File.Exists(filePath)) return;

            try
            {
                var linie = File.ReadAllLines(filePath);
                foreach (var linia in linie)
                {
                    // pomija puste linie
                    if (string.IsNullOrWhiteSpace(linia)) continue;

                    // separator CSV
                    var czesci = linia.Split(';');
                    if (czesci.Length == 3)
                    {
                        lstMaterialy.Items.Add(new PamiecUstawienMaterial
                        {
                            Nazwa = czesci[0],
                            Moc = int.Parse(czesci[1]),
                            CzasMs = int.Parse(czesci[2])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas wczytywania bazy materiałów: " + ex.Message);
            }
        }





        // Obsługa przycisków
        private void btnDodaj_Click(object sender, EventArgs e)
        {
            // 1. Walidacja Nazwy
            if (string.IsNullOrWhiteSpace(txtNazwa.Text))
            {
                MessageBox.Show("Podaj nazwę materiału!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Walidacja Mocy (0-100)
            if (!int.TryParse(txtMoc.Text, out int moc) || moc < 0 || moc > 100)
            {
                MessageBox.Show("Moc musi być liczbą całkowitą z zakresu 0 - 100%!", "Błąd zakresu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Walidacja Czasu (10-255 ms)
            if (!int.TryParse(txtCzas.Text, out int czas) || czas < 10 || czas > 255)
            {
                MessageBox.Show("Czas musi być liczbą całkowitą z zakresu 10 - 255 ms!", "Błąd zakresu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Zapis do pliku CSV
            try
            {
                // Przygotowanie linii w formacie CSV
                string nowaLinia = $"{txtNazwa.Text};{moc};{czas}";

                // AppendAllLines automatycznie doda nową linię na końcu pliku
                File.AppendAllLines(filePath, new[] { nowaLinia });

                // Wyczyszczenie pól po dodaniu
                txtNazwa.Clear();
                txtMoc.Clear();
                txtCzas.Clear();

                WczytajPlik(); // Odświeżenie ListBoxa
                MessageBox.Show("Materiał został dodany do bazy CSV.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas zapisu do pliku CSV: " + ex.Message);
            }
        }

        private void btnWybierz_Click(object sender, EventArgs e)
        {
            // Sprawdzenie, czy coś jest wybrane
            if (lstMaterialy.SelectedItem is PamiecUstawienMaterial mp)
            {
                // Przypisanie wybranego materiału do właściwości
                WybranyMaterial = mp;
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            else
            {
                MessageBox.Show("Wybierz materiał z listy!");
            }
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            if (lstMaterialy.SelectedIndex == -1) return;

            var result = MessageBox.Show("Czy na pewno chcesz usunąć ten materiał z bazy?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            // Usunięcie z listy i zapis do pliku
            try
            {
                var lista = lstMaterialy.Items.Cast<PamiecUstawienMaterial>().ToList();
                lista.RemoveAt(lstMaterialy.SelectedIndex);

                // Nadpisanie pliku CSV nową listą
                var doZapisu = lista.Select(m => $"{m.Nazwa};{m.Moc};{m.CzasMs}");
                File.WriteAllLines(filePath, doZapisu);

                WczytajPlik(); // Odświeżenie widoku
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas usuwania: " + ex.Message);
            }
        }
    }
}