# T-23d31cbb — Piano

## Submodule coinvolti
- api: campo `Priority` sul modello, validazione in creazione, endpoint `GET /api/todos/export` in CSV, test xUnit, README.
- web: campo priorità nel form e in `addTodo` di `web/src/todos.js` con test (solo se D5 = sì; in ogni caso il contratto di `POST /api/todos` cambia).

## Passi
1. api, test prima (TDD) in `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`:
   - export con lista vuota → 200, `text/csv`, solo `titolo,priorita`;
   - export dopo due creazioni → intestazione + righe nell'ordine per id, con la priorità giusta;
   - titolo con virgola e doppio apice → campo quotato RFC 4180;
   - creazione con priorità non valida → 400; senza priorità → default di D2;
   - `GET /api/todos/1` continua a funzionare accanto a `/api/todos/export`.
   Nota: i test condividono la `WebApplicationFactory` (store singleton): il test su lista vuota va isolato con una factory propria oppure verificato solo sull'intestazione.
2. api, modello in `api/src/CtbProva.Api/Program.cs`: `Todo(Id, Title, Done, Priority)`, `NewTodo(Title, Priority?)`; `TodoStore.Add(title, priority)`; validazione dei valori `bassa|media|alta` in `POST /api/todos` con `ValidationProblem` come per il titolo.
3. api, endpoint `app.MapGet("/api/todos/export", ...)` che costruisce il CSV da `store.All()` e lo restituisce con `Results.Text(csv, "text/csv; charset=utf-8")`. La rotta letterale non collide con `/api/todos/{id:int}` grazie al vincolo `int`.
4. api: aggiornare la tabella endpoint e il corpo di `POST /api/todos` in `api/README.md`.
5. web (se D5 = sì): select priorità nel form, `addTodo(title, priority)` in `web/src/todos.js`, test in `web/` con `npm test --prefix web`. Se D5 = no: nessuna modifica al web, ma `addTodo` continua a funzionare grazie al default di D2.
6. Verifica: `dotnet test api` e `npm test --prefix web`.

## Fonti
- Allegato `/work/inputs/requisiti.pdf`: "la priorita ha i valori bassa, media e alta".
- Allegato `/work/inputs/dati.csv`: intestazione `titolo,priorita`, righe `Comprare il latte,bassa` e `Preparare la demo,alta`.
- Allegato `/work/inputs/immagine-1.png`: un quadrato verde di pochi pixel, nessuno schema leggibile (vedi D4).
- `api/src/CtbProva.Api/Program.cs`: modello `Todo(Id, Title, Done)` senza priorità, store in memoria.
- `api/tests/CtbProva.Api.Tests/TodoApiTests.cs`, `api/README.md`, `web/src/todos.js`.
- `CLAUDE.md` del meta-repo: un cambio al contratto dell'API va riportato in `web/src/todos.js` e nei test di entrambi.
- `features/T-9dfe1d36/decisions.md`: nessun conflitto (riguarda l'agente `backend-dev`, da usare nell'execute).

## Rischio
Livello: giallo
- Costi: bassi, nessuna dipendenza nuova né infrastruttura.
- Complessità: bassa per l'export; media perché serve un campo nuovo sul modello che oggi non esiste.
- Sicurezza: export senza autenticazione come il resto dell'API; il CSV aperto in Excel è esposto a formula injection (titoli che iniziano con `=`, `+`, `-`, `@`), vedi D6.
- Accoppiamento: cambia il contratto di `Todo` (nuovo campo nel JSON) e di `POST /api/todos`, che il web usa.

## Domande aperte
- [ ] D1: Il modello `Todo` non ha una priorità: va aggiunto un campo `Priority` (impostabile in creazione) oppure l'export deve ricavarla in altro modo? — fonti: `requisiti.pdf` e `dati.csv` (colonna `priorita`) vs `api/src/CtbProva.Api/Program.cs` (`Todo(Id, Title, Done)`)
- [ ] D2: Se si aggiunge la priorità, quale valore ha di default una cosa da fare creata senza priorità (es. `media`), o la priorità diventa obbligatoria con 400? — fonti: `requisiti.pdf` vs contratto attuale di `POST /api/todos` usato da `web/src/todos.js`
- [ ] D3: Il CSV deve avere solo le colonne `titolo,priorita` di `dati.csv`, o anche `id` e `fatto`? E vanno esportate anche le cose già fatte? — fonti: `dati.csv` vs modello `Todo` con `Id` e `Done`
- [ ] D4: `immagine-1.png` è un quadrato verde senza schema leggibile: potete allegare di nuovo lo schema, o si procede senza? — fonti: richiesta del thread vs contenuto di `immagine-1.png`
- [ ] D5: Il web deve offrire la scelta della priorità e/o un link "Esporta CSV", o la modifica resta solo nell'API? — fonti: richiesta del thread (solo endpoint) vs `CLAUDE.md` del meta-repo (cambio di contratto riportato in `web/src/todos.js`)
- [ ] D6: Va neutralizzata la formula injection nei titoli (prefisso `'` per valori che iniziano con `=`, `+`, `-`, `@`), alterando però il titolo esportato? — fonti: formato `dati.csv` vs sicurezza dell'export
- [ ] D7: Il CSV va servito come download (`Content-Disposition: attachment; filename=todos.csv`) o mostrato inline? — fonti: richiesta del thread (non specifica)
