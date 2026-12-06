# T-56791a4d — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` la sezione `## Prove automatiche` di due righe: il canale Teams di prova riceve messaggi del programma `ctb-e2e` (test automatici end-to-end del bridge), non di persone. Il nome del programma va scritto tra apici inversi, come richiesto nel thread.
2. Verificare che la sezione abbia due righe di testo e che `api/` e `web/` non risultino modificati (`git status`).
3. Scrivere la descrizione della PR in `/work/out/meta.md`.

## Fonti
- `README.md` (struttura attuale, nessuna menzione di `ctb-e2e`)
- `CLAUDE.md` del meta-repo
- `features/T-9dfe1d36/decisions.md` (nessun conflitto)
- Nessun allegato in `/work/inputs`

## Rischio
Livello: verde
- Costi: una modifica documentale di due righe.
- Complessità: minima.
- Sicurezza: nessun segreto né codice coinvolto.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Quale canale è "il canale di prova" (nome o descrizione da citare nel README) e cosa fa `ctb-e2e` oltre a inviare messaggi? Nel repo non c'è nessun riferimento, quindi il testo resterebbe generico — fonti: richiesta del thread vs README.md
