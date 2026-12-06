# T-c1546d07 — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` alla radice del meta-repo. `api/` e `web/` non vengono toccati.

## Passi
1. Confermare il testo della riga (D1) e la posizione della sezione (D2) nel thread.
2. Aggiungere a `README.md` (meta-repo) una sezione `## Prova valutazione piani` con una sola riga di testo, nel punto confermato in D2.
3. Non modificare le altre sezioni del README e non toccare `api/` né `web/`.
4. Verificare a mano: rileggere il README, controllare che la sezione compaia una volta sola e che il diff contenga solo quella riga e il titolo.
5. Nell'execute scrivere `/work/out/meta.md` con le sezioni richieste dal bot. Non serve `/work/out/<submodule>.md`, perché nessun submodule è toccato.

## Fonti
- `CLAUDE.md` del meta-repo (struttura: il meta-repo ha solo `api` e `web` come submodule; nessuna regola sul README)
- `README.md` alla radice del meta-repo (struttura attuale: titolo, intro, blocco di clone)
- `features/T-9dfe1d36/decisions.md` e `spec.md` (convenzioni delle altre feature; nessuna decisione in conflitto)
- `features/_template/plan.md`, `spec.md`, `decisions.md` (struttura dei file della feature)
- Regole del bot D45 (job plan)
- Nessun allegato in `/work/inputs`: la cartella risulta vuota, quindi nessun allegato è stato usato.

## Rischio
Livello: verde
- Costi: una riga di markdown, nessun costo di build o runtime.
- Complessità: minima, nessun codice.
- Sicurezza: la riga non deve contenere segreti; il testo va confermato prima dell'execute.
- Accoppiamento: nessuno con i submodule; il README è letto da chi clona il meta-repo.

## Domande aperte
- [ ] D1: Qual è il testo esatto della riga da scrivere sotto "Prova valutazione piani"? La richiesta dice solo "una riga di testo" senza indicarla. — fonti: richiesta nel thread vs nessun testo fornito
- [ ] D2: Dove va collocata la sezione nel README (in fondo, oppure dopo l'intro prima del blocco di clone)? Il livello del titolo (`##`) è una scelta del piano, da confermare. — fonti: `README.md` attuale (intro, blocco di clone) vs richiesta che non indica la posizione
