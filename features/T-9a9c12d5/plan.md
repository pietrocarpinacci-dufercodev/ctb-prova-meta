# T-9a9c12d5 — Piano

## Submodule coinvolti
- api: nuovo endpoint `GET /api/reverse/{text}` in `src/CtbProva.Api/Program.cs`, test di integrazione in `tests/CtbProva.Api.Tests/`, riga nella tabella endpoint di `README.md`.

## Passi
1. In `api`, branch `claude/T-9a9c12d5`: test di integrazione prima (TDD) in un nuovo `tests/CtbProva.Api.Tests/ReverseApiTests.cs` (o in `TodoApiTests.cs`, con lo stesso `WebApplicationFactory<Program>`): `bi6h3ete5vb6` → `6bv5ete3h6ib`; testo con emoji (coppia surrogata) rovesciato senza spezzarla; testo codificato nell'URL (`ciao%20mondo` → `odnom oaic`).
2. In `Program.cs` aggiungere una sola riga di route accanto alle altre: `app.MapGet("/api/reverse/{text}", (string text) => ...)`, che rovescia per elementi di testo (`StringInfo`/`TextElementEnumerator` di `System.Globalization`) e restituisce `Results.Text(...)` (`text/plain`). Nessun servizio né classe nuova.
3. `dotnet test api`: build e test verdi.
4. Aggiornare `api/README.md` con la riga `GET | /api/reverse/{testo} | testo rovesciato`.
5. Nel meta-repo, in `e2e/ApiTests.cs`, aggiungere il test `Reverse_returns_reversed_text` che usa `GetWhenReady` su `/api/reverse/bi6h3ete5vb6` e verifica 200 e corpo `6bv5ete3h6ib`.
6. Avviare lo stack con `docker compose -f compose.yaml --profile e2e up -d --build --wait`, eseguire `E2E_BASE_URL=http://<demone del job>:8080 dotnet test e2e`, chiamare `GET /api/reverse/bi6h3ete5vb6` sullo stack e riportare la risposta nel riepilogo; fermare lo stack con `docker compose -f compose.yaml --profile e2e down`.
7. Commit `[T-9a9c12d5] ...` in `api` e nel meta-repo (test e2e, puntatore di `api`, `features/T-9a9c12d5/decisions.md`); descrizioni PR in `/work/out/meta.md` e `/work/out/api.md` (nome `api` in `.gitmodules`).

## Test e2e
- `e2e/ApiTests.cs` → `Health_answers_200` (esistente): conferma che lo stack ricostruito con il nuovo endpoint parte e risponde.
- `e2e/ApiTests.cs` → `Reverse_returns_reversed_text` (nuovo): `GET /api/reverse/bi6h3ete5vb6` sullo stack restituisce 200 e `6bv5ete3h6ib`, come chiesto dal thread.

## Fonti
- Richiesta nel thread Teams della feature T-9a9c12d5.
- `CLAUDE.md` del meta-repo (Struttura, Comandi, Stack e test e2e).
- `compose.yaml`, `e2e/ApiTests.cs`, `e2e/E2e.csproj`.
- `api/src/CtbProva.Api/Program.cs`, `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`.
- `features/T-9dfe1d36/decisions.md` (nessun conflitto: riguarda solo l'agente `backend-dev`).
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: una route di una riga, tre test di integrazione, un test e2e; build dell'immagine `api` nell'execute.
- Complessità: bassa; l'unica sottigliezza è rovesciare per elementi di testo e non per `char`.
- Sicurezza: endpoint senza stato e senza dati sensibili; input limitato dalla lunghezza massima dell'URL di Kestrel; il corpo è `text/plain`, quindi nessuna iniezione HTML lato API.
- Accoppiamento: contratto dell'API esteso con un endpoint nuovo, non usato dal web; il test e2e del meta-repo dipende dall'immagine `api` ricostruita (`--build`).

## Domande aperte
- [ ] D1: Il corpo della risposta è testo semplice (`text/plain`, `6bv5ete3h6ib`, proposta del piano) oppure JSON come gli altri endpoint (es. `{ "text": "6bv5ete3h6ib" }`)? — fonti: richiesta nel thread ("restituisce il testo rovesciato") vs `api/src/CtbProva.Api/Program.cs` (tutti gli endpoint rispondono JSON)
- [ ] D2: Il rovesciamento è per elementi di testo Unicode (`StringInfo`, emoji e accenti combinati restano interi; proposta del piano) o basta per `char`? — fonti: richiesta nel thread (non specifica) vs spec.md (criterio sulle coppie surrogate)
- [ ] D3: Va aggiornato anche il web (`web/src/todos.js` e i suoi test) o, visto che il web non usa il nuovo endpoint, basta l'API? Il piano propone di non toccare `web`. — fonti: `CLAUDE.md` del meta-repo ("Un cambio al contratto dell'API va riportato anche in `web/src/todos.js` e nei test di entrambi") vs richiesta nel thread (solo API ed e2e)
