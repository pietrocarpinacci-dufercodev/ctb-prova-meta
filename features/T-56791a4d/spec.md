# T-56791a4d — Sezione "Prove automatiche" nel README

## Richiesta
Aggiungere al README del meta-repo una sezione "Prove automatiche" di due righe che spieghi che il canale di prova riceve messaggi del programma `ctb-e2e`. Non toccare i submodule. Richieste successive: scrivere il nome del programma tra apici inversi; aggiungere una riga sul fatto che le PR delle prove restano aperte. (Thread Teams della feature T-56791a4d.)

## Criteri di accettazione
- WHEN la feature è completata, il `README.md` del meta-repo SHALL contenere una sezione con titolo `Prove automatiche`.
- Il testo della sezione SHALL dire che il canale di prova riceve messaggi del programma `ctb-e2e` (numero di righe in attesa di D2: tre se la riga sulle PR si aggiunge, due se rientra nel testo iniziale).
- Il testo della sezione SHALL contenere una riga che dica che le PR delle prove automatiche restano aperte.
- WHERE la sezione è presente, il nome del programma SHALL comparire tra apici inversi (`` `ctb-e2e` ``).
- IF la modifica è applicata THEN i submodule `api` e `web` SHALL restare invariati.
