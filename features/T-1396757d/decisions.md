# T-1396757d — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Nessun test e2e | bot (piano) | Cambia solo il README del meta-repo, lo stack non è coinvolto |
| 2026-12-08 | Se `docker run` fallisce, il README non viene modificato e il riepilogo riporta l'errore reale | bot (piano) | Evitare un output inventato nel README |
| 2026-12-08 | Nessuna delega a `backend-dev` | bot (piano) | Nessun lavoro sul codice, solo documentazione |
| 2026-12-08 | Nel README va solo lo stdout del comando (`97j8rqojiv1e`), senza i messaggi di pull di `alpine:3.20` su stderr | bot (execute) | Il pull avviene solo al primo avvio e non fa parte dell'output del comando |
