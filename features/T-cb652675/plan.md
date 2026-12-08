# T-cb652675 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. Sul branch `claude/T-cb652675` del meta-repo, aggiungere in fondo a `README.md` (dopo il blocco `git clone`) una riga vuota, l'intestazione `## Prova branch di partenza`, una riga vuota e una sola riga di testo (testo secondo la risposta a D1).
2. Verificare con `git diff` che cambi solo `README.md` e con `git status` che i submodule `api` e `web` non siano in stage.
3. Committare solo `README.md` (`git add README.md`, mai `git add -A`) con messaggio `[T-cb652675] Sezione "Prova branch di partenza" nel README`.
4. Scrivere `/work/out/meta.md` con la descrizione della PR del meta-repo; nessuna descrizione per i submodule, che non vengono toccati.

## Test e2e
Nessuno: la modifica riguarda solo la documentazione del meta-repo e non tocca API né web; inoltre il `CLAUDE.md` del progetto non ha una sezione "Stack e test e2e". Non servono nemmeno `dotnet test api` e `npm test --prefix web`, perché i submodule non cambiano.

## Fonti
- Richiesta nel thread Teams della feature T-cb652675.
- `README.md` del meta-repo (struttura attuale: titolo, descrizione, branch base, blocco `git clone`).
- `CLAUDE.md` del meta-repo (struttura dei submodule, comandi).
- `features/*/decisions.md`: nessuna decisione riguarda il README o i branch di partenza.
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: minima, un solo file Markdown.
- Sicurezza: nessun impatto, nessun codice né segreto coinvolto.
- Accoppiamento: nessuno; il working tree parte con il puntatore di `api` modificato (`M api`, branch di partenza `e2e-base`): l'execute non deve metterlo in stage.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga della sezione "Prova branch di partenza"? Proposta se non arriva risposta: "Sezione aggiunta per verificare la partenza da un branch diverso da `develop` (meta-repo e `api` da `e2e-base`, `web` da `develop`)." — fonti: richiesta del thread (testo non specificato) vs criterio di spec "una riga di testo"
- [ ] D2: Il README dice "Branch base: `develop` in tutti e tre i repo", ma questa feature parte da `e2e-base` per meta-repo e `api`: va lasciata invariata quella riga (come da piano) o aggiornata? — fonti: `README.md` riga 8 vs branch di partenza del job
