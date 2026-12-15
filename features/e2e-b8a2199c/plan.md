# e2e-b8a2199c — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo. `api` e `web` non si toccano (richiesta nel thread).

## Passi
1. Chiudere D1 (testo della riga) prima dell'execute; se non arriva, usare il default proposto in D1 e dichiararlo nell'esito.
2. Sul meta-repo creare il branch `claude/e2e-b8a2199c` da `develop` (`git checkout -b claude/e2e-b8a2199c`).
3. In fondo a `README.md` aggiungere una riga vuota, il titolo `## Prova comandi` e una riga di testo. Nessun'altra riga del README cambia.
4. Verificare con `git diff`: deve comparire solo l'aggiunta nel README; `git status` non deve mostrare `api` né `web` modificati per effetto della feature.
5. Commit locale su `claude/e2e-b8a2199c` con messaggio `[e2e-b8a2199c] README: sezione Prova comandi`, aggiungendo solo `README.md` e `features/e2e-b8a2199c/decisions.md`.
6. Scrivere `/work/out/meta.md` con titolo `# Aggiunge la sezione Prova comandi al README`, le sezioni richieste dal bot e il link a `features/e2e-b8a2199c/spec.md` e `plan.md`. Nessun file `/work/out/<submodule>.md`, perché nessun submodule è toccato.

## Test e2e
Nessuno: la modifica riguarda solo la documentazione del meta-repo; non cambia codice, contratto API/web né configurazione, quindi lo stack compose non serve. Verifica: lettura del file e `git diff`.

## Fonti
- Richiesta nel thread (testo del job di pianificazione): sezione "Prova comandi" con una riga, senza toccare i submodule.
- `CLAUDE.md` del meta-repo: struttura (submodule `api`, `web`), sezione "Stack e test e2e" (lo stack serve per il codice dei servizi, non per la documentazione).
- `README.md` del meta-repo: struttura attuale, nessuna sezione "Prova comandi" presente; in fondo al file c'è la sola sezione di clone.
- `features/T-9dfe1d36/decisions.md` e `plan.md`: nessuna decisione sul README del meta-repo; nessuna contraddizione.
- `.gitmodules`: `api` e `web` su `develop`, non interessati dalla modifica.
- `/work/inputs`: vuota, nessun allegato usato.

## Rischio
Livello: verde
- Costi: una riga di markdown nel README, nessun costo di runtime né di build.
- Complessità: minima; nessuna logica, nessun test eseguibile sul codice.
- Sicurezza: nessun segreto, nessun dato di prova da gestire; il testo non deve contenere credenziali.
- Accoppiamento: nessuno con i submodule. Attenzione: lo stato iniziale del meta-repo mostrava `M api` (puntatore di `api` con modifiche). L'execute deve committare solo `README.md` e i file della feature, senza includere il puntatore di `api`.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga di testo sotto `## Prova comandi`? Default proposto se non arriva risposta: «Sezione di prova: questa riga non richiede comandi.» — fonti: richiesta nel thread vs nessun testo indicato
