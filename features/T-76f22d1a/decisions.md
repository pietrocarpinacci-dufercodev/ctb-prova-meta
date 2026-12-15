# T-76f22d1a — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Nessun test e2e e nessun avvio dello stack per questa feature | thread | Richiesta esplicita nel thread; copertura con i test unitari di api e web |
| 2026-12-15 | Valori di `priority` non ammessi rispondono 400 (creazione, modifica, filtro) | bot (piano) | Validazione all'ingresso coerente con il 400 attuale sul titolo vuoto |
