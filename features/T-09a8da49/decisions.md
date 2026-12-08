# T-09a8da49 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Nessun test e2e e nessun avvio dello stack | thread | Richiesta esplicita nel thread |
| 2026-12-08 | `priority` facoltativo in `POST /api/todos` (vale il default di D1) | bot (piano) | Il contratto resta compatibile con i client che non mandano il campo |
| 2026-12-08 | Etichetta della priorità mostrata come testo oltre che come colore | bot (piano) | Accessibilità: il solo colore non basta |
