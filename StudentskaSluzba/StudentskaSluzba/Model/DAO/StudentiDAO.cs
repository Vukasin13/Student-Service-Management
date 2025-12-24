using StudentskaSluzba.Controller;
using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;
namespace StudentskaSluzba.Model.DAO;

public class StudentiDAO
{
    private readonly List<Student> _studenti;
    private readonly Storage<Student> _storage;



    public StudentiDAO()
    {
        _storage = new Storage<Student>("studenti.txt");
        _studenti = _storage.Load();
    }

    private int GenerateId()
    {
        if (_studenti.Count == 0) return 1;
        return _studenti[^1].Id + 1;
    }
    public Student AddStudent(Student student)
    {
        student.Id = GenerateId();
        _studenti.Add(student);
        _storage.Save(_studenti);
        return student;
    }
    public Student? UpdateStudent(Student student)
    {
        Student? oldStudent = GetStudentById(student.Id);
        if (oldStudent is null) return null;

        oldStudent.Ime = student.Ime;
        oldStudent.Prezime = student.Prezime;
        oldStudent.DatumRodjenja = student.DatumRodjenja;
        oldStudent.KontaktTelefon = student.KontaktTelefon;
        oldStudent.AdresaStanovanja = student.AdresaStanovanja;
        oldStudent.EmailAdresa = student.EmailAdresa;
        oldStudent.BrojIndeksa = student.BrojIndeksa;
        oldStudent.TrenutnaGodinaStudija = student.TrenutnaGodinaStudija;
        oldStudent.Status = student.Status;
        oldStudent.ProsecnaOcena = student.ProsecnaOcena;
        oldStudent.SpisakOcenaa = student.SpisakOcenaa;
        oldStudent.SpisakNepolozenihIspita = student.SpisakNepolozenihIspita;

        _storage.Save(_studenti);
        return oldStudent;
    }

    public Student? RemoveStudent(int id)
    {
        Student? student = GetStudentById(id);
        if (student == null) return null;

        _studenti.Remove(student);
        _storage.Save(_studenti);
        return student;
    }

    public Student? GetStudentById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _studenti.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<Student> GetAllStudents()
    {
        return _studenti;
    }
    public List<Student> GetAllStudents(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Student> studenti = _studenti;
        switch (sortCriteria)
        {
            case "Id":
                studenti = _studenti.OrderBy(x => x.Id);
                break;
            case "Ime":
                studenti = _studenti.OrderBy(x => x.Ime);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            studenti = studenti.Reverse();
        }
        // paginacija
        studenti = studenti.Skip((page - 1) * pageSize).Take(pageSize);

        return studenti.ToList();
    }
    public void PonistiOcenu(int idSt, int idOc, int idPr)
    {
        foreach (Student student in _studenti)
        {
            if (student.Id == idSt)
            {
                student.SpisakOcenaa.Remove(idOc);
                student.SpisakNepolozenihIspita.Add(idPr);
            }
        }
        _storage.Save(_studenti);
    }
    public List<Student> GetAllStudentsProfesora(SubjectController subjectController, int idProfesora)
    {
        List<Student> studenti = _studenti;
        List<Student> studenti2 = new List<Student> { };

        for (int i = studenti.Count - 1; i >= 0; i--)
        {
            foreach (int idPredmeta in studenti[i].SpisakNepolozenihIspita)
            {
                Predmet p = subjectController.GetPredmetById(idPredmeta);
                if (p.profesorId == idProfesora && !studenti2.Contains(studenti[i]))
                {
                    studenti2.Add(studenti[i]);
                }
            }
        }


        return studenti2.ToList();
    }
    public List<Student> GetAllStKojiSlusajuObaPredmeta(int id1, int id2)
    {
        List<Student> studenti = _studenti;
        List<Student> studenti2 = new List<Student> { };

        for (int i = studenti.Count - 1; i >= 0; i--)
        {
            if (studenti[i].SpisakNepolozenihIspita.Contains(id1)
                && studenti[i].SpisakNepolozenihIspita.Contains(id2))
            {
                studenti2.Add(studenti[i]);
            }
        }
        return studenti2.ToList();
    }
    public List<Student> GetAllStKojiSlusajuJedanAliNeIDrugiPredmet(int id1, int id2)
    {
        List<Student> studenti = _studenti;
        List<Student> studenti2 = new List<Student> { };

        for (int i = studenti.Count - 1; i >= 0; i--)
        {
            if (studenti[i].SpisakNepolozenihIspita.Contains(id1)
                && !studenti[i].SpisakNepolozenihIspita.Contains(id2))
            {
                studenti2.Add(studenti[i]);
            }
        }
        return studenti2.ToList();
    }

    public void Save()
    {
        _storage.Save(_studenti);
    }


    public void IzracunajProsekeOcena(GradeController gradeController)
    {
        foreach (Student student in _studenti)
        {
            student.ProsecnaOcena = gradeController.GetProsekByStudentId(student.Id);

        }

        _storage.Save(_studenti);
    }
    public Student? GetPoslednjiStudent()
    {
        return _studenti.Last();
    }
}
