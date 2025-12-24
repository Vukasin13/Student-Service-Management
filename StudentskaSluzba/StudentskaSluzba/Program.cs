using StudentskaSluzba.Console;


namespace StudentskaSluzba;

class Program
{
    static void Main(string[] args)
    {
        ConsoleView cw = new ConsoleView();
        cw.RunMenu();




        //ProfesoriDAO profesori = new ProfesoriDAO();
        //ProfesorConsoleView profesorView = new ProfesorConsoleView(profesori);
        //profesorView.RunMenu();

        //StudentiDAO studenti = new StudentiDAO();
        //StudentConsoleView studentView = new StudentConsoleView(studenti);
        //studentView.RunMenu();


        //Student s1 = new Student("Bratic","Petar", new DateOnly(1998, 10, 10), "Svetosavska 32 Kac", "069621750", "bratic@gmail.com" ,"RA142022", 3, Statusi.b, 8.94, new List<int> { }, new List<string> { ""});
        ////Console.WriteLine(s1);
        //Profesor p1 = new Profesor("Djordjevic", "Jovan", new DateOnly(1980, 1, 1), "Heroja Pinkija 1 Novi Sad", "063127865", "djojo@gmail.com", 192168221, "vanredni profesor", 23, "za sad ovako");
        ////Console.WriteLine(p1);


        //Indeks i1 = new Indeks("RA", 14, 2022);
        ////Console.WriteLine(i1);
        //Adresa a1 = new Adresa("Strazilovska", 3, "Novi Sad", "Srbija");
        ////Console.WriteLine( a1);
        //Katedra k1 = new Katedra("KEM", "Katedra za el merenja", "M Rapaic", "za sad ovako");
        ////Console.WriteLine( k1 );

        

        //Ocena o1 = new Ocena("Polozio", "algebra", 9, new DateOnly(1998, 10, 10));
        //Console.WriteLine(o1);

        //p1.ToCSV();
    }
}
