using Microsoft.Extensions.DependencyInjection;

namespace Ring.Shared.Services;

public static class RingServiceExtensions
{
    /// <summary>Registra tutti i servizi condivisi (da chiamare in Program.cs di ciascuna app).</summary>
    public static IServiceCollection AddRingServices(this IServiceCollection services)
    {
        services.AddScoped<ApiService>();
        services.AddScoped<StorageService>();
        services.AddScoped<ClockService>();
        services.AddScoped<PrivacyService>();
        services.AddScoped<DialogService>();
        services.AddScoped<NavigazioneService>();
        services.AddScoped<StatoApp>();
        return services;
    }
}
