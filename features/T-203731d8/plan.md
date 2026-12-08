# T-203731d8 — Piano

## Submodule coinvolti
- api: nuovo endpoint `GET /api/reverse/{text}` in `src/CtbProva.Api/Program.cs`, test unitario in `tests/CtbProva.Api.Tests/`, riga nella tabella di `README.md`.

## Passi
1. In `api` (branch `claude/T-203731d8`), TDD: aggiungere in `tests/CtbProva.Api.Tests/` un test che chiama `GET /api/reverse/tbfs6mimsam7` e si aspetta 200 con `7masmim6sfbt`, più un caso con emoji/accento composto (D2); verificare che fallisca.
2. In `api/src/CtbProva.Api/Program.cs` aggiungere una sola minimal API: `app.MapGet("/api/reverse/{text}", (string text) => ...)` che rovescia per grafemi (`StringInfo` / `TextElementEnumerator` della libreria standard) e risponde con `Results.Text(...)` (o JSON secondo D1). Nessuna classe o servizio nuovo.
3. Aggiungere la riga `GET /api/reverse/{testo}` alla tabella in `api/README.md`; aggiornare la riga degli endpoint nel `CLAUDE.md` del meta-repo solo se lo si ritiene parte del contratto (il web non lo usa: nessun cambio a `web/`, vedi D3).
4. `dotnet test api`: tutti verdi. Commit in `api` `[T-203731d8] Endpoint GET /api/reverse/{testo}`.
5. Nel meta-repo, in `e2e/ApiTests.cs`, aggiungere il test `Reverse_returns_reversed_text` che usa `GetWhenReady(http, "/api/reverse/tbfs6mimsam7")` e verifica 200 e corpo `7masmim6sfbt`.
6. Avviare lo stack con `docker compose -f compose.yaml --profile e2e up -d --wait --build`: il `--build` serve perché `api` ha anche `image: dufercodevteam/ctb-prova-api:latest`, e senza ricostruzione si userebbe l'immagine esistente senza il nuovo endpoint.
7. Eseguire `dotnet test e2e` con `E2E_BASE_URL=http://<demone del job>:8080`; poi leggere `GET /api/reverse/tbfs6mimsam7` dallo stack (stesso indirizzo) e riportare la risposta letterale nel riepilogo finale e nella descrizione della PR.
8. Fermare lo stack (`docker compose -f compose.yaml --profile e2e down`, senza `-v`). Commit nel meta-repo: `e2e/ApiTests.cs`, puntatore di `api`, `features/T-203731d8/decisions.md`. Scrivere `/work/out/meta.md` e `/work/out/api.md` (nome da `.gitmodules`).

## Test e2e
- `ApiTests.Reverse_returns_reversed_text` (nuovo): chiama `GET /api/reverse/tbfs6mimsam7` sullo stack e verifica 200 e `7masmim6sfbt`; è il test chiesto dalla richiesta.
- `ApiTests.Health_answers_200` (esistente): conferma che l'immagine ricostruita di `api` parte e risponde; è il controllo di regressione minimo dello stack.

## Fonti
- Richiesta nel thread Teams della feature T-203731d8.
- `CLAUDE.md` del meta-repo (sezioni Struttura, Comandi, Stack e test e2e).
- `compose.yaml`, `e2e/ApiTests.cs`, `e2e/E2e.csproj`.
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: una minimal API di poche righe, un test unitario, un test e2e; build dell'immagine `api` nell'execute.
- Complessità: bassa; l'unico punto delicato è il rovesciamento Unicode (grafemi, D2).
- Sicurezza: endpoint in sola lettura, senza stato né dati persistiti; l'input arriva dal percorso e torna nel corpo come `text/plain` (niente HTML), quindi nessun rischio XSS lato API. Nessun segreto toccato.
- Accoppiamento: contratto dell'API ampliato ma non modificato; il web non lo usa. Il test e2e dipende dall'immagine ricostruita (`--build`).

## Domande aperte
- [ ] D1: Il corpo della risposta deve essere testo semplice (`text/plain`, solo `7masmim6sfbt`) o JSON (es. `{ "text": "7masmim6sfbt" }`, come gli altri endpoint che restituiscono oggetti)? Proposta: testo semplice — fonti: richiesta ("restituisce il testo rovesciato") vs `api/src/CtbProva.Api/Program.cs` (gli altri endpoint rispondono JSON)
- [ ] D2: Il rovesciamento va fatto per grafemi (emoji e accenti composti restano integri) o basta per carattere `char` .NET? Proposta: per grafemi — fonti: richiesta (non specifica) vs comportamento di `string.Reverse` in .NET (spezza le coppie surrogate)
- [ ] D3: Il nuovo endpoint va riportato anche in `web/src/todos.js` e nei test del web, come chiede il `CLAUDE.md` per i cambi di contratto, o resta solo nell'API perché la pagina non lo usa? Proposta: solo API — fonti: richiesta (solo API ed e2e) vs `CLAUDE.md` del meta-repo ("Un cambio al contratto dell'API va riportato anche in `web/src/todos.js`")
