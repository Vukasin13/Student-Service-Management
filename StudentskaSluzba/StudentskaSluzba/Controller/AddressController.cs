using StudentskaSluzba.Model;
using StudentskaSluzba.Model.DAO;
using StudentskaSluzba.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentskaSluzba.Controller
{
    public class AddressController
    {
        private readonly AdresaDAO adresaDAO;
        public AddressController()
        {
            adresaDAO = new AdresaDAO();
        }
        public int AddAdresa(string str)
        {
            return adresaDAO.AddAdresa(str);
        }

        public Adresa AddAdresa(Adresa adresa)
        {
            return adresaDAO.AddAdresa(adresa);
        }

        public Adresa? UpdateAdresa(Adresa adresa)
        {
            return adresaDAO.UpdateAdresa(adresa);
        }

        public Adresa? RemoveAdresa(int id)
        {
            return adresaDAO.RemoveAdresa(id);
        }

        public List<Adresa> GetAllAdresa()
        {
            return adresaDAO.GetAllAdresa();
        }

        public string GetAdresa(int id)
        {
            return adresaDAO.GetAdresa(id);
        }

        public List<Adresa> GetAllAdresa(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            return adresaDAO.GetAllAdresa(page, pageSize, sortCriteria, sortDirection);
        }
    }
}
