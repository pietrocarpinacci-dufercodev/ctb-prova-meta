# e2e-328a3700 — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo; `api` e `web` non si toccano.

## Passi
1. Aggiungere in fondo a `README.md` la sezione `## Prova comandi` con una riga di testo (contenuto da D1, non ancora deciso).
2. Verificare a mano con `git diff README.md` che l'unica modifica sia l'aggiunta (nessuna riga esistente cambiata) e che non compaiano modifiche ai submodule.
3. Nell'execute: lavoro solo documentale, nessun codice; il CLAUDE.md chiede la delega a `backend-dev` per il lavoro sul codice, quindi qui si lavora inline e lo si scrive nell'esito. Aggiornare `decisions.md` e scrivere `/work/out/meta.md`. Nessun `/work/out/<nome>.md`, perché nessun submodule è toccato.

## Test e2e
Nessuno: la modifica è una sezione di testo nel README del meta-repo. Lo stack e2e del `CLAUDE.md` (`compose.yaml`, profilo `e2e`, `dotnet test e2e`) verifica il comportamento dell'API e non legge il README, quindi il test non può rilevare questa modifica.

## Fonti
- `features/e2e-328a3700/` (creata in questo job, senza decisioni precedenti da rispettare).
- `README.md` del meta-repo (contenuto attuale: titolo, descrizione dei due submodule, comando di clone).
- `CLAUDE.md` del meta-repo: sezioni "Struttura", "Comandi" e "Stack e test e2e".
- `features/T-9dfe1d36/decisions.md`, `spec.md`, `plan.md` e `features/_template/*`: solo per il formato dei file; nessuna decisione in conflitto.
- Nessun allegato di `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: una riga di markdown, nessun costo di build o runtime.
- Complessità: minima, nessun codice.
- Sicurezza: nessuna; il testo non deve contenere segreti né dati reali (regola del progetto: solo dati di prova).
- Accoppiamento: nessuno con i submodule; il README è citato solo come documentazione.

## Domande aperte
- [ ] D1: Quale testo deve contenere la riga della sezione "Prova comandi"? La richiesta non lo specifica (es. una frase fissa o un comando da provare). — fonti: richiesta nel thread vs spec (testo non specificato)
