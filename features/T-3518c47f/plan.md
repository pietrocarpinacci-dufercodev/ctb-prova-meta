# T-3518c47f — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. In `README.md` (meta-repo) aggiungere in fondo, dopo il blocco `git clone`, la sezione `## Prova cartella persistente` seguita da una riga vuota e da una sola riga di testo (testo da D1; proposta: "Sezione di prova per verificare la cartella persistente del bot.").
2. Verificare con `git diff README.md` che cambino solo le righe aggiunte e che `git status` non mostri modifiche nuove ai puntatori di `api` e `web` (il puntatore di `api` risulta già modificato nella working copy di partenza: non va aggiunto al commit).
3. Committare solo `README.md` e i file di `features/T-3518c47f/` con messaggio `[T-3518c47f] Sezione "Prova cartella persistente" nel README`.
4. Scrivere `/work/out/meta.md` con la descrizione della PR del meta-repo (nessuna PR sui submodule).

Nota: la modifica è solo documentazione, non codice; la delega a `backend-dev` prevista dal `CLAUDE.md` per il lavoro sul codice non è necessaria. Se l'execute la usa comunque, va bene.

## Test e2e
Nessuno: la modifica tocca solo il `README.md` del meta-repo e non cambia API, web né stack del compose.

## Fonti
- Richiesta nel thread Teams della feature T-3518c47f.
- `README.md` del meta-repo (struttura attuale).
- `CLAUDE.md` del meta-repo (sezioni "Agente di sviluppo" e "Stack e test e2e").
- `features/T-9dfe1d36/decisions.md` (nessun conflitto).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: minima, un solo file del meta-repo.
- Sicurezza: nessun impatto, nessun segreto né configurazione.
- Accoppiamento: nessuno, i submodule e il contratto API restano invariati.

## Domande aperte
- [ ] D1: Quale testo esatto va nella riga della sezione "Prova cartella persistente"? Se non indicato, si usa "Sezione di prova per verificare la cartella persistente del bot." — fonti: richiesta nel thread ("una riga di testo", senza contenuto) vs spec.md (criterio sul testo concordato)
