using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using StudentskaSluzba.Model;
namespace WPFApp.DTO
{
    public class KatedraDTO : INotifyPropertyChanged
    {
        public string sifra { get; set; }

        public string naziv { get; set; }

        public int sef { get; set; }

        //public string spisakProfesora { get; set; } //mislim da treba da bude lista 
        public List<int> spisakProfesora { get; set; }
        public int Id { get; set; }

        public Katedra ToKatedra()
        {
            var k = new Katedra();
            k.Id = Id;

            return k;
        
        }

        public KatedraDTO()
        {

        }

        public void FromKatedra(Katedra k)
        {
            sifra = k.sifra;
            naziv = k.naziv;
            sef = k.sef;
            spisakProfesora = k.spisakProfesora;
            Id = k.Id;
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



    }
}
