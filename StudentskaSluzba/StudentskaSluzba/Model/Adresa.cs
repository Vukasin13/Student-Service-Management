using StudentskaSluzba.Serialization;

namespace StudentskaSluzba.Model;

    public class Adresa : ISerializable
    {
        public int Id { get; set; }
        //Ulica
        public string ulica { get; set; }

        //Broj
        public int broj { get; set; }

        //Grad
        public string grad { get; set; }

        //Drzava
        public string drzava { get; set; }

        public Adresa(){}

        public Adresa(string ulica, int broj, string grad, string drzava)
        {
            this.ulica = ulica;
            this.broj = broj;
            this.grad = grad;
            this.drzava = drzava;
        }

        public string[] ToCSV()
        {
            string[] cvsValues =
           {
                ulica,
                broj.ToString(),
                grad,
                drzava,
                Id.ToString()
        };
            return cvsValues;

        }

        public void FromCSV(string[] values)
        {
            ulica = values[0];
            broj = int.Parse(values[1]);
            grad = values[2];
            drzava = values[3];
            Id = int.Parse(values[4]);
        }

        public override string? ToString()
        {
            string str = "";
           
            str += $"{ulica},";
            str += $"{broj},";
            str += $"{grad},";
            str += $"{drzava}";
            
            return str;
        }
    }

