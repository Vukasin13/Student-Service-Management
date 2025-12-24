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
    public class DepartmentController
    {
        private readonly KatedraDAO katedraDAO;
        public DepartmentController()
        {
            katedraDAO = new KatedraDAO();
        }
        public Katedra AddKatedra(Katedra katedra)
        {
            return katedraDAO.AddKatedra(katedra);
        }
        public Katedra? UpdateKatedra(Katedra katedra)
        {
            return katedraDAO.UpdateKatedra(katedra);
        }
        public void UkloniProfesora(int id)
        {
            katedraDAO.UkloniProfesora(id);
        }
        public Katedra? RemoveKatedra(int id)
        {
            return katedraDAO.RemoveKatedra(id);
        }

        public Katedra? GetKatedraById(int id)
        {
            return katedraDAO.GetKatedraById(id);
        }
        public List<Katedra> GetAllKatedra()
        {
            return katedraDAO.GetAllKatedra();
        }
        public List<Katedra> GetAllKatedra(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            return katedraDAO.GetAllKatedra(page, pageSize, sortCriteria, sortDirection);
        }
        public List<int> GetProfessors(int id)
        {
            return katedraDAO.GetProfessors(id);
        }
        public void PostaviSefa(int idProfesora, int idKatedre)
        {
            katedraDAO.PostaviSefa(idProfesora, idKatedre);
        }
        public void Save()
        {
            katedraDAO.Save();
        }
    }
}
