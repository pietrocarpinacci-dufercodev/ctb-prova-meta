# T-f21d4967 — Sezione "Prove automatiche" nel README

## Richiesta
Il team ha chiesto nel thread Teams di aggiungere al README del meta-repo una sezione "Prove automatiche" di due righe, che spieghi che il canale di prova riceve messaggi del programma ctb-e2e. Nessuna modifica ai submodule.

## Criteri di accettazione
- WHEN si apre `README.md` del meta-repo, il README SHALL contenere una sezione con titolo `## Prove automatiche`.
- Il corpo della sezione SHALL essere in italiano e lungo esattamente due righe di testo (da rivedere secondo la risposta a D4 del piano: la richiesta successiva aggiunge una riga).
- Il testo SHALL dire che il canale di prova riceve messaggi del programma `ctb-e2e`.
- Il nome del programma SHALL comparire nella sezione tra apici inversi (`` `ctb-e2e` ``), come richiesto nel thread.
- La sezione SHALL contenere una riga che dica che le PR delle prove restano aperte.
- Il job SHALL modificare solo `README.md` del meta-repo; `api/` e `web/` restano invariati e senza nuovi commit.
