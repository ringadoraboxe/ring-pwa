namespace Ring.Shared;

/// <summary>
/// TUTTI i valori da personalizzare per una palestra, in un solo punto.
/// (Nome, contatti e testi dell'informativa privacy sono in
/// <c>Services/PrivacyTesti.cs</c>; colori e logo si cambiano in
/// <c>wwwroot/css/ring.css</c> e nella cartella <c>wwwroot/img</c> di ciascuna app.)
/// </summary>
public static class Configurazione
{
    // ---- Database Supabase (STESSO progetto delle vecchie app MAUI) ----
    // Dashboard Supabase -> Project Settings -> API:
    //   "Project URL"      -> SupabaseUrl
    //   "Publishable key"  -> SupabaseAnonKey (inizia con sb_publishable_...)
    // Non inserire MAI qui la "secret key" (sb_secret_...): questo codice
    // viene pubblicato su internet e leggibile da chiunque.
    public const string SupabaseUrl = "https://pnfsehwpcxfbrwuqgavv.supabase.co";
    public const string SupabaseAnonKey = "sb_publishable_uSNDUBWhsbpDWmLynLg2jA_0_qB5Z7g";

    // ---- Moduli PDF da scaricare (pulsanti "MODULI DA SCARICARE") ----
    // Link "raw" ai file pubblicati sul repository GitHub "ringadoraboxe/download":
    // i link del tipo github.com/.../blob/... aprono una pagina web, non il file.
    public const string UrlModuloAmatore = "https://raw.githubusercontent.com/ringadoraboxe/download/main/AtletaAmatore.pdf";
    public const string UrlModuloGiovanile = "https://raw.githubusercontent.com/ringadoraboxe/download/main/AtletaGiovanile.pdf";
    public const string UrlModuloOlimpico = "https://raw.githubusercontent.com/ringadoraboxe/download/main/AtletaPugilatoOlimpico.pdf";

    // ---- Fascia "STAY TUNED" in basso ----
    public const string UrlSito = "https://www.ringadoraboxe.it";
    public const string UrlInstagram = "https://www.instagram.com/ringadoraboxe";
    public const string UrlFacebook = "https://www.facebook.com/RingadoraBoxe/?locale=it_IT";

    // ---- Chiavi di memorizzazione SOLO su questo telefono (localStorage) ----
    /// <summary>Id dell'ultima scheda aperta su questo telefono (come in RingApp: non serve
    /// più per saltare la pagina iniziale, l'app parte sempre da lì).</summary>
    public const string ChiaveAtletaId = "ring_atleta_id";

    /// <summary>Soglia di preavviso per le liste di scadenze dell'app gestore.</summary>
    public const int GiorniPreavviso = 30;
}
