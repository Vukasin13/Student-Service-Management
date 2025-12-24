using StudentskaSluzba.Serialization;

namespace StudentskaSluzba.Model;

    public class Profesor : ISerializable
    {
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
        private DateOnly datumRodjenja;
        public DateOnly DatumRodjenja
        {
            get { return datumRodjenja; }
            set { datumRodjenja = value; }
        }       
        private int adresa;
        public int Adresa
        {
            get { return adresa; }
            set { adresa = value; }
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
        private int brojLicneKarte;
        public int BrojLicneKarte
        {
            get { return brojLicneKarte; }
            set { brojLicneKarte = value; }
        }
        private string zvanje;
        public string Zvanje
        {
            get { return zvanje; }
            set { zvanje = value; }
        }
        private int godineStaza;
        public int GodineStaza
        {
            get { return godineStaza; }
            set { godineStaza = value; }
        }        
        private List<Predmet> spisakPredmeta;    
        public List<Predmet> SpisakPredmeta
        {
            get { return spisakPredmeta; }
            set { spisakPredmeta = value; }
        }
        private List<int> predmeti;
        public List<int> Predmeti
        {
        get { return predmeti; }
        set { predmeti = value; }
        }
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public Profesor()
        {
        }

        public Profesor(string prezime, string ime, DateOnly datumRodjenja, 
            int adresa, string kontaktTelefon, string emailAdresa, 
            int brojLicneKarte, string zvanje, int godineStaza, List<int> predmetii)
        {
            Prezime = prezime;
            Ime = ime;
            DatumRodjenja = datumRodjenja;
            Adresa = adresa;
            KontaktTelefon = kontaktTelefon;
            EmailAdresa = emailAdresa;
            BrojLicneKarte = brojLicneKarte;
            Zvanje = zvanje;
            GodineStaza = godineStaza;
            Predmeti = predmetii;
            
        }

        public void FromCSV(string[] values)
        {
            Prezime = values[0];
            Ime = values[1];
            DatumRodjenja = DateOnly.Parse(values[2]);
            Adresa = int.Parse(values[3]);
            KontaktTelefon = values[4];
            EmailAdresa = values[5];
            BrojLicneKarte = int.Parse(values[6]);
            Zvanje = values[7];
            GodineStaza = int.Parse(values[8]);
            Predmeti = values[9].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(); // chat gpt
            Id = int.Parse(values[10]);
        }

        public string[] ToCSV()
        {
        string[] cvsValues =
        {
            Prezime,
            Ime,
            DatumRodjenja.ToString(),
            Adresa.ToString(),
            KontaktTelefon,
            EmailAdresa,
            BrojLicneKarte.ToString(),
            Zvanje.ToString(),
            GodineStaza.ToString(),
            String.Join(',' , Predmeti),
            Id.ToString()
        };
            return cvsValues;
        }

        public override string? ToString()
        {
            //string str = $"----- PROFESOR --id:{Id}---\n";
            ////string str = "";
            //str += $"{Ime} {Prezime}, Id: {Id}\n";
            //str += $"Datum rodjenja: {DatumRodjenja}\n";
            //str += $"Adresa stanovanja: {Adresa}\n";
            //str += $"Kontakt telefon: {KontaktTelefon}\n";
            //str += $"Email adresa: {EmailAdresa}\n";
            //str += $"Broj licne karte: {BrojLicneKarte}\n";
            //str += $"Zvanje: {Zvanje}\n";
            //str += $"Godine staza: {GodineStaza}\n";
            ////str += $"Spisak predmeta: {SpisakPredmeta}\n";
            ////str += "------------------------------";
            string str = $"{Ime} {Prezime}";            
            return str;
        }
    }

