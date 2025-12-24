using System;
using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;
class StudentConsoleView
{
    private readonly StudentiDAO _studentiDao;

    

    public StudentConsoleView(StudentiDAO studentiDao)
    {
        _studentiDao = studentiDao;
    }

    public void RunMenu()
    {
        while (true)
        {
            ShowMenu();
            string userInput = System.Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput);
        }
    }

    private void ShowMenu()
    {

        System.Console.WriteLine("Izaberite opciju: ");
        System.Console.WriteLine("1: Prikazi sve studente");
        System.Console.WriteLine("2: Dodaj studenta");
        System.Console.WriteLine("3: Izmeni studenta");
        System.Console.WriteLine("4: Izbrisi studenta");
        System.Console.WriteLine("5: Prikazi i sortiraj studente");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSveStudente(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajStudenta(); break;
            case "3":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzmeniStudenta(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiStudenta(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajStudente(); break;
        }
    }
    private void PrikaziSveStudente()
    {
        IspisiStudente(_studentiDao.GetAllStudents());
    }
    private void IspisiStudente(List<Student> studenti)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Student stud in studenti)
        {
            System.Console.WriteLine(stud.ToString());
        }
    }
    private void DodajStudenta()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        Student student = InputStudenta();
        _studentiDao.AddStudent(student);
        System.Console.WriteLine("Student dodat.");
    }
    private Student InputStudenta()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        //SpisakOcena = spisakOcena;
        //SpisakNepolozenihIspita = spisakNepolozenihIspita;
        System.Console.WriteLine("Unesite ime studenta: ");
        string ime = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite prezime studenta: ");
        string prezime = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite datum rodjenja: ");
        string dt = System.Console.ReadLine() ?? string.Empty;
        DateOnly dtr = DateOnly.Parse(dt);

        System.Console.WriteLine("Unesite adresu: ");
        int adresa = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite broj telefona: ");
        string telefon = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite email adresu: ");
        string email = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite broj indeksa: ");
        string indeks = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite trenutnu godinu studija: ");
        int godina = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite status (0 za budzet, 1 za samofinansiranje): ");
        int status = int.Parse(System.Console.ReadLine() ?? string.Empty);
        Statusi statuss;
        if(status == 0)
        {
            statuss = Statusi.budzet;
        }
        else
        {
            statuss = Statusi.samofinansiranje;
        }

        System.Console.WriteLine("Unesite prosek ocena: ");
        double prosek = double.Parse(System.Console.ReadLine() ?? string.Empty);

        


        return new Student(ime, prezime, dtr, adresa, telefon, email, indeks, godina, statuss, prosek, new List<int> { }, new List<int> {});

    }
    private void IzmeniStudenta()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Student student = InputStudenta();
        student.Id = id;
        Student? updatedStudent = _studentiDao.UpdateStudent(student);
        if (updatedStudent == null)
        {
            System.Console.WriteLine("Student nije pronadjen.");
            return;
        }
        System.Console.WriteLine("Student izmenjen.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id studenta: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiStudenta()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Student? izbrisaniStudent = _studentiDao.RemoveStudent(id);
        if (izbrisaniStudent == null)
        {
            System.Console.WriteLine("Student nije pronadjen.");
            return;
        }
        System.Console.WriteLine("Student izbrisan.");
    }
    private void PrikaziISortirajStudente()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        System.Console.WriteLine("\nUnesite broj stanice: ");
        int page = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("\nUnesite velicinu stranice: ");
        int pageSize = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("\nUnesite kriterijum sortiranja: ");
        string sortCriteria = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("\nUnesite 0 za uzlazni, 1 za silazno sortiranje: ");
        int sortDirectionInput = ConsoleViewUtils.SafeInputInt();
        SortDirection sortDirection = sortDirectionInput == 0 ? SortDirection.Ascending : SortDirection.Descending;

        IspisiStudente(_studentiDao.GetAllStudents(page, pageSize, sortCriteria, sortDirection));
    }
}
