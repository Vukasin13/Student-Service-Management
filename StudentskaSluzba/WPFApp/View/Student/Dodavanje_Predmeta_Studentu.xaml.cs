using StudentskaSluzba.Controller;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
using WPFApp.DTO;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for Dodavanje_Predmeta_Studentu.xaml
    /// </summary>
    public partial class Dodavanje_Predmeta_Studentu : Window
    {
        public ObservableCollection<Predmet> Predmeti { get; set; }
        

        private Predmet selectedPredmet = null;

        
        private int idPredmeta;
        public Dodavanje_Predmeta_Studentu(SubjectController subjectController, StudentDTO studentDTO, GradeController gradeController)
        {
            
            InitializeComponent();
            DataContext = this;
            
            List<Ocena> ocene = gradeController.GetAllOceneByStudentId(studentDTO.Id);
            List<int> idsPredmeta = new List<int>();
            foreach (var ocena in ocene)
            {
                idsPredmeta.Add(ocena.predmetId);
            }
            Predmeti = new ObservableCollection<Predmet>(subjectController.GetAllPredmeteZaDodavanje(studentDTO.SpisakNepolozenihIspita, idsPredmeta, studentDTO.TrenutnaGodinaStudija));
        }
        public int GetIdPredmeta()
        {
            return idPredmeta;
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPredmet != null)
            {
                idPredmeta = selectedPredmet.Id;
                
                this.Close();
            }
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Proverite da li je neki predmet odabran
            if (listBox.SelectedItem != null)
            {
                // Uzmite selektovani predmet
                selectedPredmet = listBox.SelectedItem as Predmet;

                if (selectedPredmet != null)
                {
                    // Sada možete uraditi nešto sa selektovanim predmetom
                    // Na primer, prikazivanje informacija o predmetu
                    //MessageBox.Show($"Selektovan predmet: {selectedPredmet.nazivPredmeta}");
                    Potvrdi.IsEnabled = true;
                }
            }
            else
            {
                Potvrdi.IsEnabled = false;
            }
        }
    }
    
}
