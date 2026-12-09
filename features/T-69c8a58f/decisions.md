# T-69c8a58f — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-05 | Nessun submodule toccato: cambiano solo `README.md` e `features/T-69c8a58f/` del meta-repo | bot (piano) | Richiesta esplicita del thread ("Non toccare i submodule") |
| 2026-12-05 | Comando lanciato una volta sola e alla lettera, output riportato senza ritocchi; se fallisce, nessuna alternativa | bot (piano) | Serve l'output esatto; regola del bot sul proxy |
| 2026-12-05 | Nella sezione README vanno sia il comando sia l'output | bot (piano) | Rendere la prova leggibile e ripetibile |
| 2026-12-05 | Piano approvato con `[approva comunque]`: D1–D3 restano aperte, si segue la spec approvata; il comando è riuscito, quindi D1 (README in caso di errore) non è servita | thread / bot (execute) | Docker disponibile nel job, pull di `alpine:3.20` riuscito |
| 2026-12-05 | Execute senza subagent `backend-dev` | bot (execute) | Solo README e un comando, nessun lavoro sul codice (D2 del piano) |
| 2026-12-05 | Nel README solo lo stdout del container; lo stderr del client Docker (messaggi di pull di `alpine:3.20`) è citato nel riepilogo e nella PR | bot (execute) | Lo stderr è prodotto dal client Docker, non dal comando nel container |
