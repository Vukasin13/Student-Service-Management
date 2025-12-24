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
    public class ProfessorController
    {
        private readonly ProfesoriDAO profesoriDAO;

        public ProfessorController()
        {
            profesoriDAO = new ProfesoriDAO();
        }
        public Profesor AddProfessor(Profesor profesor)
        {
            return profesoriDAO.AddProfessor(profesor);
        }
        public Profesor? UpdateProfessor(Profesor profesor)
        {
            return profesoriDAO.UpdateProfessor(profesor);
        }

        public void DodajPredmet(Profesor prof, int idPredmeta)
        {
            profesoriDAO.DodajPredmet(prof, idPredmeta);
        }


        public Profesor? RemoveProfessor(int id)
        {
            return profesoriDAO.RemoveProfessor(id);
        }
        public void RemoveProfessor(int id, DepartmentController departmentController, SubjectController subjectController)
        {
            profesoriDAO.RemoveProfessor(id, departmentController, subjectController);
        }

        public Profesor? GetProfessorById(int id)
        {
            return profesoriDAO.GetProfessorById(id);
        }
        public List<Profesor> GetAllProfessors()
        {
            return profesoriDAO.GetAllProfessors();
        }
        public List<Profesor> GetAllProfessors(List<int> spisak)
        {
            return profesoriDAO.GetAllProfessors(spisak);
        }
        public List<Profesor> GetAllProfessors(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            return profesoriDAO.GetAllProfessors(page, pageSize, sortCriteria, sortDirection);
        }
        public void UkloniPredmet(int idProf, int idPred)
        {
            profesoriDAO.UkloniPredmet(idProf, idPred);
        }
        public void Save()
        {
           profesoriDAO.Save();
        }

        public List<Profesor> GetProfessorsBySubjectIds(List<int> ids)
        {
            return profesoriDAO.GetProfessorsBySubjectIds(ids);
        }
        public Profesor? GetPoslednjiProfesor()
        {
            return profesoriDAO.GetPoslednjiProfesor();
        }
        public string GetProfessorFullName(int id)
        {
            return profesoriDAO.GetProfessorFullName(id);
        }
    }
}
