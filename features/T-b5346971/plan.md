# T-b5346971 — Piano

## Submodule coinvolti
- api: nuovo endpoint `GET /api/reverse/{text}` in `src/CtbProva.Api/Program.cs`, test di integrazione in `tests/CtbProva.Api.Tests/`, riga nella tabella di `README.md`.

Fuori dai submodule (meta-repo): nuovo test in `e2e/ApiTests.cs` (vedi D3).

## Passi
1. Sul submodule `api`, branch `claude/T-b5346971` (da `develop`), TDD: test di integrazione in `TodoApiTests.cs` (o file `ReverseApiTests.cs` con lo stesso `WebApplicationFactory<Program>`) per `ljuasdztv5w8` → `8w5vtzdsaujl`, un caso con emoji/accento combinato e un caso con `%20`; deve fallire.
2. In `Program.cs` aggiungere una sola route minimal API accanto alle altre: `app.MapGet("/api/reverse/{text}", (string text) => Results.Text(Reverse(text)))`, con rovesciamento per text element tramite `System.Globalization.StringInfo` (formato di risposta secondo D1).
3. `dotnet test api`: tutti verdi.
4. Aggiungere la riga dell'endpoint in `api/README.md`.
5. Commit nel submodule `[T-b5346971] Endpoint GET /api/reverse/{text}`.
6. Nel meta-repo: in `e2e/ApiTests.cs` aggiungere il test `Reverse_returns_reversed_text` che usa `GetWhenReady` su `/api/reverse/ljuasdztv5w8` e verifica 200 e corpo `8w5vtzdsaujl`. Commit del test e del puntatore di `api` (secondo D3).
7. Avviare lo stack con `docker compose -f compose.yaml --profile e2e up -d --wait --build` (il `--build` serve a usare il codice nuovo di `api`), eseguire `dotnet test e2e` con `E2E_BASE_URL=http://<demone del job>:8080`.
8. Chiamare `GET <E2E_BASE_URL>/api/reverse/ljuasdztv5w8` sullo stack e riportare la risposta letterale nel riepilogo e nella PR; poi fermare lo stack.
9. Scrivere le descrizioni PR `/work/out/meta.md` e `/work/out/api.md` (nome `[submodule "api"]` in `.gitmodules`).

## Test e2e
- `ApiTests.Health_answers_200` (esistente): conferma che lo stack con l'immagine ricostruita parte e risponde.
- `ApiTests.Reverse_returns_reversed_text` (nuovo): chiama `GET /api/reverse/ljuasdztv5w8` sullo stack e verifica `8w5vtzdsaujl`; è il test richiesto nel thread e fornisce la risposta da riportare.

## Fonti
- Richiesta del thread Teams della feature T-b5346971.
- `CLAUDE.md` del meta-repo (struttura, comandi, sezione "Stack e test e2e", delega a `backend-dev`).
- `compose.yaml`, `e2e/ApiTests.cs`, `e2e/E2e.csproj`.
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `features/T-9dfe1d36/decisions.md` (nessun conflitto).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: una route, pochi test; stack e2e già esistente, circa 5 minuti di esecuzione.
- Complessità: bassa; unico punto delicato il rovesciamento Unicode, coperto da test.
- Sicurezza: endpoint pubblico senza stato e senza I/O; l'input arriva dal percorso (lunghezza già limitata da Kestrel), nessun dato salvato.
- Accoppiamento: nessun cambio al contratto di `/api/todos`; `web` non toccato (D2); il test e2e dipende dal puntatore di `api` aggiornato nel meta-repo.

## Domande aperte
- [ ] D1: La risposta deve essere testo semplice (`text/plain`, es. `8w5vtzdsaujl`) o JSON come gli altri endpoint (es. `{ "text": "8w5vtzdsaujl" }`)? Il piano propone testo semplice — fonti: richiesta del thread ("restituisce il testo rovesciato") vs convenzione JSON di `api/README.md`
- [ ] D2: Confermate che `web` non va toccato? Il `CLAUDE.md` chiede di riportare i cambi di contratto in `web/src/todos.js`, ma l'endpoint è nuovo e la pagina non lo usa — fonti: `CLAUDE.md` del meta-repo vs richiesta del thread
- [ ] D3: Il test e2e sta in `e2e/` del meta-repo, ma le regole del bot per l'execute dicono di committare nel meta-repo solo i puntatori dei submodule: si può committare anche `e2e/ApiTests.cs` nel meta-repo? — fonti: richiesta del thread e `CLAUDE.md` (progetto `e2e`) vs regole del runner (D45)
