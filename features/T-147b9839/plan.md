# T-147b9839 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` la sezione `## Prove automatiche`, in italiano, con:
   - le due righe che dicono che il canale di prova riceve i messaggi del programma `ctb-e2e` (nome tra apici inversi);
   - una riga in più che dice che le PR aperte dalle prove restano aperte (vedi D3 sul numero totale di righe).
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
- Costi: trascurabili, tre righe di documentazione.
- Complessità: nessuna.
- Sicurezza: nessun segreto coinvolto.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: "Canale di prova" e "ctb-e2e" non sono definiti nel repo (nessuna occorrenza): quale canale Teams è, e va nominato o linkato nel README? — fonti: richiesta vs README/CLAUDE.md
- [ ] D2: "Due righe" significa due righe di testo sotto il titolo (titolo escluso)? — fonti: richiesta vs spec
- [ ] D3: La sezione era chiesta "di due righe", ora va aggiunta una riga sulle PR che restano aperte: diventa di tre righe, o le tre informazioni vanno condensate in due? — fonti: richiesta iniziale del thread vs richiesta successiva del thread
- [ ] D4: "Le PR delle prove" sono le PR aperte dalle esecuzioni di `ctb-e2e` sui repo di prova (meta-repo e submodule)? Restano aperte per sempre o fino a una chiusura manuale? — fonti: richiesta del thread vs README (riga sulle PR in bozza)
