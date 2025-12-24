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
    public class GradeController
    {
        private readonly OceneDAO oceneDAO;
        public GradeController()
        {
            oceneDAO = new OceneDAO();
        }
        public int AddOcena(Ocena ocena)
        {
            return oceneDAO.AddOcena(ocena);
        }
        public Ocena? UpdateOcena(Ocena ocena)
        {
            return oceneDAO.UpdateOcena(ocena);
        }

        public Ocena? RemoveOcena(int id)
        {
            return oceneDAO.RemoveOcena(id);
        }

        public Ocena? GetOcenaById(int id)
        {
            return oceneDAO.GetOcenaById(id);
        }
        public List<Ocena> GetAllOcene()
        {
            return oceneDAO.GetAllOcene();
        }
        public List<Ocena> GetAllOcene(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            return oceneDAO.GetAllOcene(page, pageSize, sortCriteria, sortDirection);
        }

        public List<Ocena> GetAllOceneByStudentId(int studentId)
        {
            return oceneDAO.GetAllOceneByStudentId(studentId);
        }

        public double GetProsekByStudentId(int id)
        {
            return oceneDAO.GetProsekByStudentId(id);
        }

        public void Save()
        {
            oceneDAO.Save();
        }

        public void RemoveStudent(int idSt)
        {
            oceneDAO.RemoveStudent(idSt);
        }
    }
}
