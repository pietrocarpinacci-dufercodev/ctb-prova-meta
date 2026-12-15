# T-76f22d1a — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Nessun test e2e e nessun avvio dello stack per questa feature | thread | Richiesta esplicita nel thread; copertura con i test unitari di api e web |
| 2026-12-15 | Valori di `priority` non ammessi rispondono 400 (creazione, modifica, filtro) | bot (piano) | Validazione all'ingresso coerente con il 400 attuale sul titolo vuoto |
| 2026-12-15 | Valori nel JSON `low`, `medium`, `high`, confronto esatto; etichette Bassa/Media/Alta solo nel web (D1) | thread (scelta più semplice delegata al bot) | Codice in inglese per regola del progetto; nessuna normalizzazione da mantenere |
| 2026-12-15 | Priorità opzionale in creazione, default `medium`; Media preselezionata nel web (D2) | thread (proposta accettata) | Retrocompatibile con i client che inviano solo il titolo |
| 2026-12-15 | Modifica con `PUT /api/todos/{id}/priority`, body `{ "priority": "..." }` (D3) | thread (proposta accettata) | Endpoint dedicato come richiesto |
| 2026-12-15 | Ordine dell'elenco invariato in API e web (D4) | thread (scelta più semplice delegata al bot) | Nessun cambio di comportamento non richiesto |
| 2026-12-15 | Nessun filtro né modifica della priorità nel web (D5, D6) | thread (scelta più semplice delegata al bot) | La richiesta li cita solo per l'API |
| 2026-12-15 | Messaggio di validazione su `priority` in inglese ("Priority must be one of: low, medium, high."), mentre quello esistente sul titolo resta in italiano | bot (execute) | Regola del progetto: testi nel codice in inglese; il messaggio esistente non è stato toccato |
| 2026-12-15 | Lo stile barrato/grigio dei todo fatti esclude l'etichetta di priorità (`li.done span:not(.priority)`) | bot (execute) | Mantiene leggibile il testo bianco sull'etichetta colorata |
| 2026-12-15 | Lavoro sul codice delegato al subagent `backend-dev` (api e web) | bot (execute) | Regola del `CLAUDE.md` del meta-repo |
