# T-48aced07 — Piano

## Submodule coinvolti
- Nessuno: la richiesta tocca solo il `README.md` della radice del meta-repo; `api` e `web` restano invariati.

## Passi
1. Chiudere la domanda D1 nel thread (testo della riga da inserire) prima dell'approvazione.
2. Aggiungere in fondo a `README.md` la sezione `## Prova valutazione piani` con la riga di testo approvata, lasciando invariato il resto del file.
3. Nell'execute: verificare con `git diff --stat` che il diff contenga solo `README.md` e che `api` e `web` non abbiano modifiche proprie.
4. Committare nel meta-repo solo `README.md` (`git add README.md`, mai `git add -A`) con messaggio `[T-48aced07] Sezione di prova nel README`.
5. Aggiornare `features/T-48aced07/decisions.md` con la decisione sulla posizione e sul testo della riga.
6. Scrivere la descrizione della PR in `/work/out/meta.md`. Non ci sono submodule da descrivere, quindi nessun file `/work/out/<nome>.md`.

## Test e2e
Nessuno: la modifica riguarda solo un file Markdown del meta-repo; lo stack Docker del progetto (profilo `e2e`) non è coinvolto e nessun test descritto dal `CLAUDE.md` copre il README.

## Fonti
- Thread Teams: richiesta di aggiungere la sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule.
- `features/T-48aced07/spec.md` (questo piano, criteri di accettazione).
- `README.md` della radice: contenuto attuale (titolo, elenco dei submodule, blocco di clone).
- `CLAUDE.md` del meta-repo: sezioni "Struttura" e "Stack e test e2e" (per la scelta dei test e2e).
- `features/T-9dfe1d36/decisions.md`: formato della tabella delle decisioni.
- Allegati in `/work/inputs`: nessuno presente, nessun allegato usato.

## Rischio
Livello: verde
- Costi: una riga di Markdown in un file, nessuna dipendenza, nessun build o deploy.
- Complessità: nulla; un solo file del meta-repo.
- Sicurezza: nessun dato sensibile, nessun segreto, nessun cambio a compose, codice o configurazione.
- Accoppiamento: nessuno con i submodule; il README non è letto da altri componenti.

## Domande aperte
- [ ] D1: Qual è il testo della riga da inserire sotto `## Prova valutazione piani`? La richiesta dice solo "una riga di testo" senza il contenuto. Proposta del bot: "Sezione di prova per la valutazione dei piani del bot (T-48aced07)." — fonti: richiesta del thread vs requisito ambiguo (testo non specificato)
