# T-64ab438e — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo (D1).

## Passi
1. Aggiungere in fondo al `README.md` del meta-repo una riga vuota, il titolo `## Prova` e la riga `Sezione di prova per la verifica end-to-end di claude-teams-bridge.` (D2).
2. Verificare con `git diff` che cambino solo le righe aggiunte; nessun build o test da eseguire perché la modifica è solo documentale.
3. Commit `[T-64ab438e] Sezione Prova nel README` sul branch `claude/T-64ab438e` del meta-repo.

## Fonti
- Richiesta e risposte nel thread Teams della feature.
- `README.md` (meta-repo): non ha ancora una sezione «Prova».
- `CLAUDE.md` del meta-repo (struttura e branch base `develop`).
- `features/*/decisions.md`: nessuna decisione sui README.
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: nulli, una riga di documentazione.
- Complessità: minima, nessun codice.
- Sicurezza: nessun impatto, nessun segreto né dato sensibile.
- Accoppiamento: nessuno, non tocca submodule né contratti tra `api` e `web`.

## Domande aperte
- [x] D1: Quale README va modificato: quello del meta-repo (`README.md`, proposta), `api/README.md` o `web/README.md`? — risposta: il `README.md` del meta-repo
- [x] D2: Quale testo deve avere la riga della sezione «Prova»? — risposta: `Sezione di prova per la verifica end-to-end di claude-teams-bridge.`
