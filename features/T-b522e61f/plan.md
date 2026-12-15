# T-b522e61f — Piano

## Submodule coinvolti
- api: campo `Priority` nel modello e nel `POST /api/todos`, nuovo endpoint `GET /api/todos/export`, test, README.
- web: campo `priority` in `web/src/todos.js` (`addTodo`) e nei test, come chiede il `CLAUDE.md` per i cambi di contratto (portata da confermare in D4).

## Passi
1. api — test prima (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`:
   - `POST` con `priority` valida la restituisce; senza `priority` vale `media`; con valore non ammesso risponde 400.
   - `GET /api/todos/export`: 200, `text/csv; charset=utf-8`, intestazione `titolo,priorita`, una riga per todo in ordine di `Id`.
   - titolo con virgola o virgolette esportato tra virgolette con le virgolette raddoppiate.
   - Nota: la fixture `WebApplicationFactory` è condivisa fra i test della classe, quindi i test sull'export verificano che le righe attese siano presenti, non il contenuto totale (oppure usano una factory propria).
2. api — `Program.cs`:
   - `record Todo(int Id, string Title, bool Done, string Priority)` e `record NewTodo(string? Title, string? Priority)`.
   - Validazione nel `MapPost` accanto a quella del titolo: priorità ammesse `bassa`, `media`, `alta` (insieme statico), predefinita `media`; `TodoStore.Add(title, priority)`.
   - `app.MapGet("/api/todos/export", ...)`: costruisce il CSV con `StringBuilder` da `store.All()` e risponde con `Results.Text(csv, "text/csv; charset=utf-8")`. Escape RFC 4180 in un helper di una riga (virgolette solo se il campo contiene `,`, `"`, CR o LF). Nessuna libreria CSV: due colonne non la giustificano.
   - La rotta non va in conflitto con `/api/todos/{id:int}` grazie al vincolo `int`; un test lo conferma.
3. api — `README.md`: riga `GET /api/todos/export` nella tabella degli endpoint e campo `priority` nel `POST`.
4. web — `web/src/todos.js`: `addTodo(title, priority, fetchImpl)` invia `priority` se presente; test in `web/` aggiornati. Interfaccia (`app.js`: selettore della priorità, link di download) solo se confermata in D4.
5. e2e — nuovo test in `e2e/ApiTests.cs` (vedi sotto), riusando `GetWhenReady`.
6. Verifica: `dotnet test api`, `npm test --prefix web`, stack `docker compose -f compose.yaml --profile e2e up -d --wait` e `dotnet test e2e` con `E2E_BASE_URL`.

## Test e2e
- `Export_returns_csv_with_created_todo` (nuovo, in `e2e/ApiTests.cs`): crea una cosa da fare con `priority` via `POST /api/todos`, poi `GET /api/todos/export` e controlla stato 200, `Content-Type` `text/csv`, intestazione `titolo,priorita` e la riga del todo creato. Motivo: è il nuovo endpoint, va verificato sull'immagine Docker reale dell'api (routing accanto a `/api/todos/{id:int}`, content type ed encoding).
- `Health_answers_200` (esistente): rieseguito come controllo che lo stack sia su. Motivo: regressione sull'avvio dell'api dopo il cambio del modello.

## Fonti
- Allegato `/work/inputs/requisiti.pdf`: valori ammessi della priorità (bassa, media, alta).
- Allegato `/work/inputs/dati.csv`: formato del CSV (intestazione `titolo,priorita`, virgola, LF, senza virgolette).
- Allegato `/work/inputs/immagine-1.png`: nessuno schema leggibile (quadrato verde), vedi D1.
- `api/src/CtbProva.Api/Program.cs`: modello `Todo` senza priorità, endpoint esistenti, `TodoStore`.
- `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `e2e/ApiTests.cs`: stile dei test esistenti.
- `api/README.md`, `web/src/todos.js`: contratto attuale.
- `CLAUDE.md` del meta-repo: regola sui cambi di contratto (web e test di entrambi), sezione "Stack e test e2e", delega a `backend-dev` nell'execute.
- `features/T-9dfe1d36/decisions.md`: nessuna decisione in conflitto.

## Rischio
Livello: giallo
- Costi: bassi, poche decine di righe in `Program.cs` più i test; nessuna dipendenza nuova.
- Complessità: bassa per l'export, ma la priorità è un campo nuovo del modello e cambia il contratto JSON di `POST`/`GET`.
- Sicurezza: l'export restituisce testo inserito dagli utenti; un titolo che inizia con `=`, `+`, `-`, `@` può essere interpretato come formula da Excel (CSV injection), vedi D5. Nessun dato reale, nessuna autenticazione oggi (come gli altri endpoint).
- Accoppiamento: cambio di contratto tra api e web (campo `priority`); lo schema dell'immagine non è leggibile e potrebbe cambiare le colonne.

## Domande aperte
- [ ] D1: L'allegato `immagine-1.png` è un quadrato verde di pochi pixel senza schema leggibile: potete ricaricare lo schema? Fino ad allora il piano usa solo `dati.csv` e il PDF — fonti: richiesta del thread ("lo schema nell'immagine") vs `/work/inputs/immagine-1.png`
- [ ] D2: Il modello `Todo` non ha la priorità: va aggiunto un campo `Priority` (JSON `priority`) impostabile in `POST /api/todos`, con predefinita `media` quando manca? — fonti: `dati.csv` e `requisiti.pdf` vs `api/src/CtbProva.Api/Program.cs`
- [ ] D3: Il CSV ha solo le colonne `titolo,priorita` come `dati.csv`, cioè senza `id` né `done`, ed esporta anche le cose già fatte? — fonti: `dati.csv` vs modello `Todo(Id, Title, Done)`
- [ ] D4: Sul web basta aggiornare `addTodo` in `web/src/todos.js` e i test (come chiede il `CLAUDE.md`), o servono anche il selettore della priorità e un link "Esporta CSV" nella pagina? — fonti: `CLAUDE.md` (cambio di contratto) vs richiesta (solo l'endpoint)
- [ ] D5: Dettagli del formato non coperti da `dati.csv`: va bene escape RFC 4180 solo quando serve, UTF-8 senza BOM (Excel può mostrare male le lettere accentate), fine riga LF, nessun `Content-Disposition`/nome file? E i titoli che iniziano con `=`, `+`, `-`, `@` vanno neutralizzati (prefisso `'`) contro la CSV injection, alterando però il dato? — fonti: `dati.csv` vs RFC 4180 e uso con Excel
- [ ] D6: Una `priority` fuori da `bassa`, `media`, `alta` nel `POST` va rifiutata con 400 (come il titolo vuoto) o normalizzata (minuscole, spazi)? — fonti: `requisiti.pdf` vs validazione esistente in `Program.cs`
