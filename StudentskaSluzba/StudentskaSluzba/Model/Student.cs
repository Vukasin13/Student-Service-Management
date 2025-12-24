using StudentskaSluzba.Serialization;

namespace StudentskaSluzba.Model;

public enum Statusi { budzet, samofinansiranje};
public class Student : ISerializable
{
    private int id;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    private string prezime;

    public string Prezime
    {
        get { return prezime; }
        set { prezime = value; }
    }

    private string ime;

    public string Ime
    {
        get { return ime; }
        set { ime = value; }
    }

    //datum rođenja
    private DateOnly datumRodjenja;

    public DateOnly DatumRodjenja
    {
        get { return datumRodjenja; }
        set { datumRodjenja = value; }
    }

    private int adresaStanovanja;

    public int AdresaStanovanja
    {
        get { return adresaStanovanja; }
        set { adresaStanovanja = value; }
    }

    private string kontaktTelefon;

    public string KontaktTelefon
    {
        get { return kontaktTelefon; }
        set { kontaktTelefon = value; }
    }

    private string emailAdresa;

    public string EmailAdresa
    {
        get { return emailAdresa; }
        set { emailAdresa = value; }
    }

    private string brojIndeksa;

    public string BrojIndeksa
    {
        get { return brojIndeksa; }
        set { brojIndeksa = value; }
    }

    private int trenutnaGodinaStudia;

    public int TrenutnaGodinaStudija
    {
        get { return trenutnaGodinaStudia; }
        set { trenutnaGodinaStudia = value; }
    }

    private Statusi status;

    public Statusi Status
    {
        get { return status; }
        set { status = value; }
    }

    private double prosecnaOcena;

    public double ProsecnaOcena
    {
        get { return prosecnaOcena; }
        set { prosecnaOcena = value; }
    }


    private List<int> spisakOcenaa;
    public List<int> SpisakOcenaa
    {
        get { return spisakOcenaa; }
        set { spisakOcenaa = value; }
    }


    //spisak nepoloženih ispita 
    private List<int> spisakNepolozenihIspita;

    public List<int> SpisakNepolozenihIspita
    {
        get { return spisakNepolozenihIspita; }
        set { spisakNepolozenihIspita = value; }
    }

    public Student()
    {
    }

    public Student(string prezime, string ime, DateOnly datumRodjenja, 
        int adresaStanovanja, string kontaktTelefon, string emailAdresa, 
        string brojIndeksa, int trenutnaGodinaStudija, Statusi status, 
        double prosecnaOcena, List<int> spisakOcena, List<int> spisakNepolozenihIspita)
    {
        Prezime = prezime;
        Ime = ime;
        DatumRodjenja = datumRodjenja;
        AdresaStanovanja = adresaStanovanja;
        KontaktTelefon = kontaktTelefon;
        EmailAdresa = emailAdresa;
        BrojIndeksa = brojIndeksa;
        TrenutnaGodinaStudija = trenutnaGodinaStudija;
        Status = status;
        ProsecnaOcena = prosecnaOcena;
        SpisakOcenaa = spisakOcena;
        SpisakNepolozenihIspita = spisakNepolozenihIspita;
    }

    public string[] ToCSV()
    {
        //SpisakOcenaa = new List<int>{};
        if(SpisakOcenaa == null)
        {
            SpisakOcenaa = new List<int> { };
        }
        if(SpisakNepolozenihIspita == null)
        {
            SpisakNepolozenihIspita = new List<int> { };
        }
        string[] cvsValues =
        {
            Prezime,
            Ime,
            DatumRodjenja.ToString(),
            AdresaStanovanja.ToString(),
            KontaktTelefon,
            EmailAdresa,
            BrojIndeksa,
            TrenutnaGodinaStudija.ToString(),
            Status.ToString(),
            ProsecnaOcena.ToString(),            
            String.Join(',', SpisakOcenaa),
            String.Join(',', SpisakNepolozenihIspita),
            Id.ToString()
    };
        return cvsValues;
    }

    public void FromCSV(string[] values)
    {
        Prezime = values[0];
        Ime = values[1];
        DatumRodjenja = DateOnly.Parse(values[2]);
        AdresaStanovanja = int.Parse(values[3]);
        KontaktTelefon = values[4];
        EmailAdresa = values[5];
        BrojIndeksa = values[6];
        TrenutnaGodinaStudija = int.Parse(values[7]);

        if (values[8].Equals(Statusi.budzet.ToString()))
            Status = Statusi.budzet;        
        else        
            Status = Statusi.samofinansiranje;
        
        ProsecnaOcena = double.Parse(values[9]);
        SpisakOcenaa = values[10].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        SpisakNepolozenihIspita = values[11].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        Id = int.Parse(values[12]);
    }

    public override string? ToString()
    {
        //string str = $"-----STUDENT--id:{Id}---\n";
        //str += $"{Ime} {Prezime}\n";
        //str += $"Datum rodjenja: {DatumRodjenja}\n";
        //str += $"Adresa stanovanja: {AdresaStanovanja}\n";
        //str += $"Kontakt telefon: {KontaktTelefon}\n";
        //str += $"Email adresa: {EmailAdresa}\n";
        //str += $"Broj indeksa: {BrojIndeksa}\n";
        //str += $"Trenutna godina studija: {TrenutnaGodinaStudija}\n";
        //str += $"Status: {Status}\n";
        //str += $"Prosecna ocena: {ProsecnaOcena}\n";
        ////str += $"Spisak ocena: {SpisakOcena}\n";
        ////str += $"Spisak nepolozenih ispita: {SpisakNepolozenihIspita}\n";
        ////str += "-/\\-----/\\--STUDENT--/\\-----/\\--\n";
        //string str = $"{Ime} {String.Join(',', spisakNepolozenihIspita)}";
        return Ime + " " + Prezime;
    }
    public string ToStringOsnovni()
    {         
        string str = $"{Ime} {Prezime}";
        return str;
    }
}
