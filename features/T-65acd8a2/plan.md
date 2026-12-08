# T-65acd8a2 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Nel `README.md` del meta-repo aggiungere in fondo, dopo il blocco `git clone`, la sezione `## Prova branch di partenza` seguita da una riga di testo (testo da confermare, vedi D1).
2. Verificare con `git diff` che cambi solo `README.md` e che i puntatori di `api` e `web` non siano nello staging.
3. Committare nel meta-repo solo `README.md` con messaggio `[T-65acd8a2] Sezione "Prova branch di partenza" nel README`.
4. Scrivere `/work/out/meta.md` con la descrizione della PR del meta-repo (nessuna PR sui submodule).

## Test e2e
Nessuno: il progetto non descrive lo stack (il `CLAUDE.md` non ha la sezione "Stack e test e2e"), e la modifica è solo documentazione.

## Fonti
- Richiesta nel thread Teams della feature T-65acd8a2.
- `README.md` del meta-repo.
- `CLAUDE.md` del meta-repo (struttura, comandi; nessuna sezione "Stack e test e2e").
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: nessuna; niente codice né test da cambiare.
- Sicurezza: nessun impatto.
- Accoppiamento: nessuno; i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga della sezione? Proposta in mancanza di indicazioni: «Sezione aggiunta per verificare che il bot parta dal branch `e2e-base` del meta-repo invece che da `develop`.» — fonti: richiesta nel thread (testo non specificato) vs criterio di accettazione "una riga di testo"
