# T-7d1d2fa1 — Sezione di prova nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Link al thread: non disponibile nel job.

## Criteri di accettazione
- WHEN l'execute termina, il `README.md` del meta-repo SHALL contenere la sezione `## Prova valutazione piani` con una riga di testo.
- WHEN la sezione viene aggiunta, il sistema SHALL lasciare invariate le righe già presenti nel `README.md`.
- WHILE la domanda D1 di `plan.md` è aperta, l'execute SHALL usare il testo provvisorio del piano e dichiararlo nell'esito.
- WHEN l'execute termina, i submodule `api` e `web` SHALL restare invariati: nessun commit nel submodule e nessun cambio di puntatore nel meta-repo.
- WHEN l'execute committa, il meta-repo SHALL includere solo `README.md` e `features/T-7d1d2fa1/decisions.md`.
- IF il lavoro richiede modifiche a `api/`, `web/` o `CLAUDE.md` THEN l'execute SHALL non farle, SHALL chiedere la domanda nell'esito e SHALL suggerire `[piano]`.
- WHEN l'execute termina, la descrizione PR in `/work/out/meta.md` SHALL indicare che nessun test e2e è stato eseguito, con il motivo.
