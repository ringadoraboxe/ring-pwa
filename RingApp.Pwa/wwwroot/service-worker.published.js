// Service worker dell'app ATLETI (versione pubblicata).
// Tiene in memoria i file dell'app: si apre più in fretta e parte anche senza rete
// (i DATI, cioè la scheda, richiedono sempre internet).
//
// Attenzione: l'app GESTORE vive nella sottocartella "gestione/" dello stesso sito e ha il
// suo service worker. Questo qui NON deve toccare nulla di ciò che sta in "gestione/"
// (altrimenti, su un telefono dove sono usate entrambe, potrebbe mostrare l'app sbagliata).

self.importScripts('./service-worker-assets.js');
self.addEventListener('install', event => event.waitUntil(onInstall()));
self.addEventListener('activate', event => event.waitUntil(onActivate()));
self.addEventListener('fetch', event => event.respondWith(onFetch(event)));

const cacheNamePrefix = 'ring-atleti-';          // prefisso diverso da quello dell'app gestore!
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const offlineAssetsInclude = [/\.dll$/, /\.pdb$/, /\.wasm/, /\.html/, /\.js$/, /\.json$/, /\.css$/, /\.woff$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.blat$/, /\.dat$/, /\.webmanifest$/];
const offlineAssetsExclude = [/^service-worker\.js$/];

// Cartelle del sito che appartengono ad ALTRE app (percorsi relativi a questa app).
const percorsiEsclusi = ['gestione/'];

// L'indirizzo di base dell'app (es. https://utente.github.io/nome-repo/): ricavato da dove
// è installato il service worker, così funziona su qualunque sottocartella.
const baseUrl = new URL(self.registration.scope);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, baseUrl).href);
const prefissiEsclusi = percorsiEsclusi.map(p => new URL(p, baseUrl).href);

async function onInstall() {
    console.info('Service worker: installazione');
    self.skipWaiting();

    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => new Request(new URL(asset.url, baseUrl).href, { cache: 'no-cache' }));

    const cache = await caches.open(cacheName);
    await cache.addAll(assetsRequests);
}

async function onActivate() {
    console.info('Service worker: attivazione');

    // Elimina le vecchie versioni dell'app dalla memoria (solo quelle di QUESTA app)
    const cacheKeys = await caches.keys();
    await Promise.all(cacheKeys
        .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));

    await self.clients.claim();
}

async function onFetch(event) {
    const request = event.request;

    // Solo richieste GET dello stesso sito e che non appartengano a un'altra app:
    // database Supabase, moduli PDF, app gestore, ecc. passano direttamente.
    if (request.method !== 'GET') return fetch(request);
    if (!request.url.startsWith(self.location.origin)) return fetch(request);
    if (prefissiEsclusi.some(prefisso => request.url.startsWith(prefisso))) return fetch(request);

    // Per ogni navigazione si serve index.html dalla memoria (l'app gestisce da sola le pagine),
    // a meno che l'indirizzo sia proprio uno dei file dell'app.
    const serviIndex = request.mode === 'navigate' && !manifestUrlList.some(url => url === request.url);
    const cache = await caches.open(cacheName);
    const inMemoria = await cache.match(serviIndex ? new URL('index.html', baseUrl).href : request);

    return inMemoria || fetch(request);
}
