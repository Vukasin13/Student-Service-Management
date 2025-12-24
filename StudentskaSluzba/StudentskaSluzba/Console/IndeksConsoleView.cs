using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;
using System;

namespace StudentskaSluzba.Console;
class IndeksConsoleView
{
    private readonly IndeksDAO _indeksDao;

    public IndeksConsoleView(IndeksDAO indeksDao)
    {
        _indeksDao = indeksDao;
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
        System.Console.WriteLine("1: Prikazi sve indekse");
        System.Console.WriteLine("2: Dodaj indeks");
        System.Console.WriteLine("3: Izmeni indeks");
        System.Console.WriteLine("4: Izbrisi indeks");
        System.Console.WriteLine("5: Prikazi i sortiraj indeks");
        System.Console.WriteLine("0: Zatvori");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziSveIndeks(); break;
            case "2":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                DodajIndeks(); break;
            case "3":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzmeniIndeks(); break;
            case "4":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                IzbrisiIndeks(); break;
            case "5":
                System.Console.Clear();
                System.Console.WriteLine("\x1b[3J");
                PrikaziISortirajIndeks(); break;
        }
    }
    private void PrikaziSveIndeks()
    {
        //System.Console.Clear();
        IspisiIndeks(_indeksDao.GetAllIndeks());
    }
    private void IspisiIndeks(List<Indeks> indeks)
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        foreach (Indeks ind in indeks)
        {
            System.Console.WriteLine(ind.ToString());
        }
    }
    private void DodajIndeks()
    {
        Indeks indeks = InputIndeks();
        _indeksDao.AddIndeks(indeks);
        System.Console.WriteLine("Indeks dodata.");
    }
    private Indeks InputIndeks()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        //System.Console.WriteLine("Unesite id indeksa: ");
        //int id = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite oznaku: ");
        string oznaka = System.Console.ReadLine() ?? string.Empty;

        System.Console.WriteLine("Unesite broj upisa: ");
        int brojUpisa = int.Parse(System.Console.ReadLine() ?? string.Empty);

        System.Console.WriteLine("Unesite godinuUpisa: ");
        int godinaUpisa = int.Parse(System.Console.ReadLine() ?? string.Empty);
       

        return new Indeks(oznaka, brojUpisa, godinaUpisa);

    }
    private void IzmeniIndeks()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Indeks indeks = InputIndeks();
        indeks.Id = id;
        Indeks? updatedIndeks = _indeksDao.UpdateIndeks(indeks);
        if (updatedIndeks == null)
        {
            System.Console.WriteLine("Indeks nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Indeks izmenjena.");
    }
    private int InputId()
    {
        System.Console.WriteLine("Unesite id indeksa: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void IzbrisiIndeks()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        int id = InputId();
        Indeks? izbrisanaIndeks = _indeksDao.RemoveIndeks(id);
        if (izbrisanaIndeks == null)
        {
            System.Console.WriteLine("Indeks nije pronadjena.");
            return;
        }
        System.Console.WriteLine("Indeks izbrisana.");
    }
    private void PrikaziISortirajIndeks()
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

        IspisiIndeks(_indeksDao.GetAllIndeks(page, pageSize, sortCriteria, sortDirection));
    }
}
