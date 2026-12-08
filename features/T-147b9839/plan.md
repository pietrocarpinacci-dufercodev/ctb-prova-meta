# T-147b9839 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` la sezione `## Prove automatiche` di due righe, in italiano, che dice che il canale di prova riceve i messaggi del programma `ctb-e2e` (nome tra apici inversi).
2. Verificare che `git status` non mostri modifiche ai submodule `api` e `web`.

## Test e2e
Nessuno: modifica solo documentale al README, nessun codice né contratto toccato.

## Fonti
- `README.md` del meta-repo (struttura attuale, in italiano).
- `CLAUDE.md` del meta-repo (sezione "Stack e test e2e").
- Richiesta nel thread Teams.
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, due righe di documentazione.
- Complessità: nessuna.
- Sicurezza: nessun segreto coinvolto.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: "Canale di prova" e "ctb-e2e" non sono definiti nel repo (nessuna occorrenza): quale canale Teams è, e va nominato o linkato nel README? — fonti: richiesta vs README/CLAUDE.md
- [ ] D2: "Due righe" significa due righe di testo sotto il titolo (titolo escluso)? — fonti: richiesta vs spec
