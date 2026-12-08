# T-ccac11e9 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | La sezione "Prova Docker nel job" va in fondo a `README.md`, con comando e output in blocchi di codice | bot (piano) | La richiesta non indica la posizione; in fondo non altera il testo esistente |
| 2026-12-08 | Nel README e nel riepilogo va solo l'output reale del comando; se il comando fallisce, il README non si modifica | bot (piano) | La richiesta chiede l'output esatto: un valore previsto sarebbe falso |
| 2026-12-08 | Nessun test e2e e nessun subagent `backend-dev` | bot (piano) | Nessuna modifica al codice |
| 2026-12-08 | Nel README c'è solo lo stdout del comando; i messaggi del pull dell'immagine (stderr) restano fuori | bot (execute) | L'output del comando `echo \| rev` è lo stdout; il pull compare solo al primo avvio |
