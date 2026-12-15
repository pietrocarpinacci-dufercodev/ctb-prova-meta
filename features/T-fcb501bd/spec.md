# T-fcb501bd — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-fcb501bd (link non disponibile nel job): aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione e modificabile con un endpoint dedicato; filtro dell'elenco per priorità.
- Web: priorità mostrata accanto a ogni todo con un colore diverso per valore; menu per sceglierla quando si crea un todo.
- Priorità di default e ordine dell'elenco: inizialmente non decisi, poi risolti nel thread accettando le proposte del piano (D1, D2 in `plan.md`).
- Niente test e2e: non vanno aggiunti e lo stack non va avviato.

## Criteri di accettazione
- Il sistema API SHALL restituire in ogni todo (`GET /api/todos`, `GET /api/todos/{id}`, `POST /api/todos`, `POST /api/todos/{id}/done`) il campo `priority` con uno dei valori ammessi `bassa`, `media`, `alta` (confronto esatto, case-sensitive).
- WHEN un client crea un todo con `priority` valida, l'API SHALL salvare e restituire quella priorità con stato 201.
- WHEN un client crea un todo senza `priority`, l'API SHALL assegnare `media`.
- IF un client crea un todo con `priority` non ammessa THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority` e non creare il todo.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con body `{ "priority": "<valore ammesso>" }` su un todo esistente, l'API SHALL aggiornare la priorità e restituire il todo aggiornato con stato 200.
- IF l'endpoint di modifica riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF l'endpoint di modifica riceve una priorità mancante o non ammessa THEN l'API SHALL rispondere 400 e lasciare il todo invariato.
- WHEN un client chiama `GET /api/todos?priority=<valore ammesso>`, l'API SHALL restituire solo i todo con quella priorità.
- IF `GET /api/todos` riceve un `priority` non ammesso THEN l'API SHALL rispondere 400.
- WHEN un client chiama `GET /api/todos` senza filtro, l'API SHALL restituire tutti i todo ordinati per id.
- Il web SHALL mostrare accanto a ogni todo la sua priorità come testo, con un colore diverso per ciascuno dei tre valori.
- Il web SHALL offrire nel form di creazione un menu con `bassa`, `media`, `alta`, preselezionato su `media`, e SHALL inviare il valore scelto nel `POST /api/todos`.
- Il web SHALL ordinare l'elenco con i todo da fare prima di quelli fatti, poi per priorità alta→media→bassa, poi per id.
- Il web SHALL NOT offrire la modifica della priorità né il filtro per priorità.
- Il README dell'API SHALL documentare il campo `priority`, il filtro e l'endpoint di modifica.
- `dotnet test api` e `npm test --prefix web` SHALL passare, con test nuovi su creazione con e senza priorità, valore non valido, modifica, filtro (API) e invio della priorità e ordinamento (web).
