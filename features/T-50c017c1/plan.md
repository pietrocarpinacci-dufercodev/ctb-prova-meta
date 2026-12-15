# T-50c017c1 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` del meta-repo, dopo il blocco `git clone`, una sezione `## <nome deciso nel thread>` (D1).
2. Sotto il titolo, scrivere una sola riga di prova (testo come da D2).
3. Verificare che il resto del `README.md` sia invariato (`git diff README.md` mostra solo righe aggiunte).
4. Committare nel meta-repo solo `README.md` e i file della feature, con messaggio `[T-50c017c1] Sezione di prova nel README`.

## Test e2e
Nessuno: la modifica tocca solo la documentazione del meta-repo, non l'API né il web né lo stack.

## Fonti
- Richiesta nel thread Teams (messaggio del job plan).
- `README.md` del meta-repo (struttura attuale: titolo, descrizione, blocco `git clone`, nessuna sezione `##`).
- `CLAUDE.md` del meta-repo (struttura, sezione "Stack e test e2e").
- Nessun allegato in `/work/inputs`.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: minima, nessun codice.
- Sicurezza: nessun impatto, nessun segreto coinvolto.
- Accoppiamento: nessuno, i submodule e il contratto dell'API non cambiano.

## Domande aperte
- [ ] D1: Qual è il nome della sezione "deciso in questo thread"? Il nome non compare nel messaggio del job né negli allegati, quindi non posso riportarlo — fonti: richiesta nel thread vs messaggio del job e `/work/inputs` (vuota)
- [ ] D2: Quale testo deve avere la riga di prova? In mancanza di indicazioni propongo `Riga di prova.` — fonti: richiesta nel thread (testo non specificato)
