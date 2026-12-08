# T-bb82e884 — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. In `README.md` del meta-repo aggiungere in fondo una sezione `## <nome deciso nel thread>` (vedi D1).
2. Sotto il titolo della sezione aggiungere una sola riga di prova, con il testo indicato nel thread o, in mancanza, `Riga di prova per T-bb82e884.` (vedi D2).
3. Non toccare il resto del README, `CLAUDE.md` né i submodule `api` e `web`.
4. Commit nel meta-repo: `[T-bb82e884] Sezione di prova nel README`.

## Test e2e
Nessuno: la modifica tocca solo la documentazione del meta-repo, non l'API né il web.

## Fonti
- Richiesta nel thread Teams della feature T-bb82e884.
- `README.md` del meta-repo (stato attuale: titolo, descrizione dei submodule, comando di clone).
- `CLAUDE.md` del meta-repo (struttura, sezione "Stack e test e2e").
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: nessuno, solo una modifica di testo.
- Complessità: minima, due righe in un file Markdown.
- Sicurezza: nessun impatto, nessun segreto né configurazione coinvolti.
- Accoppiamento: nessuno, i submodule e il contratto API restano invariati.

## Domande aperte
- [ ] D1: Qual è il nome della sezione deciso nel thread? Nel messaggio del job non è riportato e non c'è traccia in allegati o file del repo. — fonti: richiesta del thread vs messaggio del job e `/work/inputs` (vuoto)
- [ ] D2: Che testo deve avere la riga di prova? Va bene `Riga di prova per T-bb82e884.`? — fonti: richiesta del thread ("una riga di prova") vs nessun testo specificato
