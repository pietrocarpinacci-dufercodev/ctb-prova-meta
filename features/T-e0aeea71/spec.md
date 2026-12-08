# T-e0aeea71 — Priorità delle cose da fare

## Richiesta
Dal thread Teams della feature T-e0aeea71 (link non disponibile nel job): aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato, e filtro dell'elenco per priorità.
- Web: priorità mostrata accanto a ogni todo con un colore diverso per valore, e un menu per sceglierla quando si crea un todo.
- Default e ordine dell'elenco, inizialmente indecisi, sono stati fissati nel thread accettando le proposte del piano (D1–D7 in `plan.md`).

## Criteri di accettazione
- Il servizio API SHALL includere il campo `priority` in ogni todo restituito da `GET /api/todos`, `GET /api/todos/{id}`, `POST /api/todos`, `POST /api/todos/{id}/done` e `PUT /api/todos/{id}/priority`.
- Il servizio API SHALL accettare per `priority` solo i valori `bassa`, `media` e `alta`.
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, il servizio API SHALL salvare il todo con quella priorità e rispondere 201.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, il servizio API SHALL salvare il todo con priorità `media`.
- IF `POST /api/todos` riceve un `priority` non ammesso THEN il servizio API SHALL rispondere 400 con un errore di validazione sul campo `priority` e non creare il todo.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con `{ "priority": "<valore>" }` valido, il servizio API SHALL aggiornare solo la priorità del todo e rispondere 200 con il todo aggiornato.
- IF `PUT /api/todos/{id}/priority` riceve un id inesistente THEN il servizio API SHALL rispondere 404.
- IF `PUT /api/todos/{id}/priority` riceve un valore mancante o non ammesso THEN il servizio API SHALL rispondere 400 e lasciare il todo invariato.
- WHEN un client chiama `GET /api/todos?priority=<valore>` con un valore ammesso, il servizio API SHALL restituire solo i todo con quella priorità.
- IF `GET /api/todos` riceve un parametro `priority` non ammesso THEN il servizio API SHALL rispondere 400.
- WHEN `GET /api/todos` è chiamato senza parametro `priority`, il servizio API SHALL restituire tutti i todo.
- Il servizio API SHALL mantenere l'ordine attuale dell'elenco, per id crescente.
- La pagina web SHALL mostrare accanto a ogni todo, fatti compresi, la sua priorità come testo, colorata in verde per `bassa`, ambra per `media` e rosso per `alta`.
- La pagina web SHALL offrire nel form di creazione un menu con etichetta e le tre priorità, preselezionato su `media`.
- WHEN l'utente invia il form di creazione, la pagina web SHALL inviare all'API la priorità scelta nel menu.
- La pagina web SHALL mantenere l'ordine attuale dell'elenco: prima le cose da fare, poi per id.
- Il README dell'API SHALL documentare il campo `priority`, l'endpoint `PUT /api/todos/{id}/priority` e il filtro `?priority=`.
