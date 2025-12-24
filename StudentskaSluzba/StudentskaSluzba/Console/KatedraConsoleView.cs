using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;
class KatedraConsoleView
{
    private readonly KatedraDAO _katedraDao;

    public KatedraConsoleView(KatedraDAO katedraDao)
    {
        _katedraDao = katedraDao;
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
        System.Console.WriteLine("1: Prikazi sve katedre");
        System.Console.WriteLine("2: Dodaj katedru");
        System.Console.WriteLine("3: Izmeni katedru");
        System.Console.WriteLine("4: Izbrisi katedru");
        System.Console.WriteLine("5: Prikazi i sortiraj katedre");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSveKatedre(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajKatedru(); break;
            case "3":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzmeniKatedru(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiKatedru(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajKatedre(); break;
        }
    }
    private void PrikaziSveKatedre()
    {
        //System.Console.Clear();
        IspisiKatedru(_katedraDao.GetAllKatedra());
    }
    private void IspisiKatedru(List<Katedra> katedra)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Katedra ka in katedra)
        {
            System.Console.WriteLine(ka.ToString());
        }
    }
    private void DodajKatedru()
    {
        Katedra katedra = InputKatedra();
        _katedraDao.AddKatedra(katedra);
        System.Console.WriteLine("katedra dodata.");
    }
    private Katedra InputKatedra()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        //System.Console.WriteLine("Unesite id katedre: ");
        //int id = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite sifru katedre: ");
        string sifra = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite naziv katedre: ");
        string naziv = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite sefa katedre: ");
        string sef = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite profesore katedre: ");
        string spisakProfesora = System.Console.ReadLine() ?? string.Empty;

        return new Katedra(sifra, naziv, 0, new  List<int>{ 1,1});


    }
    private void IzmeniKatedru()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Katedra katedra = InputKatedra();
        katedra.Id = id;
        Katedra? updatedKatedra = _katedraDao.UpdateKatedra(katedra);
        if (updatedKatedra == null)
        {
            System.Console.WriteLine("Katedra nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Katedra izmenjena.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id katedre: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiKatedru()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Katedra? izbrisanaKatedra = _katedraDao.RemoveKatedra(id);
        if (izbrisanaKatedra == null)
        {
            System.Console.WriteLine("Katedra nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Katedra izbrisana.");
    }
    private void PrikaziISortirajKatedre()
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

        IspisiKatedru(_katedraDao.GetAllKatedra(page, pageSize, sortCriteria, sortDirection));
    }
}
