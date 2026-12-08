# T-b108226a — Piano

## Submodule coinvolti
- api: campo `Priority` su `Todo` e `NewTodo` con validazione, nuovo endpoint `GET /api/todos/export` in CSV, test di integrazione, riga nel `README.md`.
- web: `web/src/todos.js` e i suoi test si allineano al campo `priority` nelle risposte dell'API (regola del `CLAUDE.md` sul contratto); nessun pulsante di esportazione se non lo chiede D4.

## Passi
1. api, test prima (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`:
   - export con due cose da fare: 200, `text/csv`, intestazione `titolo,priorita`, righe nell'ordine di id;
   - export senza dati: solo intestazione (con `WebApplicationFactory` condivisa nella classe, il test va in una classe a parte o verifica solo l'intestazione);
   - titolo con virgola e doppi apici quotato secondo RFC 4180; titolo che comincia con `=` preceduto da `'`;
   - `POST` con `priority` valida, assente (→ `media`) e non valida (→ 400);
   - `GET /api/todos/1` resta invariato dopo l'aggiunta della route `export`.
2. api, `Program.cs`: `Todo(int Id, string Title, bool Done, string Priority)`, `NewTodo(string? Title, string? Priority)`, validazione con l'insieme `bassa|media|alta` accanto a quella del titolo, `TodoStore.Add(title, priority)`.
3. api, `Program.cs`: `app.MapGet("/api/todos/export", ...)` che costruisce il CSV con `StringBuilder` e lo restituisce con `Results.Text(csv, "text/csv; charset=utf-8")`; una funzione locale per l'escape (RFC 4180 + prefisso `'` per `= + - @`). Nessuna libreria CSV nuova. La route `{id:int}` non va in conflitto con `export`.
4. api, `README.md`: riga `GET /api/todos/export` nella tabella e nota sul campo `priority` di `POST /api/todos`.
5. web: aggiornare `web/src/todos.js` e `web/tests/todos.test.js` solo dove leggono o costruiscono l'oggetto todo, così che il campo `priority` non rompa nulla; eventuale pulsante di download solo se D4 lo chiede.
6. Verifica: `dotnet test api`, `npm test --prefix web`, poi i test e2e sotto.
7. Aggiornare `decisions.md` con le risposte alle domande aperte.

## Test e2e
- `e2e/ApiTests.cs`, nuovo test `Export_returns_csv_with_header`: con lo stack del profilo `e2e`, crea una cosa da fare con `priority` `alta` via `POST /api/todos` e verifica che `GET /api/todos/export` risponda 200, `text/csv`, prima riga `titolo,priorita` e una riga con il titolo creato e `alta`. Motivo: verifica la route e il content type sull'immagine Docker reale dell'api, non solo con `WebApplicationFactory`.
- `Health_answers_200` esistente: resta come controllo che lo stack sia su.

## Fonti
- Allegato `/work/inputs/requisiti.pdf`: valori della priorità `bassa`, `media`, `alta`.
- Allegato `/work/inputs/dati.csv`: intestazione `titolo,priorita`, separatore virgola, valori senza apici.
- Allegato `/work/inputs/immagine-1.png`: letto, ma è un quadrato verde di pochi pixel senza contenuto leggibile (D1).
- `api/src/CtbProva.Api/Program.cs`: modello `Todo(Id, Title, Done)` senza priorità, route `{id:int}`, stile di validazione con `Results.ValidationProblem`.
- `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`: test xUnit con `WebApplicationFactory<Program>`.
- `api/README.md`: tabella degli endpoint.
- `e2e/ApiTests.cs` e `CLAUDE.md` (sezione "Stack e test e2e"): `E2E_BASE_URL`, attesa su `/api/health`.
- `CLAUDE.md` del meta-repo: un cambio al contratto dell'API va riportato in `web/src/todos.js` e nei test di entrambi.
- `features/T-9dfe1d36/decisions.md`: nessun conflitto con questa feature.

## Rischio
Livello: giallo
- Costi: bassi, una route e un campo in un'API in memoria; nessuna dipendenza nuova.
- Complessità: bassa per l'export; media per l'aggiunta della priorità, che cambia il modello e il `POST`.
- Sicurezza: l'export non ha autenticazione come il resto dell'API (progetto di prova); rischio di CSV/formula injection mitigato con il prefisso `'`.
- Accoppiamento: il campo `priority` cambia il contratto JSON usato da `web`, quindi tocca due submodule; requisiti incompleti (schema illeggibile) possono richiedere un nuovo giro di piano.

## Domande aperte
- [ ] D1: L'immagine allegata `immagine-1.png` è un quadrato verde di pochi pixel e non contiene uno schema leggibile: potete allegare lo schema corretto o confermare che basta il formato di `dati.csv`? — fonti: richiesta del thread ("lo schema nell'immagine") vs `/work/inputs/immagine-1.png`
- [ ] D2: Il CSV richiesto ha la colonna `priorita`, ma `Todo` non ha una priorità: va aggiunto il campo `priority` al modello e a `POST /api/todos` (proposta del piano), o l'export deve usare un valore fisso? — fonti: `dati.csv` e `requisiti.pdf` vs `api/src/CtbProva.Api/Program.cs`
- [ ] D3: Con la priorità nuova, quale valore hanno le cose da fare create senza priorità? Il piano propone `media` e 400 per valori fuori da `bassa|media|alta`. — fonti: `requisiti.pdf` vs contratto attuale di `POST /api/todos`
- [ ] D4: Serve anche un pulsante "Esporta CSV" nella pagina web, o basta l'endpoint? Il piano tocca `web` solo per allineare il contratto. — fonti: richiesta del thread vs `CLAUDE.md` (contratto API riportato in `web/src/todos.js`)
- [ ] D5: Il CSV deve contenere solo `titolo,priorita` come `dati.csv`, o anche `id` e lo stato `done`? Il piano segue `dati.csv` alla lettera. — fonti: `dati.csv` vs modello `Todo(Id, Title, Done)`
- [ ] D6: Encoding e intestazioni HTTP: va bene UTF-8 senza BOM e nessun `Content-Disposition: attachment` (proposta del piano), o serve il BOM per Excel e un nome file di download? — fonti: `dati.csv` (UTF-8 senza BOM) vs uso tipico in Excel
