# T-9a9c12d5 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-15 | Il test e2e va nel progetto `e2e/` del meta-repo (`e2e/ApiTests.cs`), riusando `GetWhenReady` | bot (piano) | È il progetto e2e indicato dal CLAUDE.md (sezione "Stack e test e2e") |
| 2026-12-15 | Lo stack si avvia con `--build` così l'immagine `api` include il nuovo endpoint | bot (piano) | Senza build il compose può usare l'immagine `dufercodevteam/ctb-prova-api:latest` senza l'endpoint |
| 2026-12-15 | Con `[approva comunque]` D1–D3 restano aperte: applicate le proposte della spec approvata (corpo `text/plain`, rovesciamento per elementi di testo Unicode, `web` non toccato) | bot (execute) | Le regole del bot chiedono di attenersi alla spec approvata |
| 2026-12-15 | La route è un blocco di poche righe (ciclo su `TextElementEnumerator`) invece della riga unica prevista dal piano | bot (execute) | L'enumeratore richiede un ciclo; nessuna classe o servizio nuovo |
| 2026-12-15 | Lavoro sul codice di `api` delegato al subagent `backend-dev`; test e2e, stack e commit nel meta-repo fatti dal bot | bot (execute) | Regola "Agente di sviluppo" del CLAUDE.md |
