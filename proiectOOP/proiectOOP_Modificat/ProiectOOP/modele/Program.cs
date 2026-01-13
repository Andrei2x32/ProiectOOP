using ProiectOOP.modele;

namespace ProiectOOP;

class Program
{
    static List<Utilizator> _utilizatori = new();
    static List<Comanda> _comenzi = new();
    static List<RegulaSevicii> _reguli = new();
    static List<Zona> _zone = new();
    static List<PunctLucru> _puncteLucru = new();
    static int _nextComandaId = 1;
    static PersistentaDate _persistenta = new();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        try
        {
            Console.WriteLine("🔄 Inițializare aplicație...");
            
            // Încarc datele salvate din fișiere
            if (_persistenta.ExistaDate())
            {
                Console.WriteLine("📂 Se încarcă datele salvate anterior...\n");
                IncarcaDate();
            }
            else
            {
                Console.WriteLine("📂 Nu există date salvate. Se inițializează cu date demo...\n");
                InitializeazaDate();
            }
            
            AfisareMeniu();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare de validare: {ex.Message}");
            Console.WriteLine("Aplicația s-a încheiat din cauza unei erori de date.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"❌ Eroare de operare: {ex.Message}");
            Console.WriteLine("Starea aplicației este inconsistentă.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"❌ Eroare de I/O: {ex.Message}");
            Console.WriteLine("Problemă la citirea/scrierea fișierelor.");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"❌ Eroare de acces: {ex.Message}");
            Console.WriteLine("Permisiuni insuficiente pentru a accesa fișierele.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare neașteptată: {ex.Message}");
            Console.WriteLine($"Tip eroare: {ex.GetType().Name}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Cauza: {ex.InnerException.Message}");
            }
        }
        finally
        {
            try
            {
                Console.WriteLine("\n💾 Salvare date înainte de ieșire...");
                SalveazaDate();
                Console.WriteLine("✅ Aplicație încheiată cu succes!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Eroare la salvarea datelor: {ex.Message}");
            }
        }
    }

    static void InitializeazaDate()
    {
        // Utilizatori demo
        _utilizatori.Add(new Administrator("ionescu", "admin123", "ionescu@mail.com"));
        _utilizatori.Add(new Administrator("vasile", "gest123", "vasile@mail.com"));
        _utilizatori.Add(new Expeditor("popescu", "user123", "popescu@mail.com", "0721234567"));
        _utilizatori.Add(new Expeditor("silva", "user456", "silva@mail.com", "0729876543"));
        _utilizatori.Add(new Curier("rares", "curier123", "rares@mail.com", "CJ-01-ABC", 50));
        _utilizatori.Add(new Curier("marian", "curier456", "marian@mail.com", "CJ-02-XYZ", 60));

        // Reguli servicii
        _reguli.Add(new RegulaSevicii("Standard", 30, 50, 3));
        _reguli.Add(new RegulaSevicii("Express", 20, 100, 1));
        _reguli.Add(new RegulaSevicii("Fragil", 15, 150, 2));

        // Zone si puncte de lucru demo
        _zone.Add(new Zona("Zona 1", "Descriere zona 1"));
        _zone.Add(new Zona("Zona 2", "Descriere zona 2"));
        _puncteLucru.Add(new PunctLucru("Punct 1", "Adresa punct 1", 1, "Ridicare"));
        _puncteLucru.Add(new PunctLucru("Punct 2", "Adresa punct 2", 2, "Depozit"));

        // Setare ID-uri
        for (int i = 0; i < _utilizatori.Count; i++)
            _utilizatori[i].Id = i + 1;

        Console.WriteLine("✓ Date initializate cu succes!");
    }

    static void AfisareMeniu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════╗");
            Console.WriteLine("║     SISTEM MANAGEMENT LIVRARI     ║");
            Console.WriteLine("╚════════════════════════════════════╝\n");
            Console.WriteLine("1. Autentificare");
            Console.WriteLine("2. Înregistrare Utilizator Nou");
            Console.WriteLine("3. Vizualizare Reguli Servicii");
            Console.WriteLine("4. Iesire");
            Console.Write("\nAlege optiune: ");

            string? optiune = Console.ReadLine();

            switch (optiune)
            {
                case "1":
                    Autentificare();
                    break;
                case "2":
                    InregistrareUtilizator();
                    break;
                case "3":
                    VizualizareReguli();
                    break;
                case "4":
                    Console.WriteLine("\nLa revedere!");
                    return;
                default:
                    Console.WriteLine("⚠ Optiune invalida!");
                    break;
            }

            Console.WriteLine("\nApasa orice tasta...");
            Console.ReadKey();
        }
    }

    static void InregistrareUtilizator()
    {
        Console.Clear();
        Console.WriteLine("=== ÎNREGISTRARE UTILIZATOR NOU ===\n");
        
        Console.WriteLine("Selectează tipul de utilizator:");
        Console.WriteLine("1. Expeditor");
        Console.WriteLine("2. Administrator");
        Console.WriteLine("3. Curier");
        Console.Write("Alege: ");
        
        string? tip = Console.ReadLine();

        Console.Write("Username: ");
        string? username = Console.ReadLine();

        if (string.IsNullOrEmpty(username))
        {
            Console.WriteLine("❌ Username nu poate fi gol!");
            return;
        }

        // Verifică dacă username există
        if (_utilizatori.Any(u => u.Nume == username))
        {
            Console.WriteLine("❌ Username-ul există deja!");
            return;
        }

        Console.Write("Email: ");
        string? email = Console.ReadLine();

        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            Console.WriteLine("❌ Email invalid!");
            return;
        }

        Console.Write("Parola (minim 6 caractere): ");
        string? parola = Console.ReadLine();

        if (string.IsNullOrEmpty(parola) || parola.Length < 6)
        {
            Console.WriteLine("❌ Parola trebuie să aibă minim 6 caractere!");
            return;
        }

        try
        {
            switch (tip)
            {
                case "1":
                    Console.Write("Număr telefon: ");
                    string? telefon = Console.ReadLine();

                    if (string.IsNullOrEmpty(telefon))
                    {
                        Console.WriteLine("❌ Telefon obligatoriu!");
                        return;
                    }

                    var expeditor = new Expeditor(username, parola, email, telefon);
                    expeditor.Id = _utilizatori.Count + 1;
                    _utilizatori.Add(expeditor);
                    Console.WriteLine($"✓ Expeditor {username} înregistrat cu succes!");
                    break;

                case "2":
                    var admin = new Administrator(username, parola, email);
                    admin.Id = _utilizatori.Count + 1;
                    _utilizatori.Add(admin);
                    Console.WriteLine($"✓ Administrator {username} înregistrat cu succes!");
                    break;

                case "3":
                    Console.Write("Număr mașină: ");
                    string? numarMasina = Console.ReadLine();
                    Console.Write("Capacitate maximă (kg): ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal capacitate))
                    {
                        Console.WriteLine("❌ Capacitate invalida!");
                        return;
                    }
                    if (string.IsNullOrEmpty(numarMasina))
                    {
                        Console.WriteLine("❌ Număr mașină obligatoriu!");
                        return;
                    }
                    var curier = new Curier(username, parola, email, numarMasina, capacitate);
                    curier.Id = _utilizatori.Count + 1;
                    _utilizatori.Add(curier);
                    Console.WriteLine($"✓ Curier {username} înregistrat cu succes!");
                    break;

                default:
                    Console.WriteLine("❌ Tip de utilizator invalid!");
                    break;
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Eroare: {ex.Message}");
        }
    }

    static void Autentificare()
    {
        Console.Clear();
        Console.Write("Username: ");
        string? username = Console.ReadLine();
        Console.Write("Parola: ");
        string? parola = Console.ReadLine();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(parola))
        {
            Console.WriteLine("❌ Username și parola sunt obligatorii!");
            return;
        }

        var utilizator = _utilizatori.FirstOrDefault(u => u.Nume == username);

        if (utilizator == null || !utilizator.Autentificare(parola))
        {
            Console.WriteLine("❌ Autentificare esuata!");
            return;
        }

        Console.WriteLine($"\n✓ Bine ai venit, {utilizator.Nume}!");
        MeniuUtilizator(utilizator);
    }

    static void MeniuUtilizator(Utilizator utilizator)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"\n=== Meniu {utilizator.Rol}: {utilizator.Nume} ===\n");

            if (utilizator is Administrator admin)
            {
                Console.WriteLine("1. Vizualizare Toate Comenzile");
                Console.WriteLine("2. Schimbă Status Comandă");
                Console.WriteLine("3. Atribuie Curier");
                Console.WriteLine("4. Defineste Regulă Serviciu");
                Console.WriteLine("5. Vizualizare Utilizatori");
                Console.WriteLine("6. Gestiune Zone");
                Console.WriteLine("7. Gestiune Puncte Lucru");
                Console.WriteLine("8. Iesire");
                Console.Write("\nAlege: ");

                string? opt = Console.ReadLine();
                switch (opt)
                {
                    case "1":
                        admin.VizeazaComenzile(_comenzi);
                        break;
                    case "2":
                        SchimbaStatusComanda(admin);
                        break;
                    case "3":
                        AtribuieCurier(admin);
                        break;
                    case "4":
                        DefinesteRegula(admin);
                        break;
                    case "5":
                        VizualizareToiUtilizatori();
                        break;
                    case "6":
                        MeniuGestionareZone(admin);
                        break;
                    case "7":
                        MeniuGestionarePuncteLucru(admin);
                        break;
                    case "8":
                        return;
                }
            }
            else if (utilizator is Expeditor exp)
            {
                Console.WriteLine("1. Vizualizare Comenzile Mele");
                Console.WriteLine("2. Creaza Comanda Noua");
                Console.WriteLine("3. Anuleaza Comanda");
                Console.WriteLine("4. Vizualizare Istoric");
                Console.WriteLine("5. Vizualizare Reguli Servicii");
                Console.WriteLine("6. Iesire");
                Console.Write("\nAlege: ");

                string? opt = Console.ReadLine();
                switch (opt)
                {
                    case "1":
                        exp.VizeazaComenzile(_comenzi);
                        break;
                    case "2":
                        CreazaComanda(exp);
                        break;
                    case "3":
                        AnuleazaComanda(exp);
                        break;
                    case "4":
                        exp.VizeazaIstoric(_comenzi);
                        break;
                    case "5":
                        exp.VizualizeazaReguliServicii(_reguli);
                        break;
                    case "6":
                        return;
                }
            }
            else if (utilizator is Curier curier)
            {
                Console.WriteLine("1. Vizualizare Comenzile Mele");
                Console.WriteLine("2. Preluare Comanda");
                Console.WriteLine("3. Marcheaza Livrare");
                Console.WriteLine("4. Schimbă Status Comandă");
                Console.WriteLine("5. Calculeaza Incarcare");
                Console.WriteLine("6. Iesire");
                Console.Write("\nAlege: ");

                string? opt = Console.ReadLine();
                switch (opt)
                {
                    case "1":
                        curier.VizeazaComenzile(_comenzi);
                        break;
                    case "2":
                        PreiaComanda(curier);
                        break;
                    case "3":
                        MarcareLivrare(curier);
                        break;
                    case "4":
                        SchimbaStatusComandaCurier(curier);
                        break;
                    case "5":
                        curier.CalculeazaIncarcare(_comenzi);
                        break;
                    case "6":
                        return;
                }
            }

            Console.WriteLine("\nApasa orice tasta...");
            Console.ReadKey();
        }
    }

    static void SchimbaStatusComanda(Administrator admin)
    {
        Console.Clear();
        Console.Write("ID Comanda: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var comanda = _comenzi.FirstOrDefault(c => c.Id == id);
        if (comanda == null)
        {
            Console.WriteLine("❌ Comanda nu exista!");
            return;
        }

        Console.WriteLine("Statusuri disponibile:");
        Console.WriteLine("0 - Creata\n1 - InPreluare\n2 - InTranzit\n3 - Livrata\n4 - Anulata");
        Console.Write("Alege: ");
        
        if (int.TryParse(Console.ReadLine(), out int statusInt) && statusInt >= 0 && statusInt <= 4)
        {
            admin.SchimbaStatus(comanda, (StatusComanda)statusInt);
        }
    }

    static void AtribuieCurier(Administrator admin)
    {
        Console.Clear();
        Console.WriteLine("=== ATRIBUIRE COMANDA CURIERULUI ===\n");
        
        // Afișează lista curierilor disponibili
        Console.WriteLine("Curierii disponibili:");
        var curierii = _utilizatori.OfType<Curier>().ToList();
        if (curierii.Count == 0)
        {
            Console.WriteLine("❌ Nu există curierii în sistem!");
            return;
        }

        foreach (var curier in curierii)
        {
            Console.WriteLine($"[{curier.Id}] {curier.Nume} - Mașina: {curier.NumarMasina} - Capacitate: {curier.CapacitateMaxima}kg");
        }

        Console.Write("\nID Comanda: ");
        if (!int.TryParse(Console.ReadLine(), out int idComanda)) return;

        var comanda = _comenzi.FirstOrDefault(c => c.Id == idComanda);
        if (comanda == null)
        {
            Console.WriteLine("❌ Comanda nu exista!");
            return;
        }

        Console.Write("ID Curier: ");
        if (!int.TryParse(Console.ReadLine(), out int idCurier)) return;

        // Validează că ID-ul curierului există
        var curierSelectat = curierii.FirstOrDefault(c => c.Id == idCurier);
        if (curierSelectat == null)
        {
            Console.WriteLine($"❌ Curierul cu ID {idCurier} nu exista!");
            return;
        }

        admin.AtribuieCurier(comanda, idCurier, curierii);
        Console.WriteLine($"✓ Comanda {comanda.Id} atribuită curierului {curierSelectat.Nume}");
    }

    static void DefinesteRegula(Administrator admin)
    {
        Console.Clear();
        Console.WriteLine("=== DEFINIRE REGULA SERVICIU ===\n");

        Console.Write("Tip Serviciu: ");
        string? tip = Console.ReadLine();
        
        Console.Write("Greutate Maxima (kg): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal greutate)) return;

        Console.Write("Pret: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal pret)) return;

        Console.Write("Zile Livrare: ");
        if (!int.TryParse(Console.ReadLine(), out int zile)) return;

        if (!string.IsNullOrEmpty(tip))
            admin.DefinesteRegula(_reguli, tip, greutate, pret, zile);
    }

    static void VizualizareReguli()
    {
        Console.Clear();
        Console.WriteLine("=== VIZUALIZARE REGULI SERVICII ===\n");

        if (_reguli.Count == 0)
        {
            Console.WriteLine("❌ Nu există reguli definite!");
            return;
        }

        foreach (var regula in _reguli)
        {
            Console.WriteLine($"{regula.TipServicii}: {regula.Pret:C} (max {regula.GreutateMaxima}kg, {regula.ZileLivrare} zile)");
        }
    }

    static void CreazaComanda(Expeditor exp)
    {
        try
        {
            Console.Clear();
            
            // STEP 1: Întrebare modalitate pickup
            Console.WriteLine("=== MODALITATE PICKUP ===");
            Console.WriteLine("1. Acasă (livrare la domiciliu)");
            Console.WriteLine("2. La punct de pickup");
            Console.Write("Alege opțiune: ");
            string? modalitate = Console.ReadLine();

            if (modalitate != "1" && modalitate != "2")
            {
                Console.WriteLine("❌ Opțiune invalidă!");
                return;
            }

            // STEP 2: Introducere date de bază
            Console.Clear();
            Console.Write("Adresa Pickup (locația inițială): ");
            string? pickup = Console.ReadLine();
            
            Console.Write("Adresa Livrare (destinația finală): ");
            string? livrare = Console.ReadLine();

            Console.Write("Descriere Colet: ");
            string? descriere = Console.ReadLine();

            Console.Write("Greutate (kg): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal greutate)) return;

            Console.Write("Tip Serviciu: ");
            string? tip = Console.ReadLine();

            if (string.IsNullOrEmpty(pickup) || string.IsNullOrEmpty(livrare) || string.IsNullOrEmpty(tip))
            {
                Console.WriteLine("❌ Datele sunt obligatorii!");
                return;
            }

            // STEP 2.5: VALIDARE GREUTATE vs REGULA SERVICIU
            var regula = _reguli.FirstOrDefault(r => r.TipServicii == tip);
            if (regula == null)
            {
                Console.WriteLine($"❌ Serviciul '{tip}' nu există în sistem!");
                return;
            }

            if (greutate > regula.GreutateMaxima)
            {
                Console.WriteLine($"❌ EROARE VALIDARE GREUTATE!");
                Console.WriteLine($"   Greutate colet: {greutate} kg");
                Console.WriteLine($"   Greutate maximă pentru serviciul '{tip}': {regula.GreutateMaxima} kg");
                Console.WriteLine($"   Coletul depășește greutatea maximă permisă!");
                return;
            }

            int idPunctLucru = 0; // 0 = acasă

            // STEP 3: Dacă alege punct de pickup, verifica daca adresa se afla in vreo zona
            if (modalitate == "2")
            {
                Console.Clear();
                
                if (_zone.Count == 0)
                {
                    Console.WriteLine("❌ Nu există zone disponibile!");
                    return;
                }

                // Calculeaza distanta "aproximativa" si gaseste cea mai apropiata zona
                var zonaSelectata = _zone
                    .Select(z => new { Zona = z, Distanta = Math.Abs(livrare.Length - z.Nume.Length) })
                    .OrderBy(x => x.Distanta)
                    .FirstOrDefault();

                // VALIDARE: Verifica daca adresa se afla in vreuna din zonele existente
                if (zonaSelectata == null || !zonaSelectata.Zona.Activa)
                {
                    Console.WriteLine($"❌ Eroare: Nu livram in {livrare}!");
                    return;
                }

                // Afișează punctele de pickup din zona selectată
                var punctePerZona = _puncteLucru.Where(p => p.IdZona == zonaSelectata.Zona.Id && p.Activ).ToList();

                if (punctePerZona.Count == 0)
                {
                    Console.WriteLine($"❌ Nu există puncte de pickup active în zona {zonaSelectata.Zona.Nume}!");
                    return;
                }

                Console.WriteLine($"=== PUNCTE DE PICKUP - ZONA {zonaSelectata.Zona.Nume} ===\n");
                foreach (var punct in punctePerZona)
                {
                    Console.WriteLine($"[{punct.Id}] {punct.Nume} - {punct.Adresa} ({punct.TipPunct})");
                }

                Console.Write("\nAlege ID punct de pickup: ");
                if (!int.TryParse(Console.ReadLine(), out idPunctLucru))
                {
                    Console.WriteLine("❌ ID punct invalid!");
                    return;
                }

                var punctSelectat = punctePerZona.FirstOrDefault(p => p.Id == idPunctLucru);
                if (punctSelectat == null)
                {
                    Console.WriteLine("❌ Punctul de pickup nu există!");
                    return;
                }

                Console.WriteLine($"✓ Pickup ales: {punctSelectat.Nume}");
            }
            else if (modalitate == "1")
            {
                Console.WriteLine("✓ Pickup la domiciliu");
            }

            // STEP 4: Criere comandă
            decimal pret = regula.Pret;

            var novaComanda = exp.CreazaComanda(pickup, livrare, descriere ?? string.Empty, greutate, tip, pret, _puncteLucru);
            novaComanda.Id = _nextComandaId++;
            _comenzi.Add(novaComanda);

            Console.WriteLine($"\n✓ Comandă creată cu succes!");
            Console.WriteLine($"  - ID: {novaComanda.Id}");
            if (idPunctLucru > 0)
            {
                var punct = _puncteLucru.FirstOrDefault(p => p.Id == idPunctLucru);
                var zona = _zone.FirstOrDefault(z => z.Id == punct?.IdZona);
                Console.WriteLine($"  - Zonă: {zona?.Nume}");
                Console.WriteLine($"  - Punct pickup: {punct?.Nume}");
            }
            else
            {
                Console.WriteLine($"  - Modalitate: Pickup la domiciliu");
            }
            Console.WriteLine($"  - Greutate: {greutate} kg (max: {regula.GreutateMaxima} kg)");
            Console.WriteLine($"  - Preț: {pret:C}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Eroare la crearea comenzii: {ex.Message}");
        }
    }

    static void AnuleazaComanda(Expeditor exp)
    {
        Console.Clear();
        Console.Write("ID Comanda: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var comanda = _comenzi.FirstOrDefault(c => c.Id == id && c.IdExpeditor == exp.Id);
        if (comanda == null)
        {
            Console.WriteLine("❌ Comanda nu exista!");
            return;
        }

        exp.AnuleazaComanda(comanda);
    }

    static void PreiaComanda(Curier curier)
    {
        Console.Clear();
        Console.Write("ID Comanda: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var comanda = _comenzi.FirstOrDefault(c => c.Id == id && c.IdCurier == curier.Id);
        if (comanda == null)
        {
            Console.WriteLine("❌ Comanda nu exista!");
            return;
        }

        curier.PreiaComanda(comanda);
    }

    static void MarcareLivrare(Curier curier)
    {
        Console.Clear();
        Console.Write("ID Comanda: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var comanda = _comenzi.FirstOrDefault(c => c.Id == id && c.IdCurier == curier.Id);
        if (comanda == null)
        {
            Console.WriteLine("❌ Comanda nu exista!");
            return;
        }

        curier.MarcareLivrare(comanda);
    }

    static void VizualizareToiUtilizatori()
    {
        Console.Clear();
        Console.WriteLine("=== VIZUALIZARE TOȚI UTILIZATORII ===\n");

        if (_utilizatori.Count == 0)
        {
            Console.WriteLine("❌ Nu există utilizatori în sistem!");
            return;
        }

        foreach (var utilizator in _utilizatori)
        {
            Console.WriteLine($"[{utilizator.Id}] {utilizator}");
        }
    }

    static void MeniuGestionareZone(Administrator admin)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n=== GESTIONARE ZONE ===\n");
            Console.WriteLine("1. Vizualizare Zone");
            Console.WriteLine("2. Adauga Zona Noua");
            Console.WriteLine("3. Modifica Status Zona");
            Console.WriteLine("4. Sterge Zona");
            Console.WriteLine("5. Iesire");
            Console.Write("\nAlege: ");

            string? opt = Console.ReadLine();
            switch (opt)
            {
                case "1":
                    admin.VizeazaZone(_zone);
                    break;
                case "2":
                    AdaugaZonaNoua(admin);
                    break;
                case "3":
                    ModificaStatusZona(admin);
                    break;
                case "4":
                    StergeZona(admin);
                    break;
                case "5":
                    return;
            }

            Console.WriteLine("\nApasa orice tasta...");
            Console.ReadKey();
        }
    }

    static void AdaugaZonaNoua(Administrator admin)
    {
        Console.Clear();
        Console.Write("Nume Zona: ");
        string? nume = Console.ReadLine();

        Console.Write("Descriere: ");
        string? descriere = Console.ReadLine();

        if (!string.IsNullOrEmpty(nume))
        {
            admin.DefinesteZona(_zone, nume, descriere ?? string.Empty);
        }
    }

    static void ModificaStatusZona(Administrator admin)
    {
        Console.Clear();
        admin.VizeazaZone(_zone);
        
        Console.Write("\nID Zona: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("❌ ID invalid!");
            return;
        }

        Console.Write("Activa? (1=Da, 0=Nu): ");
        if (!int.TryParse(Console.ReadLine(), out int activ))
        {
            Console.WriteLine("❌ Input invalid!");
            return;
        }

        admin.ModificaStatusZona(_zone, id, activ == 1);
    }

    static void StergeZona(Administrator admin)
    {
        Console.Clear();
        admin.VizeazaZone(_zone);
        
        Console.Write("\nID Zona pentru stergere: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("❌ ID invalid!");
            return;
        }

        admin.StergeZona(_zone, id);
    }

    static void MeniuGestionarePuncteLucru(Administrator admin)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n=== GESTIONARE PUNCTE DE LUCRU ===\n");
            Console.WriteLine("1. Vizualizare Puncte Lucru");
            Console.WriteLine("2. Vizualizare Puncte per Zona");
            Console.WriteLine("3. Adauga Punct Lucru Nou");
            Console.WriteLine("4. Modifica Status Punct");
            Console.WriteLine("5. Sterge Punct Lucru");
            Console.WriteLine("6. Iesire");
            Console.Write("\nAlege: ");

            string? opt = Console.ReadLine();
            switch (opt)
            {
                case "1":
                    admin.VizeazaPuncteLucru(_puncteLucru);
                    break;
                case "2":
                    VizualizarePuncteLucruPerZona(admin);
                    break;
                case "3":
                    AdaugaPunctLucruNou(admin);
                    break;
                case "4":
                    ModificaStatusPunct(admin);
                    break;
                case "5":
                    StergePunctLucru(admin);
                    break;
                case "6":
                    return;
            }

            Console.WriteLine("\nApasa orice tasta...");
            Console.ReadKey();
        }
    }

    static void VizualizarePuncteLucruPerZona(Administrator admin)
    {
        Console.Clear();
        admin.VizeazaZone(_zone);
        
        Console.Write("\nID Zona: ");
        if (!int.TryParse(Console.ReadLine(), out int idZona))
        {
            Console.WriteLine("❌ ID invalid!");
            return;
        }

        admin.VizeazaPuncteLucruPerZona(_puncteLucru, idZona);
    }

    static void AdaugaPunctLucruNou(Administrator admin)
    {
        Console.Clear();
        admin.VizeazaZone(_zone);
        
        Console.Write("\nNume Punct: ");
        string? nume = Console.ReadLine();

        Console.Write("Adresa: ");
        string? adresa = Console.ReadLine();

        Console.Write("ID Zona: ");
        if (!int.TryParse(Console.ReadLine(), out int idZona))
        {
            Console.WriteLine("❌ ID zona invalid!");
            return;
        }

        Console.WriteLine("Tip Punct: 1=Ridicare, 2=Depozit, 3=Amandoua");
        Console.Write("Alege: ");
        string? tipInput = Console.ReadLine();

        string tip = tipInput switch
        {
            "1" => "Ridicare",
            "2" => "Depozit",
            "3" => "Amandoua",
            _ => "Ridicare"
        };

        if (!string.IsNullOrEmpty(nume) && !string.IsNullOrEmpty(adresa))
        {
            admin.DefinestePunctLucru(_puncteLucru, nume, adresa, idZona, tip);
        }
    }

    static void ModificaStatusPunct(Administrator admin)
    {
        Console.Clear();
        admin.VizeazaPuncteLucru(_puncteLucru);
        
        Console.Write("\nID Punct: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("❌ ID invalid!");
            return;
        }

        Console.Write("Activ? (1=Da, 0=Nu): ");
        if (!int.TryParse(Console.ReadLine(), out int activ))
        {
            Console.WriteLine("❌ Input invalid!");
            return;
        }

        admin.ModificaStatusPunct(_puncteLucru, id, activ == 1);
    }

    static void StergePunctLucru(Administrator admin)
    {
        Console.Clear();
        admin.VizeazaPuncteLucru(_puncteLucru);
        
        Console.Write("\nID Punct pentru stergere: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("❌ ID invalid!");
            return;
        }

        admin.StergePunctLucru(_puncteLucru, id);
    }

    static void SchimbaStatusComandaCurier(Curier curier)
    {
        Console.Clear();
        Console.WriteLine("=== SCHIMBĂ STATUS COMANDĂ ===\n");
        
        // Afișează comenzile curierului
        var comenzileMele = _comenzi.Where(c => c.IdCurier == curier.Id).ToList();
        if (comenzileMele.Count == 0)
        {
            Console.WriteLine("❌ Nu ai comenzi atribuite!");
            return;
        }

        Console.WriteLine("Comenzile tale:");
        foreach (var cmd in comenzileMele)
        {
            Console.WriteLine($"[{cmd.Id}] Status: {cmd.Status} | Greutate: {cmd.Greutate}kg | {cmd.AdresaPickup} -> {cmd.AdresaLivrare}");
        }

        Console.Write("\nID Comanda: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var comanda = comenzileMele.FirstOrDefault(c => c.Id == id);
        if (comanda == null)
        {
            Console.WriteLine("❌ Comanda nu exista sau nu iti apartine!");
            return;
        }

        // Verifică dacă comanda este deja livrată sau anulată
        if (comanda.Status == StatusComanda.Livrata)
        {
            Console.WriteLine("❌ Comanda a fost deja livrată! Nu mai poți schimba statusul.");
            return;
        }

        if (comanda.Status == StatusComanda.Anulata)
        {
            Console.WriteLine("❌ Comanda este anulată! Nu poți schimba statusul.");
            return;
        }

        Console.WriteLine($"\nStatus curent: {comanda.Status}");
        
        // Afișează doar statusurile valide în funcție de status-ul curent
        Console.WriteLine("\nStatusuri disponibile:");
        
        if (comanda.Status == StatusComanda.InPreluare)
        {
            Console.WriteLine("2 - InTranzit");
            Console.Write("\nAlege status nou: ");
            
            if (!int.TryParse(Console.ReadLine(), out int statusInt) || statusInt != 2)
            {
                Console.WriteLine("❌ Status invalid! Din InPreluare poți trece doar la InTranzit.");
                return;
            }
            
            comanda.Status = StatusComanda.InTranzit;
            Console.WriteLine($"✓ Status comanda {comanda.Id} schimbat în InTranzit");
        }
        else if (comanda.Status == StatusComanda.InTranzit)
        {
            Console.WriteLine("3 - Livrata");
            Console.Write("\nAlege status nou: ");
            
            if (!int.TryParse(Console.ReadLine(), out int statusInt) || statusInt != 3)
            {
                Console.WriteLine("❌ Status invalid! Din InTranzit poți trece doar la Livrata.");
                return;
            }
            
            comanda.Status = StatusComanda.Livrata;
            comanda.DataLivrare = DateTime.Now;
            Console.WriteLine($"✓ Status comanda {comanda.Id} schimbat în Livrata");
            Console.WriteLine("⚠️  ATENȚIE: Comanda este acum livrată și nu mai poate fi modificată!");
        }
        else
        {
            Console.WriteLine($"❌ Comanda are un status nevalid pentru modificare: {comanda.Status}");
        }
    }

    static void SalveazaDate()
    {
        _persistenta.SalveazaUtilizatori(_utilizatori);
        _persistenta.SalveazaComenzi(_comenzi);
        _persistenta.SalveazaReguli(_reguli);
        _persistenta.SalveazaZone(_zone);
        _persistenta.SalveazaPuncteLucru(_puncteLucru);
    }

    static void IncarcaDate()
    {
        _utilizatori = _persistenta.IncarcaUtilizatori();
        _comenzi = _persistenta.IncarcaComenzi();
        _reguli = _persistenta.IncarcaReguli();
        _zone = _persistenta.IncarcaZone();
        _puncteLucru = _persistenta.IncarcaPuncteLucru();
        
        // Sincronizează _nextComandaId cu cel mai mare ID din comenzile încărcate
        if (_comenzi.Count > 0)
        {
            _nextComandaId = _comenzi.Max(c => c.Id) + 1;
            Console.WriteLine($"✓ Next Comanda ID setat la: {_nextComandaId}");
        }
    }
}
