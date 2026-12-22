-- ============================================================
-- Pulizia automatica: cancella dal database gli atleti con
-- l'abbonamento scaduto da PIU' DI 365 GIORNI.
--
-- ATTENZIONE: la cancellazione e' DEFINITIVA e non si annulla.
-- Gli atleti SENZA data di scadenza abbonamento (campo vuoto) non
-- vengono mai cancellati.
--
-- Da eseguire nell'editor SQL di Supabase:
-- Dashboard del progetto -> SQL Editor -> New query.
-- Esegui i PASSI uno alla volta, in ordine.
-- ============================================================


-- ------------------------------------------------------------
-- PASSO 1 - ANTEPRIMA (non cancella nulla): chi verrebbe cancellato?
-- Controlla questo elenco PRIMA di attivare la pulizia automatica.
-- Se nel vecchio database importato ci sono atleti con date molto
-- vecchie, questi comparirebbero qui e verrebbero cancellati alla
-- prima esecuzione.
-- ------------------------------------------------------------
select id, pugile, numero_telefono, data_scadenza_abb,
       current_date - data_scadenza_abb as giorni_scaduto
from public.ringadora
where data_scadenza_abb is not null
  and data_scadenza_abb < current_date - interval '365 days'
order by data_scadenza_abb;


-- ------------------------------------------------------------
-- PASSO 2 - Attiva l'estensione che permette le operazioni
-- pianificate. In alternativa, dal sito: Database -> Extensions ->
-- cerca "pg_cron" -> attiva (interruttore).
-- ------------------------------------------------------------
create extension if not exists pg_cron;


-- ------------------------------------------------------------
-- PASSO 3 - Pianifica la pulizia: ogni giorno alle 03:00 (ora UTC,
-- cioe' le 04:00 o le 05:00 in Italia) cancella gli atleti con
-- abbonamento scaduto da piu' di 365 giorni.
-- ------------------------------------------------------------
select cron.schedule(
    'pulizia-atleti-scaduti',
    '0 3 * * *',
    $$
    delete from public.ringadora
    where data_scadenza_abb is not null
      and data_scadenza_abb < current_date - interval '365 days';
    $$
);


-- ------------------------------------------------------------
-- UTILITA' (da eseguire solo quando servono)
-- ------------------------------------------------------------

-- Vedere se la pulizia e' attiva:
-- select jobid, jobname, schedule, active from cron.job;

-- Vedere gli ultimi risultati delle esecuzioni:
-- select status, return_message, start_time
-- from cron.job_run_details order by start_time desc limit 10;

-- Fermare / eliminare la pulizia automatica:
-- select cron.unschedule('pulizia-atleti-scaduti');
