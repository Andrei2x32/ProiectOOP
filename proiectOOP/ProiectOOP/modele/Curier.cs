// modele/Curier.cs
namespace ProiectOOP.modele;

public class Curier : Utilizator
{
    private string _numarMasina = string.Empty;
    private decimal _capacitateMaxima;

    public string NumarMasina
    {
        get => _numarMasina;
        set
        {
            try
            {
                _numarMasina = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Numar masina obligatoriu") : value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea NumarMasina: {ex.Message}");
                throw;
            }
        }
    }

    public decimal CapacitateMaxima
    {
        get => _capacitateMaxima;
        set
        {
            try
            {
                _capacitateMaxima = value > 0 ? value : throw new ArgumentException("Capacitate trebuie pozitiva");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea CapacitateMaxima: {ex.Message}");
                throw;
            }
        }
    }

    public Curier() : base() { }

    public Curier(string nume, string parola, string email, string numarMasina, decimal capacitate)
        : base(nume, parola, email, "Curier")
    {
        try
        {
            NumarMasina = numarMasina;
            CapacitateMaxima = capacitate;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Curierului: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Curierului: {ex.Message}");
            throw;
        }
    }

    public override void VizeazaComenzile(List<Comanda> comenzi)
    {
        try
        {
            if (comenzi == null)
            {
                throw new ArgumentNullException(nameof(comenzi), "Lista de comenzi nu poate fi nulă");
            }
            base.VizeazaComenzile(comenzi);
            var ale = comenzi.Where(c => c.IdCurier == Id).ToList();
            if (ale.Count == 0)
            {
                Console.WriteLine("Nicio comandă alocata.");
                return;
            }
            foreach (var c in ale)
            {
                Console.WriteLine($"ID: {c.Id} | Status: {c.Status} | Greutate: {c.Greutate}kg | De la: {c.AdresaPickup} la {c.AdresaLivrare}");
            }
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la vizualizarea comenzilor: {ex.Message}");
        }
    }

    public override void GestioneazaComanda(Comanda comanda)
    {
        try
        {
            if (comanda == null)
            {
                throw new ArgumentNullException(nameof(comanda), "Comanda nu poate fi nulă");
            }
            if (comanda.IdCurier != Id)
            {
                throw new InvalidOperationException("Comanda nu iti apartine");
            }
            MarcareLivrare(comanda);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la gestionarea comenzii: {ex.Message}");
        }
    }

    public void PreiaComanda(Comanda comanda)
    {
        try
        {
            if (comanda == null)
            {
                throw new ArgumentNullException(nameof(comanda), "Comanda nu poate fi nulă");
            }
            if (comanda.IdCurier != Id)
            {
                throw new InvalidOperationException("Comanda nu iti apartine");
            }
            if (comanda.Status != StatusComanda.InPreluare)
            {
                throw new InvalidOperationException($"Comanda trebuie sa fie în status InPreluare, nu {comanda.Status}");
            }
            comanda.Status = StatusComanda.InTranzit;
            Console.WriteLine($"✓ Comanda {comanda.Id} în tranzit!");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la preluarea comenzii: {ex.Message}");
        }
    }

    public void MarcareLivrare(Comanda comanda)
    {
        try
        {
            if (comanda == null)
            {
                throw new ArgumentNullException(nameof(comanda), "Comanda nu poate fi nulă");
            }
            if (comanda.IdCurier != Id)
            {
                throw new InvalidOperationException("Comanda nu iti apartine");
            }
            if (comanda.Status != StatusComanda.InTranzit)
            {
                throw new InvalidOperationException($"Comanda trebuie sa fie în status InTranzit, nu {comanda.Status}");
            }
            comanda.Status = StatusComanda.Livrata;
            comanda.DataLivrare = DateTime.Now;
            Console.WriteLine($"✓ Comanda {comanda.Id} marcata ca livrată!");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la marcarea livrării: {ex.Message}");
        }
    }

    public void CalculeazaIncarcare(List<Comanda> comenzi)
    {
        try
        {
            if (comenzi == null)
            {
                throw new ArgumentNullException(nameof(comenzi), "Lista de comenzi nu poate fi nulă");
            }
            var meleAlocate = comenzi
                .Where(c => c.IdCurier == Id && c.Status != StatusComanda.Livrata && c.Status != StatusComanda.Anulata)
                .ToList();
            
            decimal totalGreutate = meleAlocate.Sum(c => c.Greutate);
            decimal procentaj = (totalGreutate / CapacitateMaxima) * 100;
            
            Console.WriteLine($"\n=== Incarcare Curier {Nume} ===");
            Console.WriteLine($"Greutate transportata: {totalGreutate}kg / {CapacitateMaxima}kg");
            Console.WriteLine($"Procent: {procentaj:F2}%");
            if (procentaj > 100)
            {
                Console.WriteLine("⚠ AVERTISMENT: Capacitate depășită!");
            }
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"❌ Eroare: Capacitate maximă nu poate fi zero - {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la calcularea încărcării: {ex.Message}");
        }
    }
}
