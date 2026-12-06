# T-b7fc6b17 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` del meta-repo, dopo il blocco `git clone`, una sezione `## <nome deciso in D1>`.
2. Sotto il titolo, aggiungere una sola riga di prova (testo da D2).
3. Verificare con `git diff` che cambi solo `README.md` e che il testo esistente sia intatto; nessun test da eseguire (solo documentazione).
4. Committare `[T-b7fc6b17] Sezione di prova nel README` e scrivere la descrizione della PR in `/work/out/meta.md`.

## Fonti
- Richiesta del thread Teams (messaggio del job plan).
- `README.md` del meta-repo (struttura attuale: titolo, descrizione, elenco submodule, blocco `git clone`).
- `CLAUDE.md` del meta-repo.
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: trascurabili, una modifica di poche righe a un file di documentazione.
- Complessità: minima, nessun codice né test toccati.
- Sicurezza: nessun impatto; nessun segreto o configurazione coinvolti.
- Accoppiamento: nessuno, i submodule `api` e `web` non cambiano.

## Domande aperte
- [ ] D1: Qual è il nome della sezione "deciso in questo thread"? Il messaggio arrivato al job non lo riporta e non ci sono allegati — fonti: richiesta del thread vs contenuto disponibile al job
- [ ] D2: Quale testo deve avere la "riga di prova"? In assenza di indicazioni propongo "Riga di prova aggiunta dalla feature T-b7fc6b17." — fonti: richiesta del thread
