# T-337f26ed — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo il `README.md` del meta-repo. `api/` e `web/` non si toccano.

## Passi
1. In `README.md` (meta-repo), dopo l'ultimo blocco di codice, aggiungere una riga vuota e la sezione `## Prova chiusura thread` con la sola riga `Thread chiuso e riaperto da ctb-e2e.` (testo esatto, con il punto finale). Il titolo è di secondo livello perché il README usa `#` solo per il titolo del documento.
2. Non modificare altri file del meta-repo né i submodule. Nell'execute il commit tocca solo `README.md` e `features/T-337f26ed/decisions.md` (se aggiornato).
3. Verificare a mano (non c'è codice eseguibile): la sezione compare una sola volta, il testo della riga è identico a quello della richiesta, il resto del README è invariato (`git diff` mostra sole aggiunte).

## Test e2e
Nessuno: la modifica è solo documentazione nel README del meta-repo; non tocca `api/`, `web/`, `compose.yaml` né `e2e/`, quindi nessuno stack da avviare né test da eseguire. La verifica è quella del passo 3.

## Fonti
- Richiesta del job (thread Teams, testo riportato nel messaggio del job), con le regole comuni e la sezione "Job di pianificazione" del bot.
- `README.md` del meta-repo (struttura attuale: titolo `#`, elenco dei submodule, branch base, comando di clone).
- `CLAUDE.md` del meta-repo, sezione "Stack e test e2e": la regola per i test e2e è applicata alla modifica, che non tocca il codice dei servizi.
- `features/T-9dfe1d36/plan.md` e `decisions.md`: nessuna decisione in conflitto con questa modifica.
- Nessun allegato in `/work/inputs` usato (la cartella risulta vuota).

## Rischio
Livello: verde
- Costi: due righe di markdown, nessun costo di runtime né di build.
- Complessità: minima, nessuna logica.
- Sicurezza: nessun segreto, nessun dato sensibile; il testo è una prova di chiusura thread.
- Accoppiamento: nessuno con i submodule; il README non è letto da codice o test.

## Domande aperte
Nessuna.
