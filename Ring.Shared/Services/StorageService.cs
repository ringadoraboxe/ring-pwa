using System.Globalization;
using Microsoft.JSInterop;

namespace Ring.Shared.Services;

/// <summary>
/// Memoria locale del telefono (equivalente delle "Preferences" delle app MAUI):
/// usa il localStorage del browser/dell'app installata. I dati restano SOLO su
/// questo telefono. Se il browser blocca la memoria (es. navigazione privata)
/// i valori vengono tenuti almeno finché l'app resta aperta.
/// </summary>
public class StorageService
{
    private readonly IJSRuntime _js;
    private readonly Dictionary<string, string?> _memoria = new();

    public StorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<string?> GetAsync(string chiave)
    {
        try
        {
            var valore = await _js.InvokeAsync<string?>("localStorage.getItem", chiave);
            if (valore is not null) return valore;
        }
        catch (Exception)
        {
            // memoria del browser non disponibile: si usa quella temporanea
        }

        return _memoria.TryGetValue(chiave, out var temporaneo) ? temporaneo : null;
    }

    public async Task<int> GetIntAsync(string chiave, int predefinito = 0)
    {
        var testo = await GetAsync(chiave);
        return int.TryParse(testo, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : predefinito;
    }

    public async Task SetAsync(string chiave, string valore)
    {
        _memoria[chiave] = valore;
        try
        {
            await _js.InvokeVoidAsync("localStorage.setItem", chiave, valore);
        }
        catch (Exception)
        {
            // vedi sopra
        }
    }

    public async Task SetAsync(string chiave, long valore) =>
        await SetAsync(chiave, valore.ToString(CultureInfo.InvariantCulture));

    public async Task RemoveAsync(string chiave)
    {
        _memoria.Remove(chiave);
        try
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", chiave);
        }
        catch (Exception)
        {
            // vedi sopra
        }
    }
}
