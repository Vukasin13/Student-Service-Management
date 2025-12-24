using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;

namespace StudentskaSluzba.Model.DAO;


public class OceneDAO
{
    private readonly List<Ocena> _ocene;
    private readonly Storage<Ocena> _storage;

    // dao klasu ovde dodati za sve povezane entitete
    // ne kreira se ovde vec se prosledjuje kroz konstruktor

    // ne sme u modelu

    public OceneDAO()
    {
        _storage = new Storage<Ocena>("ocene.txt");
        _ocene = _storage.Load();
    }

    private int GenerateId()
    {
        if (_ocene.Count == 0) return 1;
        return _ocene[^1].Id + 1;
    }
    public int AddOcena(Ocena ocena)
    {
        ocena.Id = GenerateId();
        _ocene.Add(ocena);
        _storage.Save(_ocene);
        return ocena.Id;
    }
    public Ocena? UpdateOcena(Ocena ocena)
    {
        Ocena? oldOcena = GetOcenaById(ocena.Id);
        if (oldOcena is null) return null;

        oldOcena.studentId = ocena.studentId;
        oldOcena.ispit = ocena.ispit;
        oldOcena.predmetId = ocena.predmetId;
        oldOcena.ocena = ocena.ocena;

        _storage.Save(_ocene);
        return oldOcena;
    }

    public Ocena? RemoveOcena(int id)
    {
        Ocena? ocena = GetOcenaById(id);
        if (ocena == null) return null;

        _ocene.Remove(ocena);
        _storage.Save(_ocene);
        return ocena;
    }

    public Ocena? GetOcenaById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _ocene.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<Ocena> GetAllOcene()
    {
        return _ocene;
    }
    public List<Ocena> GetAllOcene(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Ocena> ocene = _ocene;
        switch (sortCriteria)
        {
            case "Id":
                ocene = _ocene.OrderBy(x => x.Id);
                break;
            case "Student":
                ocene = _ocene.OrderBy(x => x.studentId);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            ocene = ocene.Reverse();
        }
        // paginacija
        ocene = ocene.Skip((page - 1) * pageSize).Take(pageSize);

        return ocene.ToList();
    }

    public List<Ocena> GetAllOceneByStudentId(int studentId)
    {
        IEnumerable<Ocena> ocene = _ocene.Where(o => o.studentId == studentId);
        return ocene.ToList();
    }

    public double GetProsekByStudentId(int id)
    {
        double sum = 0;
        int brojac = 0;
        foreach (Ocena ocena in _ocene)
        {
            if (ocena.studentId == id)
            {
                sum += ocena.ocena;
                brojac++;
            }
        }
        if (sum > 0)
        {
            return sum / brojac;
        }
        return 0;
    }

    public void Save()
    {
        _storage.Save(_ocene);
    }

    public void RemoveStudent(int idSt)
    {
        _ocene.RemoveAll(ocena => ocena.studentId == idSt);
        Save();
    }

}
