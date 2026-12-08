# T-147b9839 — Sezione "Prove automatiche" nel README

## Richiesta
Il team ha chiesto nel thread Teams: aggiungere al README del meta-repo una sezione "Prove automatiche" di due righe che spieghi che il canale di prova riceve messaggi del programma ctb-e2e. Non toccare i submodule.

## Criteri di accettazione
- Il `README.md` del meta-repo SHALL contenere una sezione con titolo `## Prove automatiche`.
- La sezione SHALL essere lunga due righe di testo e SHALL spiegare che il canale di prova riceve messaggi del programma `ctb-e2e`.
- WHEN la sezione viene scritta, il nome del programma SHALL comparire tra apici inversi (`` `ctb-e2e` ``).
- Il testo della sezione SHALL essere in italiano.
- WHEN la feature è implementata, i submodule `api` e `web` SHALL restare invariati (nessun commit, nessun puntatore spostato).
- Le sezioni esistenti del `README.md` SHALL restare invariate.
