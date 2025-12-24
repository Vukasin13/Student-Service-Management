using StudentskaSluzba.Controller;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WPFApp.DTO;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for EditStudent.xaml
    /// </summary>
    public partial class EditStudent : Window, INotifyPropertyChanged
    {
        public ObservableCollection<string> List_Statusi { get; set; } =
            new ObservableCollection<string> { "Budžet", "Samofinansiranje" };
        public ObservableCollection<int> GodineStudija { get; set; } =
            new ObservableCollection<int> { 1, 2, 3, 4 };
        public StudentDTO StudentDto  { get; set; }
        
        //private StudentiDAO studentiDAO = new StudentiDAO();
        private StudentController studentController;
        public ObservableCollection<Profesor> Profesori { get; set; }
        public ObservableCollection<Ocena> Ocene { get; set; }
        private GradeController gradeController;
        public ObservableCollection<Predmet> Predmeti { get; set; }
        public ObservableCollection<Predmet> NepolozeniPredmeti { get; set; }
        private SubjectController subjectController;
        private AddressController addressController;
        private ProfessorController professorController;

        public ObservableCollection<PolozeniDTO> Polozeni { get; set; }

        private double _prosecnaOcena;
        public double ProsecnaOcena
        {
            get { return _prosecnaOcena; }
            set
            {
                if (_prosecnaOcena != value)
                {
                    _prosecnaOcena = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _ukupnoESPB;
        public int UkupnoESPB
        {
            get { return _ukupnoESPB; }
            set
            {
                if (_ukupnoESPB != value)
                {
                    _ukupnoESPB = value;
                    OnPropertyChanged();
                }
            }
        }
        private Predmet selectedPredmet = new Predmet();

        private Student student;
        public EditStudent(ref Student student, StudentController studentController, SubjectController subjectController, GradeController gradeController, AddressController addressController, ProfessorController professorController)
        {
            InitializeComponent();
            DataContext = this;

            this.student = student;
            this.gradeController = gradeController;
            this.subjectController = subjectController;
            this.studentController = studentController;
            this.addressController = addressController;
            this.professorController = professorController;

            StudentDto = new StudentDTO(addressController);
            StudentDto.FromStudent(student);
            

            Ocene = new ObservableCollection<Ocena>(gradeController.GetAllOceneByStudentId(student.Id));
            Predmeti = new ObservableCollection<Predmet>(subjectController.GetAllPredmete());
            NepolozeniPredmeti = new ObservableCollection<Predmet>(subjectController.GetPredmeteByIds(StudentDto.SpisakNepolozenihIspita));
            Polozeni = new ObservableCollection<PolozeniDTO>(
                from ocena in Ocene
                join predmet in Predmeti on ocena.predmetId equals predmet.Id
                select new PolozeniDTO
                {
                    IdOcene = ocena.Id,
                    StudentId = ocena.studentId,
                    SifraPredmeta = predmet.sifraPredmeta,
                    NazivPredmeta = predmet.nazivPredmeta,
                    ESPB = predmet.ESPB,
                    Ocena = ocena.ocena,
                    Datum = ocena.ispit
                });
            
            
            Profesori = new ObservableCollection<Profesor>(professorController.GetProfessorsBySubjectIds(subjectController.GetPredmetiIds(StudentDto.SpisakNepolozenihIspita))); 
             
             
            ProsecnaOcena = student.ProsecnaOcena;
            UkupnoESPB = Polozeni.Sum(p => p.ESPB);

        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (!StudentDto.IsValid)
            {
                MessageBox.Show("Student ne može biti izmenjen. Proverite unete vrednosti.");
                return;
            }
            addressController.RemoveAdresa(StudentDto.IdAdresaStanovanja);
            StudentDto.IdAdresaStanovanja = addressController.AddAdresa(StudentDto.StringAdresaStanovanja);
            
            //studentiDAO.UpdateStudent(StudentDto.ToStudent());
            studentController.UpdateStudent(StudentDto.ToStudent());
            Close();
        }

    
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void PonistiOcenu_Click(object sender, RoutedEventArgs e)
        {
            var selectedPolozeni = (PolozeniDTO)PolozeniDataGrid.SelectedItem;
            MessageBoxResult result = MessageBox.Show(
                Properties.Resources.CancelGrade,
                Properties.Resources.Confirm,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                Ocena o1 = gradeController.GetOcenaById(selectedPolozeni.IdOcene);
                //studentiDAO.PonistiOcenu(StudentDto.Id, selectedPolozeni.IdOcene, o1.predmetId);
                studentController.PonistiOcenu(StudentDto.Id, selectedPolozeni.IdOcene, o1.predmetId);
                gradeController.RemoveOcena(selectedPolozeni.IdOcene);
                subjectController.EditSpiskovi(StudentDto.Id, o1.predmetId);
                Polozeni.Remove(selectedPolozeni);
                //studentiDAO.IzracunajProsekeOcena(ref oceneDAO);
                studentController.IzracunajProsekeOcena(gradeController);

                //ProsecnaOcena = student.ProsecnaOcena;
                //ProsecnaOcena = studentiDAO.GetStudentById(StudentDto.Id).ProsecnaOcena;
                ProsecnaOcena = studentController.GetStudentById(StudentDto.Id).ProsecnaOcena;
                UkupnoESPB = Polozeni.Sum(p => p.ESPB);
            }
        }
        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            
            List <int> spisak = new List<int> {};
            if (StudentDto.SpisakNepolozenihIspita == null)
                spisak = new List<int> { };
            else
            {
                spisak = StudentDto.SpisakNepolozenihIspita.ToList();
            }
            Dodavanje_Predmeta_Studentu dodavanje_Predmeta_Studentu = new Dodavanje_Predmeta_Studentu(subjectController, StudentDto, gradeController);
            dodavanje_Predmeta_Studentu.Owner = this;
            dodavanje_Predmeta_Studentu.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            dodavanje_Predmeta_Studentu.ShowDialog();
            if (dodavanje_Predmeta_Studentu.GetIdPredmeta() != 0)
            {
                spisak.Add(dodavanje_Predmeta_Studentu.GetIdPredmeta());

                //StudentDto.SpisakNepolozenihIspita.Add(dodavanje_Predmeta_Studentu.GetIdPredmeta());

                StudentDto.SpisakNepolozenihIspita = spisak;

                //studentiDAO.UpdateStudent(StudentDto.ToStudent());
                studentController.UpdateStudent(StudentDto.ToStudent());
                subjectController.UpdatePredmet(dodavanje_Predmeta_Studentu.GetIdPredmeta(), StudentDto.Id);
                //foreach (var predmet in predmetiDAO.GetPredmeteByIds(StudentDto.SpisakNepolozenihIspita))
                //{
                //    NepolozeniPredmeti.Add(predmet);
                //}
                NepolozeniPredmeti.Clear();
                foreach (var predmet in subjectController.GetPredmeteByIds(studentController.GetStudentById(StudentDto.Id).SpisakNepolozenihIspita))
                {
                    NepolozeniPredmeti.Add(predmet);
                }
            }
            
            
            
        }
        private Predmet _predmetZaBrisanje;
        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {           
            // Izmenjeno
            _predmetZaBrisanje = (Predmet)NepolozeniPredmetiDataGrid.SelectedItem;
            if (_predmetZaBrisanje == null) return;

            // Pokreni modalni dialog sa Yes/No
            var odgovor = MessageBox.Show(
                Properties.Resources.AreYouSureSubj + "?",
                Properties.Resources.Confirm,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (odgovor != MessageBoxResult.Yes)
                return;     // ako korisnik izabere No, samo izađi

            // Ako je kliknuo Yes, izvrši brisanje:
            StudentDto.SpisakNepolozenihIspita.Remove(_predmetZaBrisanje.Id);
            //studentiDAO.UpdateStudent(StudentDto.ToStudent());
            studentController.UpdateStudent(StudentDto.ToStudent());
            NepolozeniPredmeti.Remove(_predmetZaBrisanje);
        }
        
        private void Polaganje_Click(object sender, RoutedEventArgs e)
        {
            //var selectedNepolozeni = (Predmet)NepolozeniPredmetiDataGrid.SelectedItem;
            //UpisOcene upisOcene = new UpisOcene(selectedNepolozeni.sifraPredmeta, selectedNepolozeni.nazivPredmeta);
           // upisOcene.Owner = this;
           // upisOcene.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            // 1) Uzmi selektovani predmet
            var predmet = (Predmet)NepolozeniPredmetiDataGrid.SelectedItem;
            if (predmet == null) return;

            // 2) Otvori dijalog
            var upis = new UpisOcene(predmet.sifraPredmeta, predmet.nazivPredmeta)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (upis.ShowDialog() != true)
                return;

            // 3) Kreiraj i sačuvaj novu Ocenu
            var novaOcena = new Ocena
            {
                studentId = StudentDto.Id,
                predmetId = predmet.Id,
                ocena = upis.Ocena,
                ispit = upis.DatumPolaganja
            };
            

            // 4) Ažuriraj spisak nepoloženih i UI kolekcije
            StudentDto.SpisakNepolozenihIspita.Remove(predmet.Id);
            StudentDto.SpisakOcenaa.Add(gradeController.AddOcena(novaOcena));       
            NepolozeniPredmeti.Remove(predmet);

            Polozeni.Add(new PolozeniDTO
            {
                IdOcene = novaOcena.Id,
                StudentId = novaOcena.studentId,
                SifraPredmeta = predmet.sifraPredmeta,
                NazivPredmeta = predmet.nazivPredmeta,
                ESPB = predmet.ESPB,
                Ocena = novaOcena.ocena,
                Datum = novaOcena.ispit
            });

            // 5) Ažuriraj studenta u bazi i re-izračunaj prosek + ESPB
            studentController.UpdateStudent(StudentDto.ToStudent());
            subjectController.UpdatePredmetPolozen(predmet.Id, StudentDto.Id);
            studentController.IzracunajProsekeOcena(gradeController);

            ProsecnaOcena = studentController.GetStudentById(StudentDto.Id).ProsecnaOcena;
            UkupnoESPB = Polozeni.Sum(p => p.ESPB);
        }
    
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Nepolozen_Selektovan(object sender, SelectionChangedEventArgs e)
        {
            // Proverite da li je neki predmet odabran
            if (NepolozeniPredmetiDataGrid.SelectedItem != null)
            {
                // Uzmite selektovani predmet
                selectedPredmet = NepolozeniPredmetiDataGrid.SelectedItem as Predmet;

                if (selectedPredmet != null)
                {
                    // Sada možete uraditi nešto sa selektovanim predmetom
                    // Na primer, prikazivanje informacija o predmetu
                    //MessageBox.Show($"Selektovan predmet: {selectedPredmet.nazivPredmeta}");
                    Polaganje_Dugme.IsEnabled = true;
                }
            }
            else
            {
                Polaganje_Dugme.IsEnabled = false;
            }
        }
        private void PonistiOcenuSelektovano(object sender, SelectionChangedEventArgs e)
        {
            if (PolozeniDataGrid.SelectedItem != null)
            {
                var selectedPredmet = PolozeniDataGrid.SelectedItem as PolozeniDTO;

                if (selectedPredmet != null)
                {
                    PonistiOcenuDugme.IsEnabled = true;
                }
            }
            else
            {
                PonistiOcenuDugme.IsEnabled = false;
            }
        }
    }
}
