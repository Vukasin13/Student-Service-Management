using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;

/*
 * Klasa koju koristimo za interakciju sa korisnikom.
 * Ova klasa sadrži glavnu petlju programa, i učitava
 * i ispisuje podatke korisniku.
 * Ova klasa NE TREBA da sadrži poslovnu logiku!
 * Sva poslovna logika se nalazu u DAO klasi i ova
 * klasa delegira DAO klasi svu poslovnu logiku i
 * prosleđuje joj sve potrebne podatke.
 */


class ProfesorConsoleView
{
    private readonly ProfesoriDAO _profesoriDao;

    public ProfesorConsoleView(ProfesoriDAO profesoriDAO)
    {
        _profesoriDao = profesoriDAO;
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
        System.Console.WriteLine("1: Prikazi sve profesore");
        System.Console.WriteLine("2: Dodaj profesora");
        System.Console.WriteLine("3: Izmeni profesora");
        System.Console.WriteLine("4: Izbrisi profesora");
        System.Console.WriteLine("5: Prikazi i sortiraj profesore");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSveProfesore(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajProfesora(); break;
            case "3":
                //System.Console.Clear();
                //System.Console.WriteLine("\x1b[3J");
                IzmeniProfesora(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiProfesora(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajProfesore(); break;
        }
    }
    private void PrikaziSveProfesore()
    {
        IspisiProfesore(_profesoriDao.GetAllProfessors());
    }
    private void IspisiProfesore(List<Profesor> profesori)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Profesor prof in profesori)
        { 
            System.Console.WriteLine(prof.ToString());
        }
    }
    private void DodajProfesora()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        Profesor profesor = InputProfesora();
        _profesoriDao.AddProfessor(profesor);
        System.Console.WriteLine("Profesor dodat.");
    }
    private Profesor InputProfesora()
    {
        

        System.Console.WriteLine("Unesite ime profesora: ");
        string ime = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite prezime profesora: ");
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

        System.Console.WriteLine("Unesite broj licne karte: ");
        int blk = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite zvanje: ");
        string zvanje = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite broj godina radnog staza: ");
        int godina = int.Parse(System.Console.ReadLine() ?? string.Empty);


        return new Profesor(ime, prezime, dtr, adresa, telefon, email, blk, zvanje, godina, new List<int> {});

    }
    private void IzmeniProfesora()
    {
        //System.Console.Clear();
        //System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Profesor profesor = InputProfesora();
        profesor.Id = id;
        Profesor? updatedProfesor = _profesoriDao.UpdateProfessor(profesor);
        if(updatedProfesor == null)
        {
            System.Console.WriteLine("Profesor nije pronadjen.");
            return;
        }
        System.Console.WriteLine("Profesor izmenjen.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id profesora: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiProfesora()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Profesor? izbrisaniProfesor = _profesoriDao.RemoveProfessor(id);
        if(izbrisaniProfesor == null) 
        {
            System.Console.WriteLine("Profesor nije pronadjen.");
            return;
        }
        System.Console.WriteLine("Profesor izbrisan.");
    }
    private void PrikaziISortirajProfesore()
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

        IspisiProfesore(_profesoriDao.GetAllProfessors(page, pageSize, sortCriteria, sortDirection));
    }
}

