# T-b108226a — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Intestazione e separatore del CSV presi da `dati.csv` (`titolo,priorita`, virgola) | bot (piano) | È il formato allegato nel thread |
| 2026-12-08 | Valori della priorità `bassa`, `media`, `alta` | bot (piano) | `requisiti.pdf` allegato |
| 2026-12-08 | Escape RFC 4180 e prefisso `'` per i titoli che iniziano con `= + - @` | bot (piano) | Correttezza del CSV e prevenzione di formula injection |
| 2026-12-08 | Nessuna libreria CSV: `StringBuilder` e `Results.Text` | bot (piano) | Due colonne non giustificano una dipendenza |
