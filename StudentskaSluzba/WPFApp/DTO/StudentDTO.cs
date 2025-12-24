using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System.Threading.Tasks;
using WPFApp.Properties;
using StudentskaSluzba.Controller;

namespace WPFApp.DTO
{
    public class StudentDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        //prezime
        private string prezime;

        public string Prezime
        {
            get { return prezime; }
            set { prezime = value; }
        }

        //ime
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
        private string stringDatumRodjenja;
        public string StringDatumRodjenja
        {
            get { return stringDatumRodjenja; }
            set { stringDatumRodjenja = value; }
        }

        //adresa stanovanja
        private string stringAdresaStanovanja;

        public string StringAdresaStanovanja
        {
            get { return stringAdresaStanovanja; }
            set { stringAdresaStanovanja = value; }
        }
        private int idAdresaStanovanja;

        public int IdAdresaStanovanja
        {
            get { return idAdresaStanovanja; }
            set { idAdresaStanovanja = value; }
        }


        //kontakt telefon
        private string kontaktTelefon;

        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set { kontaktTelefon = value; }
        }

        //e-mail adresa
        private string emailAdresa;

        public string EmailAdresa
        {
            get { return emailAdresa; }
            set { emailAdresa = value; }
        }

        //broj indeksa
        private string brojIndeksa;

        public string BrojIndeksa
        {
            get { return brojIndeksa; }
            set { brojIndeksa = value; }
        }

        //trenutna godina studija
        private int trenutnaGodinaStudia;

        public int TrenutnaGodinaStudija
        {
            get { return trenutnaGodinaStudia; }
            set { trenutnaGodinaStudia = value; }
        }

        //status(tipa enum: “b”- za budžet i “s” – za samofinansiranje)
        private Statusi status;

        public Statusi Status
        {
            get { return status; }
            set { status = value; }
        }
        private string stringStatus;

        public string StringStatus
        {
            get { return stringStatus; }
            set { stringStatus = value; }
        }


        //prosečna ocena
        private double prosecnaOcena;

        public double ProsecnaOcena
        {
            get { return prosecnaOcena; }
            set { prosecnaOcena = value; }
        }

        //spisak položenih ispita(spisak ocena)
        private List<int> spisakOcena;

        public List<int> SpisakOcena
        {
            get { return spisakOcena; }
            set { spisakOcena = value; }
        }


        //spisak nepoloženih ispita 
        private List<int> spisakNepolozenihIspita;

        public List<int> SpisakNepolozenihIspita
        {
            get { return spisakNepolozenihIspita; }
            set { spisakNepolozenihIspita = value; }
        }



        private List<int> spisakOcenaa;
        public List<int> SpisakOcenaa
        {
            get { return spisakOcenaa; }
            set { spisakOcenaa = value; }
        }


        private AddressController addressController;

        public string Error => null;

        private Regex _ImeRegex = new Regex("[A-ZČĆĐŠŽ][a-zčćđšž]+(-[A-ZČĆĐŠŽ][a-zčćđšž]+)?");
        private Regex _PrezimeRegex = new Regex("[A-ZČĆĐŠŽ][a-zčćđšž]+(-[A-ZČĆĐŠŽ][a-zčćđšž]+)?");
        private Regex _DatumRodjenjaRegex = new Regex(@"^(0?[1-9]|[12][0-9]|3[01])\.(0?[1-9]|1[0-2])\.(19[0-9]{2}|20[0-9]{2})\.$");
        private Regex _AdresaStanovanjaRegex = new Regex(@"^([A-Za-zŠĐČĆŽšđčćž ]+),\s*([0-9A-Za-z]+),\s*([A-Za-zŠĐČĆŽšđčćž ]+),\s*([A-Za-zŠĐČĆŽšđčćž ]+)$");
        private Regex _BrojTelefonaRegex = new Regex(@"^(\+381|00381|0)(\s|-)?(6[0-9]|11)(\s|-)?[0-9]{3}(\s|-)?[0-9]{3,4}$");
        private Regex _EmailAdresaRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        private Regex _BrojIndeksaRegex = new Regex(@"^[A-Z]{2} \d{1,3}/\d{4}$");
        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ime")
                {
                    if (string.IsNullOrEmpty(Ime))
                        return Resources.EnterFirstName;

                    Match match = _ImeRegex.Match(Ime);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrEmpty(Prezime))
                        return Resources.EnterLastName;

                    Match match = _PrezimeRegex.Match(Prezime);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "StringDatumRodjenja")
                {
                    if (string.IsNullOrEmpty(StringDatumRodjenja))
                        return Resources.EnterBirthDate;

                    Match match = _DatumRodjenjaRegex.Match(StringDatumRodjenja);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "StringAdresaStanovanja")
                {
                    if (string.IsNullOrEmpty(StringAdresaStanovanja))
                        return Resources.EnterAddress;

                    Match match = _AdresaStanovanjaRegex.Match(StringAdresaStanovanja);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "KontaktTelefon")
                {
                    if (string.IsNullOrEmpty(KontaktTelefon))
                        return Resources.EnterPhoneNumber;

                    Match match = _BrojTelefonaRegex.Match(KontaktTelefon);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "EmailAdresa")
                {
                    if (string.IsNullOrEmpty(EmailAdresa))
                        return Resources.EnterMail;

                    Match match = _EmailAdresaRegex.Match(EmailAdresa);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "BrojIndeksa")
                {
                    if (string.IsNullOrEmpty(BrojIndeksa))
                        return Resources.EnterIndex;

                    Match match = _BrojIndeksaRegex.Match(BrojIndeksa);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
               
                return null;
            }
        }
        private readonly string[] _validatedProperties = { "Ime", "Prezime", "StringDatumRodjenja", "StringAdresaStanovanja", "KontaktTelefon", "EmailAdresa", "BrojIndeksa" };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null)
                        return false;
                }

                return true;
            }
        }


        public Student ToStudent()
        {
            DatumRodjenja = DateOnly.Parse(StringDatumRodjenja);
            if (StringStatus == "Budžet" || StringStatus == "State-funded")
            {
                Status = Statusi.budzet;
            }
            else if(StringStatus == "Samofinansiranje" || StringStatus == "Self-financed")
            {
                Status = Statusi.samofinansiranje;
            }
            var p = new Student(Prezime, Ime, DatumRodjenja, IdAdresaStanovanja, KontaktTelefon, EmailAdresa, BrojIndeksa, TrenutnaGodinaStudija, Status, ProsecnaOcena, SpisakOcenaa, SpisakNepolozenihIspita);
            p.Id = Id;

            return p;

        }

        public StudentDTO(AddressController addressController)
        {
            this.addressController = addressController;
        }

        public void FromStudent(Student p)
        {
            Prezime = p.Prezime;
            Ime = p.Ime;
            StringDatumRodjenja = p.DatumRodjenja.ToString();
            IdAdresaStanovanja = p.AdresaStanovanja;
            StringAdresaStanovanja = addressController.GetAdresa(IdAdresaStanovanja);
            KontaktTelefon = p.KontaktTelefon;
            EmailAdresa = p.EmailAdresa;
            BrojIndeksa = p.BrojIndeksa;
            TrenutnaGodinaStudija = p.TrenutnaGodinaStudija;
            //StringStatus = p.Status.ToString();
            if (p.Status == Statusi.budzet)
            {
                StringStatus = "Budžet";
            }
            else if (p.Status == Statusi.samofinansiranje)
            {
                StringStatus = "Samofinansiranje";
            }
            ProsecnaOcena = p.ProsecnaOcena;
            SpisakOcenaa = p.SpisakOcenaa;
            SpisakNepolozenihIspita = p.SpisakNepolozenihIspita;
            Id = p.Id;
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        


    }
}
