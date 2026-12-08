# T-db8d00ff — Sezione "Prove automatiche" nel README

## Richiesta
Il team ha chiesto nel thread Teams: aggiungere al README del meta-repo una sezione "Prove automatiche" di due righe che spieghi che il canale di prova riceve messaggi del programma ctb-e2e. Non toccare i submodule.
Richieste successive nel thread: scrivere il nome del programma tra apici inversi; aggiungere alla sezione una riga sul fatto che le PR delle prove restano aperte.

## Criteri di accettazione
- WHEN si apre `README.md` del meta-repo, il README SHALL contenere una sezione con titolo `## Prove automatiche`.
- Il corpo della sezione SHALL avere il numero di righe deciso in D3 del piano (due in tutto oppure tre).
- Il testo della sezione SHALL dire che il canale di prova riceve messaggi del programma `ctb-e2e`, con il nome tra apici inversi.
- La sezione SHALL contenere una riga che dice che le PR delle prove restano aperte.
- Il testo esistente del README SHALL restare invariato.
- IF il job modifica file, THEN i submodule `api` e `web` SHALL restare invariati.
