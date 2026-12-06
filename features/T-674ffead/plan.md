# T-674ffead — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo il `README.md` del meta-repo.

## Passi
1. In `README.md` del meta-repo, aggiungere in fondo (dopo il blocco `git clone`) la sezione:

   ```markdown
   ## Prova branch di partenza

   Questa sezione verifica che il bot parta dal branch indicato nel job invece che dal branch base.
   ```

   La riga di testo è una proposta: se il thread indica un testo diverso (vedi D1), si usa quello.
2. Verificare con `git diff --stat` che cambi solo `README.md` e che i puntatori di `api` e `web` non siano nel commit.
3. Committare con messaggio `[T-674ffead] Sezione "Prova branch di partenza" nel README`.
4. Nessun build o test da eseguire: la modifica è solo documentazione (`dotnet test api` e `npm test --prefix web` non sono influenzati).

## Fonti
- Richiesta nel thread del job plan T-674ffead.
- `README.md` del meta-repo (struttura attuale delle sezioni).
- `CLAUDE.md` del meta-repo (struttura e comandi).
- `features/T-9dfe1d36/decisions.md` (nessun conflitto: riguarda l'agente `backend-dev`).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: minima, nessun codice.
- Sicurezza: nessun impatto, nessun segreto né configurazione.
- Accoppiamento: nessuno, i submodule e il contratto API restano invariati.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga della sezione "Prova branch di partenza"? Il piano propone una frase sulla verifica del branch di partenza — fonti: richiesta nel thread ("una riga di testo", contenuto non specificato) vs passo 1 del piano
