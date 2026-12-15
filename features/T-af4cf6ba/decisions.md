# T-af4cf6ba — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Formato CSV preso da `dati.csv`: intestazione `titolo,priorita`, separatore virgola, LF, UTF-8 senza BOM, escape RFC 4180 solo quando serve | bot (piano) | È l'unico esempio di formato fornito; l'escape evita righe rotte con titoli che contengono virgole |
| 2026-12-15 | Nessuna libreria CSV: serializzazione a mano nell'endpoint | bot (piano) | Due colonne, poche righe di codice; nessuna dipendenza nuova |
| 2026-12-15 | Valori ammessi della priorità: `bassa`, `media`, `alta`, tenuti in italiano come nei dati | bot (piano) | `requisiti.pdf`; sono valori di dato, non identificatori del codice |
