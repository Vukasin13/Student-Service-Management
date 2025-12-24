using StudentskaSluzba.Model.DAO;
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
using WPFApp.Properties;
using StudentskaSluzba.Model;
using StudentskaSluzba.Controller;
namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for AddStudent.xaml
    /// </summary>
    
    public partial class AddStudent : Window
    {
        public ObservableCollection<string> Statusi {  get; set; } = 
            new ObservableCollection<string> { Properties.Resources.StateFunded, Properties.Resources.SelfFinanced};
        
        public ObservableCollection<int> GodineStudija { get; set; } =
            new ObservableCollection<int> { 1,2,3,4 };
        public StudentDTO StudentDto { get; set; }

        private AddressController addressController;


        private StudentController studentController;




        public bool Flag { get; set; }
        public AddStudent(StudentController studentController, AddressController addressController)
        {
            InitializeComponent();
            DataContext = this;
            StudentDto = new StudentDTO(addressController);
            
            this.studentController = studentController;
            this.addressController = addressController;
            Flag = false;
        }
        public Student getStudent() {
            return studentController.GetPoslednjiStudent();
            
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!StudentDto.IsValid)
            {
                MessageBox.Show("Student ne može biti kreiran. Proverite unete vrednosti.");
                return;
            }

            StudentDto.IdAdresaStanovanja = addressController.AddAdresa(StudentDto.StringAdresaStanovanja);

            studentController.AddStudent(StudentDto.ToStudent());
            
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Flag = true;
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (StudentDto.TrenutnaGodinaStudija == 0)
                Flag = true;
            e.Cancel = false;
        }
    }
}
