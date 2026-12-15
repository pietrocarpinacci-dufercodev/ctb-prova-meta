# T-fcb501bd — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-fcb501bd (link non disponibile nel job): aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione e modificabile con un endpoint dedicato; filtro dell'elenco per priorità.
- Web: priorità mostrata accanto a ogni todo con un colore diverso per valore; menu per sceglierla quando si crea un todo.
- Non ancora decisi: priorità di default e ordine dell'elenco (domande D1, D2 in `plan.md`).
- Niente test e2e: non vanno aggiunti e lo stack non va avviato.

## Criteri di accettazione
Nota: i nomi esatti dei valori JSON (italiano o inglese) dipendono dalla D3 del piano.

- Il sistema API SHALL restituire in ogni todo (`GET /api/todos`, `GET /api/todos/{id}`, `POST /api/todos`, `POST /api/todos/{id}/done`) il campo `priority` con uno dei tre valori ammessi.
- WHEN un client crea un todo con `priority` valida, l'API SHALL salvare e restituire quella priorità con stato 201.
- WHEN un client crea un todo senza `priority`, l'API SHALL assegnare la priorità di default stabilita dalla D1.
- IF un client crea un todo con `priority` non ammessa THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority` e non creare il todo.
- WHEN un client chiama l'endpoint dedicato di modifica della priorità (D4) con un valore ammesso su un todo esistente, l'API SHALL aggiornare la priorità e restituire il todo aggiornato con stato 200.
- IF l'endpoint di modifica riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF l'endpoint di modifica riceve una priorità mancante o non ammessa THEN l'API SHALL rispondere 400 e lasciare il todo invariato.
- WHEN un client chiama `GET /api/todos?priority=<valore ammesso>`, l'API SHALL restituire solo i todo con quella priorità.
- IF `GET /api/todos` riceve un `priority` non ammesso THEN l'API SHALL rispondere 400.
- WHEN un client chiama `GET /api/todos` senza filtro, l'API SHALL restituire tutti i todo nell'ordine stabilito dalla D2.
- Il web SHALL mostrare accanto a ogni todo la sua priorità come testo, con un colore diverso per ciascuno dei tre valori.
- Il web SHALL offrire nel form di creazione un menu con i tre valori, preselezionato sulla priorità di default (D1), e SHALL inviare il valore scelto nel `POST /api/todos`.
- Il web SHALL ordinare l'elenco secondo la D2.
- Il README dell'API SHALL documentare il campo `priority`, il filtro e l'endpoint di modifica.
- `dotnet test api` e `npm test --prefix web` SHALL passare, con test nuovi su creazione con e senza priorità, valore non valido, modifica, filtro (API) e invio della priorità e ordinamento (web).
