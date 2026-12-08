# T-203731d8 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Nell'execute lo stack si avvia con `--build` | bot (plan) | `api` nel compose ha anche `image:`: senza ricostruzione il test e2e girerebbe su un'immagine senza il nuovo endpoint |
