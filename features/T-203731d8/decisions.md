# T-203731d8 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Nell'execute lo stack si avvia con `--build` | bot (plan) | `api` nel compose ha anche `image:`: senza ricostruzione il test e2e girerebbe su un'immagine senza il nuovo endpoint |
| 2026-12-08 | Risposta in `text/plain` con il solo testo rovesciato (D1, proposta del piano) | bot (execute) | Piano approvato con `[approva comunque]`: si applica la proposta della spec |
| 2026-12-08 | Rovesciamento per grafemi con `StringInfo` (D2, proposta del piano) | bot (execute) | Emoji e accenti composti restano integri |
| 2026-12-08 | Nessun cambio a `web/` (D3, proposta del piano) | bot (execute) | La pagina non usa l'endpoint; il contratto esistente non cambia |
| 2026-12-08 | Codice dell'API delegato al subagent `backend-dev`; test e2e scritto direttamente | bot (execute) | Regola di delega del `CLAUDE.md`; il test e2e è nel meta-repo |
