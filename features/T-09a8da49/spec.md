# T-09a8da49 — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-09a8da49 (link non disponibile nel job): aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato, e filtro dell'elenco per priorità.
- Web: la priorità accanto a ogni todo con un colore diverso per valore e un menu per sceglierla quando si crea un todo.
- Non ancora decisi: la priorità di default e l'ordine dell'elenco (vedi le domande aperte in `plan.md`).
- Niente test e2e: non vanno aggiunti e lo stack non va avviato.

## Criteri di accettazione
I valori JSON e la forma dell'endpoint dedicato sono le proposte del piano (D3, D4, D5) e si aggiornano con le risposte del thread.

- Il campo `priority` di ogni todo restituito dall'API SHALL valere uno fra `low`, `medium`, `high` (bassa, media, alta).
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, l'API SHALL salvare e restituire il todo con quella priorità.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, l'API SHALL assegnare la priorità di default decisa in D1.
- IF `POST /api/todos` riceve un `priority` non valido THEN l'API SHALL rispondere 400 con un problema di validazione sul campo `priority`, senza creare il todo.
- WHEN un client chiama l'endpoint dedicato alla priorità (D4) su un todo esistente con un valore valido, l'API SHALL aggiornare la priorità e restituire il todo aggiornato con 200, lasciando invariati titolo e stato.
- IF l'endpoint dedicato riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF l'endpoint dedicato riceve una priorità mancante o non valida THEN l'API SHALL rispondere 400 senza modificare il todo.
- WHEN un client chiama `GET /api/todos?priority=<valore valido>`, l'API SHALL restituire solo i todo con quella priorità.
- WHEN un client chiama `GET /api/todos` senza filtro, l'API SHALL restituire tutti i todo, nell'ordine deciso in D2.
- IF `GET /api/todos` riceve un `priority` non valido THEN l'API SHALL comportarsi come deciso in D5.
- Il web SHALL mostrare accanto a ogni todo l'etichetta della sua priorità, con un colore diverso per ciascuno dei tre valori e il testo leggibile (non solo il colore).
- Il form di creazione del web SHALL avere un menu con le tre priorità, preselezionato sul default di D1.
- WHEN l'utente crea un todo dal web, il web SHALL inviare all'API la priorità scelta nel menu.
- Il web SHALL ordinare l'elenco come deciso in D2.
- `api/README.md` SHALL documentare il campo `priority`, il filtro e l'endpoint dedicato.
