# T-7d181cd2 — Piano

## Submodule coinvolti
- api: campo priorità sul modello `Todo`, validazione su `POST /api/todos`, nuovo endpoint `GET /api/todos/export` in CSV, test xUnit, README.
- web: solo se la risposta a D4 lo chiede (priorità nel form e/o link all'export in `web/src/todos.js`, `app.js`, `index.html` e test).

## Passi
1. api, test prima (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`:
   - export con elenco vuoto → 200, `text/csv`, solo `titolo,priorita`;
   - export dopo due POST → righe nel formato di `dati.csv` (es. `Comprare il latte,bassa`, `Preparare la demo,alta`), ordinate per id;
   - titolo con virgola/apici → campo quotato RFC 4180;
   - POST senza priorità → default (D3); POST con priorità non valida → 400.
   Nota: i test condividono la `WebApplicationFactory` (store singleton), quindi il test "elenco vuoto" va isolato con una factory propria.
2. api, `Program.cs`:
   - `Todo` e `NewTodo` ricevono `Priority` (stringa tra `bassa`/`media`/`alta`, forma da confermare in D1); `TodoStore.Add(title, priority)`.
   - Validazione in `MapPost("/api/todos")` accanto a quella del titolo, con `Results.ValidationProblem`.
   - `app.MapGet("/api/todos/export", ...)` che costruisce il CSV con `StringBuilder` da `store.All()` e restituisce `Results.Text(csv, "text/csv; charset=utf-8")`. Nessuna libreria CSV: basta una funzione di escape di poche righe. Il vincolo `{id:int}` evita conflitti di routing con `/export`.
3. api, `README.md`: riga per `GET /api/todos/export` e campo `priority` nel POST.
4. web (solo se D4 lo prevede): aggiornare `web/src/todos.js` (`addTodo` con priorità e/o `exportUrl`) e `web/tests/todos.test.js`; altrimenti verificare che `npm test --prefix web` resti verde con il campo in più nel JSON.
5. Verifica: `dotnet test api` e `npm test --prefix web`.

## Fonti
- Allegato `/work/inputs/requisiti.pdf`: valori della priorità `bassa`, `media`, `alta`.
- Allegato `/work/inputs/dati.csv`: intestazione `titolo,priorita`, separatore virgola, valori di priorità in minuscolo.
- Allegato `/work/inputs/immagine-1.png`: letto, ma contiene solo un quadrato verde chiaro senza schema leggibile (D2).
- `api/src/CtbProva.Api/Program.cs`: modello `Todo(Id, Title, Done)` senza priorità, store in memoria, validazione del POST.
- `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`: stile dei test (xUnit + `WebApplicationFactory`).
- `api/README.md`: tabella degli endpoint.
- `web/src/todos.js`: contratto lato web.
- `CLAUDE.md` del meta-repo: un cambio al contratto dell'API va riportato in `web/src/todos.js` e nei test di entrambi.
- `features/T-9dfe1d36/decisions.md`: execute delegato all'agente `backend-dev`; nessuna contraddizione con questa feature.

## Rischio
Livello: giallo
- Costi: bassi, poche decine di righe nell'api più i test.
- Complessità: bassa per l'export; media perché serve un campo nuovo nel modello che oggi non esiste.
- Sicurezza: export senza autenticazione come il resto dell'API (progetto di prova, dati in memoria). Possibile CSV injection se un titolo inizia con `=`, `+`, `-`, `@` e il file viene aperto in Excel (D6).
- Accoppiamento: il campo priorità cambia il contratto JSON condiviso con il web; secondo il CLAUDE.md va riportato in `web/src/todos.js` e nei test.

## Domande aperte
- [ ] D1: Il modello `Todo` non ha la priorità, che è richiesta per l'export: va aggiunta al modello e al JSON dell'API? Con che nome e valori nel JSON (`priority` con `bassa`/`media`/`alta` come nel PDF, oppure valori inglesi `low`/`medium`/`high` tradotti solo nel CSV)? — fonti: `requisiti.pdf` e `dati.csv` vs `api/src/CtbProva.Api/Program.cs`
- [ ] D2: `immagine-1.png` contiene solo un quadrato verde chiaro, senza alcuno schema leggibile: potete reinviare l'immagine corretta o descrivere lo schema? Fino ad allora il piano segue solo `dati.csv`. — fonti: richiesta nel thread vs `immagine-1.png`
- [ ] D3: Quale priorità ricevono le cose da fare create senza indicarla (e quelle già in memoria): `media` di default, oppure la priorità diventa obbligatoria nel `POST /api/todos` (cambio non retrocompatibile per il web)? — fonti: `requisiti.pdf` vs `POST /api/todos` in `Program.cs` e `addTodo` in `web/src/todos.js`
- [ ] D4: Il web va aggiornato (scelta della priorità nel form, link o pulsante "Esporta CSV"), oppure basta l'endpoint lato API? — fonti: richiesta nel thread (solo endpoint) vs `CLAUDE.md` del meta-repo (cambio di contratto da riportare in `web/src/todos.js`)
- [ ] D5: Il CSV deve avere solo le colonne `titolo,priorita` come in `dati.csv`, o anche `id` e lo stato fatto/da fare? Serve un `Content-Disposition: attachment; filename=...` per lo scaricamento? — fonti: `dati.csv` vs modello `Todo` (`Id`, `Done`)
- [ ] D6: Va neutralizzata la CSV injection (prefisso `'` sui titoli che iniziano con `=`, `+`, `-`, `@`), anche se altera il titolo rispetto al formato di `dati.csv`? — fonti: `dati.csv` vs rischio sicurezza dell'export
