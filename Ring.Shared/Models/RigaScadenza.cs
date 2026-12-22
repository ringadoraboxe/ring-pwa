using System.Globalization;

namespace Ring.Shared.Models;

/// <summary>
/// Riga pronta per la visualizzazione in una lista di scadenze (certificato
/// medico o abbonamento): calcola già testo e colore in base a quanto manca
/// alla scadenza, così le pagine restano semplici.
/// </summary>
public class RigaScadenza
{
    public string Nome { get; init; } = string.Empty;
    public DateTime? Scadenza { get; init; }
    public string TestoScadenza { get; init; } = "Non impostata";
    public string TestoStato { get; init; } = "";
    public string ColoreSfondo { get; init; } = "#FFFFFF";

    /// <param name="oggi">Data di oggi sul telefono (senza ora).</param>
    public static RigaScadenza Crea(string nome, DateTime? scadenza, DateTime oggi)
    {
        if (!scadenza.HasValue)
            return new RigaScadenza { Nome = nome };

        var giorni = (scadenza.Value.Date - oggi.Date).Days;

        string stato = "";
        if (giorni < 0) stato = $"SCADUTO da {-giorni} giorni";
        else if (giorni == 0) stato = "SCADE OGGI";
        else if (giorni <= Configurazione.GiorniPreavviso) stato = $"Scade tra {giorni} giorni";

        string colore = "#FFFFFF";                                   // ok
        if (giorni < 0) colore = "#FFCDD2";                          // rosso chiaro: scaduto
        else if (giorni <= Configurazione.GiorniPreavviso) colore = "#FFE29B"; // giallo: in scadenza

        return new RigaScadenza
        {
            Nome = nome,
            Scadenza = scadenza,
            TestoScadenza = scadenza.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            TestoStato = stato,
            ColoreSfondo = colore
        };
    }
}
