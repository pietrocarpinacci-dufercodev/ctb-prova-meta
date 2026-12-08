# T-300c71e1 — Piano

## Submodule coinvolti
- Nessuno: `api` e `web` non cambiano; la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. In `README.md` (radice del meta-repo), in fondo al file dopo il blocco `git clone`, aggiungere una riga vuota e la sezione `## Prova valutazione piani` con una sola riga di testo (contenuto da fissare con D1).
2. Non modificare nessun'altra parte del README né altri file del meta-repo, oltre a `features/T-300c71e1/`.
3. Non modificare `api/` né `web/`, né i loro puntatori nel meta-repo.
4. Verificare nell'execute con `git diff` che il cambiamento sia solo la nuova sezione in `README.md` e che nessun submodule risulti modificato.
5. Nell'execute scrivere `/work/out/meta.md` con le sezioni richieste dal bot. Nessun `/work/out/<submodule>.md` perché nessun submodule è toccato.

## Test e2e
Nessuno: la modifica è solo documentazione nel README del meta-repo; non tocca codice, contratto API/web, `compose.yaml` né `e2e/ApiTests`, quindi lo stack e2e non ha nulla da verificare.

## Fonti
- Richiesta nel thread Teams (messaggio del job T-300c71e1, job plan).
- `README.md` del meta-repo (struttura attuale: titolo, elenco submodule, branch base, clone).
- `CLAUDE.md` del meta-repo: sezione "Struttura" (submodule `api` e `web`), sezione "Stack e test e2e" (usata per scegliere `Nessuno` nei test e2e).
- `features/T-9dfe1d36/*` e `features/_template/*`: formato di `plan.md`, `spec.md`, `decisions.md`.
- Regole del bot D45 (job runner).
- Allegati in `/work/inputs`: nessuno usato; il messaggio del job non ne cita.

## Rischio
Livello: verde
- Costi: una sezione di poche righe in un file markdown; nessun costo di build o runtime.
- Complessità: minima; nessun codice, nessuna dipendenza.
- Sicurezza: nessuna superficie; nessun segreto né dato di prova coinvolto.
- Accoppiamento: nessuno con i submodule; il README non è letto da nessun test.

## Domande aperte
- [ ] D1: Qual è il testo della riga da inserire nella sezione "Prova valutazione piani"? La richiesta non lo specifica; proposta, se non arriva altro: "Sezione di prova per la valutazione dei piani del bot; nessun contenuto operativo." — fonti: richiesta del thread vs `README.md` (nessun testo indicato)
