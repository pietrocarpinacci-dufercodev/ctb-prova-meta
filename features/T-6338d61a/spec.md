# T-6338d61a — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-6338d61a: aggiungere una priorità ai todo. Nell'API un campo `priority` con valori bassa, media e alta, impostabile in creazione e modificabile con un endpoint dedicato, e la possibilità di filtrare l'elenco per priorità. Nel web la priorità accanto a ogni todo, con un colore diverso per valore, e un menu per sceglierla quando si crea un todo. Non sono stati decisi la priorità di default né l'ordine dell'elenco (vedi domande aperte D1 e D2 in `plan.md`). Non servono test e2e.

## Criteri di accettazione
I valori `bassa|media|alta` e il percorso dell'endpoint di modifica valgono finché D3 e D4 di `plan.md` non sono risolte.

- L'API SHALL restituire in ogni todo (elenco, dettaglio, creazione, done) il campo `priority` con uno dei valori `bassa`, `media`, `alta`.
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, l'API SHALL salvare e restituire quella priorità.
- WHEN un client crea un todo senza `priority`, l'API SHALL assegnare la priorità di default decisa in D1.
- IF `POST /api/todos` riceve un `priority` diverso da `bassa`, `media`, `alta` THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority` e non creare il todo.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con `{ "priority": "<valore valido>" }`, l'API SHALL aggiornare la priorità del todo e restituire 200 con il todo aggiornato.
- IF l'endpoint di modifica della priorità riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF l'endpoint di modifica della priorità riceve un valore assente o non valido THEN l'API SHALL rispondere 400 e lasciare invariato il todo.
- WHEN un client chiama `GET /api/todos?priority=<valore valido>`, l'API SHALL restituire solo i todo con quella priorità.
- IF `GET /api/todos` riceve un `priority` non valido THEN l'API SHALL rispondere 400.
- WHEN un client chiama `GET /api/todos` senza filtro, l'API SHALL restituire tutti i todo nell'ordine deciso in D2.
- Il web SHALL mostrare accanto al titolo di ogni todo la sua priorità come testo, con un colore diverso per `bassa`, `media` e `alta`.
- Il web SHALL offrire nel form di creazione un menu (`<select>` con etichetta accessibile) con le tre priorità, preselezionato sul default di D1, e SHALL inviare la priorità scelta in `POST /api/todos`.
- WHERE il web ordina l'elenco, il web SHALL applicare l'ordine deciso in D2.
