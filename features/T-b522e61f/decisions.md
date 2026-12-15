# T-b522e61f — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Formato del CSV preso da `dati.csv` (intestazione `titolo,priorita`, virgola, LF); valori della priorità da `requisiti.pdf` | bot (piano) | Unici allegati leggibili; l'immagine non contiene uno schema (D1) |
| 2026-12-15 | CSV costruito a mano con escape RFC 4180, senza libreria | bot (piano) | Due colonne: una dipendenza non è giustificata |
| 2026-12-15 | La rotta `/api/todos/export` convive con `/api/todos/{id:int}` grazie al vincolo `int` | bot (piano) | Nessuna modifica alle rotte esistenti |
