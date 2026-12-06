# T-91cb1cd4 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. Sul branch `claude/T-91cb1cd4` del meta-repo, aggiungere in fondo a `README.md` (dopo il blocco `git clone`) la sezione `## Prova branch di partenza` con una sola riga di testo (testo secondo la risposta a D1).
2. Committare solo `README.md` con `git add README.md` e messaggio `[T-91cb1cd4] Sezione "Prova branch di partenza" nel README`; non aggiungere il puntatore di `api`, che nel working tree risulta già modificato (`M api`) ma non fa parte della feature.
3. Verifica: `git diff --stat` del commit mostra solo `README.md`; nessun build/test da eseguire (solo documentazione).
4. Scrivere `/work/out/meta.md` con la descrizione della PR del meta-repo; nessuna descrizione di submodule.

## Fonti
- Richiesta nel thread Teams (messaggio del job plan).
- `README.md` del meta-repo.
- `CLAUDE.md` del meta-repo (struttura e branch base).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: minima, nessun codice.
- Sicurezza: nessun impatto.
- Accoppiamento: nessuno; unica attenzione è non committare il puntatore di `api` già modificato nel working tree.

## Domande aperte
- [ ] D1: Quale testo va nella riga della sezione? Proposta se non indicato: "Questa sezione verifica che il bot parta dal branch `e2e-base` del meta-repo invece che da `develop`." — fonti: richiesta nel thread ("una riga di testo", contenuto non specificato) vs `README.md` (riga 8: branch base `develop` in tutti e tre i repo)
