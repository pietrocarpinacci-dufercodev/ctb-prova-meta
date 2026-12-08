# T-7fe4fd91 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Intestazioni del CSV in italiano (`titolo,priorita`) come in `dati.csv`, anche se il codice è in inglese | bot (piano) | Sono dati del formato richiesto, non identificatori del codice |
| 2026-12-08 | CSV costruito a mano con `StringBuilder`, senza librerie nuove | bot (piano) | Due colonne; l'escape RFC 4180 sta in poche righe testate |
| 2026-12-08 | Rotta `/api/todos/export` accanto a `/api/todos/{id:int}`: il vincolo `int` evita il conflitto, verificato da un test | bot (piano) | Nessun cambio alle rotte esistenti |
