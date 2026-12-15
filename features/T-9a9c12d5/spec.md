# T-9a9c12d5 — Endpoint `GET /api/reverse/{testo}` con test e2e

## Richiesta
Dal thread Teams della feature T-9a9c12d5: "Aggiungi all'API di prova l'endpoint `GET /api/reverse/{testo}` che restituisce il testo rovesciato, con un test e2e nel progetto `e2e` che lo chiama sullo stack avviato. Nell'esecuzione avvia lo stack, esegui i test e2e e riporta nel riepilogo finale la risposta di `GET /api/reverse/bi6h3ete5vb6` ottenuta dallo stack."

## Criteri di accettazione
- WHEN un client chiama `GET /api/reverse/{testo}`, l'API SHALL rispondere 200 con il testo rovesciato come corpo `text/plain` (proposta, vedi D1 nel piano).
- WHEN un client chiama `GET /api/reverse/bi6h3ete5vb6`, l'API SHALL rispondere con `6bv5ete3h6ib`.
- WHEN il testo contiene caratteri fuori dal piano base Unicode (coppie surrogate, es. emoji) o caratteri combinati, l'API SHALL rovesciarlo per elementi di testo (`StringInfo`) senza produrre surrogate spezzati (proposta, vedi D2).
- WHEN il testo arriva codificato nell'URL (es. `ciao%20mondo`), l'API SHALL rovesciare il testo decodificato (`odnom oaic`).
- WHEN si esegue `dotnet test api`, i test di integrazione dell'API SHALL coprire il caso ASCII e il caso con coppie surrogate e passare.
- WHILE lo stack `e2e` è avviato con `docker compose -f compose.yaml --profile e2e up -d --build --wait`, il test e2e in `e2e/` SHALL chiamare `GET /api/reverse/bi6h3ete5vb6` su `E2E_BASE_URL` e verificare stato 200 e corpo `6bv5ete3h6ib`.
- WHERE l'endpoint è presente, `api/README.md` SHALL elencarlo nella tabella degli endpoint.
- WHEN l'execute termina, il riepilogo finale SHALL riportare la risposta di `GET /api/reverse/bi6h3ete5vb6` ottenuta dallo stack avviato.
