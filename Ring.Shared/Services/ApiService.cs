using System.Globalization;
using System.Net.Http.Json;
using Ring.Shared.Models;

namespace Ring.Shared.Services;

/// <summary>
/// Comunica direttamente con l'API REST automatica di Supabase (PostgREST)
/// sulla tabella "ringadora", senza passare da un backend intermedio: è lo
/// STESSO database e le STESSE chiamate delle vecchie app MAUI (RingApp e
/// RingAdminApp), quindi le regole di sicurezza (RLS) impostate su Supabase
/// valgono allo stesso modo.
///
/// URL e chiave pubblica si cambiano in <see cref="Configurazione"/>.
/// </summary>
public class ApiService
{
    private static readonly HttpClient _http = CreaClient();

    private static HttpClient CreaClient()
    {
        var http = new HttpClient { BaseAddress = new Uri(Configurazione.SupabaseUrl) };
        http.DefaultRequestHeaders.Add("apikey", Configurazione.SupabaseAnonKey);
        // Nota: la Publishable key (sb_publishable_...) NON e' un JWT, quindi va
        // inviata solo nell'header "apikey", senza "Authorization: Bearer".
        return http;
    }

    // ---- Elenco / ricerca / CRUD completo ----

    public async Task<List<Atleta>> GetAtletiAsync(string? nome = null)
    {
        // PostgREST: /rest/v1/ringadora?select=*&order=pugile.asc
        var url = "/rest/v1/ringadora?select=*&order=pugile.asc";
        if (!string.IsNullOrWhiteSpace(nome))
            url += $"&pugile=ilike.*{Uri.EscapeDataString(nome)}*";

        var risultato = await _http.GetFromJsonAsync(url, AtletaJson.Default.ListAtleta);
        return risultato ?? new List<Atleta>();
    }

    public async Task<Atleta?> CreaAtletaAsync(Atleta nuovo)
    {
        nuovo.id = null; // l'id lo genera il database

        var request = new HttpRequestMessage(HttpMethod.Post, "/rest/v1/ringadora")
        {
            Content = JsonContent.Create(nuovo, AtletaJson.Default.Atleta)
        };
        // Chiediamo a PostgREST di restituire la riga appena creata
        request.Headers.Add("Prefer", "return=representation");

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var creati = await response.Content.ReadFromJsonAsync(AtletaJson.Default.ListAtleta);
        return creati?.FirstOrDefault();
    }

    /// <summary>Aggiornamento completo (app gestore): include anche le due date di scadenza.</summary>
    public async Task AggiornaAtletaAsync(long id, Atleta dati)
    {
        var response = await _http.PatchAsync($"/rest/v1/ringadora?id=eq.{id}",
            JsonContent.Create(dati, AtletaJson.Default.Atleta));
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Aggiornamento fatto dall'atleta (app atleti): NON include le date di scadenza.</summary>
    public async Task AggiornaAtletaAsync(long id, AtletaAggiornamento dati)
    {
        var response = await _http.PatchAsync($"/rest/v1/ringadora?id=eq.{id}",
            JsonContent.Create(dati, AtletaJson.Default.AtletaAggiornamento));
        response.EnsureSuccessStatusCode();
    }

    public async Task EliminaAtletaAsync(long id)
    {
        var response = await _http.DeleteAsync($"/rest/v1/ringadora?id=eq.{id}");
        response.EnsureSuccessStatusCode();
    }

    // ---- Usate per "riconoscere" l'atleta sul proprio telefono, senza login ----

    /// <summary>Recupera un solo atleta dal suo id.</summary>
    public async Task<Atleta?> GetAtletaByIdAsync(long id)
    {
        var url = $"/rest/v1/ringadora?select=*&id=eq.{id}";
        var risultato = await _http.GetFromJsonAsync(url, AtletaJson.Default.ListAtleta);
        return risultato?.FirstOrDefault();
    }

    /// <summary>Cerca tutte le schede con questo numero di telefono esatto (usato
    /// per "ritrovare" la propria scheda su un telefono nuovo/reinstallato).</summary>
    public async Task<List<Atleta>> CercaAtletiPerTelefonoAsync(long telefono)
    {
        var url = $"/rest/v1/ringadora?select=*&numero_telefono=eq.{telefono}";
        var risultato = await _http.GetFromJsonAsync(url, AtletaJson.Default.ListAtleta);
        return risultato ?? new List<Atleta>();
    }

    // ---- Viste di sola lettura (app gestore: Certificati / Abbonamenti / Agonisti) ----

    public async Task<List<RigaScadenza>> GetCertificatiInScadenzaAsync(DateTime oggi)
    {
        var limite = oggi.AddDays(Configurazione.GiorniPreavviso).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var url = $"/rest/v1/ringadora?select=pugile,scadenza_salute&scadenza_salute=not.is.null&scadenza_salute=lte.{limite}&order=scadenza_salute.asc";
        var atleti = await _http.GetFromJsonAsync(url, AtletaJson.Default.ListAtleta) ?? new List<Atleta>();
        return atleti.Select(a => RigaScadenza.Crea(a.Pugile, a.ScadenzaSalute, oggi)).ToList();
    }

    public async Task<List<RigaScadenza>> GetAbbonamentiInScadenzaAsync(DateTime oggi)
    {
        var limite = oggi.AddDays(Configurazione.GiorniPreavviso).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var url = $"/rest/v1/ringadora?select=pugile,data_scadenza_abb&data_scadenza_abb=not.is.null&data_scadenza_abb=lte.{limite}&order=data_scadenza_abb.asc";
        var atleti = await _http.GetFromJsonAsync(url, AtletaJson.Default.ListAtleta) ?? new List<Atleta>();
        return atleti.Select(a => RigaScadenza.Crea(a.Pugile, a.DataScadenzaAbb, oggi)).ToList();
    }

    public async Task<List<Atleta>> GetAgonistiAsync()
    {
        var url = "/rest/v1/ringadora?select=*&agonista=eq.SI&order=pugile.asc";
        return await _http.GetFromJsonAsync(url, AtletaJson.Default.ListAtleta) ?? new List<Atleta>();
    }
}
