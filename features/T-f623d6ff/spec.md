# T-f623d6ff — Prova chiusura thread nel README del meta-repo

## Richiesta
Nel thread Teams il team chiede di aggiungere al README del meta-repo una sezione "Prova chiusura thread" con la sola riga "Thread chiuso e riaperto da ctb-e2e.", senza toccare i submodule e senza aggiungere altro. Link al thread: non fornito nel messaggio del job.

Repository e branch di partenza: `.` → `develop`; `api` e `web` non coinvolti.

## Criteri di accettazione
- WHEN il file `README.md` del meta-repo viene letto, il sistema SHALL contenere una sezione con titolo `## Prova chiusura thread`.
- WHEN la sezione "Prova chiusura thread" viene letta, il sistema SHALL contenere la riga `Thread chiuso e riaperto da ctb-e2e.` come unico contenuto della sezione.
- WHILE la modifica è in corso, il sistema SHALL lasciare invariato il contenuto del README esistente, salvo l'aggiunta della sezione nel punto scelto in D1.
- IF il diff del meta-repo contiene file diversi da `README.md` e da `features/T-f623d6ff/` THEN l'execute SHALL fermarsi e segnalarlo nell'esito, senza committare.
- IF il diff del meta-repo contiene modifiche ai puntatori dei submodule `api` o `web` THEN l'execute SHALL fermarsi e segnalarlo nell'esito, senza committare.
