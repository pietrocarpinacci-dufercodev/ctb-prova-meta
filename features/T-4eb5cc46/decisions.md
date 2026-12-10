# T-4eb5cc46 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-06 | La sezione va in fondo a `README.md`, come titolo `##`, dopo il blocco `git clone` | Claude (piano) | Non altera il contenuto esistente e segue lo stile Markdown del file |
| 2026-12-06 | Nessun submodule coinvolto, nessun test da eseguire | Claude (piano) | La richiesta esclude i submodule e la modifica è solo documentale |
| 2026-12-06 | D1 non ha avuto risposta e il piano è stato approvato con `[approva comunque]`: si usa il testo predefinito della spec | Claude (execute) | Attenersi alla spec approvata |
| 2026-12-06 | Modifica fatta senza il subagent `backend-dev` | Claude (execute) | È una modifica solo documentale, non un lavoro sul codice |
| 2026-12-06 | La sezione contiene anche la riga `followup 1`, come paragrafo separato dopo la riga esistente; superato il vincolo "una sola riga" della spec | Thread (followup) | Richiesta esplicita nel thread; il paragrafo separato evita che Markdown unisca le due righe |
| 2026-12-06 | La sezione contiene anche la riga `followup 2`, come paragrafo separato dopo `followup 1` | Thread (followup) | Richiesta esplicita nel thread; stesso formato della riga `followup 1` |
| 2026-12-06 | La sezione contiene anche la riga `dopo pulisci`, come paragrafo separato dopo `followup 2`; il testo è inserito alla lettera, senza alcuna operazione di pulizia | Thread (followup) | Richiesta esplicita nel thread; stesso formato delle righe precedenti |
