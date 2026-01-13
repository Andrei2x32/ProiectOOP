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
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nume obligatoriu");
                }
                _nume = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($" Eroare la setarea Nume Punct: {ex.Message}");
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
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Adresa obligatorie");
                }
                _adresa = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($" Eroare la setarea Adresa: {ex.Message}");
                throw;
            }
        }
    }
    public int IdZona { get; set; }
    public string TipPunct { get; set; }
    public bool Activ { get; set; }

    public PunctLucru()
    {
        Id = _nextId++;
        _nume = string.Empty;
        _adresa = string.Empty;
        TipPunct = "Ridicare";
        Activ = true;
    }

    public PunctLucru(string nume, string adresa, int idZona, string tipPunct)
    {
        try
        {
            Id = _nextId++;
            Nume = nume;
            Adresa = adresa;

            if (idZona <= 0)
            {
                throw new ArgumentException("ID zona trebuie sa fie pozitiv");
            }

            IdZona = idZona;
            TipPunct = string.IsNullOrWhiteSpace(tipPunct) ? "Ridicare" : tipPunct;
            Activ = true;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($" Eroare la crearea Punctului de Lucru: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la crearea Punctului de Lucru: {ex.Message}");
            throw;
        }
    }

    public override string ToString()
    {
        try
        {
            return $"[ID: {Id}] {Nume} ({TipPunct}) - {Adresa} | Zona: {IdZona} | Status: {(Activ ? "Activ" : "Inactiv")}";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare neașteptată la ToString PunctLucru: {ex.Message}");
            return $"[ID: {Id}] PunctLucru - Data incorecta";
        }
    }
}
