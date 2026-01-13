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
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Numar masina obligatoriu");
                }
                _numarMasina = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Eroare la setarea NumarMasina: {ex.Message}");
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
                if (value <= 0)
                {
                    throw new ArgumentException("Capacitate trebuie pozitiva");
                }
                _capacitateMaxima = value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Eroare la setarea CapacitateMaxima: {ex.Message}");
                throw;
            }
        }
    }

    public Curier() { }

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
            Console.WriteLine($" Eroare la crearea Curierului: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la crearea Curierului: {ex.Message}");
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

            var ale = new List<Comanda>();
            
            foreach (var c in comenzi)
            {
                if (c.IdCurier == this.Id) 
                {
                    ale.Add(c);
                }
            }

            if (ale.Count == 0)
            {
                Console.WriteLine("Nu ai nicio comandă atribuită.");
                return;
            }

            foreach (var c in ale)
            {
                Console.WriteLine($"ID: {c.Id} | Status: {c.Status} | Greutate: {c.Greutate}kg");
                Console.WriteLine($"   📦 Pickup: {c.AdresaPickup}");
                Console.WriteLine($"   🏠 Livrare: {c.AdresaLivrare}");
                
                // Verifică dacă este comandă cu pickup la punct de lucru
                if (c.TipServicii.Equals("Pickup", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"   ⚠️  Coletul trebuie lăsat la punct de pickup: {c.AdresaPickup}");
                }
                Console.WriteLine();
            }
            
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la vizualizarea comenzilor: {ex.Message}");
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
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la gestionarea comenzii: {ex.Message}");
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
            Console.WriteLine($" Comanda {comanda.Id} în tranzit!");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la preluarea comenzii: {ex.Message}");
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
            Console.WriteLine($" Comanda {comanda.Id} marcata ca livrată!");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la marcarea livrării: {ex.Message}");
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
                Console.WriteLine("AVERTISMENT: Capacitate depășită!");
            }
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($" Eroare: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($" Eroare: Capacitate maximă nu poate fi zero - {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Eroare neașteptată la calcularea încărcării: {ex.Message}");
        }
    }
}
