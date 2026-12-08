# T-7fe4fd91 — Piano

## Submodule coinvolti
- api: campo `Priority` su `Todo` e `NewTodo` con validazione, endpoint `GET /api/todos/export` in CSV, test xUnit, riga nel README.
- web: `addTodo` in `web/src/todos.js` accetta e invia `priority`, con test (regola del CLAUDE.md sui cambi di contratto; si può escludere se D4 decide diversamente).

## Passi
1. api, modello: aggiungere `string Priority` a `Todo` e `string? Priority` a `NewTodo` in `api/src/CtbProva.Api/Program.cs`; `TodoStore.Add(title, priority)`; valori ammessi `bassa`, `media`, `alta` (da `requisiti.pdf`), con il default deciso in D3.
2. api, validazione: in `POST /api/todos` un valore di `priority` fuori dall'elenco restituisce `Results.ValidationProblem` sul campo `priority`, come già succede per `title`.
3. api, export: `app.MapGet("/api/todos/export", ...)` che costruisce il CSV con uno `StringBuilder` (niente librerie nuove): intestazione `titolo,priorita`, una riga per todo da `store.All()`, separatore `,`, fine riga `\n` come in `dati.csv` (da confermare in D5), escape RFC 4180 per virgole, doppi apici e a capo, protezione contro la CSV injection (D6). Risposta con `Results.File(bytes, "text/csv; charset=utf-8", "todos.csv")` o `Results.Text` più l'intestazione `Content-Disposition`.
4. api, test in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`: export vuoto (solo intestazione), export con due todo nel formato esatto di `dati.csv`, escape di un titolo con virgola e doppi apici, titolo che inizia con `=`, priorità non valida → 400, priorità mancante → default, `GET /api/todos/9999` resta 404. Nota: i test condividono la `WebApplicationFactory`, quindi l'export vuoto va verificato su una factory propria.
5. api, README: righe per `GET /api/todos/export` e per il campo `priority` del POST.
6. web: `addTodo(title, priority, fetchImpl)` (o con `priority` opzionale, senza rompere i chiamanti di `app.js`) invia `priority` nel corpo; test con `npm test --prefix web`. Nessun pulsante di export nella pagina, salvo risposta diversa a D4.
7. e2e: aggiungere il test in `e2e/ApiTests.cs` (sezione sotto).
8. Verifica: `dotnet test api`, `npm test --prefix web`, stack e2e con `dotnet test e2e`.

## Test e2e
- `Export_returns_csv_with_created_todo` in `e2e/ApiTests.cs`: crea un todo con `POST /api/todos` (priorità `alta`) e verifica che `GET /api/todos/export` risponda 200, `text/csv`, intestazione `titolo,priorita` e la riga del todo; motivo: è un endpoint nuovo e il formato del file (content type, intestazioni HTTP, codifica) va verificato sull'immagine Docker reale dell'api, non solo con `WebApplicationFactory`.
- `Health_answers_200` (esistente): resta come controllo che lo stack sia su.

## Fonti
- Allegato `/work/inputs/dati.csv`: formato del CSV (intestazione `titolo,priorita`, virgola, nessun apice).
- Allegato `/work/inputs/requisiti.pdf`: valori ammessi della priorità (`bassa`, `media`, `alta`).
- Allegato `/work/inputs/immagine-1.png`: letto, ma contiene solo un quadrato verde senza schema (D1).
- `api/src/CtbProva.Api/Program.cs`: modello `Todo(Id, Title, Done)` senza priorità, rotta `/api/todos/{id:int}`.
- `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`, `web/src/todos.js`, `e2e/ApiTests.cs`.
- `CLAUDE.md` del meta-repo: regola sui cambi di contratto (web e test di entrambi), comandi, sezione "Stack e test e2e".
- `features/T-9dfe1d36/decisions.md`: nessun conflitto (riguarda l'agente `backend-dev`).

## Rischio
Livello: giallo
- Costi: bassi, poche decine di righe in `Program.cs` e test; nessuna dipendenza nuova.
- Complessità: bassa per l'export, media per il campo nuovo `Priority` che cambia il modello e il contratto del POST.
- Sicurezza: il CSV contiene testo inserito dagli utenti; senza neutralizzare le formule (`=`, `+`, `-`, `@`) un file aperto in Excel può eseguire formule (CSV injection). Endpoint senza autenticazione come il resto dell'API.
- Accoppiamento: cambia il contratto di `POST /api/todos` e il JSON di `Todo`, quindi tocca api, web ed e2e insieme.

## Domande aperte
- [ ] D1: `immagine-1.png` è un quadrato verde di pochi pixel senza nessuno schema leggibile: potete ricaricare l'immagine giusta o descrivere lo schema (colonne, ordine, tipi)? Fino ad allora il piano segue solo `dati.csv` — fonti: richiesta nel thread ("lo schema nell'immagine") vs allegato `immagine-1.png`
- [ ] D2: il modello `Todo` non ha la priorità, mentre `dati.csv` e `requisiti.pdf` la richiedono: confermate di aggiungere `priority` al modello e al `POST /api/todos` (cambio di contratto), invece di esportare un valore fisso? — fonti: `dati.csv` e `requisiti.pdf` vs `api/src/CtbProva.Api/Program.cs`
- [ ] D3: quale priorità hanno i todo creati senza `priority` (proposta: `media`), e il campo deve essere obbligatorio nel POST? — fonti: `requisiti.pdf` (solo i tre valori) vs `POST /api/todos` attuale (solo `title`)
- [ ] D4: il web deve solo inviare la priorità in `addTodo`, oppure servono anche la scelta della priorità nella pagina e un pulsante/link di export? La richiesta parla solo dell'endpoint — fonti: richiesta nel thread vs `CLAUDE.md` (cambi di contratto riportati in `web/src/todos.js`)
- [ ] D5: il CSV deve contenere solo `titolo,priorita` come `dati.csv`, o anche `id` e lo stato `done`? E con quale codifica e fine riga (proposta: UTF-8 senza BOM, `\n`; con BOM se deve aprirsi bene in Excel con le lettere accentate)? — fonti: `dati.csv` vs modello `Todo(Id, Title, Done)`
- [ ] D6: come neutralizzare i titoli che iniziano con `=`, `+`, `-`, `@` (proposta: prefisso `'` come da raccomandazione OWASP) o volete il valore esatto senza modifiche? — fonti: sicurezza (CSV injection) vs fedeltà al formato di `dati.csv`
