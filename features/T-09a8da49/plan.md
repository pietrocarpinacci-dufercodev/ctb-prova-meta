# T-09a8da49 — Piano

## Submodule coinvolti
- api: enum `Priority` (`low`/`medium`/`high`, serializzato come stringa) nel record `Todo`, `priority` facoltativo in `POST /api/todos`, endpoint dedicato per cambiarla, filtro `?priority=` su `GET /api/todos`, test xUnit e `README.md`.
- web: `priority` in `addTodo` (`src/todos.js`), funzione per l'etichetta, menu nel form (`src/index.html`), etichetta colorata in `src/app.js` e `src/style.css`, test in `tests/todos.test.js`.

## Passi
1. api, test prima (TDD) in `tests/CtbProva.Api.Tests/TodoApiTests.cs`: creazione con priorità, creazione senza priorità (default `medium`, D1), priorità non valida in creazione → 400, `PUT /api/todos/{id}/priority` (200, 404, 400), filtro `?priority=` (valido → solo quei todo; non valido → 400, D5), elenco senza filtro ordinato per id (D2). Il test esistente deserializza `Todo`: va aggiornato con il campo nuovo.
2. api, `src/CtbProva.Api/Program.cs`:
   - `enum Priority { Low, Medium, High }` e `JsonStringEnumConverter` con naming camelCase tramite `ConfigureHttpJsonOptions`, così il JSON usa `"low"`, `"medium"`, `"high"`;
   - `record Todo(int Id, string Title, bool Done, Priority Priority)`; `NewTodo` riceve `string? Priority`, validato a mano per restituire un `ValidationProblem` sul campo `priority` (come oggi per `title`) invece dell'errore generico di binding;
   - `TodoStore.Add(title, priority)` e `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`;
   - `PUT /api/todos/{id}/priority` con body `{ "priority": "high" }` (D4): 404 se il todo non esiste, 400 se la priorità manca o non è valida;
   - `GET /api/todos` con parametro facoltativo `priority` a valore singolo, 400 se non valido (D5); ordine per id invariato (D2).
3. api, `README.md`: tabella degli endpoint aggiornata con campo, filtro ed endpoint nuovo.
4. web, test prima in `tests/todos.test.js`: `addTodo` invia la priorità scelta, `priorityLabel` restituisce bassa/media/alta per `low`/`medium`/`high`, `sortTodos` ordina non fatti prima, poi priorità alta → bassa, poi id (D2); aggiornare il test esistente di `sortTodos`.
5. web, `src/todos.js`: `addTodo(title, priority, fetchImpl)` (aggiornare la chiamata in `app.js` e i test esistenti), mappa valori → etichette italiane (D3), `sortTodos` con la priorità come secondo criterio (D2).
6. web, `src/index.html`: `<select id="priority">` con etichetta accessibile nel form, opzioni bassa/media/alta con valori `low`/`medium`/`high`, preselezionato su media (D1). Nessun controllo per cambiare priorità o filtrare (D6).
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
- [x] D1: Qual è la priorità di default quando la creazione non la specifica (e quindi anche quella preselezionata nel menu del web)? — risposta: media (`medium`), come proposto.
- [x] D2: In che ordine va l'elenco? — risposta: come proposto, l'API mantiene l'ordine per id; il web ordina prima i non fatti, poi per priorità decrescente (alta → bassa), poi per id.
- [x] D3: I valori JSON di `priority` sono in inglese o in italiano? — risposta: come proposto, JSON in inglese (`low`/`medium`/`high`), etichette UI in italiano (bassa/media/alta) come il resto della pagina.
- [x] D4: Forma dell'endpoint dedicato? — risposta: come proposto, `PUT /api/todos/{id}/priority` con body `{ "priority": "high" }`.
- [x] D5: Comportamento del filtro con valore non valido e con più valori? — risposta: come proposto, 400 con valore non valido; un solo valore per richiesta.
- [x] D6: Nel web servono anche cambio di priorità e filtro? — risposta: come proposto, no: solo etichetta colorata e menu in creazione.
