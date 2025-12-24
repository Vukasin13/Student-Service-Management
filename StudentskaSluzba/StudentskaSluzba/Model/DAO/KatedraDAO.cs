using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;

namespace StudentskaSluzba.Model.DAO;


public class KatedraDAO
{
    private readonly List<Katedra> _katedra;
    private readonly Storage<Katedra> _storage;

    public KatedraDAO()
    {
        _storage = new Storage<Katedra>("katedra.txt");
        _katedra = _storage.Load();
    }

    private int GenerateId()
    {
        if (_katedra.Count == 0) return 1;
        return _katedra[^1].Id + 1;
    }
    public Katedra AddKatedra(Katedra katedra)
    {
        katedra.Id = GenerateId();
        _katedra.Add(katedra);
        _storage.Save(_katedra);
        return katedra;
    }
    public Katedra? UpdateKatedra(Katedra katedra)
    {
        Katedra? oldKatedra = GetKatedraById(katedra.Id);
        if (oldKatedra is null) return null;

        oldKatedra.sifra = katedra.sifra;
        oldKatedra.naziv = katedra.naziv;
        oldKatedra.sef = katedra.sef;
        oldKatedra.spisakProfesora = katedra.spisakProfesora;

        _storage.Save(_katedra);
        return oldKatedra;
    }
    public void UkloniProfesora(int id)
    {
        foreach (var katedra in _katedra)
        {
            katedra.spisakProfesora.Remove(id);
        }
        _storage.Save(_katedra);
    }
    public Katedra? RemoveKatedra(int id)
    {
        Katedra? katedra = GetKatedraById(id);
        if (katedra == null) return null;

        _katedra.Remove(katedra);
        _storage.Save(_katedra);
        return katedra;
    }

    public Katedra? GetKatedraById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _katedra.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<Katedra> GetAllKatedra()
    {
        return _katedra;
    }
    public List<Katedra> GetAllKatedra(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Katedra> katedra = _katedra;
        switch (sortCriteria)
        {
            case "Id":
                katedra = _katedra.OrderBy(x => x.Id);
                break;
            case "Naziv":
                katedra = _katedra.OrderBy(x => x.naziv);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            katedra = katedra.Reverse();
        }
        // paginacija
        katedra = katedra.Skip((page - 1) * pageSize).Take(pageSize);

        return katedra.ToList();
    }
    public List<int> GetProfessors(int id)
    {
        return _katedra.Find(p => p.Id == id).spisakProfesora;
    }
    public void PostaviSefa(int idProfesora, int idKatedre)
    {
        Katedra? oldKatedra = GetKatedraById(idKatedre);
        if (oldKatedra is null) return;

        oldKatedra.sef = idProfesora;


        _storage.Save(_katedra);
        return;
    }
    public void Save()
    {
        _storage.Save(_katedra);
    }
}
