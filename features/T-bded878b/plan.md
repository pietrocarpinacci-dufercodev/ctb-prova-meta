# T-bded878b — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` del meta-repo, dopo il blocco `git clone`, una riga vuota, il titolo `## Prova cartella persistente` e una riga di testo (testo proposto: "Sezione di prova per verificare la cartella persistente del runner.", salvo risposta diversa a D1).
2. Verificare con `git diff` che cambi solo `README.md` e che i puntatori di `api` e `web` non si muovano.
3. Committare con `[T-bded878b] Sezione "Prova cartella persistente" nel README` e aggiornare `decisions.md`.
4. Nessun build o test: la modifica è solo documentazione (`dotnet test api` e `npm test --prefix web` non sono interessati).

## Fonti
- Richiesta nel thread Teams della feature.
- `README.md` del meta-repo (struttura attuale).
- `CLAUDE.md` del meta-repo (struttura e comandi).
- `features/T-9dfe1d36/decisions.md` (nessun conflitto: riguarda l'agente `backend-dev`).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: nulla, nessun codice.
- Sicurezza: nessun impatto, nessun segreto né configurazione.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga della sezione? La richiesta non lo specifica; proposta: "Sezione di prova per verificare la cartella persistente del runner." — fonti: richiesta nel thread vs `spec.md` (contenuto della riga non definito)
