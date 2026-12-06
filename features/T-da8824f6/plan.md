# T-da8824f6 — Piano

## Submodule coinvolti
- api: campo `priority` nel modello `Todo`, priorità in creazione, endpoint `PUT /api/todos/{id}/priority`, filtro `GET /api/todos?priority=`, test xUnit, `README.md`.
- web: `priority` in `addTodo` e funzione `setPriority`/etichette in `src/todos.js`, menu nel form (`src/index.html`), badge colorato in `src/app.js` e `src/style.css`, test in `tests/todos.test.js`.

## Passi
1. **api — test prima (TDD)** in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`:
   - creazione senza priorità → `medium`; creazione con `high` → `high`; creazione con valore non valido → 400;
   - `PUT /api/todos/{id}/priority` → 200 e valore aggiornato, 400 con valore non valido o assente, 404 con id inesistente;
   - `GET /api/todos?priority=high` restituisce solo le `high`; valore non valido → 400.
   Nota: la factory è condivisa tra i test (`IClassFixture`), quindi il test del filtro verifica che ogni elemento restituito abbia la priorità chiesta e che contenga quelli appena creati, non un conteggio esatto.
2. **api — codice** in `api/src/CtbProva.Api/Program.cs`:
   - `enum Priority { Low, Medium, High }` serializzato come stringa minuscola (`JsonStringEnumConverter` con `JsonNamingPolicy.CamelCase` registrato con `ConfigureHttpJsonOptions`);
   - `Todo(int Id, string Title, bool Done, Priority Priority)`, `NewTodo(string? Title, string? Priority)`, `PriorityInput(string? Priority)`;
   - parsing esplicito della stringa (solo `low|medium|high`, case-insensitive) in un helper unico, così un valore errato dà `ValidationProblem` 400 come il titolo, invece dell'errore di binding generico; vale anche per i numeri (`"1"` non è accettato);
   - `TodoStore.Add(title, priority)`, `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`, `All(Priority? filter)`; ordine invariato per id.
3. **api — `README.md`**: tabella endpoint con il filtro, il body di creazione con `priority` e il nuovo endpoint. Verifica: `dotnet test api`.
4. **web — test prima** in `web/tests/todos.test.js`: `addTodo` invia `priority`, usa `medium` se non indicata, rifiuta un valore non valido senza chiamare l'API; `priorityLabel` restituisce bassa/media/alta; `setPriority` chiama `PUT /api/todos/{id}/priority` con il body giusto.
5. **web — codice**:
   - `src/todos.js`: `PRIORITIES = ["low", "medium", "high"]`, `DEFAULT_PRIORITY = "medium"`, `priorityLabel(p)`, `addTodo(title, priority = DEFAULT_PRIORITY, fetchImpl)`, `setPriority(id, priority, fetchImpl)` (contratto riportato nel web come chiede il `CLAUDE.md`, anche se la UI di modifica non è richiesta: vedi D5); `sortTodos` invariata.
   - `src/index.html`: `<select id="priority">` con `<label>` visibile o `aria-label`, opzioni Bassa/Media/Alta, `medium` selezionata.
   - `src/app.js`: passa `select.value` ad `addTodo`; aggiunge a ogni `<li>` uno `<span class="priority priority-<valore>">` con l'etichetta; dopo la creazione il menu torna al default.
   - `src/style.css`: tre colori (es. bassa grigio-verde, media ambra, alta rosso) con contrasto almeno 4.5:1 sul testo del badge.
   Verifica: `npm test --prefix web`.
6. **Chiusura**: decisioni nuove in `decisions.md`; descrizioni PR in `/work/out/meta.md`, `/work/out/api.md`, `/work/out/web.md` (nomi da `.gitmodules`).
7. **Agente**: lavoro su `api` con il subagent `backend-dev` come chiede il `CLAUDE.md`; per `web` vedi D7.

## Fonti
- Richiesta del thread (testo nel messaggio del job); nessun allegato in `/work/inputs`.
- `CLAUDE.md` del meta-repo (contratto API↔web, comandi, regola sull'agente `backend-dev`).
- `.claude/agents/backend-dev.md` (convenzioni backend: 400 per input non valido, 404 per risorsa assente).
- `features/T-9dfe1d36/decisions.md` (D4: nessun agente Frontend).
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `web/src/todos.js`, `web/src/app.js`, `web/src/index.html`, `web/src/style.css`, `web/tests/todos.test.js`, `web/package.json`.

## Rischio
Livello: verde
- Costi: nessuna dipendenza nuova, nessun servizio esterno; dati in memoria.
- Complessità: bassa; un campo, un endpoint, un filtro, un menu e un badge.
- Sicurezza: input validato al confine (400 su valori non ammessi); il web usa `textContent`, nessun HTML iniettato.
- Accoppiamento: cambia il contratto API↔web (campo nuovo nel JSON e nel body di creazione), retrocompatibile perché `priority` è facoltativo in creazione; le due PR vanno integrate insieme.

## Domande aperte
- [ ] D1: Qual è la priorità di default quando non viene indicata? Proposta: `media`, sia nell'API sia preselezionata nel menu del web (in alternativa: priorità obbligatoria, 400 se manca) — fonti: richiesta del thread ("non abbiamo deciso la priorità di default") vs criteri di `spec.md`
- [ ] D2: L'elenco va ordinato per priorità? Proposta: ordine invariato (API per id; web prima le cose da fare, poi per id); in alternativa nel web prima da fare, poi alta→bassa, poi id — fonti: richiesta del thread ("non abbiamo deciso l'ordine dell'elenco") vs `api/src/CtbProva.Api/Program.cs` (`All()` per id) e `web/src/todos.js` (`sortTodos`)
- [ ] D3: Nel JSON i valori sono `low`/`medium`/`high` (inglese, come il codice) con le etichette italiane solo nel web, oppure `bassa`/`media`/`alta` letterali come scritto nel thread? — fonti: richiesta del thread ("valori bassa, media e alta") vs regola di lingua del progetto (codice in inglese)
- [ ] D4: Forma dell'endpoint dedicato: proposta `PUT /api/todos/{id}/priority` con body `{ "priority": "high" }`; in alternativa `POST`, coerente con `POST /api/todos/{id}/done`, o `PATCH /api/todos/{id}` — fonti: richiesta del thread ("endpoint dedicato") vs convenzione esistente in `Program.cs`
- [ ] D5: Il web deve offrire anche il filtro per priorità e la modifica della priorità di una cosa esistente? Proposta: no, la richiesta per il web cita solo visualizzazione e menu in creazione; `todos.js` espone comunque `setPriority` per allineare il contratto — fonti: richiesta del thread (filtro e modifica solo nell'API) vs `CLAUDE.md` ("un cambio al contratto dell'API va riportato anche in `web/src/todos.js`")
- [ ] D6: Colori delle priorità: vanno bene grigio-verde (bassa), ambra (media), rosso (alta), sempre con l'etichetta testuale accanto al colore? — fonti: richiesta del thread ("un colore diverso") vs nessuna palette definita in `web/src/style.css`
- [ ] D7: Il lavoro sul web va delegato anch'esso a `backend-dev` (il `CLAUDE.md` dice "per ogni lavoro sul codice") o fatto senza agente, visto che l'agente è dichiarato Backend (.NET) e non esiste un agente Frontend? Proposta: `backend-dev` per `api`, web senza agente, scritto nell'esito — fonti: `CLAUDE.md` del meta-repo vs `.claude/agents/backend-dev.md` e `features/T-9dfe1d36/decisions.md` (D4)
