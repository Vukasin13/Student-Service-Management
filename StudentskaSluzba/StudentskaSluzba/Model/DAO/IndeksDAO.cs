using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;

namespace StudentskaSluzba.Model.DAO;


class IndeksDAO
{
    private readonly List<Indeks> _indeks;
    private readonly Storage<Indeks> _storage;

    public IndeksDAO()
    {
        _storage = new Storage<Indeks>("indeks.txt");
        _indeks = _storage.Load();
    }

    private int GenerateId()
    {
        if (_indeks.Count == 0) return 1;
        return _indeks[^1].Id + 1;
    }
    public Indeks AddIndeks(Indeks indeks)
    {
        indeks.Id = GenerateId();
        _indeks.Add(indeks);
        _storage.Save(_indeks);
        return indeks;
    }
    public Indeks? UpdateIndeks(Indeks indeks)
    {
        Indeks? oldIndeks = GetIndeksById(indeks.Id);
        if (oldIndeks is null) return null;

        oldIndeks.oznaka = indeks.oznaka;
        oldIndeks.brojUpisa = indeks.brojUpisa;
        oldIndeks.godinaUpisa = indeks.godinaUpisa;

        _storage.Save(_indeks);
        return oldIndeks;
    }

    public Indeks? RemoveIndeks(int id)
    {
        Indeks? indeks = GetIndeksById(id);
        if (indeks == null) return null;

        _indeks.Remove(indeks);
        _storage.Save(_indeks);
        return indeks;
    }

    private Indeks? GetIndeksById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _indeks.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<Indeks> GetAllIndeks()
    {
        return _indeks;
    }
    public List<Indeks> GetAllIndeks(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Indeks> indeks = _indeks;
        switch (sortCriteria)
        {
            case "Id":
                indeks = _indeks.OrderBy(x => x.Id);
                break;
            case "Indeks":
                indeks = _indeks.OrderBy(x => x.oznaka);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            indeks = indeks.Reverse();
        }
        // paginacija
        indeks = indeks.Skip((page - 1) * pageSize).Take(pageSize);

        return indeks.ToList();
    }
}
