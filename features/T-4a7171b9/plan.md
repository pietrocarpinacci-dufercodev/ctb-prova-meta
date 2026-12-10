# T-4a7171b9 — Piano

## Submodule coinvolti
- nessuno: la modifica riguarda solo `README.md` del meta-repo; `api` e `web` non si toccano.

## Passi
1. In `README.md` (meta-repo), in fondo al file e dopo la sezione esistente con il comando `git clone`, aggiungere una riga vuota e poi `## Prova chiusura thread`, seguita da una riga vuota e dalla sola riga `Thread chiuso e riaperto da ctb-e2e.`.
2. Verificare con `git diff` che il diff tocchi solo `README.md` e che non compaiano modifiche ai puntatori di `api` e `web`.
3. Nell'execute: commit nel meta-repo `[T-4a7171b9] Aggiunge la sezione di prova chiusura thread al README`, aggiungendo solo `README.md` e `features/T-4a7171b9/decisions.md` (con `git add` sui file esatti, mai `git add -A`).
4. Build e test: non ci sono comandi di build né test per un README; l'esito è verificato rileggendo il file. Nessun test automatico nuovo, perché la modifica è banale.

## Fonti
- Richiesta nel thread (job plan T-4a7171b9): sezione e riga da aggiungere, vincolo di non toccare i submodule.
- `CLAUDE.md` del meta-repo: struttura, convenzioni e lingua; nessuna regola specifica sul README.
- `README.md` del meta-repo: contenuto attuale; la nuova sezione va in fondo, con intestazione `##` come standard del file (il file oggi usa solo il titolo `#`, quindi `##` è la scelta minima).
- `features/_template/plan.md`, `features/_template/spec.md`, `features/T-9dfe1d36/decisions.md`: struttura dei file della feature.
- Allegati in `/work/inputs`: nessuno trovato.

Scelte prese dal piano senza domanda (la richiesta le lascia implicite, non sono in conflitto con le fonti):
- la sezione va in fondo al README;
- il titolo è `## Prova chiusura thread`, con il testo esatto della richiesta, punto finale compreso.

## Rischio
Livello: verde
- Costi: nessuno; una riga di testo e una sezione in un file.
- Complessità: minima, nessuna logica, nessun codice.
- Sicurezza: nessun dato sensibile; il testo è fisso e non contiene segreti né istruzioni.
- Accoppiamento: nessuno; il README non è letto da altro codice né dai test dei submodule.

## Domande aperte
<!-- Nessuna: non ci sono contraddizioni tra richiesta, spec, decisioni, CLAUDE.md e codice. -->
