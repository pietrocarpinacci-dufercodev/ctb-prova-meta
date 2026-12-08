# T-337f26ed — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | La sezione "Prova chiusura thread" va in fondo al `README.md` del meta-repo, con titolo `##` | bot (piano) | Posizione non specificata nel thread: in fondo è la scelta minima; `##` perché il README usa `#` solo per il titolo |
| 2026-12-08 | Nessun test e2e: la modifica è solo documentazione nel README del meta-repo | bot (piano) | Il `CLAUDE.md` richiede e2e per il codice dei servizi; il README non è coperto da nessun test |
| 2026-12-08 | Nell'execute nessun subagent `backend-dev` e nessuno stack Docker: la modifica non è codice | bot (execute) | Il `CLAUDE.md` delega solo il lavoro sul codice; piano con test e2e `Nessuno` |
| 2026-12-08 | Il submodule `api` (modifica preesistente del puntatore nel working tree) non viene committato né puntato | bot (execute) | Non fa parte della richiesta; il commit tocca solo `README.md` e `decisions.md` |
