# T-af4cf6ba — Piano

## Submodule coinvolti
- api: campo `Priority` su `Todo` e `NewTodo`, validazione `bassa|media|alta` in `POST /api/todos`, nuovo endpoint `GET /api/todos/export` (CSV), test xUnit, tabella endpoint in `README.md`.
- web: `addTodo` in `web/src/todos.js` invia la priorità (e un selettore nella pagina) solo se la risposta a D4 lo chiede; altrimenti nessuna modifica.

## Passi
1. `api/src/CtbProva.Api/Program.cs`: aggiungere `string Priority` al record `Todo` e `string? Priority` a `NewTodo`; `TodoStore.Add(title, priority)`.
2. `POST /api/todos`: se `priority` è assente usare il valore di default (D3); se non è in `bassa|media|alta` restituire `ValidationProblem` sul campo `priority`, come già si fa per `title`.
3. Mappare `GET /api/todos/export` (nessun conflitto con `/api/todos/{id:int}` grazie al vincolo `int`): intestazione `titolo,priorita`, una riga per todo in ordine di id, LF, UTF-8 senza BOM, escape RFC 4180 solo quando serve; risposta `Results.Text(csv, "text/csv; charset=utf-8")`. Nessuna libreria CSV: bastano poche righe di codice.
4. Test in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs` (TDD): export con todo creati (intestazione, righe, content type), titolo con virgola e virgolette, priorità non valida → 400, priorità assente → default. Attenzione: la fixture `WebApplicationFactory` è condivisa tra i test della classe, quindi le asserzioni sull'export devono cercare le proprie righe e non contare il totale (oppure usare una factory dedicata per il caso "solo intestazione").
5. `api/README.md`: aggiungere la riga `GET /api/todos/export` e il campo `priority` nel body di `POST /api/todos`.
6. `web/src/todos.js` e test web: solo se D4 lo chiede. Il campo `priority` in più nel JSON non rompe il web attuale.
7. Test e2e in `e2e/ApiTests.cs` (vedi sotto); `dotnet test api`, `npm test --prefix web`, `dotnet test e2e`.

## Test e2e
- `Export_returns_csv_with_created_todo` in `e2e/ApiTests.cs`: crea una cosa da fare con priorità `alta` sullo stack, chiama `GET /api/todos/export` e verifica status 200, `Content-Type` `text/csv`, intestazione `titolo,priorita` e la riga del todo creato. Serve perché verifica il nuovo endpoint e il routing nell'immagine Docker reale, oltre ai test in memoria.
- `Health_answers_200` (esistente): resta, per controllare che lo stack sia pronto.

## Fonti
- Allegato `/work/inputs/requisiti.pdf`: valori della priorità `bassa`, `media`, `alta`.
- Allegato `/work/inputs/dati.csv`: colonne `titolo,priorita`, separatore `,`, fine riga LF.
- Allegato `/work/inputs/immagine-1.png`: nessuno schema leggibile (quadrato verde), vedi D1.
- `api/src/CtbProva.Api/Program.cs`: modello `Todo(Id, Title, Done)` senza priorità, `TodoStore` in memoria.
- `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`, `web/src/todos.js`, `e2e/ApiTests.cs`.
- `CLAUDE.md` del meta-repo: un cambio di contratto dell'API va riportato in `web/src/todos.js` e nei test di entrambi; sezione "Stack e test e2e".
- `features/T-9dfe1d36/decisions.md`: execute delegato a `backend-dev`; test xUnit.

## Rischio
Livello: giallo
- Costi: bassi, poche decine di righe nell'api più i test; nessuna dipendenza nuova.
- Complessità: bassa per l'export; serve però un campo nuovo nel modello (la priorità), che oggi non esiste.
- Sicurezza: l'export è pubblico come gli altri endpoint (CORS aperto, nessuna autenticazione); i titoli scritti dagli utenti finiscono in un CSV che si apre nei fogli di calcolo (rischio di CSV injection con `=`, `+`, `-`, `@`, vedi D6).
- Accoppiamento: cambia il contratto di `POST /api/todos` e del JSON dei todo, quindi tocca anche il web (D4); lo schema dell'immagine non è leggibile e può cambiare il formato (D1).

## Domande aperte
- [ ] D1: L'allegato `immagine-1.png` è un quadrato verde di pochi pixel senza schema leggibile: potete ricaricare l'immagine corretta? Fino ad allora il piano segue solo `dati.csv` e il PDF — fonti: richiesta nel thread ("lo schema nell'immagine") vs allegato `immagine-1.png`
- [ ] D2: Il modello `Todo` non ha la priorità, mentre `dati.csv` e il PDF la richiedono: va bene aggiungere `priority` al modello e a `POST /api/todos` (cambio di contratto)? — fonti: `dati.csv`/`requisiti.pdf` vs `api/src/CtbProva.Api/Program.cs`
- [ ] D3: Che priorità hanno i todo creati senza indicarla (proposta: `media`), e `priority` deve essere invece obbligatoria in `POST /api/todos`? — fonti: `requisiti.pdf` vs `Program.cs` (POST accetta solo `title`)
- [ ] D4: Il web deve permettere di scegliere la priorità alla creazione e/o avere un pulsante "Esporta CSV"? Il CLAUDE.md chiede di riportare i cambi di contratto in `web/src/todos.js`, ma la richiesta parla solo dell'endpoint — fonti: `CLAUDE.md` del meta-repo vs richiesta nel thread
- [ ] D5: L'export deve contenere solo le colonne di `dati.csv` (`titolo,priorita`) o anche `id` e lo stato fatto/non fatto? E vanno esportati anche i todo già fatti? — fonti: `dati.csv` vs modello `Todo(Id, Title, Done)`
- [ ] D6: Serve neutralizzare i titoli che iniziano con `=`, `+`, `-`, `@` (CSV injection quando il file si apre in Excel), anche se così il contenuto cambia rispetto al titolo salvato? — fonti: `dati.csv` (formato semplice) vs rischio di sicurezza sull'export
