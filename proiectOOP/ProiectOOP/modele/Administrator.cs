// modele/Administrator.cs
namespace ProiectOOP.modele;

public class Administrator : Utilizator
{
    private string _departament = string.Empty;

    public string Departament
    {
        get => _departament;
        set
        {
            try
            {
                _departament = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Departament obligatoriu") : value;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Eroare la setarea Departament: {ex.Message}");
                throw;
            }
        }
    }

    public Administrator() : base() { }

    public Administrator(string nume, string parola, string email, string departament)
        : base(nume, parola, email, "Administrator")
    {
        try
        {
            Departament = departament;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare la crearea Administratorului: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la crearea Administratorului: {ex.Message}");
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
            if (comenzi.Count == 0)
            {
                Console.WriteLine("Nicio comandă în sistem.");
                return;
            }
            foreach (var comanda in comenzi)
            {
                Console.WriteLine($"ID: {comanda.Id} | Expeditor: {comanda.IdExpeditor} | Status: {comanda.Status} | Curier: {comanda.IdCurier}");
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
            Console.WriteLine($"[ADMIN] Gestionare comanda {comanda.Id}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la gestionarea comenzii: {ex.Message}");
        }
    }

    public void SchimbaStatus(Comanda comanda, StatusComanda nouStatus)
    {
        try
        {
            if (comanda == null)
            {
                throw new ArgumentNullException(nameof(comanda), "Comanda nu poate fi nulă");
            }
            comanda.Status = nouStatus;
            if (nouStatus == StatusComanda.Livrata)
                comanda.DataLivrare = DateTime.Now;
            Console.WriteLine($"✓ Status comanda {comanda.Id} -> {nouStatus}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la schimbarea statusului: {ex.Message}");
        }
    }

    public void AtribuieCurier(Comanda comanda, int idCurier)
    {
        try
        {
            if (comanda == null)
            {
                throw new ArgumentNullException(nameof(comanda), "Comanda nu poate fi nulă");
            }
            if (idCurier <= 0)
            {
                throw new ArgumentException("ID curier trebuie să fie pozitiv");
            }
            
            if (comanda.Status == StatusComanda.Anulata)
            {
                throw new InvalidOperationException("Nu poți atribui o comandă anulată!");
            }
            
            if (comanda.Status == StatusComanda.Livrata)
            {
                throw new InvalidOperationException("Nu poți atribui o comandă deja livrată!");
            }

            if (comanda.Status != StatusComanda.Creata)
            {
                throw new InvalidOperationException($"Comanda trebuie să fie în status 'Creata', nu în '{comanda.Status}'!");
            }
            
            comanda.IdCurier = idCurier;
            SchimbaStatus(comanda, StatusComanda.InPreluare);
            Console.WriteLine($"✓ Comanda {comanda.Id} atribuită curierului {idCurier}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la atribuirea curierului: {ex.Message}");
        }
    }

    public void DefinesteRegula(List<RegulaSevicii> reguli, string tip, decimal greutate, decimal pret, int zile)
    {
        try
        {
            if (reguli == null)
            {
                throw new ArgumentNullException(nameof(reguli), "Lista de reguli nu poate fi nulă");
            }
            if (string.IsNullOrWhiteSpace(tip))
            {
                throw new ArgumentException("Tip serviciu obligatoriu");
            }
            if (greutate <= 0 || pret <= 0 || zile <= 0)
            {
                throw new ArgumentException("Greutate, pret și zile trebuie să fie pozitive");
            }

            if (reguli.Any(r => r.TipServicii == tip))
            {
                Console.WriteLine("⚠ Regula pentru acest serviciu există deja!");
                return;
            }

            reguli.Add(new RegulaSevicii(tip, greutate, pret, zile));
            Console.WriteLine($"✓ Regulă adăugată: {tip}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la definirea regulei: {ex.Message}");
        }
    }

    public decimal CalculeazaRaport(List<Comanda> comenzi)
    {
        try
        {
            if (comenzi == null)
            {
                throw new ArgumentNullException(nameof(comenzi), "Lista de comenzi nu poate fi nulă");
            }
            decimal total = (decimal)comenzi.Where(c => c.Status == StatusComanda.Livrata).Sum(c => c.Pret);
            Console.WriteLine($"\n=== RAPORT ADMINISTRATOR ===");
            Console.WriteLine($"Total venituri: {total:C}");
            Console.WriteLine($"Comenzi livrate: {comenzi.Count(c => c.Status == StatusComanda.Livrata)}");
            return total;
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
            return 0;
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"❌ Eroare de overflow la calcularea raportului: {ex.Message}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la calcularea raportului: {ex.Message}");
            return 0;
        }
    }

    // ===== GESTIONARE ZONE =====
    public void DefinesteZona(List<Zona> zone, string nume, string descriere)
    {
        try
        {
            if (zone == null)
            {
                throw new ArgumentNullException(nameof(zone), "Lista de zone nu poate fi nulă");
            }
            if (string.IsNullOrWhiteSpace(nume))
            {
                throw new ArgumentException("Nume zona obligatoriu");
            }
            
            if (zone.Any(z => z.Nume.Equals(nume, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("⚠ O zonă cu acest nume există deja!");
                return;
            }

            zone.Add(new Zona(nume, descriere));
            Console.WriteLine($"✓ Zonă adăugată: {nume}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la definirea zonei: {ex.Message}");
        }
    }

    public void VizeazaZone(List<Zona> zone)
    {
        try
        {
            if (zone == null)
            {
                throw new ArgumentNullException(nameof(zone), "Lista de zone nu poate fi nulă");
            }
            Console.WriteLine("\n=== ZONE DISPONIBILE ===");
            if (zone.Count == 0)
            {
                Console.WriteLine("Nicio zonă definită.");
                return;
            }
            foreach (var zona in zone)
            {
                Console.WriteLine(zona.ToString());
            }
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la vizualizarea zonelor: {ex.Message}");
        }
    }

    public void ModificaStatusZona(List<Zona> zone, int idZona, bool activa)
    {
        try
        {
            if (zone == null)
            {
                throw new ArgumentNullException(nameof(zone), "Lista de zone nu poate fi nulă");
            }
            if (idZona <= 0)
            {
                throw new ArgumentException("ID zona trebuie să fie pozitiv");
            }
            var zona = zone.FirstOrDefault(z => z.Id == idZona);
            if (zona == null)
            {
                throw new KeyNotFoundException($"Zona cu ID {idZona} nu există!");
            }

            zona.Activa = activa;
            Console.WriteLine($"✓ Status zonă {zona.Nume} -> {(activa ? "Activa" : "Inactiva")}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la modificarea statusului zonei: {ex.Message}");
        }
    }

    public void StergeZona(List<Zona> zone, int idZona)
    {
        try
        {
            if (zone == null)
            {
                throw new ArgumentNullException(nameof(zone), "Lista de zone nu poate fi nulă");
            }
            if (idZona <= 0)
            {
                throw new ArgumentException("ID zona trebuie să fie pozitiv");
            }
            var zona = zone.FirstOrDefault(z => z.Id == idZona);
            if (zona == null)
            {
                throw new KeyNotFoundException($"Zona cu ID {idZona} nu există!");
            }

            zone.Remove(zona);
            Console.WriteLine($"✓ Zonă ștearsă: {zona.Nume}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la ștergerea zonei: {ex.Message}");
        }
    }

    // ===== GESTIONARE PUNCTE DE LUCRU =====
    public void DefinestePunctLucru(List<PunctLucru> puncte, string nume, string adresa, int idZona, string telefon, string tip)
    {
        try
        {
            if (puncte == null)
            {
                throw new ArgumentNullException(nameof(puncte), "Lista de puncte nu poate fi nulă");
            }
            if (string.IsNullOrWhiteSpace(nume))
            {
                throw new ArgumentException("Nume punct obligatoriu");
            }
            if (string.IsNullOrWhiteSpace(adresa))
            {
                throw new ArgumentException("Adresa obligatorie");
            }
            if (idZona <= 0)
            {
                throw new ArgumentException("ID zona trebuie să fie pozitiv");
            }
            
            if (puncte.Any(p => p.Nume.Equals(nume, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("⚠ Un punct cu acest nume există deja!");
                return;
            }

            puncte.Add(new PunctLucru(nume, adresa, idZona, telefon, tip));
            Console.WriteLine($"✓ Punct de lucru adăugat: {nume}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la definirea punctului de lucru: {ex.Message}");
        }
    }

    public void VizeazaPuncteLucru(List<PunctLucru> puncte)
    {
        try
        {
            if (puncte == null)
            {
                throw new ArgumentNullException(nameof(puncte), "Lista de puncte nu poate fi nulă");
            }
            Console.WriteLine("\n=== PUNCTE DE LUCRU ===");
            if (puncte.Count == 0)
            {
                Console.WriteLine("Niciun punct de lucru definit.");
                return;
            }
            foreach (var punct in puncte)
            {
                Console.WriteLine(punct.ToString());
            }
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la vizualizarea punctelor de lucru: {ex.Message}");
        }
    }

    public void VizeazaPuncteLucruPerZona(List<PunctLucru> puncte, int idZona)
    {
        try
        {
            if (puncte == null)
            {
                throw new ArgumentNullException(nameof(puncte), "Lista de puncte nu poate fi nulă");
            }
            if (idZona <= 0)
            {
                throw new ArgumentException("ID zona trebuie să fie pozitiv");
            }
            var punctePerZona = puncte.Where(p => p.IdZona == idZona).ToList();
            Console.WriteLine($"\n=== PUNCTE DE LUCRU - ZONA {idZona} ===");
            if (punctePerZona.Count == 0)
            {
                Console.WriteLine("Niciun punct de lucru în această zonă.");
                return;
            }
            foreach (var punct in punctePerZona)
            {
                Console.WriteLine(punct.ToString());
            }
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la vizualizarea punctelor pe zonă: {ex.Message}");
        }
    }

    public void ModificaStatusPunct(List<PunctLucru> puncte, int idPunct, bool activ)
    {
        try
        {
            if (puncte == null)
            {
                throw new ArgumentNullException(nameof(puncte), "Lista de puncte nu poate fi nulă");
            }
            if (idPunct <= 0)
            {
                throw new ArgumentException("ID punct trebuie să fie pozitiv");
            }
            var punct = puncte.FirstOrDefault(p => p.Id == idPunct);
            if (punct == null)
            {
                throw new KeyNotFoundException($"Punct cu ID {idPunct} nu există!");
            }

            punct.Activ = activ;
            Console.WriteLine($"✓ Status punct {punct.Nume} -> {(activ ? "Activ" : "Inactiv")}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la modificarea statusului punctului: {ex.Message}");
        }
    }

    public void StergePunctLucru(List<PunctLucru> puncte, int idPunct)
    {
        try
        {
            if (puncte == null)
            {
                throw new ArgumentNullException(nameof(puncte), "Lista de puncte nu poate fi nulă");
            }
            if (idPunct <= 0)
            {
                throw new ArgumentException("ID punct trebuie să fie pozitiv");
            }
            var punct = puncte.FirstOrDefault(p => p.Id == idPunct);
            if (punct == null)
            {
                throw new KeyNotFoundException($"Punct cu ID {idPunct} nu există!");
            }

            puncte.Remove(punct);
            Console.WriteLine($"✓ Punct de lucru șters: {punct.Nume}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la ștergerea punctului de lucru: {ex.Message}");
        }
    }
}
