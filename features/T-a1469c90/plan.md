# T-a1469c90 — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo`, priorità in creazione, endpoint dedicato per modificarla, filtro `?priority=` su `GET /api/todos`, test e README.
- web: priorità colorata accanto a ogni todo, menu di scelta nel form di creazione, invio della priorità in `addTodo`, test.

## Passi
1. api, test prima (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`: creazione con priorità, creazione senza priorità → `medium` (D1), priorità non ammessa → 400, endpoint dedicato 200/400/404, filtro valido e non ammesso, campo `priority` presente nelle risposte.
2. api, `api/src/CtbProva.Api/Program.cs`:
   - `Todo(int Id, string Title, bool Done, string Priority)` e `NewTodo(string? Title, string? Priority)`; nuovo record `PriorityChange(string? Priority)`.
   - Priorità come stringa validata contro un elenco fisso `["low", "medium", "high"]` (D3): evita il convertitore enum JSON e i valori numerici che `Enum.TryParse` accetterebbe; confronto esatto in minuscolo.
   - `POST /api/todos`: priorità null → `medium` (D1); valore non ammesso → `Results.ValidationProblem` sulla chiave `priority`, come già fatto per `title`.
   - Endpoint dedicato `PUT /api/todos/{id}/priority` (D4): 404 se il todo non esiste, 400 se la priorità manca o non è ammessa, 200 con il todo aggiornato. Nuovo metodo `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`.
   - `GET /api/todos?priority=`: parametro opzionale `string? priority`; assente → tutto; ammesso → filtro; non ammesso → 400.
   - Ordine dell'elenco invariato, per id (D2).
3. api: aggiornare la tabella degli endpoint in `api/README.md`.
4. web, test prima in `web/tests/todos.test.js`: `addTodo` invia `priority` nel corpo; `PRIORITY_LABELS` (o equivalente) mappa `low/medium/high` → "bassa/media/alta"; adeguare il test esistente "addTodo invia il titolo ripulito" alla nuova firma.
5. web, `web/src/todos.js`: costante con le priorità e le etichette italiane, default `medium` (D1); `addTodo(title, priority, fetchImpl)` che invia `{ title, priority }`. `sortTodos` invariato (D2).
6. web, `web/src/index.html` e `web/src/app.js`: `<select id="priority">` con `<label>` (o `aria-label`) nel form, preselezionato su `medium`; nel `render` uno `<span class="priority priority-<valore>">` con l'etichetta testuale accanto al titolo; dopo la creazione il menu torna al default.
7. web, `web/src/style.css`: un colore di sfondo per `.priority-low`, `.priority-medium`, `.priority-high` (grigio/blu, ambra, rosso) con contrasto leggibile del testo.
8. Verifica: `dotnet test api` e `npm test --prefix web`; aggiornare `decisions.md` con le decisioni nuove dell'execute.
9. Fuori ambito (D5): filtro e cambio di priorità nella pagina web, persistenza, ordinamento per priorità.

## Fonti
- Richiesta del thread Teams della feature e risposta che accetta tutte le proposte delle domande aperte (nessun allegato in `/work/inputs` usato).
- `CLAUDE.md` del meta-repo: contratto API su `http://localhost:5000`, obbligo di riportare i cambi di contratto in `web/src/todos.js` e nei test di entrambi; comandi `dotnet test api` e `npm test --prefix web`.
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`.
- `features/T-9dfe1d36/decisions.md`: nessun vincolo in conflitto; execute delegato a `backend-dev` (D2, D6 di quella feature).

## Rischio
Livello: verde
- Costi: nessuna dipendenza nuova, dati in memoria, poche decine di righe per submodule.
- Complessità: bassa; un campo, un endpoint, un parametro di filtro, un menu e tre classi CSS.
- Sicurezza: input validato lato server contro un elenco fisso (400 sui valori non ammessi); nel web l'etichetta va inserita con `textContent`, mai `innerHTML`.
- Accoppiamento: cambia il contratto condiviso tra api e web; il cambio è compatibile (campo in più, `priority` opzionale in creazione), ma i due submodule vanno pubblicati insieme perché il web mostri la priorità.

## Domande aperte
- [x] D1: Qual è la priorità di default quando in creazione non viene indicata (e quale valore è preselezionato nel menu del web)? — risposta: media (`medium`), proposta accettata nel thread.
- [x] D2: Come va ordinato l'elenco? — risposta: invariato (API per id; web prima le cose da fare, poi per id), proposta accettata nel thread.
- [x] D3: Nel JSON i valori sono in inglese o letteralmente `bassa`, `media`, `alta`? — risposta: inglese nel contratto (`low`, `medium`, `high`), etichette "bassa", "media", "alta" solo nella pagina web; proposta accettata nel thread.
- [x] D4: Forma dell'endpoint dedicato? — risposta: `PUT /api/todos/{id}/priority` con corpo `{ "priority": "high" }`, proposta accettata nel thread.
- [x] D5: Nella pagina web servono anche il filtro per priorità e il cambio di priorità di un todo esistente? — risposta: no, solo etichetta colorata e menu in creazione; proposta accettata nel thread.
