// Piccole funzioni del telefono/browser usate dall'app (data e ora locali,
// "indietro" e installazione dell'app). Chiamate da C# tramite window.ring.
(function () {
    'use strict';

    var promptInstallazione = null;

    // Il browser (Chrome/Edge su Android) avvisa quando l'app è installabile: si
    // conserva l'evento per mostrare il pulsante "INSTALLA L'APP" al momento giusto.
    window.addEventListener('beforeinstallprompt', function (e) {
        e.preventDefault();
        promptInstallazione = e;
    });
    window.addEventListener('appinstalled', function () {
        promptInstallazione = null;
    });

    function due(n) { return n < 10 ? '0' + n : '' + n; }

    function eInstallata() {
        return (window.matchMedia && window.matchMedia('(display-mode: standalone)').matches)
            || window.navigator.standalone === true;
    }

    function eIOS() {
        var ua = navigator.userAgent || '';
        return /iphone|ipad|ipod/i.test(ua)
            || (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1); // iPad "desktop"
    }

    window.ring = {
        // Data di oggi sul telefono, "yyyy-MM-dd"
        oggi: function () {
            var d = new Date();
            return d.getFullYear() + '-' + due(d.getMonth() + 1) + '-' + due(d.getDate());
        },

        // Data e ora di adesso sul telefono, "dd/MM/yyyy HH:mm"
        adesso: function () {
            var d = new Date();
            return due(d.getDate()) + '/' + due(d.getMonth() + 1) + '/' + d.getFullYear()
                + ' ' + due(d.getHours()) + ':' + due(d.getMinutes());
        },

        // Torna alla pagina precedente; se non ce n'è una, va all'indirizzo indicato.
        indietro: function (alternativo) {
            if (window.history.length > 1) {
                window.history.back();
            } else {
                window.location.assign(alternativo);
            }
        },

        // "standalone" = già installata (aperta dall'icona); "installabile" = pulsante
        // disponibile (Android); "ios" = servono le istruzioni manuali; "" = nulla da mostrare.
        statoInstallazione: function () {
            if (eInstallata()) return 'standalone';
            if (promptInstallazione) return 'installabile';
            if (eIOS()) return 'ios';
            return '';
        },

        // Mostra la finestra di installazione del browser (solo Android/Chrome).
        installa: async function () {
            if (!promptInstallazione) return false;
            var p = promptInstallazione;
            promptInstallazione = null;
            p.prompt();
            var scelta = await p.userChoice;
            return scelta && scelta.outcome === 'accepted';
        }
    };
})();
