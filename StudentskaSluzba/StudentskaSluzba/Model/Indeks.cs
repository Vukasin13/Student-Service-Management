using StudentskaSluzba.Serialization;

namespace StudentskaSluzba.Model;

    public class Indeks : ISerializable
    {
        public int Id { get; set; }
        //Oznaka smera
        public string oznaka { get; set; }

        //Broj upisa
        public int brojUpisa { get; set; }

        //Godina upisa
        public int godinaUpisa { get; set; }

    public Indeks(){}

    public Indeks(string oznakaSmera, int brojUpisa, int godinaUpisa)
        {
            this.oznaka = oznakaSmera;
            this.brojUpisa = brojUpisa;
            this.godinaUpisa = godinaUpisa;
        }

        public string[] ToCSV()
        {
            string[] cvsValues =
            {
                oznaka,
                brojUpisa.ToString(),
                godinaUpisa.ToString(),
                Id.ToString()
        };
            return cvsValues;
        }

        public void FromCSV(string[] values)
        {
            oznaka = values[0];
            brojUpisa = int.Parse(values[1]);
            godinaUpisa = int.Parse(values[2]);
            Id = int.Parse(values[3]);
        }

        public override string? ToString()
        {
            string str = "----- INDEKS -----\n";

            str += $"Oznaka: {oznaka}\n";
            str += $"Broj upisa: {brojUpisa}\n";
            str += $"Godina upisa: {godinaUpisa}\n";
            str += "------------------------------";
            return str;
        }
    }

