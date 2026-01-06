// modele/PunctLucru.cs
namespace ProiectOOP.modele;

public class PunctLucru
{
    private static int _nextId = 1;

    private string _nume = string.Empty;
    private string _adresa = string.Empty;

    public int Id { get; internal set; }
    public string Nume
    {
        get => _nume;
        set
        {
            try
            {
                _nume = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Nume obligatoriu") : value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea Nume Punct: {ex.Message}");
                throw;
            }
        }
    }
    public string Adresa
    {
        get => _adresa;
        set
        {
            try
            {
                _adresa = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Adresa obligatorie") : value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea Adresa: {ex.Message}");
                throw;
            }
        }
    }
    public int IdZona { get; set; }
    public string Telefon { get; set; }
    public string TipPunct { get; set; }
    public bool Activ { get; set; }

    public PunctLucru()
    {
        Id = _nextId++;
        _nume = string.Empty;
        _adresa = string.Empty;
        Telefon = string.Empty;
        TipPunct = "Ridicare";
        Activ = true;
    }

    public PunctLucru(string nume, string adresa, int idZona, string telefon, string tipPunct)
    {
        try
        {
            Id = _nextId++;
            Nume = string.IsNullOrWhiteSpace(nume) ? throw new ArgumentException("Nume obligatoriu") : nume;
            Adresa = string.IsNullOrWhiteSpace(adresa) ? throw new ArgumentException("Adresa obligatorie") : adresa;

            if (idZona <= 0)
            {
                throw new ArgumentException("ID zona trebuie sa fie pozitiv");
            }

            IdZona = idZona;
            Telefon = telefon ?? string.Empty;
            TipPunct = string.IsNullOrWhiteSpace(tipPunct) ? "Ridicare" : tipPunct;
            Activ = true;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Punctului de Lucru: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Punctului de Lucru: {ex.Message}");
            throw;
        }
    }

    public override string ToString()
    {
        try
        {
            return $"[ID: {Id}] {Nume} ({TipPunct}) - {Adresa} | Zona: {IdZona} | Telefon: {Telefon} | Status: {(Activ ? "Activ" : "Inactiv")}";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la ToString PunctLucru: {ex.Message}");
            return $"[ID: {Id}] PunctLucru - Data incorecta";
        }
    }
}
