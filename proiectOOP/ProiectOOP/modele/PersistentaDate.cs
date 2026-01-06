// modele/PersistentaDate.cs
using System.Text.Json;

namespace ProiectOOP.modele;

public class PersistentaDate
{
    private const string DATA_FOLDER = "date_salvate";
    private const string UTILIZATORI_FILE = "utilizatori.json";
    private const string COMENZI_FILE = "comenzi.json";
    private const string REGULI_FILE = "reguli.json";
    private const string ZONE_FILE = "zone.json";
    private const string PUNCTE_FILE = "puncte_lucru.json";

    public PersistentaDate()
    {
        if (!Directory.Exists(DATA_FOLDER))
        {
            Directory.CreateDirectory(DATA_FOLDER);
        }
    }

    // ===== SALVARE DATE =====
    public void SalveazaUtilizatori(List<Utilizator> utilizatori)
    {
        try
        {
            var data = utilizatori.Select(u => new
            {
                u.Id,
                u.Nume,
                u.Parola,
                u.Email,
                u.Rol,
                Departament = (u is Administrator admin) ? admin.Departament : null,
                NumarTelefon = (u is Expeditor exp) ? exp.NumarTelefon : ((u is Curier cur) ? cur.NumarMasina : null),
                Adresa = (u is Expeditor exp2) ? exp2.Adresa : null,
                CapacitateMaxima = (u is Curier cur2) ? cur2.CapacitateMaxima : (decimal?)null
            }).ToList();

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(DATA_FOLDER, UTILIZATORI_FILE), json);
            Console.WriteLine("✓ Utilizatori salvati cu succes!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la salvarea utilizatorilor: {ex.Message}");
        }
    }

    public void SalveazaComenzi(List<Comanda> comenzi)
    {
        try
        {
            var data = comenzi.Select(c => new
            {
                c.Id,
                c.IdExpeditor,
                c.IdCurier,
                c.AdresaPickup,
                c.AdresaLivrare,
                c.DescrierColet,
                c.Greutate,
                c.TipServicii,
                c.Pret,
                c.Status,
                c.DataCreare,
                c.DataLivrare
            }).ToList();

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(DATA_FOLDER, COMENZI_FILE), json);
            Console.WriteLine("✓ Comenzi salvate cu succes!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la salvarea comenzilor: {ex.Message}");
        }
    }

    public void SalveazaReguli(List<RegulaSevicii> reguli)
    {
        try
        {
            var data = reguli.Select(r => new
            {
                r.TipServicii,
                r.GreutateMaxima,
                r.Pret,
                r.ZileLivrare
            }).ToList();

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(DATA_FOLDER, REGULI_FILE), json);
            Console.WriteLine("✓ Reguli salvate cu succes!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la salvarea regulilor: {ex.Message}");
        }
    }

    public void SalveazaZone(List<Zona> zone)
    {
        try
        {
            var data = zone.Select(z => new
            {
                z.Id,
                z.Nume,
                z.Descriere,
                z.Activa
            }).ToList();

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(DATA_FOLDER, ZONE_FILE), json);
            Console.WriteLine("✓ Zone salvate cu succes!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la salvarea zonelor: {ex.Message}");
        }
    }

    public void SalveazaPuncteLucru(List<PunctLucru> puncte)
    {
        try
        {
            var data = puncte.Select(p => new
            {
                p.Id,
                p.Nume,
                p.Adresa,
                p.IdZona,
                p.Telefon,
                p.TipPunct,
                p.Activ
            }).ToList();

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(DATA_FOLDER, PUNCTE_FILE), json);
            Console.WriteLine("✓ Puncte de lucru salvate cu succes!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la salvarea punctelor de lucru: {ex.Message}");
        }
    }

    public void SalveazaToteDate(List<Utilizator> utilizatori, List<Comanda> comenzi, 
                                 List<RegulaSevicii> reguli, List<Zona> zone, 
                                 List<PunctLucru> puncte)
    {
        Console.WriteLine("\n=== SALVARE DATE ===");
        SalveazaUtilizatori(utilizatori);
        SalveazaComenzi(comenzi);
        SalveazaReguli(reguli);
        SalveazaZone(zone);
        SalveazaPuncteLucru(puncte);
        Console.WriteLine("\n✓ TOATE DATELE SALVATE CU SUCCES!");
    }

    // ===== INCĂRCARE DATE =====
    public List<Utilizator> IncarcaUtilizatori()
    {
        try
        {
            string filePath = Path.Combine(DATA_FOLDER, UTILIZATORI_FILE);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("⚠ Fișierul de utilizatori nu există.");
                return new List<Utilizator>();
            }

            string json = File.ReadAllText(filePath);
            using JsonDocument doc = JsonDocument.Parse(json);
            
            List<Utilizator> utilizatori = new();
            int nextId = 1;

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                string rol = element.GetProperty("Rol").GetString() ?? "";
                string nume = element.GetProperty("Nume").GetString() ?? "";
                string parola = element.GetProperty("Parola").GetString() ?? "";
                string email = element.GetProperty("Email").GetString() ?? "";
                int id = element.GetProperty("Id").GetInt32();
                nextId = Math.Max(nextId, id + 1);

                Utilizator? utilizator = rol switch
                {
                    "Administrator" => new Administrator(
                        nume, parola, email,
                        element.GetProperty("Departament").GetString() ?? ""
                    ),
                    "Expeditor" => new Expeditor(
                        nume, parola, email,
                        element.GetProperty("NumarTelefon").GetString() ?? "",
                        element.GetProperty("Adresa").GetString() ?? ""
                    ),
                    "Curier" => new Curier(
                        nume, parola, email,
                        element.GetProperty("NumarTelefon").GetString() ?? "",
                        element.GetProperty("CapacitateMaxima").GetDecimal()
                    ),
                    _ => null
                };

                if (utilizator != null)
                {
                    utilizator.Id = id;
                    utilizatori.Add(utilizator);
                }
            }

            Console.WriteLine($"✓ {utilizatori.Count} utilizatori încărcați!");
            return utilizatori;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la încărcarea utilizatorilor: {ex.Message}");
            return new List<Utilizator>();
        }
    }

    public List<Comanda> IncarcaComenzi()
    {
        try
        {
            string filePath = Path.Combine(DATA_FOLDER, COMENZI_FILE);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("⚠ Fișierul de comenzi nu există.");
                return new List<Comanda>();
            }

            string json = File.ReadAllText(filePath);
            using JsonDocument doc = JsonDocument.Parse(json);
            
            List<Comanda> comenzi = new();

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                var comanda = new Comanda(
                    element.GetProperty("IdExpeditor").GetInt32(),
                    element.GetProperty("AdresaPickup").GetString() ?? "",
                    element.GetProperty("AdresaLivrare").GetString() ?? "",
                    element.GetProperty("DescrierColet").GetString() ?? "",
                    element.GetProperty("Greutate").GetDecimal(),
                    element.GetProperty("TipServicii").GetString() ?? "",
                    element.GetProperty("Pret").GetDecimal()
                )
                {
                    Id = element.GetProperty("Id").GetInt32(),
                    Status = (StatusComanda)element.GetProperty("Status").GetInt32(),
                    DataCreare = DateTime.Parse(element.GetProperty("DataCreare").GetString() ?? DateTime.Now.ToString())
                };

                if (element.TryGetProperty("IdCurier", out var idCurier) && idCurier.ValueKind != System.Text.Json.JsonValueKind.Null)
                {
                    comanda.IdCurier = idCurier.GetInt32();
                }

                if (element.TryGetProperty("DataLivrare", out var dataLivrare) && dataLivrare.ValueKind != System.Text.Json.JsonValueKind.Null)
                {
                    comanda.DataLivrare = DateTime.Parse(dataLivrare.GetString() ?? "");
                }

                comenzi.Add(comanda);
            }

            Console.WriteLine($"✓ {comenzi.Count} comenzi încărcate!");
            return comenzi;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la încărcarea comenzilor: {ex.Message}");
            return new List<Comanda>();
        }
    }

    public List<RegulaSevicii> IncarcaReguli()
    {
        try
        {
            string filePath = Path.Combine(DATA_FOLDER, REGULI_FILE);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("⚠ Fișierul de reguli nu există.");
                return new List<RegulaSevicii>();
            }

            string json = File.ReadAllText(filePath);
            using JsonDocument doc = JsonDocument.Parse(json);
            
            List<RegulaSevicii> reguli = new();

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                reguli.Add(new RegulaSevicii(
                    element.GetProperty("TipServicii").GetString() ?? "",
                    element.GetProperty("GreutateMaxima").GetDecimal(),
                    element.GetProperty("Pret").GetDecimal(),
                    element.GetProperty("ZileLivrare").GetInt32()
                ));
            }

            Console.WriteLine($"✓ {reguli.Count} reguli încărcate!");
            return reguli;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la încărcarea regulilor: {ex.Message}");
            return new List<RegulaSevicii>();
        }
    }

    public List<Zona> IncarcaZone()
    {
        try
        {
            string filePath = Path.Combine(DATA_FOLDER, ZONE_FILE);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("⚠ Fișierul de zone nu există.");
                return new List<Zona>();
            }

            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("⚠ Fișierul de zone este gol.");
                return new List<Zona>();
            }

            using JsonDocument doc = JsonDocument.Parse(json);
            
            List<Zona> zone = new();
            int maxId = 0;

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                try
                {
                    // Validare câmpuri obligatorii
                    if (!element.TryGetProperty("Nume", out var numeElem) || 
                        string.IsNullOrWhiteSpace(numeElem.GetString()))
                    {
                        Console.WriteLine("⚠ Zonă skipped: lipsă nume");
                        continue;
                    }

                    string nume = numeElem.GetString() ?? "";
                    string descriere = element.TryGetProperty("Descriere", out var descElem) 
                        ? descElem.GetString() ?? "" 
                        : "";
                    bool activa = element.TryGetProperty("Activa", out var activElem) 
                        ? activElem.GetBoolean() 
                        : true;
                    int id = element.TryGetProperty("Id", out var idElem) && idElem.ValueKind != System.Text.Json.JsonValueKind.Null
                        ? idElem.GetInt32()
                        : 0;

                    maxId = Math.Max(maxId, id);

                    var zona = new Zona(nume, descriere) { Activa = activa };
                    
                    // Restaurează ID-ul dacă e valid
                    if (id > 0)
                    {
                        zona.Id = id;
                    }
                    
                    zone.Add(zona);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠ Eroare la parsarea unei zone: {ex.Message}");
                    continue;
                }
            }

            // Actualizează next ID static dacă e necesar
            if (maxId > 0)
            {
                // Reflecție pentru a seta ID-ul static
                var field = typeof(Zona).GetField("_nextId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (field != null)
                {
                    field.SetValue(null, maxId + 1);
                }
            }

            Console.WriteLine($"✓ {zone.Count} zone încărcate!");
            return zone;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"❌ Eroare JSON la încărcarea zonelor: {ex.Message}");
            return new List<Zona>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la încărcarea zonelor: {ex.Message}");
            return new List<Zona>();
        }
    }

    public List<PunctLucru> IncarcaPuncteLucru()
    {
        try
        {
            string filePath = Path.Combine(DATA_FOLDER, PUNCTE_FILE);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("⚠ Fișierul de puncte de lucru nu există.");
                return new List<PunctLucru>();
            }

            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("⚠ Fișierul de puncte de lucru este gol.");
                return new List<PunctLucru>();
            }

            using JsonDocument doc = JsonDocument.Parse(json);
            
            List<PunctLucru> puncte = new();
            int maxId = 0;

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                try
                {
                    // Validare câmpuri obligatorii
                    if (!element.TryGetProperty("Nume", out var numeElem) || 
                        string.IsNullOrWhiteSpace(numeElem.GetString()))
                    {
                        Console.WriteLine("⚠ Punct skipped: lipsă nume");
                        continue;
                    }

                    if (!element.TryGetProperty("Adresa", out var adresaElem) || 
                        string.IsNullOrWhiteSpace(adresaElem.GetString()))
                    {
                        Console.WriteLine("⚠ Punct skipped: lipsă adresă");
                        continue;
                    }

                    if (!element.TryGetProperty("IdZona", out var idZonaElem) || 
                        idZonaElem.ValueKind == System.Text.Json.JsonValueKind.Null)
                    {
                        Console.WriteLine("⚠ Punct skipped: lipsă IdZona");
                        continue;
                    }

                    string nume = numeElem.GetString() ?? "";
                    string adresa = adresaElem.GetString() ?? "";
                    int idZona = idZonaElem.GetInt32();
                    string telefon = element.TryGetProperty("Telefon", out var telefElem) 
                        ? telefElem.GetString() ?? "" 
                        : "";
                    string tipPunct = element.TryGetProperty("TipPunct", out var tipElem) 
                        ? tipElem.GetString() ?? "Ridicare" 
                        : "Ridicare";
                    bool activ = element.TryGetProperty("Activ", out var activElem) 
                        ? activElem.GetBoolean() 
                        : true;
                    int id = element.TryGetProperty("Id", out var idElem) && idElem.ValueKind != System.Text.Json.JsonValueKind.Null
                        ? idElem.GetInt32()
                        : 0;

                    maxId = Math.Max(maxId, id);

                    var punct = new PunctLucru(nume, adresa, idZona, telefon, tipPunct) { Activ = activ };
                    
                    // Restaurează ID-ul dacă e valid
                    if (id > 0)
                    {
                        punct.Id = id;
                    }
                    
                    puncte.Add(punct);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠ Eroare la parsarea unui punct de lucru: {ex.Message}");
                    continue;
                }
            }

            // Actualizează next ID static
            if (maxId > 0)
            {
                var field = typeof(PunctLucru).GetField("_nextId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (field != null)
                {
                    field.SetValue(null, maxId + 1);
                }
            }

            Console.WriteLine($"✓ {puncte.Count} puncte de lucru încărcate!");
            return puncte;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"❌ Eroare JSON la încărcarea punctelor de lucru: {ex.Message}");
            return new List<PunctLucru>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată la încărcarea punctelor de lucru: {ex.Message}");
            return new List<PunctLucru>();
        }
    }

    public void IncarcaToteDate(ref List<Utilizator> utilizatori, ref List<Comanda> comenzi,
                                ref List<RegulaSevicii> reguli, ref List<Zona> zone,
                                ref List<PunctLucru> puncte)
    {
        Console.WriteLine("\n=== ÎNCĂRCARE DATE ===");
        utilizatori = IncarcaUtilizatori();
        comenzi = IncarcaComenzi();
        reguli = IncarcaReguli();
        zone = IncarcaZone();
        puncte = IncarcaPuncteLucru();
        Console.WriteLine("\n✓ TOATE DATELE ÎNCĂRCATE CU SUCCES!");
    }

    public bool ExistaDate()
    {
        return File.Exists(Path.Combine(DATA_FOLDER, UTILIZATORI_FILE)) ||
               File.Exists(Path.Combine(DATA_FOLDER, COMENZI_FILE)) ||
               File.Exists(Path.Combine(DATA_FOLDER, REGULI_FILE)) ||
               File.Exists(Path.Combine(DATA_FOLDER, ZONE_FILE)) ||
               File.Exists(Path.Combine(DATA_FOLDER, PUNCTE_FILE));
    }
}
