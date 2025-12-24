using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Model;
using System.Diagnostics;
using WPFApp.Properties;
using StudentskaSluzba.Controller;

namespace WPFApp.DTO
{
    public class ProfesorDTO: INotifyPropertyChanged, IDataErrorInfo
    {
        public string FullName => $"{Ime} {Prezime}";
        //Prezime
        private string prezime;
        public string Prezime
        {
            get { return prezime; }
            set { prezime = value; }
        }
        //Ime
        private string ime;

        public string Ime
        {
            get { return ime; }
            set { ime = value; }
        }

        //Datum rođenja
        private DateOnly datumRodjenja;

        public DateOnly DatumRodjenja
        {
            get { return datumRodjenja; }
            set { datumRodjenja = value; }
        }
        private string  stringDatumRodjenja;

        public string  StringDatumRodjenja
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

        //Kontakt telefon
        private string kontaktTelefon;

        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set { kontaktTelefon = value; }
        }

        //E-mail adresa
        private string emailAdresa;

        public string EmailAdresa
        {
            get { return emailAdresa; }
            set { emailAdresa = value; }
        }

        //Broj lične karte
        private int brojLicneKarte;

        public int BrojLicneKarte
        {
            get { return brojLicneKarte; }
            set { brojLicneKarte = value; }
        }

        //Zvanje
        private string zvanje;

        public string Zvanje
        {
            get { return zvanje; }
            set { zvanje = value; }
        }

        //Godine staža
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

        private List<int> predmetii;
        public List<int> Predmetii
        {
            get { return predmetii; }
            set { predmetii = value; }
        }

        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private AddressController addressController;

        public string Error => null;

        private Regex _ImeRegex = new Regex("[A-ZČĆĐŠŽ][a-zčćđšž]+(-[A-ZČĆĐŠŽ][a-zčćđšž]+)?");
        private Regex _PrezimeRegex = new Regex("[A-ZČĆĐŠŽ][a-zčćđšž]+(-[A-ZČĆĐŠŽ][a-zčćđšž]+)?");
        private Regex _DatumRodjenjaRegex = new Regex(@"^(0?[1-9]|[12][0-9]|3[01])\.(0?[1-9]|1[0-2])\.(19[0-9]{2}|20[0-9]{2})\.$");
        private Regex _AdresaStanovanjaRegex = new Regex(@"^([A-Za-zŠĐČĆŽšđčćž ]+),\s*([0-9A-Za-z]+),\s*([A-Za-zŠĐČĆŽšđčćž ]+),\s*([A-Za-zŠĐČĆŽšđčćž ]+)$");
        private Regex _BrojTelefonaRegex = new Regex(@"^(\+381|00381|0)(\s|-)?(6[0-9]|11)(\s|-)?[0-9]{3}(\s|-)?[0-9]{3,4}$");
        private Regex _EmailAdresaRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        private Regex _BrojLKRegex = new Regex(@"^\d{9}$");
        private Regex _ZvanjeRegex = new Regex(@"\bdocent\b|\bredovni profesor\b|\bvanredni profesor\b|\bemeritus\b");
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
                else if (columnName == "BrojLicneKarte")
                {
                    
                    if (string.IsNullOrEmpty(BrojLicneKarte.ToString()))
                        return Resources.EnterIdCardNumber;

                    Match match = _BrojLKRegex.Match(BrojLicneKarte.ToString());
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                else if (columnName == "Zvanje")
                {
                    if (string.IsNullOrEmpty(Zvanje))
                        return Resources.EnterAcademicTitle;

                    Match match = _ZvanjeRegex.Match(Zvanje);
                    if (!match.Success)
                        return Resources.BadFormatTryAgain;
                }
                return null;
            }
        }
        private readonly string[] _validatedProperties = { "Ime", "Prezime", "StringDatumRodjenja", "StringAdresaStanovanja", "KontaktTelefon", "EmailAdresa", "BrojLicneKarte", "Zvanje"};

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

        public Profesor ToProfesor()
        {
            DatumRodjenja = DateOnly.Parse(StringDatumRodjenja);
            var p = new Profesor(Prezime, Ime, DatumRodjenja, IdAdresaStanovanja, KontaktTelefon, EmailAdresa, BrojLicneKarte, Zvanje, GodineStaza, Predmetii);
            p.Id = Id;

            return p;
        }

        public ProfesorDTO(AddressController addressController)
        {
            this.addressController = addressController;
        }

        public void FromProfesor(Profesor p)
        {
            Prezime = p.Prezime;
            Ime = p.Ime;
            StringDatumRodjenja = p.DatumRodjenja.ToString();
            IdAdresaStanovanja = p.Adresa;
            Debug.WriteLine(IdAdresaStanovanja);
            StringAdresaStanovanja = addressController.GetAdresa(IdAdresaStanovanja);
            KontaktTelefon = p.KontaktTelefon;
            EmailAdresa = p.EmailAdresa;
            BrojLicneKarte = p.BrojLicneKarte;
            Zvanje = p.Zvanje;
            GodineStaza = p.GodineStaza;
            Predmetii = p.Predmeti;
            Id = p.Id;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
