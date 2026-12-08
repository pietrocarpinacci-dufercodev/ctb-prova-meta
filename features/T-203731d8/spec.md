# T-203731d8 — Endpoint `GET /api/reverse/{testo}` con test e2e

## Richiesta
Dal thread Teams della feature T-203731d8: «Aggiungi all'API di prova l'endpoint `GET /api/reverse/{testo}` che restituisce il testo rovesciato, con un test e2e nel progetto `e2e` che lo chiama sullo stack avviato. Nell'esecuzione avvia lo stack, esegui i test e2e e riporta nel riepilogo finale la risposta di `GET /api/reverse/tbfs6mimsam7` ottenuta dallo stack.»

## Criteri di accettazione
- WHEN un client chiama `GET /api/reverse/{testo}`, l'API SHALL rispondere 200 con il testo rovesciato nel corpo (formato del corpo: vedi D1 in `plan.md`; proposta: `text/plain`, corpo uguale al solo testo rovesciato).
- WHEN un client chiama `GET /api/reverse/tbfs6mimsam7`, l'API SHALL restituire `7masmim6sfbt`.
- WHEN il testo contiene caratteri fuori dal BMP o combinati (es. emoji, lettere accentate composte), l'API SHALL rovesciarli per grafemi senza spezzare le coppie surrogate (vedi D2).
- WHEN un client chiama `GET /api/reverse/` senza testo, l'API SHALL rispondere 404 (la route non corrisponde).
- WHERE il progetto `e2e` è eseguito con `E2E_BASE_URL` che punta allo stack avviato, il test e2e SHALL chiamare `GET /api/reverse/tbfs6mimsam7` e verificare 200 e corpo `7masmim6sfbt`.
- WHEN si esegue `dotnet test api`, i test unitari dell'API SHALL coprire il nuovo endpoint e passare.
- WHEN l'execute termina, il riepilogo finale SHALL riportare la risposta di `GET /api/reverse/tbfs6mimsam7` ottenuta dallo stack avviato con il compose.
- Il README dell'API (`api/README.md`) SHALL elencare il nuovo endpoint nella tabella degli endpoint.
