# e2e-328a3700 — Sezione "Prova comandi" nel README del meta-repo

## Richiesta
Il team ha chiesto nel thread Teams (link non disponibile nel job) di aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo. Nessun submodule va toccato.

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere una sezione con titolo `## Prova comandi`.
- WHEN la sezione `## Prova comandi` è presente, il sistema SHALL contenere in essa una sola riga di testo non vuota, il cui contenuto è quello deciso in D1.
- WHEN la sezione viene aggiunta, il sistema SHALL collocarla in fondo a `README.md`, dopo il contenuto esistente (scelta di piano, vedi decisions.md).
- IF la modifica altera o rimuove righe già presenti in `README.md` THEN il sistema SHALL NOT completare il lavoro e SHALL segnalarlo.
- WHILE la feature è in esecuzione, il sistema SHALL NOT modificare il codice né i puntatori dei submodule `api` e `web`.
- WHEN il lavoro è completato, il sistema SHALL elencare nell'esito che nessun test e2e è stato eseguito e perché (vedi plan.md, sezione Test e2e).
