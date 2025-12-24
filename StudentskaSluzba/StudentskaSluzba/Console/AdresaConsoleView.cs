using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;
class AdresaConsoleView
{
    private readonly AdresaDAO _adresaDao;

    public AdresaConsoleView(AdresaDAO adresaDao)
    {
        _adresaDao = adresaDao;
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
        System.Console.WriteLine("1: Prikazi sve adrese");
        System.Console.WriteLine("2: Dodaj adresu");
        System.Console.WriteLine("3: Izmeni adresu");
        System.Console.WriteLine("4: Izbrisi adresu");
        System.Console.WriteLine("5: Prikazi i sortiraj adrese");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSveAdresa(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajAdresa(); break;
            case "3":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzmeniAdresa(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiAdresa(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajAdresa(); break;
        }
    }
    private void PrikaziSveAdresa()
    {
        //System.Console.Clear();
        IspisiAdresa(_adresaDao.GetAllAdresa());
    }
    private void IspisiAdresa(List<Adresa> adresa)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Adresa ad in adresa)
        {
            System.Console.WriteLine(ad.ToString());
        }
    }
    private void DodajAdresa()
    {
        Adresa adresa = InputAdresa();
        _adresaDao.AddAdresa(adresa);
        System.Console.WriteLine("Adresa dodata.");
    }
    private Adresa InputAdresa()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        //System.Console.WriteLine("Unesite id adrese: ");
        //int id = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite ulicu: ");
        string ulica = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite broj: ");
        int broj = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite grad: ");
        string grad = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite drzavu: ");
        string drzava = System.Console.ReadLine() ?? string.Empty;
       

        return new Adresa(ulica, broj, grad, drzava);


    }
    private void IzmeniAdresa()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Adresa adresa = InputAdresa();
        adresa.Id = id;
        Adresa? updatedAdresa = _adresaDao.UpdateAdresa(adresa);
        if (updatedAdresa == null)
        {
            System.Console.WriteLine("Adresa nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Adresa izmenjena.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id adresa: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiAdresa()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Adresa? izbrisanaAdresa = _adresaDao.RemoveAdresa(id);
        if (izbrisanaAdresa == null)
        {
            System.Console.WriteLine("Adresa nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Adresa izbrisana.");
    }
    private void PrikaziISortirajAdresa()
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

        IspisiAdresa(_adresaDao.GetAllAdresa(page, pageSize, sortCriteria, sortDirection));
    }
}
