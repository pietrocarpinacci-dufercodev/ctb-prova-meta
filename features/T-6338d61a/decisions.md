# T-6338d61a — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Nessun test e2e e nessun avvio dello stack | thread | Richiesta esplicita nel thread |
| 2026-12-15 | Priorità come stringa da una lista chiusa di valori nel contratto JSON, senza enum né converter | bot (piano) | Modifica minima, valori leggibili, validazione con `ValidationProblem` come per `title` |
| 2026-12-15 | `priority` opzionale in `POST /api/todos` | bot (piano) | Compatibilità con client esistenti; il valore mancante prende il default di D1 |
| 2026-12-15 | Nel web la priorità è mostrata come testo oltre al colore | bot (piano) | Accessibilità: il colore non è l'unica informazione |
| 2026-12-15 | Priorità di default `media`, anche preselezionata nel menu del web (D1) | thread | Proposta del piano accettata |
| 2026-12-15 | L'API resta in ordine di id; il web ordina per fatto, poi priorità decrescente, poi id (D2) | thread | Proposta del piano accettata |
| 2026-12-15 | Valori del contratto JSON in italiano: `bassa`, `media`, `alta`; identificatori del codice in inglese (D3) | thread | Proposta del piano accettata, come scritto nella richiesta |
| 2026-12-15 | Endpoint di modifica `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D4) | thread | Proposta del piano accettata |
| 2026-12-15 | Nel web niente filtro né modifica della priorità: solo visualizzazione e scelta in creazione (D5) | thread | Proposta del piano accettata, ambito della richiesta |
| 2026-12-15 | Body di `PUT /api/todos/{id}/priority` come record `PriorityChange(string? Priority)`; il valore si valida prima di cercare l'id (valore non valido su id inesistente → 400) | bot (execute) | Validazione dell'input prima dell'accesso ai dati, come in `POST /api/todos` |
| 2026-12-15 | Valori di priorità confrontati esattamente: niente trim né minuscole (`"Alta"` → 400); `"priority": null` in creazione vale come assente (`media`) | bot (execute) | Lista chiusa di valori, nessuna normalizzazione non chiesta |
| 2026-12-15 | Messaggio di errore della priorità in inglese (`Priority must be one of: bassa, media, alta.`) | bot (execute) | Regola di lingua: testi nel codice in inglese |
| 2026-12-15 | Nel web `addTodo(title, priority = "media", fetchImpl)`; colori delle etichette verde/ambra/rosso con testo bianco, contrasto ≥ 5,1:1 (WCAG AA) | bot (execute) | Default di D1 e leggibilità |
| 2026-12-15 | API sviluppata col subagent `backend-dev`; web sviluppato senza agente | bot (execute) | `backend-dev` è per .NET; nessun agente Frontend (T-9dfe1d36 D4) |
