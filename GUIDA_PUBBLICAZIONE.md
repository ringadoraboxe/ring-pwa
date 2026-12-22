# Ring PWA – Guida passo passo alla pubblicazione su GitHub Pages

Alla fine avrai **due indirizzi**:

| App | Indirizzo (esempio con utente `ringadoraboxe` e repository `ring-pwa`) |
|---|---|
| App **atleti** (RingApp) | `https://ringadoraboxe.github.io/ring-pwa/` |
| App **gestore** (RingAdminApp) | `https://ringadoraboxe.github.io/ring-pwa/gestione/` |

Ogni utente apre l'indirizzo dal telefono e la "installa" sulla schermata Home: niente APK, niente Apple Developer.

---

## PARTE A – Prima di pubblicare (2 minuti)

1. Apri `Ring.Shared/Services/PrivacyTesti.cs` e sostituisci `[INSERIRE EMAIL E INDIRIZZO DELLA PALESTRA]` con email e indirizzo reali del titolare. **Senza questo l'informativa privacy pubblicata mostrerebbe la scritta tra parentesi.**
2. (Facoltativo) Colori: `css/ring.css` (variabili `--ring-*` in cima). Logo: `img/logo_ringadora.png` e le icone `icon-*.png`, `favicon.png`. Attenzione: `ring.css` e `ring.js` devono restare **identici** nelle due cartelle `wwwroot` (il workflow lo controlla).

## PARTE B – Creare il repository GitHub

1. Vai su <https://github.com/new> (accesso con il tuo account).
2. **Repository name**: `ring-pwa` (o un nome a tua scelta, senza spazi).
3. **Visibilità**: scegli **Public**. (Con un account gratuito GitHub Pages funziona solo con repository pubblici; con piano a pagamento puoi usare anche Private.)
4. Lascia **vuote** le opzioni "Add a README / .gitignore / license". Premi **Create repository**.

## PARTE C – Caricare i file

**Metodo semplice, dal browser (senza installare nulla):**

1. Decomprimi `RingPWA.zip` sul PC.
2. Nella pagina del repository appena creato premi **uploading an existing file**.
3. Trascina **il contenuto** della cartella `RingPWA` (le cartelle `.github`, `Ring.Shared`, `RingApp.Pwa`, `RingAdminApp.Pwa`, `database` e i file `.gitignore`, `RingPWA.sln`, ecc.).
   - ⚠️ La cartella `.github` è nascosta su alcuni sistemi: in Windows Esplora file → *Visualizza → Mostra → Elementi nascosti*. **Se non viene caricata il sito non si pubblica.** Verifica dopo il caricamento che nel repository esista `.github/workflows/deploy-pwa.yml`.
4. In fondo premi **Commit changes** (ramo `main`).

**Metodo alternativo con Git da riga di comando:**

```
cd RingPWA
git init -b main
git add .
git commit -m "Ring PWA"
git remote add origin https://github.com/ringadoraboxe/ring-pwa.git
git push -u origin main
```

## PARTE D – Attivare GitHub Pages

1. Nel repository: **Settings → Pages**.
2. Sotto **Build and deployment → Source** scegli **GitHub Actions**. (Non serve altro: il file del workflow sa già cosa fare.)

## PARTE E – Avviare la pubblicazione

1. Vai nella scheda **Actions** del repository. Dopo il caricamento parte da sola la procedura *"Pubblica Ring su GitHub Pages"*. Se non c'è: selezionala a sinistra → **Run workflow**.
2. Attendi 3–6 minuti: pallino giallo = in corso, ✅ verde = finita.
3. A procedura finita, apri l'indirizzo del sito (anche in **Settings → Pages**).

> **Se il pallino diventa rosso ❌**: apri la procedura, clicca sul passaggio con la X rossa, copia il messaggio d'errore e mandamelo. Il primo avvio è il vero collaudo della compilazione: nel mio ambiente di lavoro ho potuto compilare e controllare tutte le pagine e i componenti, ma non la compilazione finale WebAssembly.

## PARTE F – Collaudo prima di dirlo agli atleti

Dal tuo telefono:
1. Apri l'indirizzo atleti → deve comparire la schermata "RINGADORA BOXE" con il pulsante PRIVACY.
2. Accetta la privacy → crea una scheda di prova → controlla che compaia nel pannello gestore (`/gestione/`).
3. Prova "HO GIÀ UNA SCHEDA" con il numero di telefono, la modifica, la cancellazione e i 3 moduli PDF.
4. Elimina la scheda di prova.

## PARTE G – Installare l'app sul telefono (da dire agli atleti)

**iPhone (obbligatorio Safari):**
1. Apri l'indirizzo in **Safari**.
2. Tocca **Condividi** (quadrato con freccia verso l'alto) → **Aggiungi alla schermata Home** → **Aggiungi**.
3. Da quel momento si apre dall'icona "Ring", a tutto schermo.

**Android (Chrome):**
1. Apri l'indirizzo in **Chrome**.
2. Tocca il pulsante **INSTALLA L'APP** nella schermata (oppure menu ⋮ → **Installa app**).

Nota: sull'iPhone l'app installata ha una memoria separata da Safari, quindi la prima volta chiede di nuovo la privacy e il numero (comportamento normale).

## PARTE H – Aggiornare l'app in futuro

Modifica i file nel repository (anche dal browser: matita ✏️ sul file → Commit). Ad ogni modifica sul ramo `main` il sito si ripubblica da solo in pochi minuti. Gli utenti ricevono la nuova versione alla successiva apertura (a volte alla seconda, per via della memoria dell'app).

## PARTE I – Altre palestre

Duplica il repository (o crea un nuovo repository con gli stessi file), cambia colori, logo, icone, testi privacy, nome nei file `manifest.webmanifest`, e i dati Supabase in `Ring.Shared/Configurazione.cs`. Il software resta aperto a qualunque modifica richiesta.

---

## ⚠️ Promemoria sulla sicurezza (importante)

1. **Row Level Security.** Il file `database/schema.sql` del progetto contiene `alter table public.ringadora disable row level security;` e il README originale dice "Run without RLS". Se su Supabase hai già attivato RLS con le tue policy, l'app continua a funzionare esattamente come prima (stesse chiamate, stessa chiave pubblica); se non l'hai fatto, la tabella è leggibile/modificabile da chiunque conosca la chiave. Controlla in Supabase → *Authentication → Policies*. **Non ho modificato il database.**
2. **La pagina gestore è pubblica.** L'indirizzo `/gestione/` non ha login: chi lo conosce vede i dati degli atleti. Non diffonderlo e non linkarlo dall'app atleti. Per una protezione vera serve un accesso con password (Supabase Auth) e policy dedicate: è un lavoro in più che posso fare come passo successivo.
3. **Repository pubblico.** Il codice (compresi URL Supabase e chiave *publishable*) sarà visibile. La chiave publishable è fatta per essere pubblica, ma **non inserire mai la chiave `sb_secret_…`** nel repository. Se la vecchia chiave segreta è stata condivisa, ruotala dalle impostazioni API di Supabase.
