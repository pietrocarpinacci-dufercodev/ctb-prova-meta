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
| 2026-12-06 | `PUT /api/todos/{id}/priority`: prima il 404 (todo inesistente), poi la validazione della priorità (400) | bot (execute) | La spec non fissa l'ordine; la risorsa assente prevale, come negli altri endpoint |
| 2026-12-06 | `GET /api/todos?priority=` con valore non ammesso risponde con lo stesso ValidationProblem sulla chiave `priority` di POST e PUT | bot (execute) | La spec chiede solo 400; un solo messaggio di errore per i tre punti |
| 2026-12-06 | Nel web le opzioni del `<select>` sono generate in `app.js` da `PRIORITY_LABELS`; `addTodo` ha `priority` con default `DEFAULT_PRIORITY` | bot (execute) | Un'unica fonte per valori ed etichette; i chiamanti senza priorità restano validi |
| 2026-12-06 | L'etichetta di priorità sta dentro lo span del titolo, `inline-block`, con colore anche per i todo fatti | bot (execute) | Non sbilancia il layout flex della riga e non eredita il barrato; il colore resta distinto per valore |
| 2026-12-06 | Il messaggio di validazione nuovo della priorità è in inglese; il messaggio esistente sul titolo resta com'è | bot (execute) | Regola delle lingue: testi nel codice in inglese; il testo esistente non si tocca |
