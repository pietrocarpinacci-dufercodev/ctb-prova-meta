# T-7d1d2fa1 — Piano

## Submodule coinvolti
- Nessuno: la modifica va solo nel meta-repo (`README.md`). `api/` e `web/` non si toccano.

## Passi
1. Aprire `README.md` del meta-repo e aggiungere in fondo la sezione `## Prova valutazione piani` con una sola riga di testo. La richiesta non dice dove inserirla: scelgo la fine del file. Testo provvisorio, finché D1 non è risolta: "Riga di prova per la valutazione dei piani del bot: non descrive il progetto."
2. Non modificare altre righe del README, né `CLAUDE.md`, `api/`, `web/`, né scrivere in `docs/superpowers/`.
3. Aggiornare `features/T-7d1d2fa1/decisions.md` con il testo scelto e con l'eventuale risposta a D1.
4. Verifica a mano, perché il README non ha test: rileggere il markdown (una sola sezione nuova, nessuna riga rotta); `git status` nel meta-repo mostra solo `README.md` e `features/T-7d1d2fa1/decisions.md`; i puntatori di `api` e `web` sono invariati.
5. Commit locale nel meta-repo sul branch `claude/T-7d1d2fa1` con `git add README.md features/T-7d1d2fa1/decisions.md` (niente `git add -A`), messaggio `[T-7d1d2fa1] Sezione di prova nel README`.

## Test e2e
Nessuno: la modifica tocca solo `README.md` del meta-repo (documentazione). Nessun codice, nessun servizio del compose e nessun submodule cambiano, quindi gli e2e non hanno nulla da verificare.

## Fonti
- Richiesta nel thread Teams (job plan di T-7d1d2fa1).
- `README.md` del meta-repo: struttura attuale, nessuna sezione di prova.
- `CLAUDE.md` del meta-repo, sezioni "Struttura" e "Stack e test e2e": scelta degli e2e.
- `features/T-9dfe1d36/*`: esempio di formato di piano, spec e decisioni.
- `/work/inputs`: nessun allegato presente nel job.

## Rischio
Livello: verde
- Costi: una riga di markdown; nessun costo di build o di runtime.
- Complessità: nulla, aggiunta in fondo al file.
- Sicurezza: nessun dato, segreto o permesso coinvolto.
- Accoppiamento: nessuno con submodule o codice. Il README descrive la struttura del repo: va aggiornato se la struttura cambia.

## Domande aperte
- [ ] D1: Qual è il testo definitivo della riga sotto "Prova valutazione piani"? Il thread chiede solo "una riga di testo" — fonti: richiesta vs richiesta (testo non indicato)
