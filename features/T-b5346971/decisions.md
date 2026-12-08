# T-b5346971 — Decisioni

| Data | Decisione | Chi | Motivo |
| --- | --- | --- | --- |
| 2026-12-08 | Proposta: risposta `text/plain` con `Results.Text` (in attesa di conferma, D1) | bot (plan) | "Restituisce il testo rovesciato" letto alla lettera; gli altri endpoint usano JSON ma descrivono entità |
| 2026-12-08 | Proposta: rovesciamento per text element (`StringInfo`), non per `char` | bot (plan) | Stesso costo di codice e corretto su emoji e accenti combinati |
| 2026-12-08 | Proposta: `web` non cambia (D2) | bot (plan) | Endpoint nuovo e non usato dalla pagina: il contratto di `/api/todos` resta invariato |
| 2026-12-08 | Lo stack si avvia con `--build` nell'execute | bot (plan) | `compose.yaml` ha `image:` + `build:`: senza `--build` compose usa l'immagine già presente, che non ha l'endpoint |
| 2026-12-08 | Execute con `[approva comunque]`: applicate le proposte della spec, cioè risposta `text/plain` (D1) e `web` non toccato (D2) | bot (execute) | Domande aperte non risolte: vale la spec approvata |
| 2026-12-08 | Il test e2e `Reverse_returns_reversed_text` è committato in `e2e/ApiTests.cs` del meta-repo, insieme al puntatore di `api` (D3) | bot (execute) | Il test e2e è richiesto dalla spec e il progetto `e2e` sta solo nel meta-repo; nessun altro puntatore toccato |
