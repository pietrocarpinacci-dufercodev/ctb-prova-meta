# T-ccac11e9 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. Nel job execute lanciare `docker run --rm -e N=j9qx22jm3546 alpine:3.20 sh -c 'echo "$N" | rev'` e salvare stdout, stderr ed exit code così come sono.
2. Se il comando riesce, aggiungere in fondo a `README.md` la sezione `## Prova Docker nel job` con: il comando (blocco `bash`) e l'output esatto (blocco di testo). Se fallisce, non toccare il README e riportare l'errore nell'esito.
3. Aggiornare `features/T-ccac11e9/decisions.md` con eventuali decisioni nuove.
4. Committare nel meta-repo solo `README.md` e i file di `features/T-ccac11e9/` (messaggio `[T-ccac11e9] Sezione "Prova Docker nel job" nel README`), senza `git add -A`: il puntatore di `api` risulta modificato nel working tree di partenza e non va incluso.
5. Scrivere `/work/out/meta.md` e riportare nel riepilogo finale l'output esatto del comando.

Nota: niente subagent `backend-dev`, perché la modifica non tocca codice (solo documentazione del meta-repo).

## Test e2e
Nessuno: la feature non cambia codice né contratto dell'API, tocca solo `README.md`; il `docker run` richiesto è la verifica stessa.

## Fonti
- Richiesta nel thread Teams (messaggio del job plan).
- `CLAUDE.md` del meta-repo (sezioni "Agente di sviluppo" e "Stack e test e2e", D78 su Docker Hub ammesso nei job Docker).
- `README.md` del meta-repo.
- `features/T-9dfe1d36/decisions.md` (nessun conflitto).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: un solo `docker run` con `alpine:3.20` (pochi MB da Docker Hub, già ammesso).
- Complessità: minima, una sezione nel README.
- Sicurezza: il comando fa solo `echo | rev` di una stringa di prova in un container usa-e-getta (`--rm`), nessun segreto, nessuna rete oltre il pull dell'immagine.
- Accoppiamento: nessuno, submodule non toccati.

## Domande aperte
Nessuna.
