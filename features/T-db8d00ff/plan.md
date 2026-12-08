# T-db8d00ff — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. In `README.md`, in fondo al file, aggiungere la sezione `## Prove automatiche` con due righe in italiano; il nome del programma va scritto tra apici inversi, come `ctb-e2e` (testo definitivo dopo la risposta a D1 e D2).
2. Controllare che il resto del README sia invariato e che `api` e `web` non siano toccati.

## Test e2e
Nessuno: la modifica è solo documentazione nel README, senza effetti su API o web.

## Fonti
- `README.md` e `CLAUDE.md` del meta-repo (nessuna menzione di ctb-e2e o del canale di prova: ricerca nel meta-repo senza risultati).
- Richiesta nel thread Teams. Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: minimi, due righe di documentazione.
- Complessità: nessuna.
- Sicurezza: nessun segreto; il testo non deve riportare URL, ID o token del canale.
- Accoppiamento: nessuno, i submodule non cambiano.

## Domande aperte
- [ ] D1: Quale canale è "il canale di prova" (nome o descrizione generica, per esempio il canale Teams di test del bridge)? Il README e il CLAUDE.md non lo definiscono — fonti: richiesta vs README.md/CLAUDE.md
- [ ] D2: Cos'è il programma ctb-e2e (il progetto `e2e` del meta-repo o un altro programma)? Non è nominato nel repo, dove c'è solo `e2e/ApiTests` — fonti: richiesta vs CLAUDE.md (sezione "Stack e test e2e")
