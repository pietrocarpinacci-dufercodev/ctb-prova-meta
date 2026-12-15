# T-fcb501bd — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo`, validazione in creazione, endpoint dedicato di modifica, filtro `?priority=` su `GET /api/todos`, ordinamento (D2), test xUnit e README.
- web: `todos.js` (invio della priorità in `addTodo`, ordinamento in `sortTodos`, costanti dei valori), menu nel form di `index.html`, etichetta colorata in `app.js` e `style.css`, test in `tests/todos.test.js`.

## Passi
1. API, modello: aggiungere `Priority` a `Todo` e un `Priority?` facoltativo a `NewTodo`, con i tre valori come stringhe JSON (D3). Proposta: una costante `string[]` dei valori ammessi e la validazione su quella, senza enum con converter (meno codice, JSON già stringa).
2. API, creazione: `POST /api/todos` accetta `priority`; se assente usa il default (D1); se non ammessa risponde `ValidationProblem` sul campo `priority`, come già fa per `title`.
3. API, modifica: endpoint dedicato (proposta D4: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }`), 200 con il todo, 404 se l'id non esiste, 400 se il valore non è ammesso. `TodoStore.SetPriority(id, priority)` con lo stesso schema di `MarkDone`.
4. API, elenco: `GET /api/todos?priority=...` filtra; 400 su valore non ammesso; ordinamento secondo la D2 in `TodoStore.All()`.
5. API, test (TDD): creazione con e senza priorità, valore non valido in creazione, modifica ok / 404 / 400, filtro ok / 400, ordine dell'elenco. Aggiornare il test esistente se il record `Todo` lato test cambia forma.
6. API, README: tabella degli endpoint con `priority`, filtro e nuovo endpoint.
7. Web, logica (`todos.js`): costante `PRIORITIES`, `addTodo(title, priority, fetchImpl)` che invia `priority`, `sortTodos` secondo la D2. Nessuna funzione di modifica o filtro lato web (D7).
8. Web, UI: `<select id="priority">` nel form con i tre valori, preselezionato sul default; in `render` uno `<span class="priority priority-<valore>">` con il testo della priorità; colori in `style.css` (proposta: verde/ambra/rosso con contrasto AA; il testo resta visibile, quindi il colore non è l'unica informazione).
9. Web, test: `addTodo` invia la priorità scelta; `sortTodos` rispetta la D2; adattare i test esistenti alla nuova firma di `addTodo`.
10. Verifica: `dotnet test api` e `npm test --prefix web`. Aggiornare `decisions.md` con le risposte alle domande.

## Test e2e
Nessuno: il thread chiede esplicitamente di non aggiungere test e2e e di non avviare lo stack; l'unico e2e esistente (`Health_answers_200`) non tocca i todo.

## Fonti
- Richiesta nel thread Teams della feature (messaggio del job plan).
- `CLAUDE.md` del meta-repo: contratto API/web da riportare in `web/src/todos.js` e nei test di entrambi; comandi di test; sezione "Stack e test e2e".
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `e2e/ApiTests.cs`.
- `features/T-9dfe1d36/decisions.md` (delega a `backend-dev` nell'execute; nessun agente Frontend, D4 di quella feature).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: giallo
- Costi: bassi, nessuna dipendenza nuova né infrastruttura.
- Complessità: bassa, un campo e un endpoint su uno store in memoria, una select e un'etichetta nel web.
- Sicurezza: input non fidato su body e query string; serve la validazione dei valori ammessi (400). Nessun dato persistente.
- Accoppiamento: cambia il contratto tra `api` e `web` (nuovo campo, nuova firma di `addTodo`); le due PR vanno unite insieme.

## Domande aperte
- [ ] D1: Quale priorità di default si assegna quando la creazione non la specifica (proposta: media)? Deve valere anche come preselezione del menu nel web? — fonti: richiesta del thread ("non abbiamo deciso la priorità di default") vs spec (criterio di creazione senza priorità)
- [ ] D2: Che ordine deve avere l'elenco? Proposta: da fare prima delle fatte (come oggi in `sortTodos`), poi priorità alta→bassa, poi id; l'API ordina allo stesso modo o resta per id? — fonti: richiesta del thread ("non abbiamo deciso l'ordine") vs `TodoStore.All()` (per id) e `web/src/todos.js` `sortTodos` (fatte in fondo, poi id)
- [ ] D3: I valori JSON di `priority` sono in italiano (`bassa`, `media`, `alta`) come scritto nella richiesta, o in inglese (`low`, `medium`, `high`) con etichette italiane solo nella UI? E le etichette del menu restano in italiano come il resto della pagina? — fonti: richiesta del thread vs regola del bot "codice e testi nel codice in inglese" vs UI esistente in italiano (`index.html`, "Fatto")
- [ ] D4: Forma dell'endpoint dedicato: va bene `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }`, o si preferisce `POST` per coerenza con `POST /api/todos/{id}/done`? — fonti: richiesta del thread ("endpoint dedicato", forma non indicata) vs `api/README.md` (unico precedente `POST .../done`)
- [ ] D5: Un valore di `priority` non ammesso nel filtro `GET /api/todos?priority=` deve dare 400 (proposta) o essere ignorato restituendo tutto l'elenco? Il confronto deve essere case-insensitive? — fonti: richiesta del thread (filtro, comportamento d'errore non indicato) vs `Program.cs` (400 con `ValidationProblem` per input non valido)
- [ ] D6: Il web deve usare anche la modifica della priorità e il filtro, o basta mostrarla e sceglierla in creazione (proposta: solo questo, come da richiesta)? — fonti: richiesta del thread (web: visualizzazione e menu in creazione) vs API (modifica e filtro senza un client web)
- [ ] D7: L'execute delega a `backend-dev` anche la parte web, visto che non esiste un agente Frontend? — fonti: `CLAUDE.md` del meta-repo ("`backend-dev` per ogni lavoro sul codice") vs `features/T-9dfe1d36/decisions.md` (agente Backend .NET, nessun agente Frontend)
