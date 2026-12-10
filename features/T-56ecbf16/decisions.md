# T-56ecbf16 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-06 | Il README riporta solo l'output reale del comando, mai un valore calcolato a mano o simulato | bot (piano) | La richiesta chiede "l'output esatto del comando" |
| 2026-12-06 | Nessuna modifica ai submodule né ai loro puntatori | thread | Richiesta esplicita "Non toccare i submodule" |
| 2026-12-06 | Piano approvato con `[approva comunque]`: D1 e D2 restano aperte, si segue la spec approvata | thread | Approvazione con domande aperte |
| 2026-12-06 | `docker run` riuscito (exit 0, stdout `09g6qsaimimb`): D1 non si applica, sezione aggiunta al README con l'output reale | bot (execute) | Demone Docker disponibile nel job, `alpine:3.20` scaricata dalla cache |
| 2026-12-06 | Modifica al README fatta senza delegare a `backend-dev` (D2) | bot (execute) | Il CLAUDE.md prevede la delega per il lavoro sul codice; qui si tocca solo documentazione del meta-repo |
