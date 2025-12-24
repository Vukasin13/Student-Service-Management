using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Serialization;
using System.Runtime.CompilerServices;


namespace StudentskaSluzba.Model;

public class Ocena : ISerializable
    {
        // id ocene
        public int Id { get; set; }

        //Student koji je polozio ispit
        public int studentId { get; set; }

        // Predmet
        public int predmetId { get; set; }

        // brojcana vrednost
        public int ocena { get; set; }

        // datum odrzavanja ispita 
        public DateOnly ispit { get; set; } 

        public Ocena() { }
        
        public Ocena(int idStudenta, int idpredmeta, int ocena, DateOnly ispit)
        {            
            studentId = idStudenta;
            predmetId = idpredmeta;      
            this.ocena = ocena;
            this.ispit = ispit;
        }

        public void FromCSV(string[] values)
        {
            StudentiDAO studentiDAO = new StudentiDAO();        
            studentId = int.Parse(values[0]);        
            predmetId = int.Parse(values[1]);        
            ocena = int.Parse(values[2]);
            ispit = DateOnly.Parse(values[3]);
            Id = int.Parse(values[4]);
        }

        public string[] ToCSV()
        {
            string[] cvsValues =
            {
                studentId.ToString(),
                predmetId.ToString(),
                ocena.ToString(),
                ispit.ToString(),
                Id.ToString()
            };

            return cvsValues;
        }

        public override string? ToString()
        {           
            string str = $"ID ocene: {Id}\n";
            str += $"{studentId}\n" ;
            str += $"{predmetId}\n";
            str += $"Ocena: {ocena}\n";
            str += $"Ispit: {ispit}\n";  
            return str;
        }
    }
