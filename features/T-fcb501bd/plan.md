# T-fcb501bd — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo`, validazione in creazione, endpoint dedicato di modifica, filtro `?priority=` su `GET /api/todos` (ordine per id invariato, D2), test xUnit e README.
- web: `todos.js` (invio della priorità in `addTodo`, ordinamento in `sortTodos`, costanti dei valori), menu nel form di `index.html`, etichetta colorata in `app.js` e `style.css`, test in `tests/todos.test.js`.

## Passi
1. API, modello: aggiungere `string Priority` a `Todo` e un `string? Priority` facoltativo a `NewTodo`. Una costante `string[]` con `bassa`, `media`, `alta` (D3) e la validazione su quella, confronto esatto (D5), senza enum né converter.
2. API, creazione: `POST /api/todos` accetta `priority`; se assente usa `media` (D1); se non ammessa risponde `ValidationProblem` sul campo `priority`, come già fa per `title`.
3. API, modifica: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D4): 200 con il todo, 404 se l'id non esiste, 400 se il valore manca o non è ammesso. `TodoStore.SetPriority(id, priority)` con lo stesso schema di `MarkDone`.
4. API, elenco: `GET /api/todos?priority=...` filtra; 400 su valore non ammesso (D5); `TodoStore.All()` resta ordinato per id (D2).
5. API, test (TDD): creazione con e senza priorità, valore non valido in creazione, modifica ok / 404 / 400, filtro ok / 400. Aggiornare il test esistente se il record `Todo` lato test cambia forma.
6. API, README: tabella degli endpoint con `priority`, filtro e nuovo endpoint.
7. Web, logica (`todos.js`): costante `PRIORITIES`, `addTodo(title, priority, fetchImpl)` che invia `priority`, `sortTodos` con da fare prima delle fatte, poi alta→media→bassa, poi id (D2). Nessuna funzione di modifica o filtro lato web (D6).
8. Web, UI: `<select id="priority">` nel form con `bassa`, `media`, `alta`, preselezionato su `media` (D1); in `render` uno `<span class="priority priority-<valore>">` con il testo della priorità; colori in `style.css`: verde/ambra/rosso con contrasto AA; il testo resta visibile, quindi il colore non è l'unica informazione.
9. Web, test: `addTodo` invia la priorità scelta; `sortTodos` rispetta la D2; adattare i test esistenti alla nuova firma di `addTodo`.
10. Verifica: `dotnet test api` e `npm test --prefix web`. Tutto il lavoro sul codice (api e web) va delegato a `backend-dev` (D7).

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
- [x] D1: Quale priorità di default si assegna quando la creazione non la specifica? Vale anche come preselezione del menu nel web? — risposta: `media`, sia nell'API sia come preselezione del menu (proposta accettata nel thread)
- [x] D2: Che ordine deve avere l'elenco? — risposta: nel web da fare prima delle fatte, poi priorità alta→bassa, poi id (proposta accettata); l'API resta ordinata per id (scelta più semplice, nessuna proposta)
- [x] D3: Valori JSON di `priority` in italiano o in inglese? Etichette del menu? — risposta: valori `bassa`, `media`, `alta` come nella richiesta, usati anche come etichette nella UI (scelta più semplice: nessuna mappatura; la pagina è già in italiano). Identificatori e commenti restano in inglese
- [x] D4: Forma dell'endpoint dedicato? — risposta: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (proposta accettata)
- [x] D5: Valore non ammesso nel filtro e confronto maiuscole/minuscole? — risposta: 400 con `ValidationProblem` (proposta accettata); confronto esatto, case-sensitive, come in creazione e modifica (scelta più semplice)
- [x] D6: Il web usa anche modifica e filtro? — risposta: no, solo visualizzazione e menu in creazione (proposta accettata)
- [x] D7: L'execute delega a `backend-dev` anche la parte web? — risposta: sì, tutto il codice va a `backend-dev` come dice il `CLAUDE.md` (scelta più semplice, nessuna proposta)
