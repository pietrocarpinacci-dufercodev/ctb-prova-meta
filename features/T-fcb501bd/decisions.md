# T-fcb501bd — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Nessun test e2e e nessun avvio dello stack | thread | Richiesta esplicita nel thread |
| 2026-12-15 | Priorità validata su una lista di stringhe ammesse, input non valido → 400 `ValidationProblem` | bot (piano) | Stesso schema della validazione di `title` in `Program.cs`, nessun converter |
| 2026-12-15 | Priorità di default `media`, anche come preselezione del menu web (D1) | thread | Proposta del piano accettata |
| 2026-12-15 | Web: da fare prima delle fatte, poi alta→media→bassa, poi id; API ordinata per id (D2) | thread / bot (piano) | Proposta accettata per il web; per l'API scelta più semplice, nessuna modifica all'ordine |
| 2026-12-15 | Valori `bassa`, `media`, `alta` nel JSON e come etichette della UI; identificatori in inglese (D3) | bot (piano) | Scelta più semplice su delega del thread: nessuna mappatura, UI già in italiano |
| 2026-12-15 | Endpoint `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D4) | thread | Proposta del piano accettata |
| 2026-12-15 | Filtro con valore non ammesso → 400; confronto case-sensitive ovunque (D5) | thread / bot (piano) | Proposta accettata; case-sensitive come scelta più semplice |
| 2026-12-15 | Il web non offre modifica della priorità né filtro (D6) | thread | Proposta del piano accettata, aderente alla richiesta |
| 2026-12-15 | Nell'execute tutto il codice (api e web) va delegato a `backend-dev` (D7) | bot (piano) | Scelta più semplice su delega del thread, coerente con il `CLAUDE.md` |
| 2026-12-15 | Nel web la priorità è mostrata come testo colorato, non solo come colore | bot (piano) | Accessibilità: il colore non deve essere l'unica informazione |
| 2026-12-15 | Nel web la regola `li.done span` diventa `li.done span:not(.priority)` | bot (execute) | Nei todo fatti l'etichetta di priorità resta colorata e non barrata |
| 2026-12-15 | Messaggio di validazione della priorità in inglese; quello esistente del titolo resta in italiano | bot (execute) | Regola di lingua del progetto: testi nel codice in inglese; il testo già esistente non si tocca |
| 2026-12-15 | Il filtro con valore vuoto (`?priority=`) risponde 400 come ogni valore non ammesso | bot (execute) | Comportamento conseguente alla D5, nessun caso speciale |
| 2026-12-15 | Il test richiesto sul rifiuto di una priorità non valida in creazione estende `Invalid_priority_on_create_is_rejected`, che esisteva già, con la verifica dell'errore sulla sola chiave `priority` | bot (followup) | Il 400 e la mancata creazione erano già coperti; mancava il criterio della spec "errore di validazione sul campo `priority`" |
