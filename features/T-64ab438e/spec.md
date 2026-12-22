# T-64ab438e — Sezione «Prova» nel README

## Richiesta
Dal thread Teams della feature T-64ab438e: «aggiungi al README una sezione «Prova» con una riga di testo». Risposte nel thread: il README è quello del meta-repo; il testo è quello proposto nel piano. Il link al thread non è disponibile nel job.

## Criteri di accettazione
- WHEN si apre il `README.md` del meta-repo, il README SHALL contenere un titolo di sezione `## Prova`, posto in fondo al file.
- WHEN si legge la sezione `## Prova`, la sezione SHALL contenere esattamente una riga di testo: `Sezione di prova per la verifica end-to-end di claude-teams-bridge.`
- IF la modifica tocca il README, THEN il resto del contenuto del README SHALL restare invariato.
- WHERE la modifica è solo documentale, i submodule `api` e `web` SHALL restare invariati.
