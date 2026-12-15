# e2e-a0572f2c — Piano

## Submodule coinvolti
- Nessuno: la richiesta tocca solo il `README.md` del meta-repo; `api` e `web` non vanno modificati.

## Passi
1. In `README.md` (radice del meta-repo), dopo il blocco di codice del `git clone`, aggiungere la sezione `## Prova comandi` con una sola riga di testo. Il testo esatto dipende dalla domanda D1.
2. Non modificare nessun'altra riga del README e nessun file dei submodule.
3. Verificare con `git diff` che nel meta-repo cambino solo `README.md` e i file in `features/e2e-a0572f2c/`, e che `api` e `web` non abbiano modifiche.
4. Aggiornare `features/e2e-a0572f2c/decisions.md` con la decisione sui test e2e e con la risposta a D1.
5. Committare in locale nel meta-repo sul branch `claude/e2e-a0572f2c` con messaggio `[e2e-a0572f2c] ...`, aggiungendo i file per nome (senza `git add -A` né `git commit -a`).
6. Scrivere la descrizione della PR in `/work/out/meta.md`, con titolo `# <titolo>` su una riga, senza `[e2e-a0572f2c]`. Non ci sono submodule da descrivere, quindi non serve `/work/out/<nome>.md`.

## Test e2e
Nessuno: la modifica riguarda solo la documentazione del meta-repo (un'aggiunta al README), nessun codice e nessun contratto dell'API cambia. Lo stack del `CLAUDE.md` serve a testare l'API e il codice; qui non c'è nulla da verificare con e2e. L'execute verifica il diff come da passo 3.

## Fonti
- Richiesta nel thread Teams: sezione "Prova comandi" nel README del meta-repo, una riga di testo, nessun submodule da toccare (repo `.` → `develop`, `api` → `develop`, `web` → `develop`).
- `CLAUDE.md` del meta-repo: struttura (submodule `api` e `web`), sezione "Comandi", sezione "Stack e test e2e" (usata per scegliere `Nessuno`).
- `README.md` del meta-repo: punto di inserimento (dopo il blocco `git clone`) e stile della sezione.
- `.gitmodules`: conferma i due submodule `api` e `web`, non toccati.
- `features/_template/plan.md` e `features/T-9dfe1d36/decisions.md`: struttura dei file della feature.
- Allegati in `/work/inputs`: nessuno.

## Rischio
Livello: verde
- Costi: una riga di testo in un README, nessun costo di build o di test.
- Complessità: nulla; nessun codice, nessuna dipendenza, nessuna configurazione.
- Sicurezza: nessun segreto, nessun dato, nessun cambio di permessi o di rete.
- Accoppiamento: nessuno con i submodule; la modifica non cambia il comportamento di `api` o `web`.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga sotto `## Prova comandi`? La richiesta non lo specifica. Proposta di default: "Questa riga serve a verificare il flusso di piano ed esecuzione." — fonti: richiesta del thread vs spec.md
