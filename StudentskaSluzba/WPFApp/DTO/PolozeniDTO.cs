using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFApp.DTO
{
    public class PolozeniDTO
    {
        public string SifraPredmeta { get; set; }
        public string NazivPredmeta { get; set; }
        public int ESPB { get; set; }
        public int Ocena { get; set; }
        public DateOnly Datum { get; set; }
        


        public int StudentId { get; set; }
        public int IdOcene { get; set; }

        



    }
}
