-- ============================================================
-- Schema database "Ring" (gestione atleti/pugili) per Supabase
-- (PostgreSQL). Da eseguire nell'editor SQL di Supabase:
-- Dashboard del progetto -> SQL Editor -> New query -> incolla
-- questo script -> Run.
-- ============================================================

create table public.ringadora (
    id                    bigint generated always as identity primary key,
    pugile                text        not null,
    eta                   integer,
    numero_telefono       bigint,     -- ex NumTesseraSocio
    numero_match          text,       -- ex CertificatoSalute
    peso                  double precision,
    tipo_abbonamento      text,
    agonista              text,
    data_scadenza_abb     date,
    scadenza_salute       date,
    tipo_corso            text,
    numero_tessera_socio  text,
    data_creazione        timestamptz not null default now(),
    data_modifica         timestamptz
);

-- Indice per velocizzare le ricerche per nome (come faceva la Form4
-- originale con "Pugile LIKE ...")
create index ix_ringadora_pugile on public.ringadora (pugile);

-- Sicurezza: Row Level Security (RLS) di Supabase.
-- La disabilitiamo perché l'app non ha login (accesso libero, come
-- richiesto) e la "chiave pubblica" incorporata nell'app deve poter
-- leggere/scrivere liberamente su questa tabella tramite l'API REST
-- automatica di Supabase (PostgREST).
--
-- ATTENZIONE: questo significa che chiunque ottenga la chiave
-- pubblica (leggibile dentro l'app installata) può leggere/scrivere
-- su questa tabella. Accettabile per un'app privata ad uso interno
-- della palestra; se in futuro servisse più sicurezza, si può
-- riabilitare RLS con policy specifiche o aggiungere un login
-- (Supabase Auth).
alter table public.ringadora disable row level security;

-- ============================================================
-- Aggiunta successiva: colonne "Tipo Corso" e "Numero Tessera Socio".
-- Se la tabella "ringadora" esiste già (creata prima di questa
-- modifica), esegui SOLO queste due righe nello SQL Editor di
-- Supabase per aggiungere le nuove colonne senza perdere i dati già
-- presenti: le righe esistenti avranno semplicemente questi due
-- campi vuoti (NULL) finché non li compili.
-- ============================================================
alter table public.ringadora add column if not exists tipo_corso text;
alter table public.ringadora add column if not exists numero_tessera_socio text;
