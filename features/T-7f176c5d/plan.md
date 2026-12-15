# T-7f176c5d — Piano

## Submodule coinvolti
Nessuno: la richiesta tocca solo il `README.md` del meta-repo.

## Passi
1. Eseguire nel container del job `docker run --rm -e N=qbofwzujlj17 alpine:3.20 sh -c 'echo "$N" | rev'` e salvare lo stdout esatto (atteso `71jlujzwfobq`, ma fa fede l'output reale).
2. Se il comando fallisce: fermarsi, riportare l'errore nel riepilogo e non modificare il README.
3. Aggiungere in fondo a `README.md` la sezione `## Prova Docker nel job` con il comando e l'output reale in blocchi di codice.
4. Committare solo `README.md` (e `features/T-7f176c5d/decisions.md` se cambia) con `[T-7f176c5d] Sezione "Prova Docker nel job" nel README`, aggiungendo i file per nome: niente `git add -A`, niente puntatori di `api`/`web` (nel working tree `api` risulta già modificato e non va committato).
5. Scrivere `/work/out/meta.md` con titolo e sezioni richieste; nessuna descrizione per i submodule.
6. Nel riepilogo finale riportare l'output esatto del comando.

## Test e2e
Nessuno: la modifica riguarda solo il README del meta-repo, l'API e il web non cambiano.

## Fonti
- Richiesta nel thread Teams della feature.
- `CLAUDE.md` del meta-repo (sezione "Stack e test e2e": Docker Hub già ammesso nei job Docker, D78).
- `README.md` del meta-repo.
- `features/T-9dfe1d36/decisions.md` (nessun conflitto).
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: un `docker run` di un'immagine alpine (~3 MB), trascurabile.
- Complessità: una sezione di README, nessun codice.
- Sicurezza: il comando non usa segreti né rete oltre al pull da Docker Hub (già ammesso); il valore `N` è un dato di prova.
- Accoppiamento: nessuno, i submodule non cambiano.

## Domande aperte
Nessuna. Nota: la regola del `CLAUDE.md` che chiede di delegare a `backend-dev` riguarda il lavoro sul codice; qui si modifica solo documentazione, quindi l'execute può lavorare senza agente e lo scriverà nell'esito.
