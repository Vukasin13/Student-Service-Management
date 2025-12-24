using StudentskaSluzba.Model.DAO;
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
using WPFApp.DTO;
using StudentskaSluzba.Model;
using System.Collections.ObjectModel;
using StudentskaSluzba.Controller;
using System.Diagnostics;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for EditPredmet.xaml
    /// </summary>
    public partial class EditPredmet : Window
    {
        public ObservableCollection<int> GodineStudija { get; set; } =
            new ObservableCollection<int> { 1, 2, 3, 4 };
        public ObservableCollection<string> Semestri { get; set; } =
            new ObservableCollection<string> { "Letnji", "Zimski" };
        private AddressController addressController;
        
        public PredmetDTO PredmetDto { get; set; }
        private SubjectController subjectController;
        private ProfessorController professorController;
        private Profesor professor;
        
        
        public EditPredmet(ref Predmet predmet, SubjectController subjectController, AddressController addressController)
        {
            InitializeComponent();
            DataContext = this;
            

            PredmetDto = new PredmetDTO();
            this.addressController = addressController;
            this.subjectController = subjectController;
            professorController = new ProfessorController();

            PredmetDto.FromPredmet(predmet);
            PredmetDto.ProfesorImePrez = professorController.GetProfessorFullName(PredmetDto.profesorId);

            professor = professorController.GetProfessorById(PredmetDto.profesorId);

            UpdateProfessorButtons();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            subjectController.UpdatePredmet(PredmetDto.ToPredmet());
            
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddProfessor_Click(object sender, RoutedEventArgs e)
        {
            //ProfesorDTO profesorDto = new ProfesorDTO(addressController);    
            
            //if (dialog.ShowDialog() == true && dialog.IzabraniProfesor != null)
            //{
            //    PredmetDto.profesor = $"{dialog.IzabraniProfesor.Ime} {dialog.IzabraniProfesor.Prezime}";
            //}

            OdaberiProfesora odaberiProfesora = new OdaberiProfesora(addressController);
            odaberiProfesora.Owner = this;
            odaberiProfesora.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            odaberiProfesora.ShowDialog();
            //Debug.WriteLine(odaberiProfesora.IzabraniProfesor.Id);

            professorController.DodajPredmet(odaberiProfesora.IzabraniProfesor, PredmetDto.Id);
            PredmetDto.profesorId = odaberiProfesora.IzabraniProfesor.Id;
            subjectController.DodajProfesora(PredmetDto.Id, odaberiProfesora.IzabraniProfesor.Id);
            professor = odaberiProfesora.IzabraniProfesor;

            PredmetDto.ProfesorImePrez = professorController.GetProfessorFullName(PredmetDto.profesorId);
            UpdateProfessorButtons();
        }

        private void RemoveProfessor_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                Properties.Resources.AreYouSureProf + "?",
                Properties.Resources.Warning + "!",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (result == MessageBoxResult.Yes)
            {
                professorController.UkloniPredmet(professor.Id, PredmetDto.Id);
                PredmetDto.profesorId = 0;
                subjectController.UkloniProfesora(PredmetDto.Id);
                PredmetDto.ProfesorImePrez = professorController.GetProfessorFullName(PredmetDto.profesorId);
                UpdateProfessorButtons();
            }
        }
        private void UpdateProfessorButtons()
        {
            bool profesorPostavljen = PredmetDto.profesorId != 0;

            AddProfBtn.IsEnabled = !profesorPostavljen;
            RemoveProfBtn.IsEnabled = profesorPostavljen;
        }
    }
}
