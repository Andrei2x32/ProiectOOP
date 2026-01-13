namespace ProiectOOP.modele;

public class RegulaSevicii
{
    private string _tipServicii = string.Empty;
    private decimal _greutateMaxima;
    private decimal _pret;
    private int _zileLivrare;

    public int Id { get; set; }
    
    public string TipServicii
    {
        get => _tipServicii;
        set
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tip serviciu obligatoriu");
                }
                _tipServicii = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea TipServicii: {ex.Message}");
                throw;
            }
        }
    }

    public decimal GreutateMaxima
    {
        get => _greutateMaxima;
        set
        {
            try
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Greutate maxima trebuie pozitiva");
                }
                _greutateMaxima = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea GreutateMaxima: {ex.Message}");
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
                if (value < 0)
                {
                    throw new ArgumentException("Pret nu poate fi negativ");
                }
                _pret = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea Pret: {ex.Message}");
                throw;
            }
        }
    }

    public int ZileLivrare
    {
        get => _zileLivrare;
        set
        {
            try
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Zile livrare trebuie pozitive");
                }
                _zileLivrare = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea ZileLivrare: {ex.Message}");
                throw;
            }
        }
    }

    public RegulaSevicii() { }

    public RegulaSevicii(string tipServicii, decimal greutateMaxima, decimal pret, int zileLibrare)
    {
        try
        {
            TipServicii = tipServicii;
            GreutateMaxima = greutateMaxima;
            Pret = pret;
            ZileLivrare = zileLibrare;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Regulii de Servicii: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Regulii de Servicii: {ex.Message}");
            throw;
        }
    }

    public override string ToString()
    {
        try
        {
            return $"{TipServicii}: {Pret:C} (max {GreutateMaxima}kg, {ZileLivrare} zile)";
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"❌ Eroare la formatare regula: {ex.Message}");
            return $"{TipServicii} - Data incorecta";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la ToString Regula: {ex.Message}");
            return "Regula - Data incorecta";
        }
    }
}