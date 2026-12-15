# T-85fa7a2e — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. In `README.md` del meta-repo aggiungi in fondo, dopo il blocco `git clone`, la sezione `## Prova cartella persistente` con una sola riga di testo (testo secondo la risposta a D1; proposta: "Sezione di prova per verificare che la cartella di lavoro del bot resti persistente tra i job.").
2. Verifica con `git diff` che cambi solo `README.md` e che i puntatori di `api` e `web` non siano nello stage.
3. Committa nel meta-repo solo `README.md` e i file della feature con messaggio `[T-85fa7a2e] Sezione "Prova cartella persistente" nel README`.
4. Scrivi `/work/out/meta.md` con la descrizione della PR (nessun file per i submodule, che non sono toccati).

Nota: è una modifica di documentazione, non di codice; il subagent `backend-dev` (CLAUDE.md, sezione "Agente di sviluppo") non serve.

## Test e2e
Nessuno: cambia solo il README del meta-repo, nessun codice né stack coinvolto.

## Fonti
- Richiesta nel thread Teams della feature.
- `README.md` del meta-repo (struttura attuale).
- `CLAUDE.md` del meta-repo (sezioni "Agente di sviluppo" e "Stack e test e2e").
- `features/T-9dfe1d36/decisions.md` (nessun conflitto).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: nulli, una riga di documentazione.
- Complessità: minima, un solo file.
- Sicurezza: nessun impatto, nessun segreto né codice.
- Accoppiamento: nessuno, i submodule non sono toccati.

## Domande aperte
- [ ] D1: Quale testo va nella riga della sezione? La richiesta non lo specifica; proposta: "Sezione di prova per verificare che la cartella di lavoro del bot resti persistente tra i job." — fonti: richiesta nel thread ("una riga di testo") vs spec.md (contenuto non definito)
