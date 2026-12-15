# T-0043ae86 — Piano

## Submodule coinvolti
- Nessuno: la richiesta modifica solo il `README.md` del meta-repo; `api` e `web` non si toccano.

## Passi
1. In `README.md` (meta-repo, branch `claude/T-0043ae86` da `develop`), dopo il blocco di codice con il comando `git clone`, aggiungere in fondo al file una riga vuota, il titolo `## Prova chiusura thread` e la riga "Thread chiuso e riaperto da ctb-e2e." Nessun'altra modifica al file.
2. Verificare nel diff del meta-repo che siano presenti solo `README.md` e i file in `features/T-0043ae86/`, e che i puntatori `api` e `web` non cambino.
3. Commit locale in italiano con messaggio `[T-0043ae86] Aggiunge la sezione "Prova chiusura thread" al README`, includendo solo `README.md` (più `features/T-0043ae86/decisions.md` se aggiornato). Nessun `git add -A`.
4. Nell'execute, la PR descrive la modifica in `/work/out/meta.md`; nessun file in `/work/out/` per i submodule, perché non ne vengono toccati.

## Test e2e
Nessuno: la modifica riguarda solo la documentazione del meta-repo (un file markdown). Né il codice dell'API né la pagina web né lo stack del compose cambiano, quindi lo stack e2e non verificherebbe nulla di diverso da prima.

## Fonti
- Richiesta del job plan (thread Teams della feature T-0043ae86; nessun allegato in `/work/inputs`, cartella vuota).
- `README.md` del meta-repo (contenuto attuale, sezione unica con il comando di clone).
- `CLAUDE.md` del meta-repo: sezioni "Struttura" e "Stack e test e2e" (per la scelta dei test e2e).
- `features/_template/*` e `features/T-9dfe1d36/*` (formato dei file della feature).

## Rischio
Livello: verde
- Costi: una riga di testo in un file markdown; nessun costo di build o di runtime.
- Complessità: nulla; nessuna logica, nessuna dipendenza.
- Sicurezza: nessuna; il testo è fisso e non contiene segreti.
- Accoppiamento: nessuno con i submodule né con altre feature; il README non è letto da nessun codice.

## Domande aperte
Nessuna domanda aperta: la richiesta è unica e non contraddice spec, decisioni di altre feature o CLAUDE.md. Il livello del titolo (`##`) è stato deciso nel piano (vedi `decisions.md`).
