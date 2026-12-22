using Ring.Shared.Models;

namespace Ring.Shared.Services;

/// <summary>
/// Piccola "memoria di lavoro" condivisa fra le pagine mentre l'app è aperta
/// (equivale ai parametri che le pagine MAUI si passavano nel costruttore).
/// Non viene salvata: se l'app si ricarica, riparte pulita dalla pagina iniziale.
/// </summary>
public class StatoApp
{
    /// <summary>App atleti: la scheda dell'atleta aperta in "La Mia Scheda".
    /// App gestore: l'atleta aperto in "Modifica Atleta".</summary>
    public Atleta? Atleta { get; set; }

    /// <summary>App atleti: numero già scritto nel popup "Crea la tua scheda".</summary>
    public long? TelefonoPrecompilato { get; set; }

    /// <summary>App atleti: l'informativa privacy è già stata proposta in questa apertura.</summary>
    public bool PrivacyProposta { get; set; }
}
