namespace Ring.Shared.Services;

/// <summary>
/// Gestisce il consenso privacy dell'atleta, salvato SOLO su questo telefono.
/// Se in futuro il testo dell'informativa cambia in modo sostanziale, basta
/// aumentare <see cref="VersioneInformativa"/>: l'app richiederà di nuovo il consenso.
/// </summary>
public class PrivacyService
{
    /// <summary>Versione corrente dell'informativa (vedi PrivacyTesti).</summary>
    public const int VersioneInformativa = 1;

    private const string ChiaveVersione = "ring_privacy_versione";
    private const string ChiaveData = "ring_privacy_data";

    private readonly StorageService _storage;
    private readonly ClockService _orologio;

    public PrivacyService(StorageService storage, ClockService orologio)
    {
        _storage = storage;
        _orologio = orologio;
    }

    /// <summary>True se su questo telefono è stata accettata l'informativa corrente.</summary>
    public async Task<bool> AccettataAsync() =>
        await _storage.GetIntAsync(ChiaveVersione, 0) >= VersioneInformativa;

    public Task<string?> DataAccettazioneAsync() => _storage.GetAsync(ChiaveData);

    public async Task AccettaAsync()
    {
        await _storage.SetAsync(ChiaveVersione, VersioneInformativa);
        await _storage.SetAsync(ChiaveData, await _orologio.AdessoAsync());
    }

    public async Task RevocaAsync()
    {
        await _storage.RemoveAsync(ChiaveVersione);
        await _storage.RemoveAsync(ChiaveData);
    }
}
