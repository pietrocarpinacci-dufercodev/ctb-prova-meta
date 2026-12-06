# T-a1469c90 — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo`, priorità in creazione, endpoint dedicato per modificarla, filtro `?priority=` su `GET /api/todos`, test e README.
- web: priorità colorata accanto a ogni todo, menu di scelta nel form di creazione, invio della priorità in `addTodo`, test.

## Passi
1. api, test prima (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`: creazione con priorità, creazione senza priorità → default (D1), priorità non ammessa → 400, endpoint dedicato 200/400/404, filtro valido e non ammesso, campo `priority` presente nelle risposte.
2. api, `api/src/CtbProva.Api/Program.cs`:
   - `Todo(int Id, string Title, bool Done, string Priority)` e `NewTodo(string? Title, string? Priority)`; nuovo record `PriorityChange(string? Priority)`.
   - Priorità come stringa validata contro un elenco fisso `["low", "medium", "high"]` (D3): evita il convertitore enum JSON e i valori numerici che `Enum.TryParse` accetterebbe; confronto esatto in minuscolo.
   - `POST /api/todos`: priorità null → default (D1); valore non ammesso → `Results.ValidationProblem` sulla chiave `priority`, come già fatto per `title`.
   - Endpoint dedicato (D4, proposta `PUT /api/todos/{id}/priority`): 404 se il todo non esiste, 400 se la priorità manca o non è ammessa, 200 con il todo aggiornato. Nuovo metodo `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`.
   - `GET /api/todos?priority=`: parametro opzionale `string? priority`; assente → tutto; ammesso → filtro; non ammesso → 400.
   - Ordine dell'elenco secondo D2 (proposta: invariato, per id).
3. api: aggiornare la tabella degli endpoint in `api/README.md`.
4. web, test prima in `web/tests/todos.test.js`: `addTodo` invia `priority` nel corpo; `PRIORITY_LABELS` (o equivalente) mappa `low/medium/high` → "bassa/media/alta"; adeguare il test esistente "addTodo invia il titolo ripulito" alla nuova firma.
5. web, `web/src/todos.js`: costante con le priorità e le etichette italiane, default di D1; `addTodo(title, priority, fetchImpl)` che invia `{ title, priority }`. Ordinamento in `sortTodos` secondo D2 (proposta: invariato).
6. web, `web/src/index.html` e `web/src/app.js`: `<select id="priority">` con `<label>` (o `aria-label`) nel form, preselezionato sul default; nel `render` uno `<span class="priority priority-<valore>">` con l'etichetta testuale accanto al titolo; dopo la creazione il menu torna al default.
7. web, `web/src/style.css`: un colore di sfondo per `.priority-low`, `.priority-medium`, `.priority-high` (proposta: grigio/blu, ambra, rosso) con contrasto leggibile del testo.
8. Verifica: `dotnet test api` e `npm test --prefix web`; aggiornare `decisions.md` con le risposte alle domande aperte.
9. Fuori ambito salvo risposta diversa a D5: filtro e cambio di priorità nella pagina web, persistenza, ordinamento per priorità.

## Fonti
- Richiesta del thread Teams della feature (nessun allegato in `/work/inputs` usato).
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
- [ ] D1: Qual è la priorità di default quando in creazione non viene indicata (e quale valore è preselezionato nel menu del web)? Proposta: media (`medium`). — fonti: richiesta del thread ("non abbiamo deciso la priorità di default") vs spec (serve un valore per i todo creati senza priorità)
- [ ] D2: Come va ordinato l'elenco? Proposta: invariato (API per id; web prima le cose da fare, poi per id). Alternativa: nel web prima le da fare, poi per priorità alta→bassa, poi per id; e in quel caso anche l'API deve ordinare per priorità? — fonti: richiesta del thread ("non abbiamo deciso l'ordine dell'elenco") vs `sortTodos` in `web/src/todos.js` e `TodoStore.All()` in `api/src/CtbProva.Api/Program.cs`
- [ ] D3: Nel JSON i valori sono in inglese (`low`, `medium`, `high`) con etichette italiane solo nella pagina, oppure letteralmente `bassa`, `media`, `alta` come scritto nel thread? Proposta: inglese nel contratto. — fonti: richiesta del thread (valori "bassa, media e alta") vs regola delle lingue del progetto (codice e testi nel codice in inglese)
- [ ] D4: Forma dell'endpoint dedicato: `PUT /api/todos/{id}/priority` con corpo `{ "priority": "high" }` (proposta) oppure `POST /api/todos/{id}/priority` come l'esistente `POST /api/todos/{id}/done`? — fonti: richiesta del thread ("endpoint dedicato", senza forma) vs stile degli endpoint esistenti in `api/README.md`
- [ ] D5: Nella pagina web servono anche il filtro per priorità e il cambio di priorità di un todo esistente, o bastano etichetta colorata e menu in creazione come scritto nel thread? Proposta: solo quanto richiesto. — fonti: richiesta del thread (filtro e modifica citati solo per l'API) vs `CLAUDE.md` del meta-repo (i cambi di contratto vanno riportati in `web/src/todos.js`)
