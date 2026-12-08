# T-e0aeea71 — Priorità delle cose da fare

## Richiesta
Dal thread Teams della feature T-e0aeea71 (link non disponibile nel job): aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato, e filtro dell'elenco per priorità.
- Web: priorità mostrata accanto a ogni todo con un colore diverso per valore, e un menu per sceglierla quando si crea un todo.
- Non sono ancora decisi la priorità di default né l'ordine dell'elenco (vedi domande aperte D1 e D2 in `plan.md`).

## Criteri di accettazione
<!-- Valori JSON, default, forma dell'endpoint e ordine dipendono dalle domande aperte di plan.md: qui la proposta del piano. -->
- Il servizio API SHALL includere il campo `priority` in ogni todo restituito da `GET /api/todos`, `GET /api/todos/{id}`, `POST /api/todos` e `POST /api/todos/{id}/done`.
- Il servizio API SHALL accettare per `priority` solo i valori `bassa`, `media` e `alta` (D3).
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, il servizio API SHALL salvare il todo con quella priorità e rispondere 201.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, il servizio API SHALL salvare il todo con la priorità di default (D1).
- IF `POST /api/todos` riceve un `priority` non ammesso THEN il servizio API SHALL rispondere 400 con un errore di validazione sul campo `priority` e non creare il todo.
- WHEN un client chiama l'endpoint dedicato `PUT /api/todos/{id}/priority` con `{ "priority": "<valore>" }` valido, il servizio API SHALL aggiornare solo la priorità del todo e rispondere 200 con il todo aggiornato (D4).
- IF l'endpoint di modifica della priorità riceve un id inesistente THEN il servizio API SHALL rispondere 404.
- IF l'endpoint di modifica della priorità riceve un valore mancante o non ammesso THEN il servizio API SHALL rispondere 400 e lasciare il todo invariato.
- WHEN un client chiama `GET /api/todos?priority=<valore>` con un valore ammesso, il servizio API SHALL restituire solo i todo con quella priorità.
- IF `GET /api/todos` riceve un parametro `priority` non ammesso THEN il servizio API SHALL rispondere 400 (D5).
- WHEN `GET /api/todos` è chiamato senza parametro `priority`, il servizio API SHALL restituire tutti i todo come oggi.
- Il servizio API SHALL ordinare l'elenco come deciso in D2 (proposta: ordine attuale per id, invariato).
- La pagina web SHALL mostrare accanto a ogni todo la sua priorità come testo, con un colore diverso per bassa, media e alta (D7).
- La pagina web SHALL offrire nel form di creazione un menu con le tre priorità, preselezionato sulla priorità di default (D1).
- WHEN l'utente invia il form di creazione, la pagina web SHALL inviare all'API la priorità scelta nel menu.
- La pagina web SHALL ordinare l'elenco come deciso in D2 (proposta: ordine attuale, prima da fare poi per id).
- Il README dell'API SHALL documentare il campo `priority`, l'endpoint di modifica e il filtro.
