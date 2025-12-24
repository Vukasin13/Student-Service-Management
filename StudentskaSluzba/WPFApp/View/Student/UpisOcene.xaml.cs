using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for UpisOcene.xaml
    /// </summary>
    public partial class UpisOcene : Window
    {

        public string Sifra { get; set; }

        public string Naziv { get; set; }

        public int Ocena { get; set; }
        public DateOnly DatumPolaganja { get; set; }
        public UpisOcene(string sifra, string naziv)
        {
            InitializeComponent();
            DataContext = this;
            this.Sifra = sifra;
            this.Naziv = naziv;
            // Kačimo event-e za validaciju unosa
            cmbOcena.SelectionChanged += (_, __) => ValidateInputs();
            txtDatum.TextChanged += (_, __) => ValidateInputs();
        }
        // Svaki put proveri da li dugme može da se omogući
        private void ValidateInputs()
        {
            bool ocValid = cmbOcena.SelectedItem is ComboBoxItem ci
                           && int.TryParse(ci.Content.ToString(), out _);
            bool dtValid = DateOnly.TryParse(txtDatum.Text, out DateOnly dt)
                           && dt <= DateOnly.FromDateTime(DateTime.Now);

            btnPotvrdi.IsEnabled = ocValid && dtValid;
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // 1) Parsiranje ocene
            var item = cmbOcena.SelectedItem as ComboBoxItem;
            if (item == null || !int.TryParse(item.Content.ToString(), out int oc))
                return;  // ne bi trebalo da se desi

            // 2) Parsiranje datuma i zabranjeni budući datumi
            if (!DateOnly.TryParse(txtDatum.Text, out DateOnly dt))
            {
                MessageBox.Show("Unesite ispravan datum.", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var danas = DateOnly.FromDateTime(DateTime.Now);
            if (dt > danas)
            {
                MessageBox.Show("Datum ne može biti u budućnosti.", "Greška",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3) Sve validno -> popuni svojstva i signaliziraj uspeh
            Ocena = oc;
            DatumPolaganja = dt;
            DialogResult = true;
        }
    }
}
