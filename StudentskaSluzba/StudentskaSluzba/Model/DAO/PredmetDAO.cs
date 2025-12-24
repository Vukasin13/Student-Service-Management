using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;
using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace StudentskaSluzba.Model.DAO;


public class PredmetDAO
{
    private readonly List<Predmet> _predmeti;
    private readonly Storage<Predmet> _storage;

    public PredmetDAO()
    {
        _storage = new Storage<Predmet>("predmeti.txt");
        _predmeti = _storage.Load();
    }

    private int GenerateId()
    {
        if (_predmeti.Count == 0) return 1;
        return _predmeti[^1].Id + 1;
    }
    public Predmet AddPredmet(Predmet predmet)
    {
        predmet.Id = GenerateId();
        _predmeti.Add(predmet);
        _storage.Save(_predmeti);
        return predmet;
    }
    public Predmet? UpdatePredmet(Predmet predmet)
    {
        Predmet? oldPredmet = GetPredmetById(predmet.Id);
        if (oldPredmet is null) return null;

        oldPredmet.nazivPredmeta = predmet.nazivPredmeta;
        oldPredmet.sifraPredmeta = predmet.sifraPredmeta;
        oldPredmet.godinaStudija = predmet.godinaStudija;
        oldPredmet.semestar = predmet.semestar;
        oldPredmet.ESPB = predmet.ESPB;


        _storage.Save(_predmeti);
        return oldPredmet;
    }
    public void UpdatePredmet(int idPred, int idStud)
    {
        Predmet p1 = GetPredmetById(idPred);
        p1.spisakPali.Add(idStud);
        _storage.Save(_predmeti);
    }
    public void UpdatePredmetPolozen(int idPred, int idStud)
    {
        Predmet p1 = GetPredmetById(idPred);
        p1.spisakPolozili.Add(idStud);
        _storage.Save(_predmeti);
    }

    public void DodajProfesora(int idPredmeta, int idProfesora)
    {
        Predmet p1 = GetPredmetById(idPredmeta);
        p1.profesorId = idProfesora;
        _storage.Save(_predmeti);
    }

    public Predmet? RemovePredmet(int id)
    {
        Predmet? predmet = GetPredmetById(id);
        if (predmet == null) return null;

        _predmeti.Remove(predmet);
        _storage.Save(_predmeti);
        return predmet;
    }

    public Predmet? GetPredmetById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _predmeti.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<int> GetPredmetiIds(List<int> ids)
    {
        if (ids == null)
            return new List<int> { };

        HashSet<int> idSet = new HashSet<int>(ids); // Brža provera ID-eva
        List<Predmet> pr1 = _predmeti.Where(p => idSet.Contains(p.Id)).ToList();
        List<int> ids1 = new List<int> { };

        foreach (var pred in pr1)
        {
            ids1.Add(pred.Id);
        }
        return ids1;
    }


    public List<Predmet> GetAllPredmete()
    {
        return _predmeti;
    }
    public List<Predmet> GetAllPredmete(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Predmet> predmeti = _predmeti;
        switch (sortCriteria)
        {
            case "Id":
                predmeti = _predmeti.OrderBy(x => x.Id);
                break;
            case "Student":
                predmeti = _predmeti.OrderBy(x => x.nazivPredmeta);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            predmeti = predmeti.Reverse();
        }
        // paginacija
        predmeti = predmeti.Skip((page - 1) * pageSize).Take(pageSize);

        return predmeti.ToList();
    }

    public List<Predmet> GetAllPredmeteProfesora(List<int> ids)
    {


        IEnumerable<Predmet> predmeti = _predmeti.Where(p => ids.Contains(p.Id));

        return predmeti.ToList();
    }
    public List<Predmet> GetAllSlobodnePredmeteKojeProfNePredaje(List<int> ids)
    {


        IEnumerable<Predmet> predmeti = _predmeti.Where(p => !ids.Contains(p.Id) && p.profesorId == 0);

        return predmeti.ToList();
    }

    public void UkloniProfesora(int idPred)
    {
        Predmet p1 = GetPredmetById(idPred);
        p1.profesorId = 0;
        _storage.Save(_predmeti);
    }
    public void UkloniProfesoraTotalno(int idProf)
    {
        foreach (var pred in _predmeti)
        {
            if (pred.profesorId == idProf)
                pred.profesorId = 0;
        }
        _storage.Save(_predmeti);
    }
    public void EditSpiskovi(int idSt, int idPr)
    {
        foreach (var pred in _predmeti)
        {
            if (pred.Id == idPr)
            {
                pred.spisakPolozili.Remove(idSt);
                pred.spisakPali.Add(idSt);
            }
        }
        _storage.Save(_predmeti);
    }
    public List<Predmet> GetPredmeteByIds(List<int> ids)
    {
        if (ids == null)
            return new List<Predmet> { };

        HashSet<int> idSet = new HashSet<int>(ids); // Brža provera ID-eva
        return _predmeti.Where(p => idSet.Contains(p.Id)).ToList();
    }
    public List<Predmet> GetAllPredmeteZaDodavanje(List<int> ids1, List<int> ids2, int StudentovaGodina)
    {
        if (ids1 == null)
            ids1 = new List<int>();
        if (ids2 == null)
            ids2 = new List<int>();

        List<Predmet> predmeti = _predmeti;
        List<Predmet> predmeti2 = new List<Predmet> { };
        List<Predmet> predmeti3 = new List<Predmet> { };

        ids1.AddRange(ids2);

        for (int i = predmeti.Count - 1; i >= 0; i--)
        {
            if (ids1.Contains(predmeti[i].Id))
                continue;
            predmeti2.Add(predmeti[i]);
        }

        foreach (var pred in predmeti2)
        {
            if (StudentovaGodina >= pred.godinaStudija)
                predmeti3.Add(pred);
        }

        return predmeti3.ToList();
    }
    public void Save()
    {
        _storage.Save(_predmeti);
    }

    public void RemoveStudent(int idSt)
    {
        foreach (Predmet predmet in _predmeti)
        {
            predmet.spisakPali.RemoveAll(id => id == idSt);
            predmet.spisakPolozili.RemoveAll(id => id == idSt);
        }
        Save();
    }

    public List<Predmet> GetPredmetiByProfesorId(int profesorId)
    {
        return _predmeti.Where(p => p.profesorId == profesorId).ToList();
    }
    //// metoda samo za testiranje
    //public string getPoslednjiPredmet()
    //{
    //    return _predmeti.Last().ToString();
    //}

    public Predmet? GetPoslednjiPredmet()
    {
        return _predmeti.Last();
    }
}
