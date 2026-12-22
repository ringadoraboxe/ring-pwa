using System.Text.Json.Serialization;

namespace Ring.Shared.Models;

/// <summary>
/// Riga della tabella "ringadora" di Supabase (stessi nomi di colonna, in snake_case).
/// Usata per leggere e per CREARE un atleta (tutti i campi, date comprese).
/// Per l'AGGIORNAMENTO fatto dall'atleta stesso si usa <see cref="AtletaAggiornamento"/>.
/// </summary>
public class Atleta
{
    // Omesso dal JSON quando è null: la colonna "id" su Supabase è
    // "generated always as identity" e Postgres rifiuta un insert/update
    // che la includa esplicitamente, anche con valore null.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? id { get; set; }

    public string pugile { get; set; } = string.Empty;
    public int? eta { get; set; }
    public long? numero_telefono { get; set; }
    public string? numero_match { get; set; }
    public double? peso { get; set; }
    public string? tipo_abbonamento { get; set; }
    public string? agonista { get; set; }
    public DateTime? data_scadenza_abb { get; set; }
    public DateTime? scadenza_salute { get; set; }
    public string? tipo_corso { get; set; }
    public string? numero_tessera_socio { get; set; }

    // Proprietà "comode" in italiano/PascalCase per il resto del codice
    // (pagine Razor), che restano invariate anche se sotto il cofano i nomi
    // delle colonne Supabase sono in snake_case.
    [JsonIgnore] public long Id => id ?? 0;
    [JsonIgnore] public string Pugile { get => pugile; set => pugile = value; }
    [JsonIgnore] public int? Eta { get => eta; set => eta = value; }
    [JsonIgnore] public long? NumeroTelefono { get => numero_telefono; set => numero_telefono = value; }
    [JsonIgnore] public string? NumeroMatch { get => numero_match; set => numero_match = value; }
    [JsonIgnore] public double? Peso { get => peso; set => peso = value; }
    [JsonIgnore] public string? TipoAbbonamento { get => tipo_abbonamento; set => tipo_abbonamento = value; }
    [JsonIgnore] public string? Agonista { get => agonista; set => agonista = value; }
    [JsonIgnore] public DateTime? DataScadenzaAbb { get => data_scadenza_abb; set => data_scadenza_abb = value; }
    [JsonIgnore] public DateTime? ScadenzaSalute { get => scadenza_salute; set => scadenza_salute = value; }
    [JsonIgnore] public string? TipoCorso { get => tipo_corso; set => tipo_corso = value; }
    [JsonIgnore] public string? NumeroTesseraSocio { get => numero_tessera_socio; set => numero_tessera_socio = value; }
}

/// <summary>
/// Dati inviati quando è l'ATLETA a modificare la propria scheda (app atleti).
/// Non contiene le due date di scadenza (abbonamento e certificato): da questa
/// app l'atleta non può più modificarle e, non essendo nella richiesta di
/// salvataggio, il valore impostato dal gestore non rischia mai di essere
/// sovrascritto.
/// </summary>
public class AtletaAggiornamento
{
    public string pugile { get; set; } = string.Empty;
    public int? eta { get; set; }
    public long? numero_telefono { get; set; }
    public string? numero_match { get; set; }
    public double? peso { get; set; }
    public string? tipo_abbonamento { get; set; }
    public string? agonista { get; set; }
    public string? tipo_corso { get; set; }
    public string? numero_tessera_socio { get; set; }
}
