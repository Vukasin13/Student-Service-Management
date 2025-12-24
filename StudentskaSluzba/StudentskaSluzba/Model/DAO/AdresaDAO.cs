using StudentskaSluzba.Model;
using StudentskaSluzba.Storage;

namespace StudentskaSluzba.Model.DAO;

public class AdresaDAO
{
    private readonly List<Adresa> _adresa;
    private readonly Storage<Adresa> _storage;

    public AdresaDAO()
    {
        _storage = new Storage<Adresa>("adresa.txt");
        _adresa = _storage.Load();
    }

    private int GenerateId()
    {
        if (_adresa.Count == 0) return 1;
        return _adresa[^1].Id + 1;
    }

    public int AddAdresa(string str)
    {
        string[] strr = str.Split(',');
        Adresa a1 = new Adresa(strr[0], int.Parse(strr[1]), strr[2], strr[3]);
        return AddAdresa(a1).Id;

    }

    public Adresa AddAdresa(Adresa adresa)
    {
        adresa.Id = GenerateId();
        _adresa.Add(adresa);
        _storage.Save(_adresa);
        return adresa;
    }

    public Adresa? UpdateAdresa(Adresa adresa)
    {
        Adresa? oldAdresa = GetAdresaById(adresa.Id);
        if (oldAdresa is null) return null;

        oldAdresa.ulica = adresa.ulica;
        oldAdresa.broj = adresa.broj;
        oldAdresa.grad = adresa.grad;
        oldAdresa.drzava = adresa.drzava;

        _storage.Save(_adresa);
        return oldAdresa;
    }

    public Adresa? RemoveAdresa(int id)
    {
        Adresa? adresa = GetAdresaById(id);
        if (adresa == null) return null;

        _adresa.Remove(adresa);
        _storage.Save(_adresa);
        return adresa;
    }

    private Adresa? GetAdresaById(int id)
    // upitnik oznacava da se moze vratiti i null vrednost
    {
        return _adresa.Find(p => p.Id == id);
        // lambda izraz, sa leve strane su ulazni parametri,
        // sa desne logicki uslov
    }
    public List<Adresa> GetAllAdresa()
    {
        return _adresa;
    }

    public string GetAdresa(int id)
    {
        return _adresa.Find(p => p.Id == id).ToString();
    }

    public List<Adresa> GetAllAdresa(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Adresa> adresa = _adresa;
        switch (sortCriteria)
        {
            case "Id":
                adresa = _adresa.OrderBy(x => x.Id);
                break;
            case "Ulica":
                adresa = _adresa.OrderBy(x => x.ulica);
                break;
        }
        // promeni redosled ukoliko treba
        if (sortDirection == SortDirection.Descending)
        {
            adresa = adresa.Reverse();
        }
        // paginacija
        adresa = adresa.Skip((page - 1) * pageSize).Take(pageSize);

        return adresa.ToList();
    }
}
