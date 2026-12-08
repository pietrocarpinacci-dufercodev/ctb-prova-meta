# T-1396757d — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Eseguire nel terminale, una sola volta e senza variazioni, `docker run --rm -e N=e1vijoqr8j79 alpine:3.20 sh -c 'echo "$N" | rev'`; salvare stdout, stderr ed exit code.
2. Se l'exit code è 0: aggiungere in fondo a `README.md` la sezione `## Prova Docker nel job` con una riga di contesto (feature T-1396757d), il comando in un blocco `bash` e l'output esatto in un blocco di testo.
3. Se il comando fallisce: non toccare il README, riportare errore ed exit code nel riepilogo e in `/work/out/meta.md`.
4. Committare solo `README.md` (e `features/T-1396757d/decisions.md` se cambia) con `[T-1396757d] Sezione "Prova Docker nel job" nel README`; nessun puntatore di submodule.
5. Scrivere `/work/out/meta.md`; nessuna descrizione per `api` o `web`, che non vengono toccati.
6. Nel riepilogo finale riportare l'output esatto del comando.

Lavoro non di codice (solo documentazione): il subagent `backend-dev` non serve; l'execute lo scrive nell'esito.

## Test e2e
Nessuno: la richiesta non tocca `api` né `web`, cambia solo il README del meta-repo; lo stack del `compose.yaml` non è coinvolto.

## Fonti
- Richiesta nel thread Teams della feature.
- `CLAUDE.md` del meta-repo (sezione "Stack e test e2e": Docker Hub ammesso nei job Docker, D78; regola su `backend-dev`).
- `README.md` del meta-repo.
- `features/T-9dfe1d36/decisions.md` (nessun conflitto).
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: un pull di `alpine:3.20` (pochi MB) da Docker Hub, dominio già ammesso.
- Complessità: minima, una sezione nel README.
- Sicurezza: il container non monta volumi né usa segreti, `--rm` lo rimuove a fine esecuzione; il valore `N` è una stringa di prova.
- Accoppiamento: nessuno, i submodule restano invariati.

## Domande aperte
Nessuna.
