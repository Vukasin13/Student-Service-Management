using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;
using StudentskaSluzba.Model.DAO;

namespace StudentskaSluzba.Controller
{
    public class StudentController
    {
        private readonly StudentiDAO studentiDAO;
        

        public StudentController()
        {
            studentiDAO = new StudentiDAO();
        }
        public List<Student> GetAllStudents()
        {
            return studentiDAO.GetAllStudents();
        }
        public void AddStudent(Student student)
        {
            studentiDAO.AddStudent(student);
        }
        public void RemoveStudent(int studentId) 
        {
            studentiDAO.RemoveStudent(studentId);
        }
        public Student? GetPoslednjiStudent()
        {
            return studentiDAO.GetPoslednjiStudent();
        }
        public Student? UpdateStudent(Student student)
        {
            return studentiDAO.UpdateStudent(student);
        }
        public void PonistiOcenu(int idSt, int idOc, int idPr)
        {
            studentiDAO.PonistiOcenu(idSt, idOc, idPr);
        }
        public void IzracunajProsekeOcena(GradeController gradeController)
        {
            studentiDAO.IzracunajProsekeOcena(gradeController);
        }
        public Student? GetStudentById(int id)
        {
            return studentiDAO.GetStudentById(id);  
        }
        public List<Student> GetAllStudents(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
        {
            return studentiDAO.GetAllStudents(page, pageSize, sortCriteria, sortDirection);
        }
        public List<Student> GetAllStudentsProfesora(SubjectController subjectController, int idProfesora)
        {
            return studentiDAO.GetAllStudentsProfesora(subjectController, idProfesora);
        }
        public List<Student> GetAllStKojiSlusajuObaPredmeta(int id1, int id2)
        {
            return studentiDAO.GetAllStKojiSlusajuObaPredmeta(id1, id2);
        }
        public List<Student> GetAllStKojiSlusajuJedanAliNeIDrugiPredmet(int id1, int id2)
        {
            return studentiDAO.GetAllStKojiSlusajuJedanAliNeIDrugiPredmet(id1, id2);
        }
        public void Save()
        {
            studentiDAO.Save();
        }
    }
}
