# T-6338d61a — Piano

## Submodule coinvolti
- api: campo `priority` nel record `Todo` e in `NewTodo`, validazione, endpoint di modifica, filtro `?priority=` su `GET /api/todos`, test xUnit, tabella endpoint in `api/README.md`.
- web: `priority` in `addTodo` e nuova costante dei valori in `web/src/todos.js`, menu nel form di `index.html`, etichetta colorata in `app.js` e `style.css`, test in `web/tests/todos.test.js`.

## Passi
1. api (TDD, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`): test rossi per creazione con priorità, default `media` senza priorità, 400 su valore non valido in creazione, modifica con `PUT /api/todos/{id}/priority` (200, 404, 400), filtro `GET /api/todos?priority=` (solo i todo richiesti, 400 su valore non valido). La factory è condivisa tra i test: i controlli sul filtro verificano che ogni todo restituito abbia la priorità richiesta e che compaia quello appena creato, non un conteggio esatto.
2. api (`api/src/CtbProva.Api/Program.cs`): aggiungere `string Priority` a `Todo` e `string? Priority` a `NewTodo`; un array statico dei valori ammessi (`bassa`, `media`, `alta`) e la validazione con `Results.ValidationProblem` come per `title`; `TodoStore.Add(title, priority)`, `TodoStore.SetPriority(id, priority)` sul modello di `MarkDone`, `All(priority?)` con filtro e ordine per id invariato. Niente enum né converter: la priorità resta stringa nel contratto JSON.
3. api: aggiornare la tabella degli endpoint in `api/README.md` (campo `priority`, nuovo endpoint, filtro).
4. web (TDD, `web/tests/todos.test.js`): test rossi per `addTodo(title, priority, fetchImpl)` che invia `priority`, per `sortTodos` (fatto, poi alta → media → bassa, poi id) e per la costante `PRIORITIES`.
5. web (`web/src/todos.js`): esportare `PRIORITIES = ["bassa", "media", "alta"]` e `DEFAULT_PRIORITY = "media"`; aggiungere `priority` al body di `addTodo`; in `sortTodos` aggiungere tra `done` e `id` il confronto per indice decrescente in `PRIORITIES`. Aggiornare le chiamate esistenti nei test alla nuova firma.
6. web (`web/src/index.html`, `web/src/app.js`, `web/src/style.css`): `<select id="priority">` con `<label>` nel form e le tre opzioni, preselezionato su `media`; in `render` uno `<span class="priority priority-<valore>">` col testo della priorità accanto al titolo; tre colori in CSS con contrasto leggibile (il testo resta, il colore non è l'unica informazione). Nessun filtro né modifica della priorità nel web (D5).
7. Verifica: `dotnet test api` e `npm test --prefix web` verdi; aggiornare `decisions.md` con le decisioni nuove dell'execute.

## Test e2e
Nessuno: la richiesta del thread esclude esplicitamente i test e2e e l'avvio dello stack; il contratto è coperto dai test d'integrazione dell'API (`WebApplicationFactory`) e dai test unitari del web.

## Fonti
- Richiesta nel thread Teams della feature T-6338d61a (nessun allegato in `/work/inputs`) e risposta alle domande D1–D5 (proposte accettate).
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
- [x] D1: Quale priorità di default si assegna a un todo creato senza `priority` (e quale preselezionare nel menu del web)? — risposta: `media` (proposta accettata nel thread)
- [x] D2: In che ordine va l'elenco? — risposta: l'API resta in ordine di id; il web ordina per fatto, poi priorità decrescente (alta → bassa), poi id (proposta accettata nel thread)
- [x] D3: I valori nel contratto JSON sono in italiano o in inglese? — risposta: italiano, `bassa`, `media`, `alta`, come scritto nel thread; sono dati del contratto, gli identificatori del codice restano in inglese (proposta accettata nel thread)
- [x] D4: Forma dell'endpoint dedicato? — risposta: `PUT /api/todos/{id}/priority` con body `{ "priority": "alta" }` (proposta accettata nel thread)
- [x] D5: Il web deve anche filtrare per priorità e modificare la priorità di un todo esistente? — risposta: no, solo mostrarla e sceglierla in creazione; filtro e modifica restano nell'API (proposta accettata nel thread)
