using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using WPFApp.View;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System.Collections.ObjectModel;
using System.Diagnostics;
using StudentskaSluzba.Controller;
using WPFApp.Properties;

namespace WPFApp
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private App app;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        public string StatusBarString;

        private List<Profesor> _displayedProfessors;  // inicijalizuješ ih u ctor: _displayedProfessors = Profesori.ToList();
        private List<Predmet> _displayedPredmeti;    // isto: _displayedPredmeti = Predmeti.ToList();

        public ObservableCollection<Profesor> Profesori { get; set; }
        public ObservableCollection<Predmet> Predmeti { get; set; }


        private StudentController studentController {  get; set; }
        private ProfessorController professorController { get; set; }
        private SubjectController subjectController { get; set; }
        private DepartmentController departmentController { get; set; }
        private GradeController gradeController { get; set; }
        private AddressController addressController { get; set; }


        Predmet SelectedPredmet = null;
        Student SelectedStudent = null;
        Profesor SelectedProfesor = null;

        
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            app = (App)System.Windows.Application.Current;
            app.ChangeLanguage(ENG);


            studentController = new StudentController();
            professorController = new ProfessorController();
            subjectController = new SubjectController();
            departmentController = new DepartmentController();
            gradeController = new GradeController();
            addressController = new AddressController();

            Studenti = new ObservableCollection<Student>(studentController.GetAllStudents());
            _displayedStudents = new ObservableCollection<Student>();
            _currentPage = 1;
            NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);
            PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);
            FirstPageCommand = new RelayCommand(GoToFirstPage, () => CurrentPage > 1);
            LastPageCommand = new RelayCommand(GoToLastPage, () => CurrentPage < TotalPages);
            UpdateDisplayedEntities();
            //otkomentarisati po potrebi
            studentController.IzracunajProsekeOcena(gradeController);
            Profesori = new ObservableCollection<Profesor>(professorController.GetAllProfessors());            
            Predmeti = new ObservableCollection<Predmet>(subjectController.GetAllPredmete());

            podesiEkran();
        }
        

        // POZIVI METODA ZA DODAVANJE ENTITETA
        private void Dodaj(object sender, RoutedEventArgs e)
        {
            var selectedTab = MyTabControl.SelectedItem as TabItem;
            if (selectedTab != null)
            {
                // Proveri naziv trenutno selektovanog taba
                if (selectedTab.Header.ToString() == Properties.Resources.Students)
                {
                    // Ako je tab "Studenti", pozovi metodu za dodavanje studenta
                    New_Student(sender, e);
                }
                else if (selectedTab.Header.ToString() == Properties.Resources.Professors)
                {
                    // Ako je tab "Profesori", pozovi metodu za dodavanje profesora
                    New_Professor(sender, e);
                }
                else if (selectedTab.Header.ToString() == Properties.Resources.Subjects)
                {
                    // Ako je tab "Predmeti", pozovi metodu za dodavanje predmeta
                    New_Predmet(sender, e);
                }
            }
            UpdateDisplayedEntities();

        }
        private void New_Professor(object sender, RoutedEventArgs e)
        {
            AddProfesor addProfesor = new AddProfesor(professorController, addressController);
            addProfesor.Owner = this;
            addProfesor.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            addProfesor.ShowDialog();
            if(addProfesor.Flag == false)
                Profesori.Add(addProfesor.getProfesor());

        }
        private void New_Predmet(object sender, RoutedEventArgs e)
        {
            
            AddPredmet addPredmet = new AddPredmet(subjectController);
            addPredmet.Owner = this;
            addPredmet.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            addPredmet.ShowDialog();
            if(addPredmet.Flag == false)
                Predmeti.Add(addPredmet.getPredmet());
        }
        private void New_Student(object sender, RoutedEventArgs e)
        {
            AddStudent addStudent = new AddStudent(studentController, addressController);
            addStudent.Owner = this;
            addStudent.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            addStudent.ShowDialog();
            if (addStudent.Flag == false)
                Studenti.Add(addStudent.getStudent());
        }



        // POZIVI METODA ZA IZMENU ENTITETA
        private void Edit(object sender, RoutedEventArgs e)
        {
            var selectedTab = MyTabControl.SelectedItem as TabItem;

            if (selectedTab != null)
            {
                // Proveri naziv trenutno selektovanog taba
                if (selectedTab.Header.ToString() == Properties.Resources.Students)
                {
                    // Ako je tab "Studenti", pozovi metodu za dodavanje studenta
                    Edit_Student(sender, e);
                }
                else if (selectedTab.Header.ToString() == Properties.Resources.Professors)
                {
                    // Ako je tab "Profesori", pozovi metodu za dodavanje profesora
                    Edit_Profesor(sender, e);
                }
                else if (selectedTab.Header.ToString() == Properties.Resources.Subjects)
                {
                    // Ako je tab "Predmeti", pozovi metodu za dodavanje predmeta
                    Edit_Predmet(sender, e);
                }
            }
            UpdateDisplayedEntities();

        }
        private void Edit_Profesor(object sender, RoutedEventArgs e)
        {
            if (SelectedProfesor == null)
            {
                MessageBox.Show(Properties.Resources.NoProfessorHasBeenChosen, Properties.Resources.Warning);
                return;
            }
            Debug.WriteLine(SelectedProfesor.Adresa);
            EditProfesor editProfesor = new EditProfesor(ref SelectedProfesor, professorController, subjectController, studentController, addressController);
            editProfesor.Owner = this;
            editProfesor.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            editProfesor.ShowDialog();
            Profesori.Clear();
            foreach (var profesor in professorController.GetAllProfessors())
            {
                Profesori.Add(profesor);
            }
        }
        private void Edit_Predmet(object sender, RoutedEventArgs e)
        {
            if(SelectedPredmet == null)
            {
                MessageBox.Show(Properties.Resources.NoSubjectHasBeenChosen, Properties.Resources.Warning);
                return;
            }

            EditPredmet editPredmet = new EditPredmet(ref SelectedPredmet, subjectController, addressController);
            editPredmet.Owner = this;
            editPredmet.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            editPredmet.ShowDialog();
            Predmeti.Clear();
            foreach (var predmet in subjectController.GetAllPredmete())
            {
                Predmeti.Add(predmet);
            }
        }
        private void Edit_Student(object sender, RoutedEventArgs e)
        {
            
            if (SelectedStudent == null)
            {
                MessageBox.Show(Properties.Resources.NoStudentHasBeenChosen, Properties.Resources.Warning);
                return;
            }
            EditStudent editStudent = new EditStudent(ref SelectedStudent, studentController, subjectController, gradeController, addressController, professorController);
            editStudent.Owner = this;
            editStudent.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            editStudent.ShowDialog();
            Studenti.Clear();
            foreach(var student in studentController.GetAllStudents())
            {
                Studenti.Add(student);
            }
            
            
        }



        // POZIVI METODA ZA BRISANJE ENTITETA
        private void Delete(object sender, RoutedEventArgs e)
        {
            
            var selectedTab = MyTabControl.SelectedItem as TabItem;

            if (selectedTab != null)
            {
                // Proveri naziv trenutno selektovanog taba
                if (selectedTab.Header.ToString() == Properties.Resources.Students)
                {
                    // Ako je tab "Studenti", pozovi metodu za dodavanje studenta
                    Delete_Student(sender, e);
                }
                else if (selectedTab.Header.ToString() == Properties.Resources.Professors)
                {
                    // Ako je tab "Profesori", pozovi metodu za dodavanje profesora
                    Delete_Profesor(sender, e);
                }
                else if (selectedTab.Header.ToString() == Properties.Resources.Subjects)
                {
                    // Ako je tab "Predmeti", pozovi metodu za dodavanje predmeta
                    Delete_Predmet(sender, e);
                }
            }
            UpdateDisplayedEntities();

        }
        private void Delete_Predmet(object sender, RoutedEventArgs e) // VULE TO DO
        {
            if (SelectedPredmet == null)
            {
                MessageBox.Show(Properties.Resources.NoSubjectHasBeenChosen, Properties.Resources.Warning);
                return;
            }

            // Iskakajući prozor za potvrdu
            MessageBoxResult result = MessageBox.Show(
                Properties.Resources.AreYouSureSubj + $" \"{SelectedPredmet.nazivPredmeta}\"?",
                Properties.Resources.Confirm,
                MessageBoxButton.YesNo,
                MessageBoxImage.None,
                MessageBoxResult.No
            );

            // Ako korisnik potvrdi, brišemo predmet
            if (result == MessageBoxResult.Yes)
            {
                subjectController.RemovePredmet(SelectedPredmet.Id);
                Predmeti.Remove(SelectedPredmet); // Ažuriraj ObservableCollection
            }


        }
        private void Delete_Student(object sender, RoutedEventArgs e)
        {
            if (SelectedStudent == null)
            {
                MessageBox.Show(Properties.Resources.NoStudentHasBeenChosen, Properties.Resources.Warning);
                return;
            }

            // Iskakajući prozor za potvrdu
            MessageBoxResult result = MessageBox.Show(
                Properties.Resources.AreYouSureStud + $" \"{SelectedStudent.Ime} {SelectedStudent.Prezime}\"?",
                Properties.Resources.Confirm,
                MessageBoxButton.YesNo,
                MessageBoxImage.None,
                MessageBoxResult.No
            );

            // Ako korisnik potvrdi, brišemo studenta
            if (result == MessageBoxResult.Yes)
            {
                studentController.RemoveStudent(SelectedStudent.Id);
                gradeController.RemoveStudent(SelectedStudent.Id);
                subjectController.RemoveStudent(SelectedStudent.Id);
                Studenti.Remove(SelectedStudent); // Ažuriraj ObservableCollection
                addressController.RemoveAdresa(SelectedStudent.AdresaStanovanja);
            }


        }
        private void Delete_Profesor(object sender, RoutedEventArgs e)
        {
            if (SelectedProfesor == null)
            {
                MessageBox.Show(Properties.Resources.NoProfessorHasBeenChosen, Properties.Resources.Warning);
                return;
            }

            // Iskakajući prozor za potvrdu
            MessageBoxResult result = MessageBox.Show(
                Properties.Resources.AreYouSureProf + $" \"{SelectedProfesor.Ime} {SelectedProfesor.Prezime}\"?",
                Properties.Resources.Confirm,
                MessageBoxButton.YesNo,
                MessageBoxImage.None
            );

            // Ako korisnik potvrdi, brišemo profesora
            if (result == MessageBoxResult.Yes)
            {
                professorController.RemoveProfessor(SelectedProfesor.Id, departmentController, subjectController);
                addressController.RemoveAdresa(SelectedProfesor.Adresa);
                Profesori.Remove(SelectedProfesor); // Ažuriraj ObservableCollection
            }


        }



        // METODE ZA PRETRAZIVANJE ENTITETA
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var searchText = SearchTextBox.Text.ToLower(); // Kriterijum pretrage, sve u malim slovima za lakse poredjenje
            string[] reci = searchText.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int brojReci = reci.Length;

            var selectedTab = MyTabControl.SelectedItem as TabItem;

            if (selectedTab == null)
                return;

            if (selectedTab.Header.ToString() == Properties.Resources.Students)
                Studenti_Search(reci, brojReci);

            else if (selectedTab.Header.ToString() == Properties.Resources.Professors)
                Profesori_Search(reci, brojReci);

            else if (selectedTab.Header.ToString() == Properties.Resources.Subjects)
                Predmeti_Search(reci, brojReci);
        }
        private void Studenti_Search(string[] reci, int brojReci)
        {
            switch (brojReci)
            {
                case 0:
                    {
                        StudentiDataGrid.ItemsSource = _displayedStudents;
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
        private void Profesori_Search(string[] reci, int brojReci)
        {
            /// TO DO sto bi se reklo
            //var filteredProfessors = Profesori.Where(p => p.Ime.ToLower().Contains(reci[0]) ||
           //                                                     p.Prezime.ToLower().Contains(reci[0]) ||
            //                                                    p.EmailAdresa.ToLower().Contains(reci[0])).ToList();
           // ProfesoriDataGrid.ItemsSource = filteredProfessors;
            switch (brojReci)
            {
                case 0:
                    // reset na celu, original listu
                    ProfesoriDataGrid.ItemsSource = _displayedProfessors;
                    break;

                case 1:
                    // jedna reč -> pretraga po imenu, prezimenu ili emailu
                    var f1 = Profesori
                        .Where(p =>
                            p.Ime.ToLower().Contains(reci[0]) ||
                            p.Prezime.ToLower().Contains(reci[0]) ||
                            p.EmailAdresa.ToLower().Contains(reci[0]))
                        .ToList();
                    ProfesoriDataGrid.ItemsSource = f1;
                    break;

                case 2:
                    // dve reči -> prva u prezimenu, druga u imenu
                    var f2 = Profesori
                        .Where(p =>
                            p.Prezime.ToLower().Contains(reci[0]) &&
                            p.Ime.ToLower().Contains(reci[1]))
                        .ToList();
                    ProfesoriDataGrid.ItemsSource = f2;
                    break;

                case 3:
                    // tri reči -> možda: ID, ime i prezime
                    var f3 = Profesori
                        .Where(p =>
                            p.Id.ToString().Contains(reci[0]) &&
                            p.Ime.ToLower().Contains(reci[1]) &&
                            p.Prezime.ToLower().Contains(reci[2]))
                        .ToList();
                    ProfesoriDataGrid.ItemsSource = f3;
                    break;

                default:
                    // više od 3 -> traži sve reči po svim poljima
                    var fall = Profesori
                        .Where(p => reci.All(r =>
                            p.Ime.ToLower().Contains(r) ||
                            p.Prezime.ToLower().Contains(r) ||
                            p.EmailAdresa.ToLower().Contains(r)))
                        .ToList();
                    ProfesoriDataGrid.ItemsSource = fall;
                    break;
            }
        }
        private void Predmeti_Search(string[] reci, int brojReci)
        {
            /// i ovo je TO DO
           // var filteredSubjects = Predmeti.Where(sub => sub.nazivPredmeta.ToLower().Contains(reci[0]) ||
            //                                                    sub.sifraPredmeta.ToLower().Contains(reci[0])).ToList();
           // PredmetiDataGrid.ItemsSource = filteredSubjects;
            switch (brojReci)
            {
                case 0:
                    // bez filtera
                    PredmetiDataGrid.ItemsSource = _displayedPredmeti;
                    break;

                case 1:
                    // jedna reč -> šifra ili naziv
                    var s1 = Predmeti
                        .Where(sub =>
                            sub.sifraPredmeta.ToLower().Contains(reci[0]) ||
                            sub.nazivPredmeta.ToLower().Contains(reci[0]))
                        .ToList();
                    PredmetiDataGrid.ItemsSource = s1;
                    break;

                case 2:
                    // dve reči -> prva u šifri, druga u nazivu
                    var s2 = Predmeti
                        .Where(sub =>
                            sub.sifraPredmeta.ToLower().Contains(reci[0]) &&
                            sub.nazivPredmeta.ToLower().Contains(reci[1]))
                        .ToList();
                    PredmetiDataGrid.ItemsSource = s2;
                    break;

                case 3:
                    // tri reči -> šifra, naziv i semestar
                    var s3 = Predmeti
                        .Where(sub =>
                            sub.sifraPredmeta.ToLower().Contains(reci[0]) &&
                            sub.nazivPredmeta.ToLower().Contains(reci[1]))
                        .ToList();
                    PredmetiDataGrid.ItemsSource = s3;
                    break;

                default:
                    // više od 3 -> AND po svim važnim poljima
                    var sall = Predmeti
                        .Where(sub => reci.All(r =>
                            sub.sifraPredmeta.ToLower().Contains(r) ||
                            sub.nazivPredmeta.ToLower().Contains(r)))
                        .ToList();
                    PredmetiDataGrid.ItemsSource = sall;
                    break;
            }
        }



        // OSTALE METODE
        private void podesiEkran()
        {
            // Uzmi dimenzije ekrana
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            // Podesi veličinu prozora na 3/4 ekrana
            this.Width = screenWidth * 0.75;
            this.Height = screenHeight * 0.75;

            // Podesi da prozor bude centriran
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {

        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            departmentController.Save();
            gradeController.Save();
            subjectController.Save();
            professorController.Save();
            subjectController.Save();
            //MessageBox.Show("Upozorenje! Ovo dugme nije skroz testirano!", "Upozorenje!");
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void PrebaciNaStudente_Click(object sender, RoutedEventArgs e)
        {
            MyTabControl.SelectedItem = MyTabControl.Items.OfType<TabItem>().FirstOrDefault(t => t.Header.ToString() == Properties.Resources.Students);
        }
        private void PrebaciNaPredmete_Click(object sender, RoutedEventArgs e)
        {
            MyTabControl.SelectedItem = MyTabControl.Items.OfType<TabItem>().FirstOrDefault(t => t.Header.ToString() == Properties.Resources.Subjects);
        }
        private void PrebaciNaProfesore_Click(object sender, RoutedEventArgs e)
        {
            MyTabControl.SelectedItem = MyTabControl.Items.OfType<TabItem>().FirstOrDefault(t => t.Header.ToString() == Properties.Resources.Professors);
        }
        private void Katedre_Click(object sender, RoutedEventArgs e)
        {
            Katedre_View katedre = new Katedre_View(professorController, departmentController);
            katedre.Owner = this;
            katedre.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            katedre.ShowDialog();

        }
        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Proveri da li je pritisnut Enter (key code 13)
            if (e.Key == Key.Enter)
            {
                Search_Click(sender, e); // Pozovi Search_Click metodu
            }
        }
        private void About_page(object sender, RoutedEventArgs e)
        {
            About about = new About();
            about.Owner = this;
            about.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            about.ShowDialog();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Dohvata veličinu ekrana
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;

            // Postavlja veličinu prozora na ¾ dimenzija ekrana
            this.Width = screenWidth * 0.75;
            this.Height = screenHeight * 0.75;

            // Postavlja prozor u centar ekrana
            this.Left = (screenWidth - this.Width) / 2;
            this.Top = (screenHeight - this.Height) / 2;

            DispatcherTimer timer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Normal, (object s, EventArgs ev) =>
            {
                
                this.MojeVremeIDatum.Text = DateTime.Now.ToString("HH:mm d. MMMM yyyy.", app.GetCultureInfo());
            }, this.Dispatcher);
            timer.Start();
        }               
        private void EditPredmetDataGrid(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                DataGrid dg = (DataGrid)sender;
                SelectedPredmet = (Predmet)dg.SelectedItem;
            }
            catch (Exception ex) { }

        }        
        private void EditStudentDataGrid(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                DataGrid dg = (DataGrid)sender;
                SelectedStudent = (Student)dg.SelectedItem;
            }
            catch (Exception ex) { }

        }        
        private void EditProfesorDataGrid(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                DataGrid dg = (DataGrid)sender;
                SelectedProfesor = (Profesor)dg.SelectedItem;
            }
            catch (Exception ex) { }

        }                    
        private void MenuItem_Click_Serbian(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(SRB);
           
        }
        private void MenuItem_Click_English(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(ENG);
            
        }
        private void SviKojiSlusajuObaPredmeta_Click(object sender, RoutedEventArgs e)
        {
            StudentUslovPredmet_Helper(0);
        }
        private void SviKojiSlusajuJedanAliNeIDrugiPredmet_Click(object sender, RoutedEventArgs e)
        {
            StudentUslovPredmet_Helper(1);
        }
        private void StudentUslovPredmet_Helper(int mode)
        {
            var selectedRows = PredmetiDataGrid.SelectedItems.Cast<Predmet>().ToList();
            if (selectedRows.Count != 2)
            {
                string caption = Properties.Resources.Warning;
                string text = Properties.Resources.SubjectsTabMessage;
                
                MessageBox.Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
                
                return;
            }
            int id1 = selectedRows[0].Id;
            int id2 = selectedRows[1].Id;

            StudentUslovPredmet studentUslovPredmet = new StudentUslovPredmet(studentController, id1, id2, mode);
            studentUslovPredmet.Owner = this;
            studentUslovPredmet.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            studentUslovPredmet.ShowDialog();
        }



        // PAGINACIJA (studenti) --------------------------------------

        private const int PageSize = 16;
        private int _currentPage;
        private ObservableCollection<Student> Studenti { get; set; }
        private ObservableCollection<Student> _displayedStudents;

        public ObservableCollection<Student> DisplayedStudents
        {
            get => _displayedStudents;
            set
            {
                _displayedStudents = value;
                OnPropertyChanged(nameof(DisplayedStudents));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
                UpdateDisplayedEntities();
            }
        }
        public int TotalPages => (int)Math.Ceiling((double)Studenti.Count / PageSize);
        public ICommand NextPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand FirstPageCommand { get; }
        public ICommand LastPageCommand { get; }
        private void UpdateDisplayedEntities()
        {
            DisplayedStudents.Clear();
            var items = Studenti.Skip((CurrentPage - 1) * PageSize).Take(PageSize);
            foreach (var item in items)
                DisplayedStudents.Add(item);

            OnPropertyChanged(nameof(TotalPages));
            OnPropertyChanged(nameof(CurrentPage));

            // Osvežavanje komandi
            CommandManager.InvalidateRequerySuggested();
        }
        private void NextPage()
        {
            if (CurrentPage < TotalPages)
                CurrentPage++;
        }
        private void PreviousPage()
        {
            if (CurrentPage > 1)
                CurrentPage--;
        }
        private void GoToFirstPage()
        {
            CurrentPage = 1;
        }
        private void GoToLastPage()
        {
            CurrentPage = TotalPages;
        }
        private string _currentSortColumn;
        private ListSortDirection _currentSortDirection = ListSortDirection.Ascending;
        private void SortData(string columnName)
        {
            // chatgpt
            // ne mogu da verujem koliko dobro radi
            if (_currentSortColumn == columnName)
            {
                // Ako već sortira po istoj koloni, samo obrni redosled
                _currentSortDirection = _currentSortDirection == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                // Ako je nova kolona, podrazumevano sortiranje je rastuće
                _currentSortColumn = columnName;
                _currentSortDirection = ListSortDirection.Ascending;
            }

            // Sortiramo celokupnu listu pre nego što se prikaže aktivna stranica
            IOrderedEnumerable<Student> sortedList;
            switch (_currentSortColumn)
            {
                case "BrojIndeksa":
                    sortedList = _currentSortDirection == ListSortDirection.Ascending
                        ? Studenti.OrderBy(s => s.BrojIndeksa)
                        : Studenti.OrderByDescending(s => s.BrojIndeksa);
                    break;
                case "Ime":
                    sortedList = _currentSortDirection == ListSortDirection.Ascending
                        ? Studenti.OrderBy(s => s.Ime)
                        : Studenti.OrderByDescending(s => s.Ime);
                    break;
                case "Prezime":
                    sortedList = _currentSortDirection == ListSortDirection.Ascending
                        ? Studenti.OrderBy(s => s.Prezime)
                        : Studenti.OrderByDescending(s => s.Prezime);
                    break;
                case "TrenutnaGodinaStudija":
                    sortedList = _currentSortDirection == ListSortDirection.Ascending
                        ? Studenti.OrderBy(s => s.TrenutnaGodinaStudija)
                        : Studenti.OrderByDescending(s => s.TrenutnaGodinaStudija);
                    break;
                case "Status":
                    sortedList = _currentSortDirection == ListSortDirection.Ascending
                        ? Studenti.OrderBy(s => s.Status)
                        : Studenti.OrderByDescending(s => s.Status);
                    break;
                case "ProsecnaOcena":
                    sortedList = _currentSortDirection == ListSortDirection.Ascending
                        ? Studenti.OrderBy(s => s.ProsecnaOcena)
                        : Studenti.OrderByDescending(s => s.ProsecnaOcena);
                    break;
                default:
                    return;
            }

            Studenti = new ObservableCollection<Student>(sortedList);
            UpdateDisplayedEntities();
        }
        private void StudentiDataGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            if (DataContext is MainWindow viewModel)
            {
                e.Handled = true; // Sprečavamo podrazumevano sortiranje DataGrid-a
                viewModel.SortData(e.Column.SortMemberPath);
            }
        }
        // -------------------------------------------------

    }
}