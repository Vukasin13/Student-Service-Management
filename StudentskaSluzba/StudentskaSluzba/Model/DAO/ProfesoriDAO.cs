using StudentskaSluzba.Controller;
using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;
using System.Collections.Generic;

namespace StudentskaSluzba.Model.DAO;

/*
* Klasa koju koristimo za pristup podacima (Data Access Object).
* Ova klasa enkapsulira listu Profesor objekata i pruža metode
* za dodavanje, izmenu, brisanje i pregled Profesor objekata.
* Dodatno ova klasa koristi ProfesorStorage za učitavanje i čuvanje objekata.
*/
public class ProfesoriDAO
{
    private readonly List<Profesor> _profesori;
    private readonly Storage<Profesor> _storage;

    public ProfesoriDAO()
    {
        _storage = new Storage<Profesor>("profesori.txt");
        _profesori = _storage.Load();
    }

    private int GenerateId()
    {
        if (_profesori.Count == 0) return 1;
        return _profesori[^1].Id + 1;
    }
    public Profesor AddProfessor(Profesor profesor)
    {
        profesor.Id = GenerateId();
        _profesori.Add(profesor);
        _storage.Save(_profesori);
        return profesor;
    }
    public Profesor? UpdateProfessor(Profesor profesor)
    {
        Profesor? oldProfesor = GetProfessorById(profesor.Id);
        if (oldProfesor is null) return null;

        oldProfesor.Ime = profesor.Ime;
        oldProfesor.Prezime = profesor.Prezime;
        oldProfesor.BrojLicneKarte = profesor.BrojLicneKarte;
        oldProfesor.Adresa = profesor.Adresa;
        oldProfesor.DatumRodjenja = profesor.DatumRodjenja;
        oldProfesor.KontaktTelefon = profesor.KontaktTelefon;
        oldProfesor.EmailAdresa = profesor.EmailAdresa;
        oldProfesor.Zvanje = profesor.Zvanje;
        oldProfesor.GodineStaza = profesor.GodineStaza;
        oldProfesor.Predmeti = profesor.Predmeti;
        _storage.Save(_profesori);
        return oldProfesor;
    }

    public void DodajPredmet(Profesor prof, int idPredmeta)
    {
        Profesor prof1 = GetProfessorById(prof.Id);

        prof1.Predmeti.Add(idPredmeta);
        _storage.Save(_profesori);
    }


    public Profesor? RemoveProfessor(int id)
    {
        Profesor? profesor = GetProfessorById(id);
        if (profesor == null) return null;

        _profesori.Remove(profesor);
        _storage.Save(_profesori);
        return profesor;
    }
    public void RemoveProfessor(int id, DepartmentController departmentController, SubjectController subjectController)
    {
        Profesor? profesor = GetProfessorById(id);
        if (profesor == null) return;

        _profesori.Remove(profesor);
        _storage.Save(_profesori);

        departmentController.UkloniProfesora(profesor.Id);
        subjectController.UkloniProfesoraTotalno(profesor.Id);
    }

    public Profesor? GetProfessorById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _profesori.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<Profesor> GetAllProfessors()
    {
        return _profesori;
    }
    public List<Profesor> GetAllProfessors(List<int> spisak)
    {
        return _profesori.Where(p => spisak.Contains(p.Id)).ToList();
    }
    public List<Profesor> GetAllProfessors(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Profesor> profesori = _profesori;
        switch (sortCriteria)
        {
            case "Id":
                profesori = _profesori.OrderBy(x => x.Id);
                break;
            case "Ime":
                profesori = _profesori.OrderBy(x => x.Ime);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            profesori = profesori.Reverse();
        }
        // paginacija
        profesori = profesori.Skip((page - 1) * pageSize).Take(pageSize);

        return profesori.ToList();
    }
    public void UkloniPredmet(int idProf, int idPred)
    {
        Profesor prof1 = GetProfessorById(idProf);

        prof1.Predmeti.Remove(idPred);
        _storage.Save(_profesori);
    }
    public void Save()
    {
        _storage.Save(_profesori);
    }

    public List<Profesor> GetProfessorsBySubjectIds(List<int> ids)
    {
        // Pretpostavka: postoji kolekcija svih profesora u bazi/memoriji
        List<Profesor> sviProfesori = _profesori; // metoda koju već imaš
        List<Profesor> filtrirani = new List<Profesor>();
        List<int> idProfesora = new List<int>();

        foreach (var prof in sviProfesori)
        {
            foreach (var pred in prof.Predmeti)
            {
                if (ids.Contains(pred) && !idProfesora.Contains(prof.Id))
                {
                    filtrirani.Add(prof);
                    idProfesora.Add(prof.Id);

                }
            }
        }
        return filtrirani;
    }
    public Profesor? GetPoslednjiProfesor()
    {
        return _profesori.Last();
    }
    public string GetProfessorFullName(int id)
    {
        Profesor? profesor = GetProfessorById(id);
        if (profesor == null)
            return "Nepoznat profesor";

        return $"{profesor.Ime} {profesor.Prezime}";
    }
}
