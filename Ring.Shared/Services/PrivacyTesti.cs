namespace Ring.Shared.Services;

/// <summary>
/// Testi dell'informativa privacy (art. 13 Reg. UE 2016/679 - GDPR).
/// Per personalizzare l'app per un'altra palestra basta cambiare le costanti
/// qui sotto: il resto delle pagine le usa tutte da qui.
/// </summary>
public static class PrivacyTesti
{
    public const string NomeTitolare = "Ringadora Boxe";

    public const string ContattoTitolare = "Ringadora Boxe, Via Giuliano Cassiani 161, 41122 Modena (MO) - email: ringadoraboxe@libero.it";

    public const string Titolo = "INFORMATIVA SULLA PRIVACY";

    public static readonly (string Titolo, string Testo)[] Sezioni =
    {
        ("Chi tratta i tuoi dati",
         $"Il titolare del trattamento è {NomeTitolare}. Per qualsiasi richiesta puoi scrivere a: {ContattoTitolare}."),

        ("Quali dati raccogliamo",
         "Quando crei la tua scheda: nome e cognome, età, numero di telefono, numero tessera socio, tipo di corso, " +
         "numero match, peso, tipo di abbonamento e sua scadenza, indicazione se sei agonista e la data di scadenza " +
         "del certificato medico. Il certificato medico NON viene caricato: viene salvata solo la data di scadenza, " +
         "che è un'informazione relativa alla salute e per questo richiede il tuo consenso esplicito."),

        ("Perché li usiamo",
         "Per gestire la tua iscrizione e il tuo abbonamento, avvisarti delle scadenze di certificato e abbonamento, " +
         "organizzare corsi e attività agonistiche e permetterti di ritrovare la tua scheda anche da un altro telefono " +
         "tramite il tuo numero. Non usiamo i tuoi dati per pubblicità né li vendiamo a nessuno."),

        ("Base giuridica",
         "Il trattamento si basa sul tuo consenso (art. 6.1.a GDPR) e, per i dati relativi alla salute, sul tuo " +
         "consenso esplicito (art. 9.2.a GDPR), oltre che sulla necessità di gestire il rapporto associativo con la palestra."),

        ("Dove sono salvati e chi può vederli",
         "I dati sono salvati in un database online (servizio cloud Supabase) che funziona come nostro fornitore " +
         "tecnico. Possono consultarli solo il titolare e gli allenatori autorizzati dalla palestra tramite l'app " +
         "riservata. Non sono diffusi né ceduti ad altri. Fra le schermate di questa app non c'è alcun accesso con " +
         "password: la tua scheda è associata al tuo telefono e si ritrova con il numero di telefono indicato."),

        ("Per quanto tempo",
         "Per tutta la durata dell'iscrizione e poi per il tempo necessario agli obblighi di legge e " +
         "amministrativi della palestra. Le schede non più attive possono essere cancellate periodicamente dal titolare."),

        ("Minorenni",
         "Se hai meno di 14 anni il consenso deve essere dato da chi esercita la responsabilità genitoriale, " +
         "che compila e usa la scheda per te. Fra i 14 e i 18 anni consigliamo di leggere l'informativa insieme a un genitore."),

        ("I tuoi diritti",
         "Puoi in qualsiasi momento chiedere di accedere ai tuoi dati, correggerli, cancellarli, limitarne l'uso, " +
         "riceverli in formato leggibile ed opporti al trattamento. Dall'app puoi già modificare la tua scheda ed " +
         "eliminarla definitivamente con il pulsante ELIMINA. Puoi inoltre revocare il consenso in qualsiasi momento " +
         "da questa stessa pagina (la revoca non pregiudica la correttezza dei trattamenti già fatti) e, se ritieni " +
         "che i tuoi dati siano trattati in modo scorretto, proporre reclamo al Garante per la protezione dei dati " +
         "personali (www.garanteprivacy.it)."),

        ("Se non dai il consenso",
         "Il consenso è facoltativo, ma senza di esso non è possibile creare né consultare la scheda: " +
         "l'app resta bloccata finché non lo confermi dal pulsante PRIVACY."),
    };

    public const string FraseConsenso =
        "Dichiaro di aver letto l'informativa e acconsento al trattamento dei miei dati personali, " +
        "compresa la data di scadenza del certificato medico (dato relativo alla salute), per le finalità indicate.";
}
