# T-a1469c90 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-06 | Priorità rappresentata come stringa validata contro un elenco fisso, non come enum C# | bot (piano) | Niente convertitore JSON per gli enum né valori numerici accettati da `Enum.TryParse`; i test esistenti deserializzano `Todo` senza opzioni extra |
| 2026-12-06 | Nella pagina web la priorità è un'etichetta testuale colorata, non solo un colore | bot (piano) | Accessibilità: l'informazione non deve dipendere dal solo colore |
| 2026-12-06 | Priorità di default `medium`, preselezionata anche nel menu del web (D1) | thread | Proposta del piano accettata |
| 2026-12-06 | Ordine dell'elenco invariato: API per id, web prima le cose da fare poi per id (D2) | thread | Proposta del piano accettata |
| 2026-12-06 | Valori JSON `low`, `medium`, `high`; etichette "bassa", "media", "alta" solo nella pagina (D3) | thread | Proposta del piano accettata; rispetta la regola del codice in inglese |
| 2026-12-06 | Endpoint dedicato `PUT /api/todos/{id}/priority` con corpo `{ "priority": "..." }` (D4) | thread | Proposta del piano accettata |
| 2026-12-06 | Nel web solo etichetta colorata e menu in creazione; filtro e modifica della priorità solo nell'API (D5) | thread | Proposta del piano accettata; ambito della richiesta |
