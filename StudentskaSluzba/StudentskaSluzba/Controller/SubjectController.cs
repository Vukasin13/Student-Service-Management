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
    public class SubjectController
    {
        private readonly PredmetDAO predmetDAO;

        public SubjectController()
        {
            predmetDAO = new PredmetDAO();
        }
        public Predmet AddPredmet(Predmet predmet)
        {
            return predmetDAO.AddPredmet(predmet);
        }
        public Predmet? UpdatePredmet(Predmet predmet)
        {
            return predmetDAO.UpdatePredmet(predmet);
        }
        public void UpdatePredmet(int idPred, int idStud)
        {
            predmetDAO.UpdatePredmet(idPred, idStud);
        }
        public void UpdatePredmetPolozen(int idPred, int idStud)
        {
            predmetDAO.UpdatePredmetPolozen(idPred, idStud);
        }

        public void DodajProfesora(int idPredmeta, int idProfesora)
        {
            predmetDAO.DodajProfesora(idPredmeta, idProfesora);
        }

        public Predmet? RemovePredmet(int id)
        {
           return predmetDAO.RemovePredmet(id);
        }

        public Predmet? GetPredmetById(int id)
        {
           return predmetDAO.GetPredmetById(id);
        }
        public List<int> GetPredmetiIds(List<int> ids)
        {
            return predmetDAO.GetPredmetiIds(ids);
        }


        public List<Predmet> GetAllPredmete()
        {
            return predmetDAO.GetAllPredmete();
        }
        public List<Predmet> GetAllPredmete(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            return predmetDAO.GetAllPredmete(page, pageSize, sortCriteria, sortDirection);
        }

        public List<Predmet> GetAllPredmeteProfesora(List<int> ids)
        {
            return predmetDAO.GetAllPredmeteProfesora(ids);
        }
        public List<Predmet> GetAllSlobodnePredmeteKojeProfNePredaje(List<int> ids)
        {
            return predmetDAO.GetAllSlobodnePredmeteKojeProfNePredaje(ids);
        }

        public void UkloniProfesora(int idPred)
        {
            predmetDAO.UkloniProfesora(idPred);
        }
        public void UkloniProfesoraTotalno(int idProf)
        {
            predmetDAO.UkloniProfesoraTotalno(idProf);
        }
        public void EditSpiskovi(int idSt, int idPr)
        {
            predmetDAO.EditSpiskovi(idSt, idPr);
        }
        public List<Predmet> GetPredmeteByIds(List<int> ids)
        {
           return predmetDAO.GetPredmeteByIds(ids);
        }
        public List<Predmet> GetAllPredmeteZaDodavanje(List<int> ids1, List<int> ids2, int StudentovaGodina)
        {
            return predmetDAO.GetAllPredmeteZaDodavanje(ids1, ids2, StudentovaGodina);
        }
        public void Save()
        {
            predmetDAO.Save();
        }

        public void RemoveStudent(int idSt)
        {
            predmetDAO.RemoveStudent(idSt);
        }

        public List<Predmet> GetPredmetiByProfesorId(int profesorId)
        {
            return predmetDAO.GetPredmetiByProfesorId(profesorId);
        }
        
        public Predmet? GetPoslednjiPredmet()
        {
            return predmetDAO.GetPoslednjiPredmet();
        }
    }
}
