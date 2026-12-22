using System.Globalization;

namespace Ring.Shared.Models;

/// <summary>
/// Valori dei campi della scheda atleta così come li vede la persona nel modulo
/// (testi). Le conversioni in numeri seguono le stesse regole delle vecchie app:
/// se un valore non è un numero valido diventa 0.
/// </summary>
public class AtletaForm
{
    public static readonly string[] Corsi = { "BOXEO OLIMPICO", "FIGHT CAMP", "CANGURINI", "AGONISTI", "GIRLZ" };
    public static readonly string[] SiNo = { "SI", "NO" };

    public string Pugile { get; set; } = "";
    public string Eta { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string TesseraSocio { get; set; } = "";
    public string? TipoCorso { get; set; }
    public string NumeroMatch { get; set; } = "";
    public DateTime? ScadenzaCertificato { get; set; }
    public string Peso { get; set; } = "";
    public string Abbonamento { get; set; } = "";
    public DateTime? ScadenzaAbbonamento { get; set; }
    public string? Agonista { get; set; }

    // ---- Conversioni ----

    public int EtaNum => int.TryParse(Eta?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var e) ? e : 0;

    /// <summary>Tiene solo le cifre: "333 123 4567" diventa 3331234567 (come viene salvato nel database).</summary>
    public long TelefonoNum => SoloCifre(Telefono, out var t) ? t : 0;

    public double PesoNum
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Peso)) return 0;
            var normalizzato = Peso.Trim().Replace(',', '.');
            return double.TryParse(normalizzato, NumberStyles.Float, CultureInfo.InvariantCulture, out var p) ? p : 0;
        }
    }

    public static bool SoloCifre(string? testo, out long numero)
    {
        numero = 0;
        if (string.IsNullOrWhiteSpace(testo)) return false;
        var cifre = new string(testo.Where(char.IsDigit).ToArray());
        return long.TryParse(cifre, NumberStyles.Integer, CultureInfo.InvariantCulture, out numero);
    }

    /// <summary>Peso come testo con la virgola (es. "72,5"), come mostrava il telefono in italiano.</summary>
    public static string FormattaPeso(double? peso) =>
        peso.HasValue ? peso.Value.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',') : "0";

    // ---- Da/verso l'atleta ----

    /// <param name="oggi">Data di oggi sul telefono: usata come data iniziale se la scheda non ne ha una.</param>
    public static AtletaForm Da(Atleta a, DateTime oggi)
    {
        // Selezione case-insensitive; se il valore salvato è un testo libero
        // vecchio, non presente nell'elenco, il menu resta vuoto e al
        // salvataggio il valore precedente viene conservato.
        var corso = Corsi.FirstOrDefault(c => string.Equals(c, a.TipoCorso?.Trim(), StringComparison.OrdinalIgnoreCase));

        return new AtletaForm
        {
            Pugile = a.Pugile,
            Eta = a.Eta?.ToString(CultureInfo.InvariantCulture) ?? "0",
            Telefono = a.NumeroTelefono?.ToString(CultureInfo.InvariantCulture) ?? "0",
            TesseraSocio = a.NumeroTesseraSocio ?? "",
            TipoCorso = corso,
            NumeroMatch = a.NumeroMatch ?? "",
            Peso = FormattaPeso(a.Peso),
            Abbonamento = a.TipoAbbonamento ?? "",
            Agonista = a.Agonista,
            ScadenzaAbbonamento = a.DataScadenzaAbb ?? oggi,
            ScadenzaCertificato = a.ScadenzaSalute ?? oggi
        };
    }

    /// <summary>Atleta completo (usato per creare una scheda nuova e dall'app gestore per modificarla).</summary>
    public Atleta ToAtleta(string? corsoPrecedente = null) => new()
    {
        Pugile = Pugile,
        Eta = EtaNum,
        NumeroTelefono = TelefonoNum,
        NumeroMatch = NumeroMatch,
        Peso = PesoNum,
        TipoAbbonamento = Abbonamento,
        Agonista = string.IsNullOrEmpty(Agonista) ? null : Agonista,
        DataScadenzaAbb = ScadenzaAbbonamento,
        ScadenzaSalute = ScadenzaCertificato,
        NumeroTesseraSocio = TesseraSocio,
        TipoCorso = string.IsNullOrEmpty(TipoCorso) ? corsoPrecedente : TipoCorso
    };

    /// <summary>Dati senza le due date: per il salvataggio fatto dall'atleta stesso.</summary>
    public AtletaAggiornamento ToAggiornamento(string? corsoPrecedente = null) => new()
    {
        pugile = Pugile,
        eta = EtaNum,
        numero_telefono = TelefonoNum,
        numero_match = NumeroMatch,
        peso = PesoNum,
        tipo_abbonamento = Abbonamento,
        agonista = string.IsNullOrEmpty(Agonista) ? null : Agonista,
        numero_tessera_socio = TesseraSocio,
        tipo_corso = string.IsNullOrEmpty(TipoCorso) ? corsoPrecedente : TipoCorso
    };
}
