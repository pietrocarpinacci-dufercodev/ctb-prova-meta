# T-9a9c12d5 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Il test e2e va nel progetto `e2e/` del meta-repo (`e2e/ApiTests.cs`), riusando `GetWhenReady` | bot (piano) | È il progetto e2e indicato dal CLAUDE.md (sezione "Stack e test e2e") |
| 2026-12-15 | Lo stack si avvia con `--build` così l'immagine `api` include il nuovo endpoint | bot (piano) | Senza build il compose può usare l'immagine `dufercodevteam/ctb-prova-api:latest` senza l'endpoint |
