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
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System.Collections.ObjectModel;
using StudentskaSluzba.Controller;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for AddPredmet.xaml
    /// </summary>
    public partial class AddPredmet : Window
    {
        public ObservableCollection<int> GodineStudija { get; set; } =
            new ObservableCollection<int> { 1, 2, 3, 4 };
        public ObservableCollection<string> Semestri { get; set; } =
            new ObservableCollection<string> { "LETNJI", "ZIMSKI" };
        public PredmetDTO PredmetDto { get; set; }
        //private PredmetDAO predmetiDAO = new PredmetDAO();
        private SubjectController subjectController;
        public bool Flag { get; set; }
        public AddPredmet(SubjectController subjectController)
        {
            InitializeComponent();
            DataContext = this;
            PredmetDto = new PredmetDTO();
            this.subjectController = subjectController;
            Flag = false;
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            subjectController.AddPredmet(PredmetDto.ToPredmet());
            
            Close();
        }
        //public PredmetDAO getPredmetiDAO()
        //{
        //    return predmetiDAO;
        //}
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Flag = true;
            this.Close();
        }


        public Predmet getPredmet()
        {
            return subjectController.GetPoslednjiPredmet();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(PredmetDto.ESPB == 0)
                Flag = true;
            e.Cancel = false;
        }
    }
}
