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
using StudentskaSluzba.Model.DAO;
using WPFApp.DTO;
using StudentskaSluzba.Model;
using StudentskaSluzba.Controller;


namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for AddProfesor.xaml
    /// </summary>
    public partial class AddProfesor : Window
    {
        
        public ProfesorDTO ProfesorDto { get; set; }

    
        private ProfessorController professorController;
        private AddressController addressController;
        public bool Flag { get; set; }
        public AddProfesor(ProfessorController professorController, AddressController addressController)
        {
            InitializeComponent();
            DataContext = this;
            ProfesorDto = new ProfesorDTO(addressController);
            this.professorController = professorController;
            this.addressController = addressController;
            Flag = false;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!ProfesorDto.IsValid)
            {
                MessageBox.Show("Profesor ne može biti kreiran. Proverite unete vrednosti.");
                return;
            }
            ProfesorDto.Predmetii = new List<int> {};
            ProfesorDto.IdAdresaStanovanja = addressController.AddAdresa(ProfesorDto.StringAdresaStanovanja);
            professorController.AddProfessor(ProfesorDto.ToProfesor());
            Close();
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Flag = true;
            this.Close();
        }



        public Profesor getProfesor()
        {
            return professorController.GetPoslednjiProfesor();
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (ProfesorDto.GodineStaza == 0 && ProfesorDto.BrojLicneKarte == 0)
                Flag = true;
            e.Cancel = false;
        }

    }
}
