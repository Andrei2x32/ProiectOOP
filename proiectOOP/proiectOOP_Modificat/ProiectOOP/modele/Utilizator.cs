// modele/Utilizator.cs
namespace ProiectOOP.modele;

public abstract class Utilizator
{
    private int _id;
    private string _nume = string.Empty;
    private string _parola = string.Empty;
    private string _email = string.Empty;

    public int Id
    {
        get => _id;
        set
        {
            try
            {
                if (value <= 0)
                {
                    throw new ArgumentException("ID trebuie pozitiv");
                }
                _id = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Eroare la setarea ID: {ex.Message}");
                throw;
            }
        }
    }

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
                Console.WriteLine($"Eroare la setarea Nume: {ex.Message}");
                throw;
            }
        }
    }

    public string Parola
    {
        get => _parola;
        set
        {
            try
            {
                if (value == null || value.Length < 6)
                {
                    throw new ArgumentException("Parola minim 6 caractere");
                }
                _parola = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Eroare la setarea Parola: {ex.Message}");
                throw;
            }
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            try
            {
                if (value == null || !value.Contains("@"))
                {
                    throw new ArgumentException("Email invalid");
                }
                _email = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Eroare la setarea Email: {ex.Message}");
                throw;
            }
        }
    }

    public DateTime DataCreare { get; set; }
    public string Rol { get; set; } = string.Empty;

    protected Utilizator() 
    { 
        Nume = string.Empty;
        Parola = string.Empty;
        Email = string.Empty;
    }

    protected Utilizator(string nume, string parola, string email, string rol)
    {
        try
        {
            Nume = nume;
            Parola = parola;
            Email = email;
            Rol = rol;
            DataCreare = DateTime.Now;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Eroare la inițializarea utilizatorului: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare neașteptată la crearea utilizatorului: {ex.Message}");
            throw;
        }
    }

    public virtual void VizeazaComenzile(List<Comanda> comenzi)
    {
        Console.WriteLine($"\n=== Comenzi pentru {Nume} ({Rol}) ===");
    }

    public abstract void GestioneazaComanda(Comanda comanda);

    public virtual bool Autentificare(string parola)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(parola))
            {
                throw new ArgumentException("Parola nu poate fi goală");
            }
            return Parola == parola;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Eroare la autentificare: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare neașteptată la autentificare: {ex.Message}");
            return false;
        }
    }

    public override string ToString()
    {
        return $"{Rol}: {Nume} ({Email})";
    }
}