using StudentskaSluzba.Controller;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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
    /// Interaction logic for AssignSubjectToProfessor.xaml
    /// </summary>
    public partial class AssignSubjectToProfessor : Window
    {
        
        public ObservableCollection<Predmet> Predmeti { get; set; }
        

        private Predmet selectedPredmet = null;

        
        private ProfessorController professorController;
        private Profesor prof1 = new Profesor();
        private SubjectController subjectController;
        private int idPredmeta;
        public AssignSubjectToProfessor(Profesor prof, ProfessorController professorController, SubjectController subjectController)
        {
            InitializeComponent();


            this.subjectController = subjectController;
            this.professorController = professorController;
            Predmeti = new ObservableCollection<Predmet>(subjectController.GetAllSlobodnePredmeteKojeProfNePredaje(prof.Predmeti));
            prof1 = prof;
            
            DataContext = this;



        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPredmet != null)
            {
                idPredmeta = selectedPredmet.Id;
                professorController.DodajPredmet(prof1, idPredmeta);
                subjectController.DodajProfesora(idPredmeta, prof1.Id);
                this.Close();
            }
            
            
        }

        // osvezavanje podataka
        public Predmet GetPredmet()
        {

            return subjectController.GetPredmetById(idPredmeta);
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
