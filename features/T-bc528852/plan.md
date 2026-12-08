# T-bc528852 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. In `README.md` del meta-repo, dopo il blocco `git clone` (riga 12), aggiungere una riga vuota, il titolo `## <nome deciso in D1>` e sotto una sola riga di prova con il testo deciso in D2.
2. Verificare con `git diff` che cambi solo `README.md` (più i file di `features/T-bc528852/`) e che le righe esistenti siano intatte.
3. Commit nel meta-repo: `[T-bc528852] Sezione di prova nel README`, aggiungendo solo `README.md` e `features/T-bc528852/`.
4. Aggiornare `features/T-bc528852/decisions.md` con nome della sezione e testo della riga.

## Test e2e
Nessuno: cambia solo la documentazione del meta-repo, nessun codice di `api` o `web` né dello stack compose.

## Fonti
- Messaggio del job plan (richiesta del thread).
- `README.md` del meta-repo (struttura attuale, righe 1-12).
- `CLAUDE.md` del meta-repo (struttura, sezione "Stack e test e2e").
- `features/*/decisions.md`: nessuna decisione sul README.
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: nessuno, una modifica di poche righe in un file Markdown.
- Complessità: minima.
- Sicurezza: nessun impatto, nessun segreto né codice eseguibile.
- Accoppiamento: nessuno, i submodule non sono toccati.

## Domande aperte
- [ ] D1: Qual è il nome della sezione "deciso in questo thread"? Il messaggio del job non lo riporta e non ci sono allegati né decisioni che lo fissino. — fonti: richiesta del thread vs messaggio del job / `features/T-bc528852/` (assente)
- [ ] D2: Quale testo deve avere la "riga di prova" (per esempio `Riga di prova.`)? — fonti: richiesta del thread (testo non specificato)
