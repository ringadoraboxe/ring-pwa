using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Ring.Shared.Services;

/// <summary>
/// Navigazione "a pila" come nelle app MAUI (PushAsync / PopAsync): la freccia
/// indietro e dopo certi salvataggi si torna alla pagina precedente.
/// </summary>
public class NavigazioneService
{
    private readonly IJSRuntime _js;
    private readonly NavigationManager _nav;

    public NavigazioneService(IJSRuntime js, NavigationManager nav)
    {
        _js = js;
        _nav = nav;
    }

    /// <summary>Torna alla pagina precedente (PopAsync). Se non ce n'è una
    /// (es. app riaperta direttamente su questa pagina) va a <paramref name="percorsoAlternativo"/>.</summary>
    public async Task IndietroAsync(string percorsoAlternativo = "")
    {
        try
        {
            var base_ = _nav.BaseUri;
            var alternativo = new Uri(new Uri(base_), percorsoAlternativo.TrimStart('/')).ToString();
            await _js.InvokeVoidAsync("ring.indietro", alternativo);
        }
        catch (Exception)
        {
            _nav.NavigateTo(percorsoAlternativo);
        }
    }

    /// <summary>Apre una pagina sopra a quella attuale (PushAsync).</summary>
    public void Apri(string percorso) => _nav.NavigateTo(percorso);

    /// <summary>Sostituisce la pagina attuale (senza lasciarla nella cronologia).</summary>
    public void Sostituisci(string percorso) => _nav.NavigateTo(percorso, replace: true);
}
