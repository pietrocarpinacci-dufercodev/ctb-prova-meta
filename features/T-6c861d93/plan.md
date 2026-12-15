# T-6c861d93 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. In `README.md`, dopo il blocco `git clone`, aggiungere `## Prove automatiche` con due righe: il canale di prova riceve messaggi del programma `ctb-e2e` (nome tra apici inversi, come da richiesta del thread; il riferimento al canale resta da confermare in D1). Aggiungere una riga che dica che le PR delle prove restano aperte (numero totale di righe da confermare in D2).
2. Verificare che il diff tocchi solo `README.md` e `features/T-6c861d93/`.
3. Scrivere `/work/out/meta.md` come descrizione della PR.

## Test e2e
Nessuno: modifica solo documentale, nessun cambio di codice, API o stack.

## Fonti
- `README.md` e `CLAUDE.md` del meta-repo.
- Ricerca di `ctb-e2e` nel repo: nessun riscontro, quindi non esiste una definizione del programma o del canale.

## Rischio
Livello: verde
- Costi: trascurabili, due righe di documentazione.
- Complessità: nessuna.
- Sicurezza: nessun segreto coinvolto.
- Accoppiamento: nessuno, submodule non toccati.

## Domande aperte
- [ ] D1: Quale canale Teams è il "canale di prova" e cos'è esattamente ctb-e2e? Nel repo non ci sono riferimenti: va indicato il nome del canale o basta la formula generica? — fonti: richiesta del thread vs README/CLAUDE.md (nessuna definizione)
- [ ] D2: La riga sulle PR delle prove che restano aperte è una terza riga, quindi la sezione passa a tre righe, o le due righe vanno riscritte per contenere anche questa informazione? — fonti: prima richiesta del thread ("sezione di due righe") vs ultima richiesta del thread ("aggiungi una riga")
