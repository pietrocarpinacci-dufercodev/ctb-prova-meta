# T-76f22d1a — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-76f22d1a: aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato; elenco filtrabile per priorità.
- Web: priorità mostrata accanto a ogni todo con un colore diverso per valore; menu per sceglierla quando si crea un todo.
- Non deciso: priorità di default e ordine dell'elenco (vedi domande aperte in `plan.md`).
- Nessun test e2e: non vanno aggiunti e lo stack non va avviato.

## Criteri di accettazione
- Il `Todo` restituito dall'API SHALL contenere il campo `priority`, con uno dei tre valori ammessi (bassa, media, alta; nome esatto dei valori nel JSON secondo D1).
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, l'API SHALL salvare e restituire il todo con quella priorità.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, l'API SHALL assegnare la priorità di default (secondo D2).
- IF `POST /api/todos` riceve un `priority` non ammesso THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority`, senza creare il todo.
- WHEN un client chiama l'endpoint dedicato di modifica della priorità (forma secondo D3) su un todo esistente con un valore valido, l'API SHALL aggiornare la priorità e restituire il todo aggiornato con 200.
- IF l'endpoint di modifica della priorità riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF l'endpoint di modifica della priorità riceve un valore non ammesso THEN l'API SHALL rispondere 400 senza modificare il todo.
- WHEN un client chiama `GET /api/todos?priority=<valore>` con un valore ammesso, l'API SHALL restituire solo i todo con quella priorità.
- WHEN un client chiama `GET /api/todos` senza `priority`, l'API SHALL restituire tutti i todo, come oggi.
- IF `GET /api/todos` riceve un `priority` non ammesso THEN l'API SHALL rispondere 400.
- La pagina web SHALL mostrare la priorità accanto al titolo di ogni todo, con un colore diverso per ciascuno dei tre valori e un'etichetta testuale (il colore non è l'unica informazione).
- La pagina web SHALL offrire nel form di creazione un menu (`<select>` con etichetta) con le tre priorità, preselezionato sul default (secondo D2).
- WHEN l'utente crea un todo dal web, la pagina SHALL inviare all'API la priorità scelta nel menu.
- L'elenco dell'API e quello del web SHALL seguire l'ordine deciso in D4.
- `api/README.md` SHALL documentare il campo `priority`, il filtro e l'endpoint di modifica.
