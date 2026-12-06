# T-4eb5cc46 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` del meta-repo, dopo il blocco `git clone`, una riga vuota, il titolo `## Prova cartella persistente` e una riga di testo (testo predefinito in `spec.md`, o quello indicato in risposta a D1).
2. Verificare con `git diff` che cambi solo `README.md` e che i puntatori di `api` e `web` non siano modificati.
3. Committare nel meta-repo solo `README.md` con messaggio `[T-4eb5cc46] Sezione "Prova cartella persistente" nel README`.
4. Nessun test da eseguire: la modifica è solo documentale (`dotnet test api` e `npm test --prefix web` non sono interessati).

## Fonti
- Richiesta nel thread Teams del job.
- `README.md` del meta-repo (struttura attuale: titolo, descrizione submodule, branch base, blocco `git clone`).
- `CLAUDE.md` del meta-repo (struttura e comandi).
- `features/*/decisions.md`: nessuna decisione riguarda il README.
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: nulla, nessun codice.
- Sicurezza: nessun impatto, nessun segreto o configurazione coinvolti.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Quale testo va nella riga della sezione? Se non specificato si usa «Sezione di prova per verificare la cartella persistente del runner claude-teams-bridge.» — fonti: richiesta nel thread ("una riga di testo", testo non indicato) vs `spec.md` (testo predefinito proposto)
