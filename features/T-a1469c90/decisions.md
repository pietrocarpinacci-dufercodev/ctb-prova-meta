# T-a1469c90 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-06 | Priorità rappresentata come stringa validata contro un elenco fisso, non come enum C# | bot (piano) | Niente convertitore JSON per gli enum né valori numerici accettati da `Enum.TryParse`; i test esistenti deserializzano `Todo` senza opzioni extra |
| 2026-12-06 | Nella pagina web la priorità è un'etichetta testuale colorata, non solo un colore | bot (piano) | Accessibilità: l'informazione non deve dipendere dal solo colore |
