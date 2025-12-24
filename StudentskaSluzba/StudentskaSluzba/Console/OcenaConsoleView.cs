using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;
class OcenaConsoleView
{
    private readonly OceneDAO _oceneDao;

    public OcenaConsoleView(OceneDAO oceneDao)
    {
        _oceneDao = oceneDao;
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
        System.Console.WriteLine("1: Prikazi sve ocene");
        System.Console.WriteLine("2: Dodaj ocenu");
        System.Console.WriteLine("3: Izmeni ocenu");
        System.Console.WriteLine("4: Izbrisi ocenu");
        System.Console.WriteLine("5: Prikazi i sortiraj ocene");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSveOcene(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajOcenu(); break;
            case "3":
                //System.Console.Clear();
                //System.Console.WriteLine("\x1b[3J");
                IzmeniOcenu(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiOcenu(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajOcene(); break;
        }
    }
    private void PrikaziSveOcene()
    {
        //System.Console.Clear();
        IspisiOcene(_oceneDao.GetAllOcene());
    }
    private void IspisiOcene(List<Ocena> ocene)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Ocena oc in ocene)
        {
            System.Console.WriteLine(oc.ToString());
        }
    }
    private void DodajOcenu()
    {
        Ocena ocena = InputOcene();
        _oceneDao.AddOcena(ocena);
        System.Console.WriteLine("Ocena dodata.");
    }
    private Ocena InputOcene()
    {
        //System.Console.Clear();
        //System.Console.WriteLine("\x1b[3J");
        System.Console.WriteLine("Unesite id studenta koji je polozio: ");
        int id = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite id predmeta koji je polozio: ");
        int idpredmeta = int.Parse(System.Console.ReadLine() ?? string.Empty);

        int brojcanaVrednost = 0;
        do
        {
            System.Console.WriteLine("Unesite ocenu koju je student dobio (od 6 do 10): ");
            brojcanaVrednost = int.Parse(System.Console.ReadLine() ?? string.Empty);
        } while (brojcanaVrednost < 6 || brojcanaVrednost > 10);
        

        System.Console.WriteLine("Unesite datum polaganja: ");
        string dt = System.Console.ReadLine() ?? string.Empty;
        DateOnly dtp = DateOnly.Parse(dt);
        
        return new Ocena(id, idpredmeta, brojcanaVrednost, dtp);
        

    }
    private void IzmeniOcenu()
    {
        //System.Console.Clear();
        //System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Ocena ocena = InputOcene();
        ocena.Id = id;
        Ocena? updatedOcena = _oceneDao.UpdateOcena(ocena);
        if (updatedOcena == null)
        {
            System.Console.WriteLine("Ocena nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Ocena izmenjena.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id ocene: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiOcenu()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Ocena? izbrisanaOcena = _oceneDao.RemoveOcena(id);
        if (izbrisanaOcena == null)
        {
            System.Console.WriteLine("Ocena nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Ocena izbrisana.");
    }
    private void PrikaziISortirajOcene()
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

        IspisiOcene(_oceneDao.GetAllOcene(page, pageSize, sortCriteria, sortDirection));
    }
}
