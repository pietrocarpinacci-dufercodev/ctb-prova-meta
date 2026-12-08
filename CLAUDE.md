# ctb-prova — meta-repo

Progetto di prova per la verifica end-to-end di claude-teams-bridge: un elenco di cose da fare con API .NET e pagina web statica. Nessun cliente reale.

Le regole operative del bot Teams arrivano dal runner (D45): qui solo le regole del progetto, valide anche per chi lavora in locale.

## Struttura

| Submodule | Percorso | Ruolo | Branch base |
| --- | --- | --- | --- |
| ctb-prova-api | api | Web API .NET 10 (cose da fare in memoria) | develop |
| ctb-prova-web | web | pagina HTML/JS statica che usa l'API | develop |

Il web chiama l'API su `http://localhost:5000` (endpoint `/api/todos`, `/api/todos/{id}`, `/api/todos/{id}/done`, `/api/health`; vedi `api/README.md`). Un cambio al contratto dell'API va riportato anche in `web/src/todos.js` e nei test di entrambi.

## Comandi

- API: `dotnet test api` (build e test).
- Web: `npm test --prefix web` (runner integrato di Node, nessuna dipendenza da installare).

## Agente di sviluppo

Negli execute e followup usa in modo proattivo il subagent `backend-dev` (`.claude/agents/backend-dev.md`, tool Agent con `subagent_type: backend-dev`) per ogni lavoro sul codice, dopo l'approvazione di plan, spec e decisions. Nei job plan non si usa. Le regole del bot prevalgono: se non è possibile delegare, si lavora senza agente e lo si scrive nell'esito.

## Stack e test e2e

- Compose: `compose.yaml` (radice del meta-repo), profilo `e2e` (avvia solo quello che serve agli e2e).
- Servizi del progetto (con `image:` e `build:`, così si costruiscono se cambiano e si scaricano se no): `api` da `api/` (Dockerfile nella radice del submodule `ctb-prova-api`).
- Pronto quando: `docker compose -f compose.yaml --profile e2e up -d --wait` termina senza errori (`postgres` ha un healthcheck; l'immagine di `api` non ha `curl` né `wget`, quindi senza healthcheck: il test e2e aspetta `GET /api/health` fino a un minuto).
- Test e2e: `dotnet test e2e`, con l'indirizzo dello stack in `E2E_BASE_URL` (nei job è `http://<demone del job>:8080`, mai `localhost`). Durata attesa: 5 minuti.
- Servizi esterni: finti nel compose (`mailpit` per la posta), mai chiavi vere né servizi esterni veri.
- Dati: solo dati di prova nel repo; l'API tiene i dati in memoria e non c'è nessun seed.
- Nessun segreto nel compose né in questo file: la password di `postgres` (`prova-solo-test`) è un valore di prova. Mcr e Docker Hub sono già ammessi nei job Docker (D78), nessun dominio in più.
