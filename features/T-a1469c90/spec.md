# T-a1469c90 — Priorità delle cose da fare

## Richiesta
Il team ha chiesto nel thread Teams della feature T-a1469c90 (link non disponibile nel job) di aggiungere una priorità ai todo:
- API: campo `priority` con valori bassa, media e alta, impostabile in creazione, modificabile con un endpoint dedicato, e filtro dell'elenco per priorità;
- web: priorità mostrata accanto a ogni todo con un colore diverso per valore e un menu per sceglierla quando si crea un todo.

Nel thread non sono stati decisi la priorità di default né l'ordine dell'elenco (vedi Domande aperte D1 e D2 in `plan.md`).

Proposta del piano, da confermare nel thread: nel contratto JSON i valori sono `low`, `medium`, `high` (D3); nella pagina web le etichette sono "bassa", "media", "alta".

## Criteri di accettazione
- Ogni todo restituito dall'API SHALL avere il campo `priority` con uno dei valori `low`, `medium`, `high`.
- WHEN `POST /api/todos` riceve `priority` valido, l'API SHALL creare il todo con quella priorità.
- WHEN `POST /api/todos` riceve un corpo senza `priority` o con `priority` null, l'API SHALL creare il todo con la priorità di default (D1, proposta `medium`).
- IF `POST /api/todos` riceve `priority` con un valore non ammesso THEN l'API SHALL rispondere 400 con un ValidationProblem sulla chiave `priority` e SHALL NOT creare il todo.
- WHEN l'endpoint dedicato (D4, proposta `PUT /api/todos/{id}/priority` con corpo `{ "priority": "high" }`) riceve una priorità valida per un todo esistente, l'API SHALL aggiornarne la priorità e rispondere 200 con il todo aggiornato.
- IF l'endpoint dedicato riceve un id inesistente THEN l'API SHALL rispondere 404.
- IF l'endpoint dedicato riceve una priorità mancante o non ammessa THEN l'API SHALL rispondere 400 con un ValidationProblem sulla chiave `priority`.
- WHEN `GET /api/todos?priority=<valore>` riceve un valore ammesso, l'API SHALL restituire solo i todo con quella priorità.
- WHEN `GET /api/todos` è chiamato senza `priority`, l'API SHALL restituire tutti i todo come oggi.
- IF `GET /api/todos?priority=<valore>` riceve un valore non ammesso THEN l'API SHALL rispondere 400.
- L'elenco SHALL rispettare l'ordine deciso in D2 (proposta: invariato, cioè API per id e web con prima le cose da fare e poi per id).
- WHILE la pagina web mostra l'elenco, la pagina SHALL mostrare accanto a ogni todo l'etichetta testuale della priorità ("bassa", "media", "alta") con un colore diverso per ciascun valore.
- La pagina web SHALL NOT affidare l'informazione al solo colore: l'etichetta testuale resta sempre visibile (accessibilità).
- Il form di creazione SHALL avere un menu (`<select>` con etichetta accessibile) con le tre priorità, preselezionato sul default di D1.
- WHEN l'utente crea un todo, la pagina web SHALL inviare all'API la priorità scelta nel menu.
- `api/README.md` SHALL documentare il campo `priority`, il parametro di filtro e l'endpoint dedicato.
- `dotnet test api` e `npm test --prefix web` SHALL passare con test nuovi per creazione con e senza priorità, valore non ammesso, endpoint dedicato (200, 400, 404), filtro (valido, non ammesso), e lato web per l'invio della priorità e la mappa delle etichette.
