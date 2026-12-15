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
