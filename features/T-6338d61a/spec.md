# T-6338d61a — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-6338d61a: aggiungere una priorità ai todo. Nell'API un campo `priority` con valori bassa, media e alta, impostabile in creazione e modificabile con un endpoint dedicato, e la possibilità di filtrare l'elenco per priorità. Nel web la priorità accanto a ogni todo, con un colore diverso per valore, e un menu per sceglierla quando si crea un todo. Non servono test e2e. Nel thread sono state accettate le proposte del piano per default, ordine, valori, endpoint e ambito del web (D1–D5 in `plan.md`).

## Criteri di accettazione
- L'API SHALL restituire in ogni todo (elenco, dettaglio, creazione, done, modifica della priorità) il campo `priority` con uno dei valori `bassa`, `media`, `alta`.
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, l'API SHALL salvare e restituire quella priorità.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, l'API SHALL assegnare la priorità `media`.
- IF `POST /api/todos` riceve un `priority` diverso da `bassa`, `media`, `alta` THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority` e non creare il todo.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con `{ "priority": "<valore valido>" }`, l'API SHALL aggiornare la priorità del todo e rispondere 200 con il todo aggiornato.
- IF `PUT /api/todos/{id}/priority` riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF `PUT /api/todos/{id}/priority` riceve un valore assente o non valido THEN l'API SHALL rispondere 400 e lasciare invariato il todo.
- WHEN un client chiama `GET /api/todos?priority=<valore valido>`, l'API SHALL restituire solo i todo con quella priorità, in ordine di id.
- IF `GET /api/todos` riceve un `priority` non valido THEN l'API SHALL rispondere 400.
- WHEN un client chiama `GET /api/todos` senza filtro, l'API SHALL restituire tutti i todo in ordine di id.
- Il web SHALL mostrare accanto al titolo di ogni todo la sua priorità come testo, con un colore diverso per `bassa`, `media` e `alta`.
- Il web SHALL offrire nel form di creazione un menu (`<select>` con etichetta accessibile) con le tre priorità, preselezionato su `media`, e SHALL inviare la priorità scelta in `POST /api/todos`.
- Il web SHALL ordinare l'elenco mettendo prima i todo non fatti, poi per priorità decrescente (`alta`, `media`, `bassa`), poi per id.
