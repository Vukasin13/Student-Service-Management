using StudentskaSluzba.Controller;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for EditProfesor.xaml
    /// </summary>
    public partial class EditProfesor : Window
    {
        public ObservableCollection<Student> Studenti { get; set; }
        public ProfesorDTO ProfesorDto { get; set; }
        

        public ObservableCollection<Predmet> Predmeti { get; set; }
        
        
        private StudentController studentController;
        private ProfessorController professorController;
        private SubjectController subjectController;
        private AddressController addressController;

        Profesor prof = new Profesor();
        private Predmet selectedPredmet = new Predmet();
        
        public EditProfesor(ref Profesor profesor, ProfessorController professorController, SubjectController subjectController, StudentController studentController, AddressController addressController)
        {
            InitializeComponent();
            DataContext = this;

            ProfesorDto = new ProfesorDTO(addressController);
            this.professorController = professorController;
            ProfesorDto.FromProfesor(profesor);
            prof = profesor;
            this.subjectController = subjectController;
            this.studentController = studentController;
            this.addressController = addressController;
            Predmeti = new ObservableCollection<Predmet>(subjectController.GetAllPredmeteProfesora(ProfesorDto.Predmetii));
            Studenti = new ObservableCollection<Student>(studentController.GetAllStudentsProfesora(subjectController, ProfesorDto.Id));

        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            addressController.RemoveAdresa(ProfesorDto.IdAdresaStanovanja);
            ProfesorDto.IdAdresaStanovanja = addressController.AddAdresa(ProfesorDto.StringAdresaStanovanja);
            professorController.UpdateProfessor(ProfesorDto.ToProfesor());
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        


        private void DodajPredmet_Click(object sender, RoutedEventArgs e)
        {
            
            
            AssignSubjectToProfessor assignSubjectToProfessor = new AssignSubjectToProfessor(prof, professorController, subjectController);
            assignSubjectToProfessor.Owner = this;
            assignSubjectToProfessor.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            assignSubjectToProfessor.ShowDialog();


            // osvezavanje podataka
            if(assignSubjectToProfessor.GetPredmet() != null)
                Predmeti.Add(assignSubjectToProfessor.GetPredmet());



        }
        private void UkloniPredmet_Click(object sender, RoutedEventArgs e)
        {
            professorController.UkloniPredmet(prof.Id, selectedPredmet.Id);
            subjectController.UkloniProfesora(selectedPredmet.Id);
            Predmeti.Remove(selectedPredmet);
        }
        private void Predmet_Selektovan(object sender, SelectionChangedEventArgs e)
        {
            // Proverite da li je neki predmet odabran
            if (Lista_Predmeta.SelectedItem != null)
            {
                // Uzmite selektovani predmet
                selectedPredmet = Lista_Predmeta.SelectedItem as Predmet;

                if (selectedPredmet != null)
                {
                    // Sada možete uraditi nešto sa selektovanim predmetom
                    // Na primer, prikazivanje informacija o predmetu
                    //MessageBox.Show($"Selektovan predmet: {selectedPredmet.nazivPredmeta}");
                    Ukloni_Button.IsEnabled = true;
                }
            }
            else
            {
                Ukloni_Button.IsEnabled = false;
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var searchText = SearchTextBox.Text.ToLower(); // Kriterijum pretrage, sve u malim slovima za lakse poredjenje
            string[] reci = searchText.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int brojReci = reci.Length;


            switch (brojReci)
            {
                case 0:
                    {
                        StudentiDataGrid.ItemsSource = Studenti;
                        break;
                    }
                case 1:
                    {
                        var filteredStudents = Studenti.Where(s => s.Prezime.ToLower().Contains(reci[0])).ToList();
                        StudentiDataGrid.ItemsSource = filteredStudents;
                        break;
                    }
                case 2:
                    {
                        var filteredStudents = Studenti.Where(s => s.Prezime.ToLower().Contains(reci[0])).ToList();
                        var filteredStudents2 = filteredStudents.Where(s => s.Ime.ToLower().Contains(reci[1])).ToList();
                        StudentiDataGrid.ItemsSource = filteredStudents2;
                        break;
                    }
                case 3:
                    {
                        var filteredStudents = Studenti.Where(s => s.BrojIndeksa.ToLower().Contains(reci[0])).ToList();
                        var filteredStudents2 = filteredStudents.Where(s => s.Ime.ToLower().Contains(reci[1])).ToList();
                        var filteredStudents3 = filteredStudents2.Where(s => s.Prezime.ToLower().Contains(reci[2])).ToList();
                        StudentiDataGrid.ItemsSource = filteredStudents3;
                        break;
                    }
            }
        }





    }
}
