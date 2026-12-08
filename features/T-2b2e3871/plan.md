# T-2b2e3871 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Sul branch `claude/T-2b2e3871` del meta-repo, aggiungere in fondo a `README.md` una riga vuota, l'intestazione `## Prova cartella persistente`, una riga vuota e la riga di testo concordata (D1).
2. Committare solo `README.md` (e `features/T-2b2e3871/decisions.md` se aggiornato) con messaggio `[T-2b2e3871] Sezione "Prova cartella persistente" nel README`, senza `git add -A`: il puntatore di `api` risulta modificato nel working tree e non va incluso.
3. Scrivere `/work/out/meta.md` con la descrizione della PR; nessuna descrizione per i submodule, che non vengono toccati.

## Test e2e
Nessuno: la modifica è solo documentazione del meta-repo e non tocca API, web, compose né progetto `e2e`.

## Fonti
- Richiesta nel thread Teams della feature.
- `README.md` del meta-repo (struttura attuale: titolo, descrizione, blocco `git clone`).
- `CLAUDE.md` del meta-repo (struttura, sezione "Stack e test e2e").
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: nessuno, una modifica di poche righe a un file Markdown.
- Complessità: minima, nessun codice né build coinvolti.
- Sicurezza: nessun impatto, nessun segreto né configurazione.
- Accoppiamento: nessuno, i submodule e il contratto API/web non cambiano.

## Domande aperte
- [ ] D1: Quale riga di testo va nella sezione "Prova cartella persistente"? La richiesta non la specifica; proposta: "Sezione di prova per verificare la cartella persistente del bot." — fonti: richiesta del thread ("una riga di testo") vs `spec.md` (testo non definito)
