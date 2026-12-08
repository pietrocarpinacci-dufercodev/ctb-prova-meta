# e2e-0ae5ec2c — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo; `api/` e `web/` non si toccano.

## Passi
1. In `README.md` (radice del meta-repo), dopo il blocco `git clone`, aggiungere la sezione `## Prova comandi` con una sola riga di testo. Il testo della riga dipende dalla domanda D1.
2. Non modificare altri file: né `api/`, né `web/`, né `compose.yaml`, né `CLAUDE.md`.
3. Verificare a mano: rileggere `README.md` e controllare che l'unica differenza sia la nuova sezione (in execute: `git diff --stat` deve mostrare solo `README.md` e la cartella `features/e2e-0ae5ec2c/`).
4. Aggiornare `features/e2e-0ae5ec2c/decisions.md` con le decisioni prese (posizione della sezione, assenza di submodule e di test e2e).
5. In execute: committare solo `README.md` e `features/e2e-0ae5ec2c/` con messaggio `[e2e-0ae5ec2c] Sezione Prova comandi nel README`; nessun puntatore di submodule.
6. In execute: scrivere la descrizione PR in `/work/out/meta.md` (nessun file `/work/out/<nome>.md`, perché non ci sono submodule toccati).

## Test e2e
Nessuno: la modifica è solo documentale nel README del meta-repo; non tocca codice, contratto API, `compose.yaml` né lo stack e2e.

## Fonti
- Richiesta nel thread (job plan): aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo; non toccare i submodule.
- `README.md` del meta-repo (struttura attuale, nessuna sezione "Prova comandi" presente).
- `CLAUDE.md` del meta-repo: sezione "Struttura", "Comandi" e "Stack e test e2e" (letta per scegliere i test e2e).
- `features/_template/*` e `features/T-9dfe1d36/*` (formato di piano e decisioni).
- Allegati in `/work/inputs`: nessuno presente.
- Stato iniziale del repo (snapshot gitStatus): `M api`, cioè il submodule `api` risulta già modificato nel working tree; questo piano non lo tocca.

## Rischio
Livello: verde
- Costi: una sezione di una riga in un file markdown; nessun costo di build o runtime.
- Complessità: minima; nessuna logica né dipendenze.
- Sicurezza: nessun dato sensibile; il README non contiene segreti né configurazioni.
- Accoppiamento: nessuno con i submodule né con gli altri feature; il README è solo documentazione. Il `M api` iniziale è fuori da questa modifica e non va incluso nei commit.

## Domande aperte
- [ ] D1: Qual è il testo della riga sotto "Prova comandi"? Il thread chiede solo "una riga di testo" senza indicare il contenuto. — fonti: richiesta nel thread vs criteri della spec (nessun testo fissato)
