// modele/Expeditor.cs
namespace ProiectOOP.modele;

public class Expeditor : Utilizator
{
    private string _numarTelefon = string.Empty;
    private string _adresa = string.Empty;

    public string NumarTelefon
    {
        get => _numarTelefon;
        set
        {
            try
            {
                _numarTelefon = (value != null && value.Length >= 10) ? value : throw new ArgumentException("Telefon invalid");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea NumarTelefon: {ex.Message}");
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

    public Expeditor() : base() { }

    public Expeditor(string nume, string parola, string email, string telefon, string adresa)
        : base(nume, parola, email, "Expeditor")
    {
        try
        {
            NumarTelefon = telefon;
            Adresa = adresa;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Expeditorului: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Expeditorului: {ex.Message}");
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
            var meele = comenzi.Where(c => c.IdExpeditor == Id).ToList();
            if (meele.Count == 0)
            {
                Console.WriteLine("Nu ai nicio comandă.");
                return;
            }
            foreach (var c in meele)
            {
                Console.WriteLine($"ID: {c.Id} | Status: {c.Status} | Greutate: {c.Greutate}kg | Pret: {c.Pret:C}");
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
            if (comanda.IdExpeditor != Id)
            {
                throw new InvalidOperationException("Comanda nu iti apartine");
            }
            AnuleazaComanda(comanda);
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

    public Comanda CreazaComanda(string pickup, string livrare, string descriere, decimal greutate, string tip, decimal pret, List<PunctLucru> puncteLucru)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(pickup))
            {
                throw new ArgumentException("Adresa de pickup obligatorie");
            }
            if (string.IsNullOrWhiteSpace(livrare))
            {
                throw new ArgumentException("Adresa de livrare obligatorie");
            }
            if (greutate <= 0)
            {
                throw new ArgumentException("Greutate trebuie sa fie pozitiva");
            }
            if (pret <= 0)
            {
                throw new ArgumentException("Pret trebuie sa fie pozitiv");
            }
            if (puncteLucru == null)
            {
                throw new ArgumentNullException(nameof(puncteLucru), "Lista de puncte de lucru nu poate fi nulă");
            }

            // Validare pickup - trebuie să existe în punctele de lucru active doar dacă serviciul include pickup din zonă
            if (tip.Equals("Pickup", StringComparison.OrdinalIgnoreCase))
            {
                var punctPickup = puncteLucru.FirstOrDefault(p => 
                    p.Adresa.Equals(pickup, StringComparison.OrdinalIgnoreCase) && p.Activ);
                if (punctPickup == null)
                {
                    throw new InvalidOperationException($"❌ Eroare: Adresa de pickup '{pickup}' nu este în niciun punct de lucru activ!");
                }
            }

            // Livrarea acasă nu necesită validare - indiferent de adresa va fi livrată acasă

            var comanda = new Comanda(Id, pickup, livrare, descriere, greutate, tip, pret);
            Console.WriteLine($"✓ Comandă creată cu ID: {comanda.Id}");
            return comanda;
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
            throw;
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"{ex.Message}");
            throw;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea comenzii: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea comenzii: {ex.Message}");
            throw;
        }
    }

    public void AnuleazaComanda(Comanda comanda)
    {
        try
        {
            if (comanda == null)
            {
                throw new ArgumentNullException(nameof(comanda), "Comanda nu poate fi nulă");
            }
            
            if (comanda.Status != StatusComanda.Creata)
            {
                throw new InvalidOperationException($"Doar comenzile în status 'Creata' pot fi anulate! Status curent: {comanda.Status}");
            }

            comanda.Status = StatusComanda.Anulata;
            Console.WriteLine($"✓ Comanda {comanda.Id} anulată.");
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
            Console.WriteLine($"❌ Eroare neașteptată la anularea comenzii: {ex.Message}");
        }
    }

    public void VizeazaIstoric(List<Comanda> comenzi)
    {
        try
        {
            if (comenzi == null)
            {
                throw new ArgumentNullException(nameof(comenzi), "Lista de comenzi nu poate fi nulă");
            }

            Console.WriteLine($"\n=== Istoric Expeditor: {Nume} ===");
            var istoric = comenzi.Where(c => c.IdExpeditor == Id && (c.Status == StatusComanda.Livrata || c.Status == StatusComanda.Anulata)).ToList();
            
            if (istoric.Count == 0)
            {
                Console.WriteLine("Niciun istoric disponibil.");
                return;
            }

            decimal totalVenit = 0;
            foreach (var c in istoric)
            {
                Console.WriteLine($"ID: {c.Id} | Status: {c.Status} | Data: {c.DataLivrare:dd/MM/yyyy} | Pret: {c.Pret:C}");
                if (c.Status == StatusComanda.Livrata)
                    totalVenit += c.Pret;
            }
            Console.WriteLine($"Total venit: {totalVenit:C}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"❌ Eroare la formatare data: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la vizualizarea istoricului: {ex.Message}");
        }
    }
}
