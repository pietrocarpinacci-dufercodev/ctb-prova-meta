# T-23d31cbb — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-06 | Formato CSV: intestazione `titolo,priorita`, separatore virgola, UTF-8, escape RFC 4180 (proposta, da confermare con D3) | bot (piano) | È il formato di `dati.csv`; l'escape evita righe rotte con titoli che contengono virgole |
| 2026-12-06 | Serializzazione CSV a mano in `Program.cs`, senza librerie nuove | bot (piano) | Due colonne: una libreria CSV sarebbe una dipendenza in più per poche righe |
| 2026-12-06 | `immagine-1.png` non usata come fonte di schema finché non arriva un'immagine leggibile (D4) | bot (piano) | Il file è un quadrato verde senza contenuto |
