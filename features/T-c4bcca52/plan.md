# T-c4bcca52 — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo il `README.md` del meta-repo; `api` e `web` non si toccano.

## Passi
1. Attendere la risposta alle domande D1 e D2 nel thread (o l'approvazione con `[approva comunque]`, che lascia le domande aperte).
2. Nel meta-repo, in `README.md`, aggiungere in fondo al file (o nella posizione indicata da D2) la sezione `## Prova valutazione piani` con una riga di testo in italiano (testo da D1), lasciando invariato il resto del file.
3. Verificare con `git diff` che cambi solo `README.md` e che non compaiano puntatori dei submodule `api` e `web` nel commit.
4. Committare in locale sul branch `claude/T-c4bcca52` con messaggio `[T-c4bcca52] Aggiunge sezione Prova valutazione piani al README`, e scrivere la descrizione PR in `/work/out/meta.md`.
5. Nessun build né test: il progetto non ha test per il README; `dotnet test api` e `npm test --prefix web` non sono pertinenti e non vanno eseguiti come esito.

## Fonti
- Richiesta nel thread Teams (job plan T-c4bcca52): aggiungere la sezione con una riga di testo, senza toccare i submodule.
- `CLAUDE.md` del meta-repo: struttura, submodule `api` e `web`, branch base `develop`.
- `README.md` del meta-repo: contenuto attuale (titolo, elenco submodule, branch base, blocco `git clone`), in italiano.
- `.gitmodules`: submodule `api` e `web`, nessuna modifica prevista.
- `features/T-9dfe1d36/spec.md` e `decisions.md`: feature già completata, nessun conflitto con questa richiesta.
- `features/_template/`: struttura dei file della feature.
- `/work/inputs`: vuota, nessun allegato usato.

## Rischio
Livello: verde
- Costi: una riga di documentazione in un file, nessun build né test richiesti.
- Complessità: minima, nessuna logica né dipendenza nuova.
- Sicurezza: nessun dato sensibile né input esterno coinvolto; il testo della riga resta da definire (D1).
- Accoppiamento: nessuno con i submodule; il commit tocca solo `README.md` e non sposta i puntatori.

## Domande aperte
- [ ] D1: Qual è il testo della riga da inserire sotto "Prova valutazione piani"? La richiesta non lo specifica — fonti: richiesta nel thread vs spec (testo non ancora definito)
- [ ] D2: In quale posizione va la sezione nel README: in fondo al file, oppure dopo la descrizione dei submodule e prima del blocco `git clone`? — fonti: richiesta nel thread vs `README.md` attuale (nessuna posizione indicata)
