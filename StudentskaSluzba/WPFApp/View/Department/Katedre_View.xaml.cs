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
using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Controller;
namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for Katedre_View.xaml
    /// </summary>
    public partial class Katedre_View : Window
    {
        public ObservableCollection<Katedra> Katedre { get; set; }

        private DepartmentController departmentController;
        private ProfessorController professorController;
        private Katedra selectedKatedra = null;
        public Katedre_View(ProfessorController professorController, DepartmentController departmentController)
        {
            InitializeComponent();
            this.DataContext = this;
            this.Width = SystemParameters.PrimaryScreenWidth * 0.6;
            this.Height = SystemParameters.PrimaryScreenHeight * 0.45;
            this.departmentController = departmentController;
            this.professorController = professorController;
            Katedre = new ObservableCollection<Katedra>(departmentController.GetAllKatedra());
        }
        private void IzaberiKatedru_Click(object sender, RoutedEventArgs e)
        {
            if(selectedKatedra != null) {
                SingleKatedraView singleKatedraView = new SingleKatedraView(professorController, departmentController, selectedKatedra.Id);
                singleKatedraView.Owner = this;
                singleKatedraView.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                singleKatedraView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Selektujte katedru!", "Upozorenje!");
            }
            
           
        }
        private void KatedreDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedKatedra = (Katedra)KatedreDataGrid.SelectedItem;
            if (selectedKatedra != null)
            {
                // Ovde radite sa selektovanom katedrom
                //MessageBox.Show($"Izabrana katedra: {selectedKatedra.naziv}");
            }
        }
    }
    
}
