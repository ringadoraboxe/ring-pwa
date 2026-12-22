using System.Globalization;
using Microsoft.JSInterop;

namespace Ring.Shared.Services;

/// <summary>
/// Data e ora del TELEFONO (fuso orario locale). Nel browser il fuso orario
/// letto direttamente dal codice .NET non è affidabile, quindi data e ora si
/// leggono dal telefono tramite JavaScript.
/// </summary>
public class ClockService
{
    private readonly IJSRuntime _js;

    public ClockService(IJSRuntime js)
    {
        _js = js;
    }

    /// <summary>Data di oggi (senza ora) sul telefono.</summary>
    public async Task<DateTime> OggiAsync()
    {
        try
        {
            var testo = await _js.InvokeAsync<string>("ring.oggi");
            if (DateTime.TryParseExact(testo, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
        }
        catch (Exception)
        {
            // se per qualunque motivo non si riesce a leggerla dal telefono
        }

        return DateTime.UtcNow.Date;
    }

    /// <summary>Data e ora di adesso, già formattate come "dd/MM/yyyy HH:mm".</summary>
    public async Task<string> AdessoAsync()
    {
        try
        {
            return await _js.InvokeAsync<string>("ring.adesso");
        }
        catch (Exception)
        {
            return DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        }
    }
}
