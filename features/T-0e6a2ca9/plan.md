# T-0e6a2ca9 — Piano

## Submodule coinvolti
- Nessuno: la richiesta riguarda solo il README del meta-repo, e i submodule `api` e `web` non si toccano.

## Passi
1. Attendere le risposte a D1 e D2 nel thread (il bot blocca `[approva]` finché sono aperte).
2. Aggiornare `README.md` del meta-repo: in fondo al file (o nel punto indicato da D2) aggiungere la sezione `## Prova valutazione piani` con una riga di testo in italiano (testo da D1).
3. Verificare con `git diff` che cambi solo `README.md` e che non ci siano modifiche ai submodule `api` e `web`.
4. Nell'execute: commit locale nel meta-repo sul branch `claude/T-0e6a2ca9` con messaggio `[T-0e6a2ca9] <cosa>`, senza `git add -A` (si aggiunge solo `README.md` e, se serve, i file di `features/T-0e6a2ca9/`).
5. Aggiornare `features/T-0e6a2ca9/decisions.md` con le decisioni nuove emerse nel thread.
6. Scrivere `/work/out/meta.md` con titolo `# <titolo>`, sezioni Cosa cambia, File toccati, Build e test (nessun comando applicabile: è un file markdown; esito "non applicabile"), Test non eseguiti nel container, Decisioni nuove, con i link a `spec.md` e `plan.md`.
7. Nessun submodule modificato: nessun file `/work/out/<nome>.md` da scrivere.

Scelta del job execute: il lavoro è solo documentale, quindi la regola di delega a `backend-dev` (riguarda il lavoro sul codice) non si applica; lo dico nell'esito.

## Fonti
- `CLAUDE.md` del meta-repo (struttura, comandi, convenzioni del progetto)
- `README.md` del meta-repo (testo attuale, struttura da mantenere)
- `features/T-9dfe1d36/spec.md`, `plan.md`, `decisions.md` (esempio della struttura delle feature già approvate)
- `features/_template/*` (non letti in dettaglio: le strutture sono quelle fornite dal runner)
- Regole del bot D45 (job runner)
- Allegati in `/work/inputs`: la cartella risulta vuota, nessun allegato usato

## Rischio
Livello: verde
- Costi: una sezione di una riga in un file markdown, nessun costo di runtime.
- Complessità: minima; il punto aperto è il testo, non il codice.
- Sicurezza: nessuna esposizione di dati; il testo non deve contenere segreti.
- Accoppiamento: nessuno con i submodule; il README è letto solo dalle persone.

## Domande aperte
- [ ] D1: Qual è il testo esatto della riga da inserire sotto "Prova valutazione piani"? Il thread chiede "una riga di testo" senza indicarne il contenuto. — fonti: richiesta nel thread vs spec (testo non definito)
- [ ] D2: In quale punto del README va la sezione: in fondo al file, o dopo il blocco di `git clone` già presente? — fonti: richiesta nel thread vs `README.md` attuale (struttura senza sezioni)
