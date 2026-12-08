# T-09a8da49 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Nessun test e2e e nessun avvio dello stack | thread | Richiesta esplicita nel thread |
| 2026-12-08 | `priority` facoltativo in `POST /api/todos` (vale il default di D1) | bot (piano) | Il contratto resta compatibile con i client che non mandano il campo |
| 2026-12-08 | Etichetta della priorità mostrata come testo oltre che come colore | bot (piano) | Accessibilità: il solo colore non basta |
| 2026-12-08 | Priorità di default `medium`, anche preselezionata nel menu del web (D1) | thread | Proposta del piano accettata |
| 2026-12-08 | API ordinata per id; web ordinato per stato, poi priorità alta → bassa, poi id (D2) | thread | Proposta del piano accettata |
| 2026-12-08 | Valori JSON in inglese (`low`/`medium`/`high`), etichette UI in italiano (D3) | thread | Proposta del piano accettata; rispetta la regola di lingua e la UI esistente |
| 2026-12-08 | Endpoint dedicato `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D4) | thread | Proposta del piano accettata |
| 2026-12-08 | Filtro `?priority=` a valore singolo, 400 se non valido (D5) | thread | Proposta del piano accettata |
| 2026-12-08 | Nel web solo etichetta colorata e menu in creazione, niente cambio priorità né filtro (D6) | thread | Proposta del piano accettata |
| 2026-12-08 | `priority` accettato solo come uno dei tre nomi, senza distinguere maiuscole e minuscole; numeri, nomi combinati e stringa vuota → 400; `null` in creazione = default `medium` | bot (execute) | `Enum.TryParse` da solo accetterebbe anche `"1"` e `"Low, High"` |
| 2026-12-08 | In `PUT /api/todos/{id}/priority` la priorità si valida prima di cercare il todo: id inesistente con priorità non valida → 400 | bot (execute) | Validazione dell'input al confine prima dell'accesso ai dati |
| 2026-12-08 | Il messaggio di validazione nuovo è in inglese; quello esistente sul titolo resta in italiano | bot (execute) | Regola di lingua del bot per i testi nel codice; il testo esistente non si tocca |
| 2026-12-08 | Implementazione delegata al subagent `backend-dev` | bot (execute) | Regola del CLAUDE.md del meta-repo |
