# T-6c861d93 — Sezione "Prove automatiche" nel README

## Richiesta
Il team ha chiesto nel thread Teams: aggiungere al README del meta-repo una sezione "Prove automatiche" di due righe che spieghi che il canale di prova riceve messaggi del programma ctb-e2e. Non toccare i submodule.

## Criteri di accettazione
- WHEN il README del meta-repo viene aperto, il README SHALL contenere una sezione con titolo `## Prove automatiche`.
- Il testo della sezione SHALL dire che il canale di prova riceve messaggi del programma `ctb-e2e`, con il nome scritto tra apici inversi.
- Il testo della sezione SHALL contenere una riga che dica che le PR delle prove restano aperte.
- Il testo della sezione SHALL occupare due righe più la riga sulle PR, salvo diversa risposta a D2 del piano.
- WHERE la modifica è applicata, il job SHALL cambiare solo `README.md` del meta-repo (e `features/T-6c861d93/`), senza toccare `api/` né `web/`.
