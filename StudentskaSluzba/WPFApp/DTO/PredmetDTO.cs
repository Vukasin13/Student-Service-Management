using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using StudentskaSluzba.Model;

namespace WPFApp.DTO
{
    public class PredmetDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        //Sifra predmeta
        public string sifraPredmeta { get; set; }

        //Naziv predmeta
        public string nazivPredmeta { get; set; }

        //Semestar(Letnji ili zimski)
        public SEMESTAR semestar { get; set; }
        public string stringSemestar { get; set; }

        //Godina studija u kojoj se predmet izvodi
        public int godinaStudija { get; set; }

        //Predmetni profesor
        public Profesor profesorPredmeta { get; set; }
        public int profesorId { get; set; }

        //Broj ESPB bodova
        public int ESPB { get; set; }

        //Spisak studenata koji su polozili predmet
        public List<int> spisakPolozili { get; set; }  // mozda lista?

        //Spisak studenata koji nisu polozili predmet
        public List<int> spisakPali { get; set; }  // mozda lista?

        public string profesorImePrez;
        public string ProfesorImePrez
        {
            get => profesorImePrez;
            set
            {
                if (profesorImePrez != value)
                {
                    profesorImePrez = value;
                    OnPropertyChanged(nameof(ProfesorImePrez));
                }
            }
        }

        public Predmet ToPredmet()
        {
            if(stringSemestar == "Letnji")
            {
                semestar = SEMESTAR.LETNJI;
            }
            else if(stringSemestar == "Zimski")
            {
                semestar = SEMESTAR.ZIMSKI;
            }
            var p = new Predmet(sifraPredmeta, nazivPredmeta, semestar, godinaStudija, ESPB, spisakPolozili, spisakPali);
            p.Id = Id;

            return p;
        }

        public PredmetDTO()
        {

        }

        public void FromPredmet(Predmet p)
        {
            sifraPredmeta = p.sifraPredmeta;
            nazivPredmeta = p.nazivPredmeta;
            semestar = p.semestar;
            godinaStudija = p.godinaStudija;
            profesorId = p.profesorId;
            ESPB = p.ESPB;
            spisakPolozili = p.spisakPolozili;
            spisakPali = p.spisakPali;
            Id = p.Id;
            if(p.semestar == SEMESTAR.ZIMSKI)
            {
                stringSemestar = "Zimski";
            }
            else if(p.semestar == SEMESTAR.LETNJI)
            {
                stringSemestar = "Letnji";
            }
        }

       


        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        





    }
}
