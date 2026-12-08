# T-e0aeea71 — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo` e in `NewTodo`, validazione in creazione, endpoint `PUT /api/todos/{id}/priority`, filtro `?priority=` su `GET /api/todos`, test xUnit, README.
- web: `addTodo` con priorità in `web/src/todos.js`, menu nel form di `index.html`, etichetta colorata in `app.js` e `style.css`, test in `web/tests/todos.test.js`.

## Passi
1. api — modello: in `api/src/CtbProva.Api/Program.cs` aggiungere `Priority` al record `Todo` e un `Priority` opzionale a `NewTodo`. Valori come stringhe ammesse (`bassa`, `media`, `alta`, salvo D3) controllate da un set statico, senza enum con converter: il JSON resta identico ai valori del thread.
2. api — creazione: `POST /api/todos` usa la priorità ricevuta o il default (D1); valore non ammesso → `Results.ValidationProblem` sul campo `priority`, come già fatto per `title`.
3. api — modifica: nuovo `PUT /api/todos/{id:int}/priority` con body `{ "priority": "..." }` (D4) e metodo `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`: 404 se l'id non esiste, 400 se il valore manca o non è ammesso.
4. api — filtro: `GET /api/todos` accetta `string? priority` da query; se presente e ammesso filtra, se non ammesso 400 (D5), se assente tutto come oggi. Ordine secondo D2 (proposta: invariato, per id).
5. api — test (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`: creazione con priorità, creazione senza priorità (default), priorità non valida in creazione (400), modifica OK, modifica su id inesistente (404), modifica con valore non valido (400), filtro per priorità, filtro con valore non valido (400). Aggiornare `api/README.md`. Verifica: `dotnet test api`.
6. web — logica: in `web/src/todos.js` esportare `PRIORITIES` (`bassa`, `media`, `alta`) e `DEFAULT_PRIORITY` (D1); `addTodo(title, priority = DEFAULT_PRIORITY, fetchImpl)` invia `{ title, priority }`. Attenzione: oggi `fetchImpl` è il secondo parametro, quindi vanno aggiornati i test esistenti che lo passano. Se D2 sceglie un ordine per priorità, aggiornare `sortTodos` e il suo test.
7. web — UI: in `index.html` un `<select id="priority">` con `<label>` accessibile e le tre opzioni, preselezionato sul default; in `app.js` passare `select.value` ad `addTodo` e aggiungere a ogni `<li>` uno `<span class="priority priority-<valore>">` con il testo della priorità; in `style.css` tre colori (proposta: bassa grigio/verde, media ambra, alta rosso, contrasto AA), sempre con il testo accanto al colore (D7).
8. web — test in `web/tests/todos.test.js`: `addTodo` invia la priorità scelta e il default quando non è passata. Verifica: `npm test --prefix web`.
9. e2e: aggiungere i test della sezione "Test e2e" in `e2e/ApiTests.cs` (riusando `GetWhenReady`) ed eseguirli con lo stack del profilo `e2e`.
10. Aggiornare `features/T-e0aeea71/decisions.md` con le decisioni dell'execute; descrizioni PR in `/work/out/`.

## Test e2e
- `Create_with_priority_and_filter`: crea due todo con priorità diverse via `POST /api/todos` e verifica che `GET /api/todos?priority=alta` restituisca solo quello con `alta` — copre contratto JSON e filtro sull'immagine Docker reale dell'API.
- `Update_priority_endpoint`: crea un todo, chiama `PUT /api/todos/{id}/priority` e verifica con `GET /api/todos/{id}` la nuova priorità — copre il nuovo endpoint end-to-end.
- `Health_answers_200` (esistente): resta come controllo che lo stack sia pronto.
- Il web non è nello stack compose: nessun test e2e del web, la UI è coperta dai test `node --test` sulla logica.

## Fonti
- Richiesta nel thread Teams della feature (testo del messaggio del job); nessun allegato in `/work/inputs`.
- `CLAUDE.md` del meta-repo (struttura, contratto API↔web, sezione "Stack e test e2e").
- `api/src/CtbProva.Api/Program.cs`, `api/README.md`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `compose.yaml`, `e2e/ApiTests.cs`.
- `features/T-9dfe1d36/decisions.md` (agente `backend-dev` per l'execute; nessun agente Frontend, D4 di quella feature).

## Rischio
Livello: giallo
- Costi: bassi, nessuna dipendenza nuova né servizio esterno; dati in memoria.
- Complessità: bassa-media, un campo, un endpoint e un filtro più UI e test su due submodule.
- Sicurezza: nuovo input dall'esterno (body e query) validato contro un elenco chiuso; nessun dato sensibile.
- Accoppiamento: cambia il contratto API↔web (nuovo campo, nuovo endpoint, nuovo parametro di `addTodo`): le due PR vanno integrate insieme, come richiede il `CLAUDE.md`.

## Domande aperte
- [ ] D1: Qual è la priorità di default quando non viene indicata in creazione (proposta: `media`), oppure il campo deve essere obbligatorio con 400 se manca? Vale anche per la preselezione del menu nel web. — fonti: thread ("non abbiamo deciso quale debba essere la priorità di default") vs criteri di accettazione in `spec.md`
- [ ] D2: L'ordine dell'elenco cambia? Proposta: invariato (API per id, web prima da fare poi per id); in alternativa per priorità decrescente, e in quel caso va deciso se nell'API, nel web (`sortTodos`) o in entrambi e come si combina con fatto/da fare. — fonti: thread ("non abbiamo deciso … l'ordine dell'elenco") vs `TodoStore.All()` in `api/src/CtbProva.Api/Program.cs` e `sortTodos` in `web/src/todos.js`
- [ ] D3: I valori nel JSON dell'API restano in italiano (`bassa`, `media`, `alta`, come scritto nel thread) o vanno in inglese (`low`, `medium`, `high`) con etichette italiane solo nel web? Proposta: italiano come nel thread. — fonti: thread ("valori bassa, media e alta") vs regola di progetto "codice in inglese"
- [ ] D4: Forma dell'endpoint dedicato: proposta `PUT /api/todos/{id}/priority` con body `{ "priority": "alta" }`; in alternativa `POST /api/todos/{id}/priority` come l'esistente `/done`, o `PATCH`. — fonti: thread ("endpoint dedicato", forma non indicata) vs convenzione esistente `POST /api/todos/{id}/done` in `api/README.md`
- [ ] D5: Il filtro accetta un solo valore (`?priority=alta`) e un valore non ammesso dà 400 (proposta), oppure serve il filtro su più valori o un valore errato va ignorato? — fonti: thread ("filtrare l'elenco per priorità") vs `spec.md`
- [ ] D6: Il web deve offrire anche il filtro per priorità e la modifica della priorità di un todo esistente? Il thread chiede nel web solo visualizzazione e menu in creazione: proposta di non farli ora. — fonti: thread (parte web) vs parte API del thread (filtro e modifica)
- [ ] D7: Quali colori per le tre priorità (proposta: bassa verde, media ambra, alta rosso, sempre con il testo per non affidarsi solo al colore)? Anche i todo fatti mostrano la priorità? — fonti: thread ("un colore diverso") vs `web/src/style.css`
