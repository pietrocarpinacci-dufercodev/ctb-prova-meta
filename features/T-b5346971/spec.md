# T-b5346971 — Endpoint `GET /api/reverse/{testo}` con test e2e

## Richiesta
Dal thread Teams della feature T-b5346971: aggiungere all'API di prova l'endpoint `GET /api/reverse/{testo}` che restituisce il testo rovesciato, con un test e2e nel progetto `e2e` che lo chiama sullo stack avviato. Nell'esecuzione: avviare lo stack, eseguire i test e2e e riportare nel riepilogo finale la risposta di `GET /api/reverse/ljuasdztv5w8` ottenuta dallo stack.

## Criteri di accettazione
- WHEN un client chiama `GET /api/reverse/{testo}`, l'API SHALL rispondere 200 con il testo rovesciato come corpo `text/plain` (formato da confermare in D1).
- WHEN un client chiama `GET /api/reverse/ljuasdztv5w8`, l'API SHALL rispondere `8w5vtzdsaujl`.
- WHEN il testo contiene caratteri composti o fuori dal piano base (accenti combinati, emoji), l'API SHALL rovesciarlo per caratteri visibili (text element) senza spezzare le coppie surrogate.
- WHEN il testo nel percorso è codificato in URL (es. `%20`), l'API SHALL rovesciare il testo decodificato.
- WHEN si esegue `dotnet test api`, la suite SHALL contenere un test di integrazione dell'endpoint e passare.
- WHILE lo stack e2e è avviato, `dotnet test e2e` con `E2E_BASE_URL` SHALL eseguire un test che chiama `GET /api/reverse/ljuasdztv5w8` e verifica `8w5vtzdsaujl`, insieme al test di health esistente.
- WHEN l'execute termina, il riepilogo SHALL riportare la risposta reale di `GET /api/reverse/ljuasdztv5w8` ottenuta dallo stack avviato.
- WHERE l'endpoint esiste, `api/README.md` SHALL elencarlo nella tabella degli endpoint.
