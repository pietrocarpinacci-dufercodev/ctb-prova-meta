# T-76f22d1a — Piano

## Submodule coinvolti
- api (ctb-prova-api): campo `priority` nel modello, validazione in creazione, endpoint `PUT /api/todos/{id}/priority`, filtro su `GET /api/todos`, test xUnit e README.
- web (ctb-prova-web): menu di scelta nel form, invio della priorità in `addTodo`, etichetta colorata per ogni todo, test `node --test`.

## Passi
1. **api — modello**: in `api/src/CtbProva.Api/Program.cs` aggiungere a `record Todo` il campo `string Priority` e a `NewTodo` un `string? Priority` opzionale. Valori ammessi `low`, `medium`, `high` in un solo punto (set statico di stringhe), confronto esatto (D1).
2. **api — creazione**: in `POST /api/todos` validare `priority`: assente (`null`) → `medium` (D2); non ammesso → `ValidationProblem` su `priority`, come oggi per `title`. `TodoStore.Add` riceve la priorità.
3. **api — modifica**: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (D3); `TodoStore.SetPriority(id, priority)` con lo stesso pattern di `MarkDone` (`with { Priority = ... }`); 400 se il valore manca o non è ammesso (controllo prima della ricerca), 404 se l'id non esiste.
4. **api — filtro**: `GET /api/todos` accetta il parametro query opzionale `priority`; valore non ammesso → 400; ordine invariato per `Id` (D4).
5. **api — test** (`api/tests/CtbProva.Api.Tests/TodoApiTests.cs`): creazione con priorità e senza (`medium`), priorità non valida in creazione (400, anche `"High"`), modifica ok / 404 / 400, filtro che restituisce solo la priorità chiesta e filtro non valido (400). La `WebApplicationFactory` è condivisa tra i test della classe: il test del filtro verifica che tutti gli elementi abbiano la priorità chiesta e che contenga i todo creati, senza contare il totale.
6. **api — README**: aggiornare la tabella endpoint di `api/README.md` (campo `priority`, filtro, nuovo endpoint).
7. **web — logica** (`web/src/todos.js`): costante `PRIORITIES` con valori e etichette in italiano (`low` → Bassa, `medium` → Media, `high` → Alta); `addTodo(title, priority, fetchImpl)` invia `{ title, priority }`. `sortTodos` invariato (D4). Aggiornare la chiamata in `app.js` e i test, perché cambia la firma.
8. **web — pagina**: `index.html` aggiunge al form un `<select id="priority">` con `<label>` e le tre opzioni, `medium` preselezionata (D2); `app.js` passa il valore scelto ad `addTodo` e, in `render`, aggiunge per ogni todo uno `<span class="priority priority-<valore>">` con l'etichetta; `style.css` aggiunge tre colori distinti con contrasto sufficiente sul testo. Nessun filtro né modifica della priorità nel web (D5, D6).
9. **web — test** (`web/tests/todos.test.js`): `addTodo` invia la priorità; i test esistenti adeguati alla nuova firma.
10. Verifica: `dotnet test api` e `npm test --prefix web` verdi. Esecuzione con il subagent `backend-dev`, come da `CLAUDE.md`.

Fuori ambito: filtro e modifica della priorità nella pagina web, ordinamento per priorità, persistenza.

## Test e2e
Nessuno: la richiesta del thread esclude esplicitamente i test e2e e l'avvio dello stack; il comportamento è coperto dai test xUnit dell'api (con `WebApplicationFactory`) e dai test `node --test` del web.

## Fonti
- Richiesta e risposte nel thread Teams della feature T-76f22d1a (nessun allegato in `/work/inputs` usato).
- `CLAUDE.md` del meta-repo (struttura, comandi, regola sul contratto API riportato in `web/src/todos.js` e nei test di entrambi, delega a `backend-dev`, sezione "Stack e test e2e").
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `e2e/ApiTests.cs` (non toccato).
- `features/T-9dfe1d36/decisions.md` (agente `backend-dev`; nessun conflitto con questa feature).

## Rischio
Livello: verde
- Costi: modifica piccola su due submodule, nessuna dipendenza nuova, nessuna infrastruttura.
- Complessità: bassa; un campo, un endpoint, un filtro, un menu e uno stile.
- Sicurezza: input nuovo validato su un insieme chiuso di valori (400 sugli altri); nessun dato sensibile, dati in memoria.
- Accoppiamento: cambia il contratto API ↔ web (campo `priority`, nuovo endpoint, firma di `addTodo`); va allineato nei due submodule nella stessa feature. Il campo in più nella risposta è retrocompatibile per i client esistenti.

## Domande aperte
- [x] D1: Valori di `priority` nel JSON in italiano o in inglese, e confronto case-insensitive? — risposta: scelta più semplice: `low`, `medium`, `high` (codice in inglese), etichette italiane solo nel web, confronto esatto.
- [x] D2: Priorità di default se `POST /api/todos` non la indica e voce preselezionata nel web? — risposta: proposta accettata: `medium` (Media), campo opzionale.
- [x] D3: Forma dell'endpoint dedicato di modifica? — risposta: proposta accettata: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }`.
- [x] D4: Ordine dell'elenco? — risposta: scelta più semplice: ordine invariato (API per id; web prima i non fatti, poi per id).
- [x] D5: Filtro per priorità anche nel web? — risposta: scelta più semplice: no, solo nell'API.
- [x] D6: Priorità modificabile anche dal web? — risposta: scelta più semplice: no, solo con l'endpoint API.
