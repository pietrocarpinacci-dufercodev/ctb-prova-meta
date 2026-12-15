# T-76f22d1a — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-76f22d1a: aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato; elenco filtrabile per priorità.
- Web: priorità mostrata accanto a ogni todo con un colore diverso per valore; menu per sceglierla quando si crea un todo.
- Nessun test e2e: non vanno aggiunti e lo stack non va avviato.
- Risposte alle domande del piano (thread): accettate le proposte; dove non c'era proposta, la scelta più semplice (vedi `decisions.md`).

## Criteri di accettazione
- Il `Todo` restituito dall'API SHALL contenere il campo `priority`, con uno dei valori `low`, `medium`, `high` (bassa, media, alta).
- IF un valore di `priority` differisce da `low`, `medium`, `high` anche solo per maiuscole o spazi THEN l'API SHALL considerarlo non ammesso.
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, l'API SHALL salvare e restituire il todo con quella priorità.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, l'API SHALL assegnare `medium`.
- IF `POST /api/todos` riceve un `priority` non ammesso THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority`, senza creare il todo.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con body `{ "priority": "<valore>" }` su un todo esistente e un valore ammesso, l'API SHALL aggiornare la priorità e restituire il todo aggiornato con 200.
- IF `PUT /api/todos/{id}/priority` riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF `PUT /api/todos/{id}/priority` riceve un valore non ammesso o mancante THEN l'API SHALL rispondere 400 senza modificare il todo.
- WHEN un client chiama `GET /api/todos?priority=<valore>` con un valore ammesso, l'API SHALL restituire solo i todo con quella priorità.
- WHEN un client chiama `GET /api/todos` senza `priority`, l'API SHALL restituire tutti i todo, come oggi.
- IF `GET /api/todos` riceve un `priority` non ammesso THEN l'API SHALL rispondere 400.
- L'API SHALL mantenere l'ordine attuale dell'elenco (per id) e il web SHALL mantenere l'ordine attuale (prima i non fatti, poi per id).
- La pagina web SHALL mostrare accanto al titolo di ogni todo un'etichetta in italiano (Bassa, Media, Alta) con un colore diverso per ciascuno dei tre valori.
- La pagina web SHALL offrire nel form di creazione un `<select>` con etichetta e le tre priorità, con Media preselezionata.
- WHEN l'utente crea un todo dal web, la pagina SHALL inviare all'API la priorità scelta nel menu.
- `api/README.md` SHALL documentare il campo `priority`, il filtro e l'endpoint `PUT /api/todos/{id}/priority`.
