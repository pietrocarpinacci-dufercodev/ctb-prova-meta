# T-ee1493bc — Sezione "Prova valutazione piani" nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Link al thread: non fornito nel messaggio del job.

Branch di partenza: `.` → `develop`, `api` → `develop`, `web` → `develop`. Il lavoro va sul branch `claude/T-ee1493bc` del solo meta-repo.

## Criteri di accettazione
- WHEN il `README.md` del meta-repo viene letto, il README SHALL contenere una sezione con titolo `## Prova valutazione piani`.
- WHEN la sezione `## Prova valutazione piani` viene letta, la sezione SHALL contenere esattamente un paragrafo di testo non vuoto, in italiano (il testo è in attesa di risposta, vedi D1 in `plan.md`).
- WHEN la sezione viene aggiunta, il README SHALL mantenere invariato il resto del suo contenuto (nessuna riga rimossa o riordinata).
- IF una modifica della feature tocca i file dei submodule `api/` o `web/`, THEN l'esecuzione SHALL fermarsi e segnalarlo nell'esito, perché la richiesta esclude i submodule.
- WHILE la feature è in execute, il commit SHALL includere solo `README.md` (nessun `git add -A`, nessun puntatore di submodule modificato).
