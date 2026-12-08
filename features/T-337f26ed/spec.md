# T-337f26ed — Sezione "Prova chiusura thread" nel README del meta-repo

## Richiesta
Nel thread Teams (link non disponibile nel messaggio del job) il team chiede di aggiungere al README del meta-repo una sezione "Prova chiusura thread" con la sola riga "Thread chiuso e riaperto da ctb-e2e.". Niente altro: nessuna modifica ai submodule `api/` e `web/`.

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere esattamente una sezione di titolo `## Prova chiusura thread`.
- WHEN la sezione `## Prova chiusura thread` è presente, il sistema SHALL riportare come unico contenuto testuale la riga `Thread chiuso e riaperto da ctb-e2e.`.
- WHEN la sezione viene aggiunta, il sistema SHALL lasciare invariato il contenuto esistente del README (titolo, elenco dei submodule, branch base, comando di clone).
- IF la modifica produce altri file o altre righe oltre al README e ai file di `features/T-337f26ed/`, THEN il job SHALL essere considerato non conforme.
- WHERE la feature è implementata, il sistema SHALL non modificare i submodule `api/` e `web/` (nessun commit, nessun puntatore spostato).
