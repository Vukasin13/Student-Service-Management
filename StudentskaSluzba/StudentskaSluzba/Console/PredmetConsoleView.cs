using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;

class PredmetConsoleView
{
    private readonly PredmetDAO _predmetDao;

    public PredmetConsoleView(PredmetDAO predmetDAO)
    {
        _predmetDao = predmetDAO;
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
        System.Console.WriteLine("1: Prikazi sve predmete");
        System.Console.WriteLine("2: Dodaj predmet");
        System.Console.WriteLine("3: Izmeni predmet");
        System.Console.WriteLine("4: Izbrisi predmet");
        System.Console.WriteLine("5: Prikazi i sortiraj predmete");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSvePredmete(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajPredmet(); break;
            case "3":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzmeniPredmet(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiPredmet(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajPredmete(); break;
        }
    }
    private void PrikaziSvePredmete()
    {
        IspisiPredmete(_predmetDao.GetAllPredmete());
    }
    private void IspisiPredmete(List<Predmet> predmeti)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Predmet pred in predmeti)
        {
            System.Console.WriteLine(pred.ToString());
        }
    }
    private void DodajPredmet()
    {
        Predmet predmet = InputPredmet();
        _predmetDao.AddPredmet(predmet);
        System.Console.WriteLine("Predmet dodat.");
    }
    private Predmet InputPredmet()
    {


        System.Console.WriteLine("Unesite sifru predmeta: ");
        string sifraPredmeta = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite naziv predmeta: ");
        string nazivPredmeta = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite semestar (0 za Zimski, 1 za Letnji): ");
        int semestar = int.Parse(System.Console.ReadLine() ?? string.Empty);
        SEMESTAR semestri;
        if (semestar == 0)
        {
            semestri = SEMESTAR.ZIMSKI;
        }
        else
        {
            semestri = SEMESTAR.LETNJI;
        }

        System.Console.WriteLine("Unesite godinu studija: ");
        int godinaStudija = int.Parse(System.Console.ReadLine() ?? string.Empty);

        //System.Console.WriteLine("Unesite profesora predmeta: ");
       // Profesor profesorPredmeta = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite broj ESPB: ");
        int ESPB = int.Parse(System.Console.ReadLine() ?? string.Empty);

        //System.Console.WriteLine("Unesite Id: ");
        //int Id = int.Parse(System.Console.ReadLine() ?? string.Empty);

        
        return new Predmet(sifraPredmeta, nazivPredmeta, semestri, godinaStudija, ESPB, new List<int> { },new List<int> { });

    }
    private void IzmeniPredmet()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Predmet predmet = InputPredmet();
        predmet.Id = id;
        Predmet? updatedPredmet = _predmetDao.UpdatePredmet(predmet);
        if (updatedPredmet == null)
        {
            System.Console.WriteLine("Predmet nije pronadjen.");
            return;
        }
        System.Console.WriteLine("Predmet izmenjen.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id predmeta: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiPredmet()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Predmet? izbrisaniPredmet = _predmetDao.RemovePredmet(id);
        if (izbrisaniPredmet == null)
        {
            System.Console.WriteLine("Predmet nije pronadjen.");
            return;
        }
        System.Console.WriteLine("Predmet izbrisan.");
    }
    private void PrikaziISortirajPredmete()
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

        IspisiPredmete(_predmetDao.GetAllPredmete(page, pageSize, sortCriteria, sortDirection));
    }
}

