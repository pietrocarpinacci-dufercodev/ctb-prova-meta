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
| 2026-12-08 | Valori di `priority` confrontati in modo esatto (maiuscole/minuscole contano): `Alta` dà 400 | bot (execute) | Elenco chiuso come da D3, nessuna normalizzazione richiesta |
| 2026-12-08 | `PUT /api/todos/{id}/priority`: id inesistente dà 404 anche se il valore non è valido (controllo id prima del valore) | bot (execute) | Ordine dei criteri di accettazione; la spec non fissa il caso combinato |
| 2026-12-08 | Nuovi messaggi di validazione in inglese; "Il titolo è obbligatorio." resta invariato | bot (execute) | Indicazione dell'avvio dell'execute: codice e messaggi nuovi in inglese |
| 2026-12-08 | Web: priorità come etichetta con sfondo colorato e testo (bassa `#067647`/bianco 5.69:1, media `#fdb022`/`#1d2330` 8.54:1, alta `#b42318`/bianco 6.57:1) | bot (execute) | D7 con contrasto AA verificato; l'ambra come colore del testo non raggiunge AA |
| 2026-12-08 | Web: barrato e grigio dei todo fatti solo sul titolo, non sull'etichetta di priorità | bot (execute) | La regola `li.done span` avrebbe tolto il colore alla priorità |
| 2026-12-08 | Web: dopo l'invio il menu tiene l'ultima priorità scelta, si svuota solo il titolo | bot (execute) | Nessuna richiesta di reset; codice minimo |
| 2026-12-08 | Test sul rifiuto di priorità non valide in creazione: il test unitario esistente diventa `[Theory]` (`urgente`, `Alta`, vuota) e si aggiunge l'e2e `Create_with_invalid_priority_is_rejected` | bot (followup) | Richiesta del thread; il caso `urgente` era già coperto da un test unitario, quindi si coprono maiuscole, stringa vuota e immagine Docker reale |
