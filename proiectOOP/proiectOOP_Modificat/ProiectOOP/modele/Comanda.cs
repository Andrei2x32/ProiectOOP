// modele/Comanda.cs
namespace ProiectOOP.modele;

public class Comanda
{
    private int _id;
    private decimal _greutate;
    private decimal _pret;

    public int Id
    {
        get => _id;
        set
        {
            try
            {
                _id = value > 0 ? value : throw new ArgumentException("ID trebuie pozitiv");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea ID Comanda: {ex.Message}");
                throw;
            }
        }
    }

    public int IdExpeditor { get; set; }
    public int? IdCurier { get; set; }

    public string AdresaPickup { get; set; } = string.Empty;
    public string AdresaLivrare { get; set; } = string.Empty;
    public string DescrierColet { get; set; } = string.Empty;

    public decimal Greutate
    {
        get => _greutate;
        set
        {
            try
            {
                _greutate = value > 0 ? value : throw new ArgumentException("Greutate trebuie pozitiva");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea Greutate: {ex.Message}");
                throw;
            }
        }
    }

    public decimal Pret
    {
        get => _pret;
        set
        {
            try
            {
                _pret = value >= 0 ? value : throw new ArgumentException("Pret nu poate fi negativ");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea Pret: {ex.Message}");
                throw;
            }
        }
    }

    public string TipServicii { get; set; } = string.Empty;
    public StatusComanda Status { get; set; }
    public DateTime DataCreare { get; set; }
    public DateTime? DataLivrare { get; set; }

    public Comanda() { }

    public Comanda(int idExpeditor, string pickup, string livrare, string descriere, decimal greutate, string tip, decimal pret)
    {
        try
        {
            IdExpeditor = idExpeditor;
            AdresaPickup = pickup ?? string.Empty;
            AdresaLivrare = livrare ?? string.Empty;
            DescrierColet = descriere ?? string.Empty;
            Greutate = greutate;
            TipServicii = tip ?? string.Empty;
            Pret = pret;
            Status = StatusComanda.Creata;
            DataCreare = DateTime.Now;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Comenzii: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Comenzii: {ex.Message}");
            throw;
        }
    }

    public override string ToString()
    {
        try
        {
            return $"Comanda {Id}: {AdresaPickup} -> {AdresaLivrare} ({Greutate}kg) - {Pret:C}";
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"❌ Eroare la formatare Comanda: {ex.Message}");
            return $"Comanda {Id}: Date incorecte";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la ToString Comanda: {ex.Message}");
            return "Comanda - Data incorecta";
        }
    }
}
