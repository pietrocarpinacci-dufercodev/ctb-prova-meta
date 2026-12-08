# T-e0aeea71 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Priorità come stringa validata contro un elenco chiuso, senza enum con converter JSON | bot (piano) | Il JSON coincide con i valori del thread, meno codice |
| 2026-12-08 | Test e2e solo sull'API: il web non è nello stack compose | bot (piano) | `compose.yaml` avvia solo `api`, `postgres`, `mailpit` |
| 2026-12-08 | Priorità di default `media`, anche come preselezione del menu web (D1) | thread | Proposta del piano accettata |
| 2026-12-08 | Ordine dell'elenco invariato in API e web (D2) | thread | Proposta del piano accettata |
| 2026-12-08 | Valori JSON in italiano: `bassa`, `media`, `alta`; codice in inglese (D3) | thread | Proposta del piano accettata, valori come nel thread |
| 2026-12-08 | Endpoint di modifica `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D4) | thread | Proposta del piano accettata |
| 2026-12-08 | Filtro a valore singolo `?priority=`, 400 se il valore non è ammesso (D5) | thread | Proposta del piano accettata |
| 2026-12-08 | Nel web niente filtro né modifica della priorità per ora (D6) | thread | Proposta del piano accettata |
| 2026-12-08 | Colori: bassa verde, media ambra, alta rosso, sempre con il testo (D7) | thread | Proposta del piano accettata |
| 2026-12-08 | La priorità si mostra anche sui todo fatti (D7, parte senza proposta) | bot (piano) | Scelta più semplice, come chiesto nel thread: nessuna condizione nel rendering |
