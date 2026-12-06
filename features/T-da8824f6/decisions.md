# T-da8824f6 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-06 | Un valore di `priority` non valido (in creazione, nella modifica o nel filtro) risponde 400 con `ValidationProblem`, come il titolo vuoto | bot (piano) | Convenzione "validazione ai confini" di `backend-dev.md` |
| 2026-12-06 | `priority` facoltativo in creazione, per non rompere i client esistenti (salvo risposta diversa a D1) | bot (piano) | Contratto API↔web retrocompatibile |
| 2026-12-06 | Nel web la priorità si mostra come testo più colore, non solo colore | bot (piano) | Accessibilità |
| 2026-12-06 | Priorità di default `medium`, anche preselezionata nel menu del web (D1) | thread | Proposta del piano accettata |
| 2026-12-06 | Ordine dell'elenco invariato in API e web, nessun ordinamento per priorità (D2) | thread | Proposta del piano accettata |
| 2026-12-06 | Valori JSON `low`/`medium`/`high`, etichette italiane bassa/media/alta solo nel web (D3) | thread | Scelta più semplice, coerente col codice in inglese |
| 2026-12-06 | Endpoint dedicato `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D4) | thread | Proposta del piano accettata |
| 2026-12-06 | Nel web nessun filtro né modifica della priorità in pagina; `todos.js` espone `setPriority` per allineare il contratto (D5) | thread | Il web richiesto cita solo visualizzazione e menu in creazione |
| 2026-12-06 | Colori: grigio-verde bassa, ambra media, rosso alta, con etichetta testuale (D6) | thread | Proposta del piano accettata |
| 2026-12-06 | `backend-dev` per `api`, lavoro sul `web` senza agente, segnalato nell'esito (D7) | thread | L'agente è solo Backend (.NET); nessun agente Frontend (T-9dfe1d36 D4) |
| 2026-12-06 | La priorità in ingresso è accettata senza distinzione tra maiuscole e minuscole (`"High"` → `high`); in uscita è sempre minuscola | bot (execute) | Parsing unico e tollerante; nessun impatto sul web, che invia minuscolo |
| 2026-12-06 | Una priorità numerica nel JSON (`"priority": 1`) risponde 400 dal binding del framework, senza `ValidationProblem` con chiave `priority`; la stringa `"1"` dà invece il `ValidationProblem` | bot (execute) | La spec chiede solo 400; tenere il campo `string?` è la soluzione più semplice |
| 2026-12-06 | Messaggio d'errore della priorità nel codice in inglese ("Priority must be low, medium or high."); quello esistente del titolo resta in italiano | bot (execute) | Regola di lingua: testi nel codice in inglese, testo esistente invariato |
| 2026-12-06 | `addTodo(title, priority = "medium", fetchImpl)` nel web: la priorità è il secondo parametro, i test esistenti sono stati adattati | bot (execute) | Ordine naturale degli argomenti; `fetchImpl` resta l'ultimo, come nelle altre funzioni |
| 2026-12-06 | Test del web eseguiti con `npm test` in un container `node:22-alpine`: nel container del job c'è solo Node 18, senza npm | bot (execute) | `package.json` richiede Node >= 20 |
