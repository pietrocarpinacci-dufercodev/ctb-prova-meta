# T-73b8db5d — Piano

## Submodule coinvolti
- nessuno: la modifica tocca solo `README.md` del meta-repo; i submodule `api/` e `web/` restano invariati.

## Passi
1. In `README.md` del meta-repo, dopo la sezione esistente (in fondo al file), aggiungere il titolo `## Prova valutazione piani` seguito da una riga di testo.
2. Quando D1 è risolta, sostituire il segnaposto con il testo indicato nel thread.
3. Verificare che la sezione compaia una sola volta e che `api/` e `web/` non risultino modificati.

## Fonti
- Richiesta nel thread Teams (job plan T-73b8db5d): sezione "Prova valutazione piani", una riga di testo, nessuna modifica ai submodule.
- `README.md` del meta-repo: struttura attuale, lingua italiana, nessuna sezione con questo titolo.
- `CLAUDE.md` del meta-repo: nessuna regola sul README; regole di struttura e comandi non coinvolte.
- `features/T-9dfe1d36/decisions.md`: nessun conflitto con questa richiesta.
- Allegati di `/work/inputs`: nessuno.

## Rischio
Livello: verde
- Costi: nulli, una sezione di testo in un file esistente.
- Complessità: minima, nessun codice.
- Sicurezza: nessuna; nessun segreto né input esterno coinvolto.
- Accoppiamento: nullo con submodule e con il codice.

## Domande aperte
- [ ] D1: Qual è il testo della riga da inserire sotto `## Prova valutazione piani`? — fonti: richiesta nel thread vs README.md (il thread non indica il contenuto)
