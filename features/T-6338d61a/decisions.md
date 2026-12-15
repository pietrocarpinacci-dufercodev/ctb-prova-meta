# T-6338d61a — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Nessun test e2e e nessun avvio dello stack | thread | Richiesta esplicita nel thread |
| 2026-12-15 | Priorità come stringa da una lista chiusa di valori nel contratto JSON, senza enum né converter | bot (piano) | Modifica minima, valori leggibili, validazione con `ValidationProblem` come per `title` |
| 2026-12-15 | `priority` opzionale in `POST /api/todos` | bot (piano) | Compatibilità con client esistenti; il valore mancante prende il default di D1 |
| 2026-12-15 | Nel web la priorità è mostrata come testo oltre al colore | bot (piano) | Accessibilità: il colore non è l'unica informazione |
