# T-6338d61a — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo` e in `NewTodo`, validazione, endpoint di modifica, filtro `?priority=` su `GET /api/todos`, test xUnit, tabella endpoint in `api/README.md`.
- web: `priority` in `addTodo` e nuova costante dei valori in `web/src/todos.js`, menu nel form di `index.html`, etichetta colorata in `app.js` e `style.css`, test in `web/tests/todos.test.js`.

## Passi
1. api (TDD, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`): test rossi per creazione con priorità, default senza priorità, 400 su valore non valido in creazione, modifica con `PUT /api/todos/{id}/priority` (200, 404, 400), filtro `GET /api/todos?priority=` (solo i todo richiesti, 400 su valore non valido), ordine dell'elenco secondo D2.
2. api (`api/src/CtbProva.Api/Program.cs`): aggiungere `string Priority` a `Todo` e `string? Priority` a `NewTodo`; un array statico dei valori ammessi e la validazione con `Results.ValidationProblem` come per `title`; `TodoStore.Add(title, priority)`, `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`, `All(priority?)` con filtro e ordine di D2. Niente enum né converter: la priorità resta stringa nel contratto JSON.
3. api: aggiornare la tabella degli endpoint in `api/README.md` (campo `priority`, nuovo endpoint, filtro).
4. web (TDD, `web/tests/todos.test.js`): test rossi per `addTodo(title, priority, fetchImpl)` che invia `priority`, per `sortTodos` secondo D2 e per la costante `PRIORITIES`.
5. web (`web/src/todos.js`): esportare `PRIORITIES = ["bassa", "media", "alta"]` e il default di D1; aggiungere `priority` al body di `addTodo`; aggiornare `sortTodos` se D2 lo richiede. Aggiornare le chiamate esistenti nei test alla nuova firma.
6. web (`web/src/index.html`, `web/src/app.js`, `web/src/style.css`): `<select id="priority">` con `<label>` nel form, preselezionato sul default; in `render` uno `<span class="priority priority-<valore>">` col testo della priorità accanto al titolo; tre colori in CSS con contrasto leggibile (il testo resta, il colore non è l'unica informazione).
7. Verifica: `dotnet test api` e `npm test --prefix web` verdi; aggiornare `decisions.md` con le decisioni nuove dell'execute.

## Test e2e
Nessuno: la richiesta del thread esclude esplicitamente i test e2e e l'avvio dello stack; il contratto è coperto dai test d'integrazione dell'API (`WebApplicationFactory`) e dai test unitari del web.

## Fonti
- Richiesta nel thread Teams della feature T-6338d61a (nessun allegato in `/work/inputs`).
- `CLAUDE.md` del meta-repo: contratto API da riportare in `web/src/todos.js` e nei test di entrambi; comandi di test; sezione "Stack e test e2e".
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `features/T-9dfe1d36/decisions.md`: uso dell'agente `backend-dev` nell'execute (D2, D6); nessun agente Frontend (D4).

## Rischio
Livello: verde
- Costi: modifica piccola su due submodule, nessuna dipendenza nuova, nessun servizio esterno.
- Complessità: bassa; un campo, un endpoint, un filtro e un menu, sui pattern già presenti (`MarkDone`, `ValidationProblem`).
- Sicurezza: input validato contro una lista chiusa di valori lato API; nel web la priorità va inserita con `textContent`, come il titolo, e la classe CSS solo da valori della lista.
- Accoppiamento: cambia il contratto tra api e web (nuovo campo e nuovo endpoint), da rilasciare insieme; il campo in creazione è opzionale, quindi un web vecchio continua a funzionare con l'API nuova.

## Domande aperte
- [ ] D1: Quale priorità di default si assegna a un todo creato senza `priority` (e quale preselezionare nel menu del web)? Proposta: `media`. — fonti: richiesta nel thread ("non abbiamo deciso la priorità di default") vs spec (criterio sulla creazione senza priorità)
- [ ] D2: In che ordine va l'elenco? Oggi l'API ordina per id e il web mette prima i non fatti e poi per id. Proposta: lasciare l'API per id e nel web ordinare per fatto, poi priorità decrescente (alta → bassa), poi id. — fonti: richiesta nel thread ("non abbiamo deciso l'ordine dell'elenco") vs `TodoStore.All()` in `api/src/CtbProva.Api/Program.cs` e `sortTodos` in `web/src/todos.js`
- [ ] D3: I valori nel contratto JSON restano in italiano (`bassa`, `media`, `alta`, come scritto nel thread) o vanno in inglese (`low`, `medium`, `high`) mostrando le etichette italiane solo nel web? Proposta: italiano, come chiesto. — fonti: richiesta nel thread vs regola di lingua del progetto (codice in inglese)
- [ ] D4: Forma dell'endpoint dedicato: `PUT /api/todos/{id}/priority` con body `{ "priority": "alta" }` (proposta) oppure `POST`, come l'esistente `POST /api/todos/{id}/done`? — fonti: richiesta nel thread ("endpoint dedicato") vs convenzione di `api/README.md`
- [ ] D5: Il web deve anche filtrare l'elenco per priorità e modificare la priorità di un todo esistente, o basta mostrarla e sceglierla in creazione come chiesto? Proposta: solo quanto chiesto; filtro e modifica restano disponibili nell'API. — fonti: richiesta nel thread (filtro e modifica citati per l'API, non per il web) vs `CLAUDE.md` ("un cambio al contratto dell'API va riportato anche in `web/src/todos.js`")
