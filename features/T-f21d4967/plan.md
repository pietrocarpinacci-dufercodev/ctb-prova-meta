# T-f21d4967 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. In `README.md` aggiungere in fondo (dopo il blocco `git clone`) la sezione `## Prove automatiche` di due righe, in italiano, che dica che il canale di prova riceve messaggi del programma `ctb-e2e`, scritto sempre con il nome tra apici inversi. Aggiungere una riga che dica che le PR delle prove restano aperte (numero totale di righe da confermare con D4; testo definitivo dopo la risposta a D1 e D2).
2. Verificare che il README abbia la sezione con il numero di righe concordato (D4) e che `git status` dei submodule `api` e `web` sia pulito.
3. Nell'execute scrivere `/work/out/meta.md` (nessuna PR per i submodule).

## Fonti
- `README.md` e `CLAUDE.md` del meta-repo (nessuna regola in conflitto).
- `features/T-9dfe1d36/decisions.md` (nessuna contraddizione).
- Nessun allegato in `/work/inputs` usato. Una ricerca nei file `.md` non ha trovato riferimenti a `ctb-e2e` né a "canale di prova".

## Rischio
Livello: verde
- Costi: trascurabili, una sezione di documentazione.
- Complessità: minima, un solo file di testo.
- Sicurezza: nessun segreto né comando; il testo non deve riportare identificativi o URL del canale.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Quale canale è "il canale di prova" (nome o descrizione, es. canale Teams)? Nel repo non è definito e non va inventato — fonti: richiesta vs README/CLAUDE.md
- [ ] D2: Cos'è `ctb-e2e` e va descritto in qualche modo (es. "programma di test end-to-end")? Nel repo non risulta — fonti: richiesta vs README/CLAUDE.md
- [ ] D3: Dove va la sezione nel README (in fondo o dopo l'introduzione)? Si assume in fondo — fonti: richiesta vs README
- [ ] D4: La riga sulle PR delle prove che restano aperte porta la sezione a tre righe, oppure le righe restano due in tutto (riga nuova al posto di una delle due, o contenuti uniti)? — fonti: prima richiesta del thread ("sezione di due righe") vs richiesta successiva ("aggiungi una riga")
