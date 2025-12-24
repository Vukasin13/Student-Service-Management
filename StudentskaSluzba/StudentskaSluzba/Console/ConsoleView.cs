using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Console;
class ConsoleView
    {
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
        System.Console.Clear();
        System.Console.WriteLine("******** STUDENTSKA SLUZBA (by Vule i Pera) ********");
        System.Console.WriteLine("Izaberite opciju: ");
        System.Console.WriteLine("1: Profesori");
        System.Console.WriteLine("2: Studenti");
        System.Console.WriteLine("3: Ocene");
        System.Console.WriteLine("4: Adresa");
        System.Console.WriteLine("5: Indeks");
        System.Console.WriteLine("6: Predmet");
        System.Console.WriteLine("7: Katedra");
        System.Console.WriteLine("0: Zatvori");
    }
    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                //System.Console.Clear();
                Profesori(); break;
            case "2":
                //System.Console.Clear();
                Studenti(); break;
            case "3":
                  //System.Console.Clear();
                Ocene(); break;
            case "4":
            //    System.Console.Clear();
                Adresa(); break;
            case "5":
            //    System.Console.Clear();
                Indeks(); break;
            case "6":
                //    System.Console.Clear();
                Predmet(); break;
            case "7":
                //    System.Console.Clear();
                Katedra(); break;
           
        }
    }
    private void Profesori()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        ProfesoriDAO profesori = new ProfesoriDAO();
        ProfesorConsoleView profesorView = new ProfesorConsoleView(profesori);
        profesorView.RunMenu();
    }
    private void Studenti()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        StudentiDAO studenti = new StudentiDAO();
        StudentConsoleView studentView = new StudentConsoleView(studenti);
        studentView.RunMenu();

    }
    private void Ocene()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        OceneDAO ocene = new OceneDAO();
        OcenaConsoleView ocenaView = new OcenaConsoleView(ocene);
        ocenaView.RunMenu();
    }
    private void Adresa()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        AdresaDAO adrese = new AdresaDAO();
        AdresaConsoleView adresaView = new AdresaConsoleView(adrese);
        adresaView.RunMenu();
    }
    private void Indeks()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        IndeksDAO indeksi = new IndeksDAO();
        IndeksConsoleView indeksView = new IndeksConsoleView(indeksi);
        indeksView.RunMenu();
    }
    private void Predmet()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        PredmetDAO predmeti = new PredmetDAO();
        PredmetConsoleView predmetView = new PredmetConsoleView(predmeti);
        predmetView.RunMenu();
    }
    private void Katedra()
    {
        System.Console.Clear();
        System.Console.WriteLine("\x1b[3J");
        KatedraDAO katedre = new KatedraDAO();
        KatedraConsoleView katedraView = new KatedraConsoleView(katedre);
        katedraView.RunMenu();
    }
}

