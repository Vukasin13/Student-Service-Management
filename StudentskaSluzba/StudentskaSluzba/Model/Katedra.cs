using StudentskaSluzba.Serialization;

namespace StudentskaSluzba.Model;

    public class Katedra : ISerializable
    {
        public string sifra { get; set; }

        public string naziv { get; set; }

        public int sef { get; set; }

        public List<int> spisakProfesora { get; set; }
        public int Id { get; set; }
        public Katedra() { }
        public Katedra(string sifraKatedre, string nazivKatedre, int sefKatedre, List<int> spisakProfesora)
        {
            this.sifra = sifraKatedre;
            this.naziv = nazivKatedre;
            this.sef = sefKatedre;
            this.spisakProfesora = spisakProfesora;
        }

        public void FromCSV(string[] values)
        {
            sifra = values[0];
            naziv = values[1];
            sef = int.Parse(values[2]);
            spisakProfesora = values[3].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            Id = int.Parse(values[4]);
         }

        public string[] ToCSV()
        {
            string[] cvsValues =
          {
                sifra,
                naziv,
                sef.ToString(),
                String.Join(',', spisakProfesora),
                Id.ToString()

        };
            return cvsValues;
        }

        public override string? ToString()
        {
            string str = "----- KATEDRA -----\n";

            str += $"Sifra: {sifra}\n";
            str += $"Naziv: {naziv}\n";
            str += $"Sef: {sef}\n";
            str += $"Spisak profesora: {spisakProfesora}\n";
            str += "------------------------------";
            return str;
        }
    }

