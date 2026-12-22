# T-75c0cfab — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-22 | Il Dockerfile va nella radice del meta-repo con nome `Dockerfile` | bot (piano) | La richiesta dice "al meta-repo" senza percorso; la radice è libera e `compose.yaml` non la usa |
| 2026-12-22 | Stampa con `CMD ["echo", "ciao"]`, non con `RUN` | bot (piano) | La verifica richiesta è l'output di `docker run` |
| 2026-12-22 | Nessun `.dockerignore` né servizio nel `compose.yaml` | bot (piano) | Non richiesti; il Dockerfile non copia file dal contesto |
