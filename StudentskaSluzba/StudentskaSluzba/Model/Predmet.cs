using StudentskaSluzba.Serialization;

namespace StudentskaSluzba.Model;

public enum SEMESTAR { LETNJI, ZIMSKI }
public class Predmet : ISerializable
    {
        public int Id { get; set; }
        
        public string sifraPredmeta { get; set; }
            
        public string nazivPredmeta { get; set; }

        //Semestar(Letnji ili zimski)
        public SEMESTAR semestar { get; set; }

        //Godina studija u kojoj se predmet izvodi
        public int godinaStudija { get; set; }

        public int profesorId { get; set; }

        //Broj ESPB bodova
        public int ESPB { get; set; }

        //Spisak studenata koji su polozili predmet
        public List<int> spisakPolozili { get; set; }  // mozda lista?

        //Spisak studenata koji nisu polozili predmet
        public List<int> spisakPali { get; set; }  // mozda lista?

        public Predmet()
        {
        }

        public Predmet(string sifraPredmeta, string nazivPredmeta, SEMESTAR semestar, int godinaStudija, int eSPB, List<int> spisakPolozili, List<int> spisakPali)
        {
            this.sifraPredmeta = sifraPredmeta;
            this.nazivPredmeta = nazivPredmeta;
            this.semestar = semestar;
            this.godinaStudija = godinaStudija;
            
            ESPB = eSPB;
            this.spisakPolozili = spisakPolozili;
            this.spisakPali = spisakPali;
        }

        public string[] ToCSV()
        {
            if(spisakPolozili == null)
            {
                spisakPolozili = new List<int>();
            }
            if(spisakPali == null)
            {
                spisakPali= new List<int>();
            }
            
            string[] cvsValues =
            {
                sifraPredmeta,
                nazivPredmeta,
                semestar.ToString(),
                godinaStudija.ToString(),
                profesorId.ToString(),
                ESPB.ToString(),
                String.Join(',', spisakPolozili),
                String.Join(',', spisakPali),
                Id.ToString()
            };

            return cvsValues;
        }

        public void FromCSV(string[] values)
        {
       
            sifraPredmeta = values[0];
            nazivPredmeta = values[1];

            if (values[2].Equals(SEMESTAR.ZIMSKI.ToString()))
                semestar = SEMESTAR.ZIMSKI;          
            else
                semestar = SEMESTAR.LETNJI;
            
            godinaStudija = int.Parse(values[3]);
            profesorId = int.Parse(values[4]);
            ESPB = int.Parse(values[5]);
            spisakPolozili = values[6].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(); ;
            spisakPali = values[7].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(); ;
            Id = int.Parse(values[8]);
        }

        public override string? ToString()
        {
            // string str = $"---- PREDMET --id:{Id}--\n";
            // str += $"Sifra predmeta: {sifraPredmeta}\n";
            // str += $"Naziv predmeta: {nazivPredmeta}\n";
            // str += $"Semestar: {semestar}\n";
            // str += $"Godina studija:{godinaStudija}\n";
            //// str += $"Profesor predmeta: {profesorPredmeta.ToString()}\n";
            // str += $"ESPB: {ESPB}\n";
            // //str += $"Spisak polozenih predmeta: {spisakPolozili}\n";
            // //str += $"Spisak palih predmeta:{spisakPali}\n";
            // //str += "--------------------------";

            string str = $"{sifraPredmeta} - {nazivPredmeta}";
            return str;
        }
    public string ToStringOsnovni()
    {
        string str = $"Naziv predmeta: {nazivPredmeta}";
        return str;
    }
}

