# T-09a8da49 — Priorità dei todo

## Richiesta
Dal thread Teams della feature T-09a8da49 (link non disponibile nel job): aggiungere una priorità ai todo.
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato, e filtro dell'elenco per priorità.
- Web: la priorità accanto a ogni todo con un colore diverso per valore e un menu per sceglierla quando si crea un todo.
- Default e ordine dell'elenco, inizialmente non decisi, sono stati fissati nel thread accettando le proposte del piano (D1–D6 in `plan.md`).
- Niente test e2e: non vanno aggiunti e lo stack non va avviato.

## Criteri di accettazione
- Il campo `priority` di ogni todo restituito dall'API SHALL valere uno fra `low`, `medium`, `high`.
- WHEN un client crea un todo con `POST /api/todos` e un `priority` valido, l'API SHALL salvare e restituire il todo con quella priorità.
- WHEN un client crea un todo con `POST /api/todos` senza `priority`, l'API SHALL assegnare la priorità `medium`.
- IF `POST /api/todos` riceve un `priority` non valido THEN l'API SHALL rispondere 400 con un problema di validazione sul campo `priority`, senza creare il todo.
- WHEN un client chiama `PUT /api/todos/{id}/priority` con body `{ "priority": "<valore valido>" }` su un todo esistente, l'API SHALL aggiornare la priorità e rispondere 200 con il todo aggiornato, lasciando invariati titolo e stato.
- IF `PUT /api/todos/{id}/priority` riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF `PUT /api/todos/{id}/priority` riceve una priorità mancante o non valida THEN l'API SHALL rispondere 400 senza modificare il todo.
- WHEN un client chiama `GET /api/todos?priority=<valore valido>`, l'API SHALL restituire solo i todo con quella priorità, ordinati per id.
- WHEN un client chiama `GET /api/todos` senza filtro, l'API SHALL restituire tutti i todo ordinati per id.
- IF `GET /api/todos` riceve un `priority` non valido THEN l'API SHALL rispondere 400.
- Il web SHALL mostrare accanto a ogni todo l'etichetta testuale della sua priorità (bassa, media, alta), con un colore diverso per ciascuno dei tre valori.
- Il form di creazione del web SHALL avere un menu con le priorità bassa, media e alta, preselezionato su media.
- WHEN l'utente crea un todo dal web, il web SHALL inviare all'API il valore (`low`, `medium`, `high`) scelto nel menu.
- Il web SHALL ordinare l'elenco mettendo prima i todo non fatti, poi per priorità da alta a bassa, poi per id.
- `api/README.md` SHALL documentare il campo `priority`, il filtro e l'endpoint `PUT /api/todos/{id}/priority`.
