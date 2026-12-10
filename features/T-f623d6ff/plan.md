# T-f623d6ff — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo; `api` e `web` non si toccano.

## Passi
1. Aprire `README.md` (meta-repo) e aggiungere in fondo una sezione `## Prova chiusura thread` con la sola riga `Thread chiuso e riaperto da ctb-e2e.`, separata dal contenuto esistente da una riga vuota. Il punto di inserimento è quello indicato da D1 (default: in fondo).
2. Nell'execute non modificare nessun submodule; verificare con `git status` che il diff del meta-repo contenga solo `README.md` e `features/T-f623d6ff/`.
3. Nell'execute aggiornare `features/T-f623d6ff/decisions.md` con la decisione sul punto di inserimento (D1).
4. Nessun test automatico previsto: il repo non ha test per il README. Verifica manuale: rileggere la sezione e controllare che la riga sia esatta, con il punto finale.
5. Nell'execute scrivere `/work/out/meta.md` con le sezioni richieste dal bot. Nessun `/work/out/<submodule>.md`, perché nessun submodule è toccato.

## Fonti
- Messaggio del job e richiesta nel thread (testo della sezione e vincolo "non toccare i submodule")
- `README.md` del meta-repo (contenuto attuale, struttura delle sezioni: solo titolo e testo, nessuna sezione `##` ancora presente)
- `CLAUDE.md` del meta-repo (struttura e comandi; nessuna regola che vieti la modifica al README)
- `features/_template/plan.md`, `features/_template/spec.md`, `features/T-9dfe1d36/decisions.md` (formato dei file della feature)
- Nessun allegato in `/work/inputs` usato

## Rischio
Livello: verde
- Costi: una riga di markdown in un file, nessun costo di runtime.
- Complessità: minima; nessun codice, nessun test.
- Sicurezza: nessuna: il testo è fisso e non contiene dati sensibili.
- Accoppiamento: nessuno con submodule o con altre feature; il README è letto solo come documentazione.

## Domande aperte
- [ ] D1: Dove inserire la sezione "Prova chiusura thread" nel README: in fondo al file (default proposto) oppure dopo l'introduzione, prima del blocco `git clone`? — fonti: richiesta del thread (nessuna posizione indicata) vs struttura attuale di `README.md`
