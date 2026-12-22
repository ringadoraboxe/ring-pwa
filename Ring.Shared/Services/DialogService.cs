namespace Ring.Shared.Services;

public enum TipoDialogo
{
    /// <summary>Messaggio con un solo pulsante (DisplayAlert con solo "OK").</summary>
    Avviso,
    /// <summary>Domanda con due pulsanti (DisplayAlert con accetta/annulla).</summary>
    Conferma,
    /// <summary>Richiesta di un testo (DisplayPromptAsync).</summary>
    Testo,
    /// <summary>Elenco di voci fra cui scegliere (DisplayActionSheet).</summary>
    Scelta
}

public sealed class RichiestaDialogo
{
    public TipoDialogo Tipo { get; init; }
    public string Titolo { get; init; } = "";
    public string Messaggio { get; init; } = "";
    public string Accetta { get; init; } = "OK";
    public string? Annulla { get; init; }
    public string? Segnaposto { get; init; }
    public int LunghezzaMax { get; init; } = 100;
    public string InputMode { get; init; } = "text";
    public IReadOnlyList<string> Voci { get; init; } = Array.Empty<string>();

    internal TaskCompletionSource<object?> Esito { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}

/// <summary>
/// Finestre di dialogo al posto di DisplayAlert / DisplayPromptAsync /
/// DisplayActionSheet delle app MAUI. Le richieste si accodano: ne compare una
/// alla volta (la mostra il componente DialogHost).
/// </summary>
public class DialogService
{
    private readonly Queue<RichiestaDialogo> _coda = new();

    /// <summary>La finestra attualmente visibile (null se non ce n'è).</summary>
    public RichiestaDialogo? Corrente { get; private set; }

    /// <summary>Sollevato quando la finestra visibile cambia.</summary>
    public event Action? Cambiato;

    public async Task AvvisoAsync(string titolo, string messaggio, string ok = "OK")
    {
        await Accoda(new RichiestaDialogo { Tipo = TipoDialogo.Avviso, Titolo = titolo, Messaggio = messaggio, Accetta = ok });
    }

    public async Task<bool> ConfermaAsync(string titolo, string messaggio, string accetta, string annulla)
    {
        var esito = await Accoda(new RichiestaDialogo
        {
            Tipo = TipoDialogo.Conferma,
            Titolo = titolo,
            Messaggio = messaggio,
            Accetta = accetta,
            Annulla = annulla
        });
        return esito is true;
    }

    /// <returns>Il testo scritto, oppure null se la persona ha premuto Annulla.</returns>
    public async Task<string?> TestoAsync(string titolo, string messaggio, string accetta, string annulla,
        string segnaposto = "", int lunghezzaMax = 100, string inputMode = "text")
    {
        var esito = await Accoda(new RichiestaDialogo
        {
            Tipo = TipoDialogo.Testo,
            Titolo = titolo,
            Messaggio = messaggio,
            Accetta = accetta,
            Annulla = annulla,
            Segnaposto = segnaposto,
            LunghezzaMax = lunghezzaMax,
            InputMode = inputMode
        });
        return esito as string;
    }

    /// <returns>Posizione della voce scelta (da 0), oppure -1 se la persona ha annullato.</returns>
    public async Task<int> SceltaAsync(string titolo, string annulla, IReadOnlyList<string> voci)
    {
        var esito = await Accoda(new RichiestaDialogo
        {
            Tipo = TipoDialogo.Scelta,
            Titolo = titolo,
            Annulla = annulla,
            Voci = voci
        });
        return esito is int indice ? indice : -1;
    }

    /// <summary>Chiamato dal DialogHost quando la persona risponde.</summary>
    public void Completa(object? esito)
    {
        var richiesta = Corrente;
        if (richiesta is null) return;

        Corrente = null;
        richiesta.Esito.TrySetResult(esito);
        Avanza();
    }

    private Task<object?> Accoda(RichiestaDialogo richiesta)
    {
        _coda.Enqueue(richiesta);
        if (Corrente is null) Avanza();
        return richiesta.Esito.Task;
    }

    private void Avanza()
    {
        Corrente = _coda.Count > 0 ? _coda.Dequeue() : null;
        Cambiato?.Invoke();
    }
}
