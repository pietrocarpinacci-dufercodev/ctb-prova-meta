# T-09a8da49 — Piano

## Submodule coinvolti
- api: enum `Priority` (`low`/`medium`/`high`, serializzato come stringa) nel record `Todo`, `priority` facoltativo in `POST /api/todos`, endpoint dedicato per cambiarla, filtro `?priority=` su `GET /api/todos`, test xUnit e `README.md`.
- web: `priority` in `addTodo` (`src/todos.js`), funzione per l'etichetta, menu nel form (`src/index.html`), etichetta colorata in `src/app.js` e `src/style.css`, test in `tests/todos.test.js`.

## Passi
1. api, test prima (TDD) in `tests/CtbProva.Api.Tests/TodoApiTests.cs`: creazione con priorità, creazione senza priorità (default D1), priorità non valida in creazione → 400, endpoint dedicato (200, 404, 400), filtro `?priority=` (valido e, secondo D5, non valido), ordine dell'elenco secondo D2.
2. api, `src/CtbProva.Api/Program.cs`:
   - `enum Priority { Low, Medium, High }` e `JsonStringEnumConverter` con naming camelCase tramite `ConfigureHttpJsonOptions`, così il JSON usa `"low"`, `"medium"`, `"high"`;
   - `record Todo(int Id, string Title, bool Done, Priority Priority)`; `NewTodo` riceve `string? Priority`, validato a mano per restituire un `ValidationProblem` sul campo `priority` (come oggi per `title`) invece dell'errore generico di binding;
   - `TodoStore.Add(title, priority)` e `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`;
   - endpoint dedicato secondo D4 (proposta: `PUT /api/todos/{id}/priority` con body `{ "priority": "high" }`);
   - `GET /api/todos` con parametro facoltativo `priority` (D5) e ordine secondo D2.
3. api, `README.md`: tabella degli endpoint aggiornata con campo, filtro ed endpoint nuovo.
4. web, test prima in `tests/todos.test.js`: `addTodo` invia la priorità scelta, `priorityLabel` restituisce l'etichetta per i tre valori, ordinamento secondo D2.
5. web, `src/todos.js`: `addTodo(title, priority, fetchImpl)` (aggiornare la chiamata in `app.js`), costante con i tre valori ed etichette (lingua secondo D3), `sortTodos` aggiornata se D2 lo richiede.
6. web, `src/index.html`: `<select id="priority">` con etichetta accessibile nel form, preselezionato sul default D1.
7. web, `src/app.js` e `src/style.css`: in ogni `<li>` uno `<span class="priority priority-<valore>">` con l'etichetta testuale; colori proposti verde (bassa), ambra (media), rosso (alta), con contrasto leggibile.
8. Verifica: `dotnet test api` e `npm test --prefix web`. Il progetto `e2e` non cambia.

## Test e2e
Nessuno: la richiesta nel thread esclude esplicitamente i test e2e e l'avvio dello stack; il cambio è coperto dai test di integrazione dell'api (`WebApplicationFactory`) e dai test unitari del web.

## Fonti
- Richiesta nel thread della feature (nessun allegato in `/work/inputs` usato).
- `CLAUDE.md` del meta-repo: contratto API da riportare in `web/src/todos.js` e nei test di entrambi; comandi di test; sezione "Stack e test e2e".
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `e2e/ApiTests.cs` (solo `/api/health`, non toccato dal cambio).
- `features/T-9dfe1d36/decisions.md`: nessun conflitto (delega a `backend-dev` nell'execute).

## Rischio
Livello: verde
- Costi: nessuno; dati in memoria, nessuna dipendenza nuova.
- Complessità: bassa; un campo, un endpoint, un filtro, un menu e uno stile.
- Sicurezza: nessun impatto; input validato lato API (400 sui valori non validi), nessun segreto.
- Accoppiamento: cambia il contratto fra api e web (campo `priority` in risposta e in creazione); i due submodule vanno aggiornati insieme. Con `priority` facoltativo in creazione il web attuale continua a funzionare.

## Domande aperte
- [ ] D1: Qual è la priorità di default quando la creazione non la specifica (e quindi anche quella preselezionata nel menu del web)? Proposta: media. — fonti: richiesta nel thread ("non abbiamo deciso la priorità di default") vs criteri di creazione della spec
- [ ] D2: In che ordine va l'elenco? Proposta: l'API mantiene l'ordine per id; il web ordina prima i non fatti, poi per priorità decrescente (alta → bassa), poi per id. — fonti: richiesta nel thread ("non abbiamo deciso l'ordine dell'elenco") vs `TodoStore.All()` e `sortTodos` attuali (stato, poi id)
- [ ] D3: I valori JSON di `priority` sono in inglese (`low`/`medium`/`high`) con etichette italiane nell'interfaccia (bassa/media/alta), oppure vanno in italiano anche nel JSON? Proposta: JSON in inglese, etichette UI in italiano come il resto della pagina (`lang="it"`, "Aggiungi", "Fatto"). — fonti: richiesta nel thread ("valori bassa, media e alta") vs regola di lingua del bot (testi nel codice in inglese) e UI esistente in italiano
- [ ] D4: Forma dell'endpoint dedicato: `PUT /api/todos/{id}/priority` con body `{ "priority": "high" }` (proposta), oppure `POST` come l'esistente `/api/todos/{id}/done`, o `PATCH`? — fonti: richiesta nel thread ("endpoint dedicato") vs convenzione esistente in `Program.cs` (`POST .../done`)
- [ ] D5: Con `GET /api/todos?priority=<valore non valido>` l'API risponde 400 (proposta) o ignora il filtro e restituisce tutto? E serve filtrare per più priorità insieme? Proposta: un solo valore. — fonti: richiesta nel thread ("filtrare l'elenco per priorità") vs spec (comportamento sugli errori non specificato)
- [ ] D6: Nel web servono anche il cambio di priorità di un todo esistente e il filtro per priorità, o solo etichetta colorata e menu in creazione (proposta)? — fonti: richiesta nel thread (web: solo etichetta e menu) vs funzioni nuove dell'API (endpoint dedicato e filtro)
