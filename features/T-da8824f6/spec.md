# T-da8824f6 — Priorità delle cose da fare

## Richiesta
Dal thread Teams della feature T-da8824f6 (link al thread non disponibile nel job):

> Vorrei aggiungere una priorità ai todo: nell'API un campo "priority" con valori bassa, media e alta, impostabile in creazione e modificabile con un endpoint dedicato, e la possibilità di filtrare l'elenco per priorità; nel web la priorità accanto a ogni todo con un colore diverso e un menu per sceglierla quando si crea un todo. Non abbiamo deciso quale debba essere la priorità di default né l'ordine dell'elenco.

Il thread ha accettato tutte le proposte del piano (D1–D7 in `plan.md`): valori, default, forma dell'endpoint, ordine dell'elenco e colori qui sotto sono decisi.

## Criteri di accettazione

### API (`api`)
- Il sistema SHALL includere in ogni cosa da fare restituita dall'API il campo `priority` con uno dei valori `low`, `medium`, `high` (D3: in JSON valori inglesi, etichette italiane bassa/media/alta solo nel web).
- WHEN un client crea una cosa da fare con `POST /api/todos` e un `priority` valido, il sistema SHALL salvarla con quella priorità e restituirla nella risposta 201.
- WHEN un client crea una cosa da fare senza `priority`, il sistema SHALL assegnarle la priorità di default `medium` (D1).
- IF `POST /api/todos` riceve un `priority` diverso da `low`, `medium`, `high` THEN il sistema SHALL rispondere 400 senza creare la cosa da fare.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con `{ "priority": "<valore valido>" }`, il sistema SHALL aggiornare la priorità e restituire 200 con la cosa da fare aggiornata (D4), senza cambiare titolo e stato `done`.
- IF `PUT /api/todos/{id}/priority` riceve un valore assente o non valido THEN il sistema SHALL rispondere 400 e lasciare invariata la cosa da fare.
- IF `PUT /api/todos/{id}/priority` riguarda un id inesistente THEN il sistema SHALL rispondere 404.
- WHEN un client chiama `GET /api/todos?priority=<valore valido>`, il sistema SHALL restituire solo le cose da fare con quella priorità.
- WHEN un client chiama `GET /api/todos` senza `priority`, il sistema SHALL restituire tutte le cose da fare, come oggi.
- IF `GET /api/todos` riceve un `priority` non valido THEN il sistema SHALL rispondere 400.
- Il sistema SHALL mantenere l'ordine attuale dell'elenco dell'API, per id crescente (D2).
- Il sistema SHALL documentare in `api/README.md` il campo `priority`, il filtro e il nuovo endpoint.

### Web (`web`)
- Il sistema SHALL mostrare accanto a ogni cosa da fare la sua priorità come testo (bassa, media, alta) con un colore diverso per ciascun valore: grigio-verde per bassa, ambra per media, rosso per alta (D6: il testo resta visibile, non solo il colore).
- Il sistema SHALL offrire nel form di creazione un menu (`<select>` con etichetta accessibile) con le tre priorità, preselezionato sul default `media` (D1).
- WHEN l'utente crea una cosa da fare, il sistema SHALL inviare all'API la priorità scelta nel menu.
- IF `addTodo` riceve una priorità non valida THEN il sistema SHALL rifiutarla senza chiamare l'API.
- Il sistema SHALL mantenere l'ordine attuale dell'elenco nel web: prima le cose da fare, poi per id (D2).
- Il sistema SHALL esporre in `web/src/todos.js` la funzione `setPriority(id, priority)` che chiama `PUT /api/todos/{id}/priority`, senza UI di modifica né filtro per priorità nella pagina (D5).
