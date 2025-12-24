using StudentskaSluzba.Controller;
using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interaction logic for SingleKatedraView.xaml
    /// </summary>
    public partial class SingleKatedraView : Window, INotifyPropertyChanged
    {
        private ProfessorController professorController;
        public ObservableCollection<Profesor> Profesori { get; set; }
        public string Naziv { get; set; }
        private DepartmentController departmentController;
        private Profesor selectedProfessor = new Profesor();
        private Katedra katedra = new Katedra();

        private string _sef;
        
        private PredmetDAO predmetiDAO = new PredmetDAO();
        private ObservableCollection<Predmet> _predmetiZaProfesora;
        public ObservableCollection<Predmet> PredmetiZaProfesora
        {
            get => _predmetiZaProfesora;
            set
            {
                _predmetiZaProfesora = value;
                OnPropertyChanged(nameof(PredmetiZaProfesora));
            }
        }

        public string Sef
        {
            get => _sef;
            set
            {
                if (_sef != value)
                {
                    _sef = value;
                    OnPropertyChanged(nameof(Sef)); // Obavesti UI da je svojstvo promenjeno
                }
            }
        }
        public SingleKatedraView(ProfessorController professorController, DepartmentController departmentController, int idKatedre)
        {
            InitializeComponent();
            DataContext = this;
            this.professorController = professorController;
            this.departmentController = departmentController;
            List<int> profesoriKatedre = departmentController.GetProfessors(idKatedre);
            Profesori = new ObservableCollection<Profesor>(professorController.GetAllProfessors(profesoriKatedre));
            
            katedra = departmentController.GetKatedraById(idKatedre);
            Naziv = katedra.naziv;
            Sef = professorController.GetProfessorById(katedra.sef).ToString();
        }
        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {            
            if (ListBox.SelectedItem != null)
            {
                selectedProfessor = ListBox.SelectedItem as Profesor;

                if(selectedProfessor != null)
                {
                    PostaviZaSefaButton.IsEnabled = true;

                    // Učitaj predmete koje drži selektovani profesor
                    PredmetiZaProfesora = new ObservableCollection<Predmet>(predmetiDAO.GetPredmetiByProfesorId(selectedProfessor.Id));
                    
                }

            }
            else
            {
                PostaviZaSefaButton.IsEnabled=false;         
                PredmetiZaProfesora?.Clear();
            }
        }

        private void PostaviZaSefa_Click(object sender, EventArgs e)
        {
            string imeSefa = professorController.GetProfessorById(katedra.sef).Ime;
            string prezimeSefa = professorController.GetProfessorById(katedra.sef).Prezime;

            if (selectedProfessor.Ime == imeSefa
                && selectedProfessor.Prezime == prezimeSefa)
            {
                MessageBox.Show(Properties.Resources.ProfWarningDepartment, Properties.Resources.Warning+"!");
            }
            if((selectedProfessor.Zvanje == "redovni profesor"
                || selectedProfessor.Zvanje == "vanredni profesor")
                && selectedProfessor.GodineStaza >= 5)
            {
                departmentController.PostaviSefa(selectedProfessor.Id, katedra.Id);
                
                (this.DataContext as SingleKatedraView).Sef = professorController.GetProfessorById(katedra.sef).ToString();
            }
            else
            {
                MessageBox.Show(Properties.Resources.ProfConditionDepartment, Properties.Resources.Warning+"!");
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
