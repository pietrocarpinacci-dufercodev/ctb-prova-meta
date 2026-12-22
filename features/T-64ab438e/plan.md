# T-64ab438e — Piano

## Submodule coinvolti
Nessuno con la proposta attuale (README del meta-repo). Se la risposta a D1 indica un altro README:
- api: sezione `## Prova` in `api/README.md`;
- web: sezione `## Prova` in `web/README.md`.

## Passi
1. Aggiungere in fondo al `README.md` scelto (proposta: `README.md` del meta-repo) una riga vuota, il titolo `## Prova` e una riga di testo (testo da D2; in mancanza di risposta: `Sezione di prova per la verifica end-to-end di claude-teams-bridge.`).
2. Verificare con `git diff` che cambino solo le righe aggiunte; nessun build o test da eseguire perché la modifica è solo documentale.
3. Commit `[T-64ab438e] Sezione Prova nel README` sul branch `claude/T-64ab438e` del repo toccato (e, se è un submodule, puntatore nel meta-repo).

## Fonti
- Richiesta nel thread Teams della feature.
- `README.md` (meta-repo), `api/README.md`, `web/README.md`: nessuno ha già una sezione «Prova».
- `CLAUDE.md` del meta-repo (struttura e branch base `develop`).
- `features/*/decisions.md`: nessuna decisione sui README.
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: nulli, una riga di documentazione.
- Complessità: minima, nessun codice.
- Sicurezza: nessun impatto, nessun segreto né dato sensibile.
- Accoppiamento: nessuno, non tocca contratti tra `api` e `web`.

## Domande aperte
- [ ] D1: Quale README va modificato: quello del meta-repo (`README.md`, proposta), `api/README.md` o `web/README.md`? — fonti: richiesta del thread («al README») vs tre README presenti nel repo
- [ ] D2: Quale testo deve avere la riga della sezione «Prova»? Se non specificato si usa `Sezione di prova per la verifica end-to-end di claude-teams-bridge.` — fonti: richiesta del thread («una riga di testo») vs testo non indicato
