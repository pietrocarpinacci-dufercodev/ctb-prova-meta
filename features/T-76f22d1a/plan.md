# T-76f22d1a — Piano

## Submodule coinvolti
- api (ctb-prova-api): campo `priority` nel modello, validazione in creazione, endpoint di modifica, filtro su `GET /api/todos`, test xUnit e README.
- web (ctb-prova-web): menu di scelta nel form, invio della priorità in `addTodo`, etichetta colorata per ogni todo, test `node --test`.

## Passi
1. **api — modello**: in `api/src/CtbProva.Api/Program.cs` aggiungere a `record Todo` il campo `Priority` e a `NewTodo` un `Priority` opzionale. Valori ammessi in un solo punto (es. array/set statico di stringhe o enum serializzato come stringa, scelta minima in base a D1); confronto esatto o case-insensitive secondo D1.
2. **api — creazione**: in `POST /api/todos` validare `priority` (assente → default di D2; non ammesso → `ValidationProblem` su `priority`, come oggi per `title`); `TodoStore.Add` riceve la priorità.
3. **api — modifica**: endpoint dedicato nella forma di D3 (proposta: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }`); `TodoStore.SetPriority(id, priority)` con lo stesso pattern di `MarkDone` (`with { Priority = ... }`); 404 se l'id non esiste, 400 se il valore non è ammesso.
4. **api — filtro**: `GET /api/todos` accetta il parametro query opzionale `priority`; valore non ammesso → 400; ordine dell'elenco secondo D4 (oggi per `Id`).
5. **api — test** (`api/tests/CtbProva.Api.Tests/TodoApiTests.cs`): creazione con priorità e senza (default), priorità non valida in creazione (400), modifica ok / 404 / 400, filtro che restituisce solo la priorità chiesta e filtro non valido (400). Attenzione: la `WebApplicationFactory` è condivisa tra i test della classe, quindi il test del filtro deve verificare che tutti gli elementi restituiti abbiano la priorità chiesta e che contenga i todo creati, non contare il totale.
6. **api — README**: aggiornare la tabella endpoint di `api/README.md` (campo `priority`, filtro, nuovo endpoint).
7. **web — logica** (`web/src/todos.js`): costante `PRIORITIES` con i valori ammessi e le etichette in italiano; `addTodo(title, priority, fetchImpl)` invia `{ title, priority }`; se D4 lo prevede, `sortTodos` ordina anche per priorità. Aggiornare tutte le chiamate di `addTodo` (oggi solo `app.js`) e i test, perché cambia la firma.
8. **web — pagina**: `index.html` aggiunge al form un `<select id="priority">` con `<label>`, opzioni generate da `PRIORITIES` o scritte a mano, default di D2 preselezionato; `app.js` passa il valore scelto ad `addTodo` e, in `render`, aggiunge per ogni todo uno `<span class="priority priority-<valore>">` con l'etichetta; `style.css` aggiunge tre colori distinti con contrasto sufficiente sul testo.
9. **web — test** (`web/tests/todos.test.js`): `addTodo` invia la priorità; eventuale ordinamento per priorità (D4); i test esistenti adeguati alla nuova firma.
10. Verifica: `dotnet test api` e `npm test --prefix web` verdi. Esecuzione con il subagent `backend-dev`, come da `CLAUDE.md`.

Fuori ambito (non richiesto): filtro per priorità nella pagina web, modifica della priorità dalla pagina web, persistenza.

## Test e2e
Nessuno: la richiesta del thread esclude esplicitamente i test e2e e l'avvio dello stack; il comportamento è coperto dai test xUnit dell'api (con `WebApplicationFactory`) e dai test `node --test` del web.

## Fonti
- Richiesta nel thread Teams della feature T-76f22d1a (nessun allegato in `/work/inputs` usato).
- `CLAUDE.md` del meta-repo (struttura, comandi, regola sul contratto API riportato in `web/src/todos.js` e nei test di entrambi, delega a `backend-dev`, sezione "Stack e test e2e").
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `e2e/ApiTests.cs` (non toccato).
- `features/T-9dfe1d36/decisions.md` (agente `backend-dev`; nessun conflitto con questa feature).

## Rischio
Livello: verde
- Costi: modifica piccola su due submodule, nessuna dipendenza nuova, nessuna infrastruttura.
- Complessità: bassa; un campo, un endpoint, un filtro, un menu e uno stile.
- Sicurezza: input nuovo da validare (valori ammessi chiusi, 400 sugli altri); nessun dato sensibile, dati in memoria.
- Accoppiamento: cambia il contratto API ↔ web (campo `priority`, nuovo endpoint, firma di `addTodo`); va allineato nei due submodule nella stessa feature. Il campo in più nella risposta è retrocompatibile per i client esistenti.

## Domande aperte
- [ ] D1: Nel JSON i valori di `priority` restano in italiano (`bassa`, `media`, `alta`, come nella richiesta) o vanno in inglese (`low`, `medium`, `high`, con le etichette italiane solo nel web)? E il confronto in input è case-insensitive? — fonti: richiesta nel thread ("valori bassa, media e alta") vs regola del progetto sul codice in inglese
- [ ] D2: Qual è la priorità di default quando `POST /api/todos` non la indica (proposta: media) e quale voce è preselezionata nel menu del web? In alternativa la priorità è obbligatoria in creazione (400 se manca)? — fonti: richiesta nel thread ("non abbiamo deciso quale debba essere la priorità di default") vs criteri della spec
- [ ] D3: Forma dell'endpoint dedicato di modifica: `PUT /api/todos/{id}/priority` con body `{ "priority": "..." }` (proposta), `PATCH /api/todos/{id}` oppure `POST /api/todos/{id}/priority` come l'attuale `/done`? — fonti: richiesta nel thread ("endpoint dedicato") vs `api/README.md` (azioni oggi in `POST`)
- [ ] D4: Ordine dell'elenco: resta l'attuale (API per id; web prima i non fatti poi per id) o va ordinato per priorità (alta → bassa), e in tal caso solo nel web, solo nell'API o in entrambi? — fonti: richiesta nel thread ("non abbiamo deciso … l'ordine dell'elenco") vs `TodoStore.All` e `sortTodos` in `web/src/todos.js`
- [ ] D5: Il filtro per priorità serve anche nella pagina web (es. un secondo menu sopra l'elenco) o solo nell'API? — fonti: richiesta nel thread (filtro citato solo per l'API) vs `CLAUDE.md` (cambio di contratto da riportare in `web/src/todos.js`)
- [ ] D6: La priorità va resa modificabile anche dalla pagina web, o basta l'endpoint API? — fonti: richiesta nel thread (web: solo visualizzazione e scelta in creazione) vs nuovo endpoint dedicato nell'API
