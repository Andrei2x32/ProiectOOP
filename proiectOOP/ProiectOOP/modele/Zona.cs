// modele/Zona.cs
namespace ProiectOOP.modele;

public class Zona
{
    private static int _nextId = 1;
    private string _nume = string.Empty;
    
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
                Console.WriteLine($"❌ Eroare la setarea Nume Zona: {ex.Message}");
                throw;
            }
        }
    }
    public string Descriere { get; set; }
    public bool Activa { get; set; }

    public Zona()
    {
        Id = _nextId++;
        _nume = string.Empty;
        Descriere = string.Empty;
        Activa = true;
    }

    public Zona(string nume, string descriere)
    {
        try
        {
            Id = _nextId++;
            Nume = string.IsNullOrWhiteSpace(nume) ? throw new ArgumentException("Nume obligatoriu") : nume;
            Descriere = descriere ?? string.Empty;
            Activa = true;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Zonei: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Zonei: {ex.Message}");
            throw;
        }
    }

    public override string ToString()
    {
        try
        {
            return $"[ID: {Id}] {Nume} - {Descriere} - Status: {(Activa ? "Activa" : "Inactiva")}";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la ToString Zona: {ex.Message}");
            return $"[ID: {Id}] Zona - Data incorecta";
        }
    }
}
