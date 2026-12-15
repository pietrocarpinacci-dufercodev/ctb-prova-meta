# e2e-9c9772d1 — Piano

## Submodule coinvolti
Nessun submodule coinvolto: la modifica riguarda solo `README.md` del meta-repo. `api/` e `web/` non si toccano.

## Passi
1. Aprire `README.md` alla radice del meta-repo (branch `claude/e2e-9c9772d1`, partenza `develop`).
2. Aggiungere in fondo al file la sezione `## Prova comandi` con una sola riga di testo. Testo e posizione: default proposto "in fondo al file" con testo da D1; il testo finale dipende dalla risposta a D1.
3. Verificare con `git diff` che cambi solo `README.md` (e poi `features/e2e-9c9772d1/decisions.md` nel commit) e che `api` e `web` non risultino modificati.
4. Aggiornare `features/e2e-9c9772d1/decisions.md` con la decisione sulla posizione della sezione e sul testo scelto.
5. Commit nel meta-repo con messaggio `[e2e-9c9772d1] Sezione "Prova comandi" nel README`, solo con i file indicati al passo 3 (niente `git add -A`).
6. Descrizione PR in `/work/out/meta.md` con sezioni: Cosa cambia, File toccati, Build e test (nessun comando di build previsto per una modifica di sola documentazione), Test non eseguiti nel container (nessuno), Decisioni nuove, link a `spec.md` e `plan.md`.

Nota: nessun codice cambia, quindi nessuna modifica a contratti API, a `web/src/todos.js` o ai test.

## Test e2e
Nessuno: la modifica è solo documentazione nel `README.md` del meta-repo; nessun codice, nessun endpoint e nessun contratto tra `api` e `web` cambia, quindi lo stack e2e non aggiunge verifiche utili.

## Fonti
- `CLAUDE.md` del meta-repo: struttura (submodule `api` e `web`), comandi, sezione "Stack e test e2e" usata per decidere la sezione Test e2e.
- `README.md` del meta-repo: contenuto attuale, file da modificare.
- `features/T-9dfe1d36/decisions.md`: nessuna decisione in conflitto con questa feature.
- `features/_template/plan.md`: struttura del piano.
- Richiesta del thread (testo nel messaggio del job).
- Allegati in `/work/inputs`: nessuno trovato nella cartella, quindi nessun allegato usato.

## Rischio
Livello: verde
- Costi: una riga di documentazione; nessun costo di build o di test.
- Complessità: minima, un solo file e una sezione in fondo.
- Sicurezza: nessuna; il testo è documentazione, senza segreti né configurazioni.
- Accoppiamento: nessuno con submodule, API o web; nessuna PR nei submodule.

## Domande aperte
- [ ] D1: Qual è il testo della riga da inserire sotto "Prova comandi" (e va in fondo al README)? Il thread non lo indica; default proposto: "in fondo al README", testo da confermare — fonti: richiesta del thread vs regola "una riga di testo" senza contenuto
