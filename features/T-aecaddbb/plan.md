# T-aecaddbb — Piano

## Submodule coinvolti
- nessuno: la richiesta tocca solo il `README.md` del meta-repo ("Non toccare i submodule").

## Passi
1. Verificare che Docker sia disponibile nel container (`docker version`), senza installarlo né cercare alternative se manca.
2. Eseguire esattamente `docker run --rm -e N=s3xs1h7pxrd3 alpine:3.20 sh -c 'echo "$N" | rev'`, catturando stdout, stderr e codice di uscita.
3. Se il comando riesce: aggiungere in fondo a `README.md` la sezione `## Prova Docker nel job` con il comando, la data del job e l'output esatto in un blocco di codice. Se fallisce: seguire la risposta a D1.
4. Aggiornare `features/T-aecaddbb/decisions.md` con eventuali decisioni nuove.
5. Committare nel meta-repo solo `README.md` e i file di `features/T-aecaddbb/` con messaggio `[T-aecaddbb] Sezione "Prova Docker nel job" nel README` (nessun `git add -A`, nessun puntatore di submodule).
6. Scrivere `/work/out/meta.md` (nessuna descrizione per `api` e `web`, non toccati) e riportare nel riepilogo finale l'output esatto del comando e il codice di uscita.

## Fonti
- Richiesta nel thread Teams della feature (nessun allegato in `/work/inputs` usato).
- `README.md` del meta-repo (struttura attuale, in italiano).
- `CLAUDE.md` del meta-repo (struttura, regola di delega a `backend-dev`).
- `features/T-9dfe1d36/decisions.md` (D2, D6: delega dell'execute a `backend-dev`).
- Regole del bot (D45): rete limitata ai domini del proxy, nessuna alternativa se una dipendenza non si scarica.

## Rischio
Livello: giallo
- Costi: trascurabili; un'immagine `alpine` di pochi MB.
- Complessità: minima; un comando e una sezione di README.
- Sicurezza: il job esegue un'immagine scaricata da un registry esterno e richiede accesso a un demone Docker dal container, che di solito equivale a privilegi elevati sull'host; il valore `N` è innocuo, ma l'output finisce in un file pubblicato.
- Accoppiamento: nessuno sul codice; dipende dall'ambiente del runner (Docker presente, `registry-1.docker.io` ammesso dal proxy).

## Domande aperte
- [ ] D1: Se nel container Docker non c'è o il proxy blocca il download di `alpine:3.20`, cosa va fatto sul README: aggiungere comunque la sezione con l'errore esatto, oppure non toccare il README e riportare l'errore solo nel riepilogo? — fonti: richiesta nel thread ("aggiungi ... con quell'output") vs regole del bot (rete limitata al proxy, segnalare invece di cercare alternative)
- [ ] D2: L'accesso a un demone Docker dal container del runner è voluto e autorizzato per questo progetto? Il socket Docker dà di fatto privilegi sull'host. — fonti: richiesta nel thread vs regole di sicurezza dell'organizzazione e del bot
- [ ] D3: La regola del `CLAUDE.md` chiede di delegare a `backend-dev` "ogni lavoro sul codice"; qui si tratta di un comando di shell e di una modifica a un README, non di codice .NET. Va comunque delegato a `backend-dev` o lo fa direttamente il runner? — fonti: `CLAUDE.md` del meta-repo e `features/T-9dfe1d36/decisions.md` (D2, D6) vs natura della richiesta (solo documentazione)
- [ ] D4: La sezione "Prova Docker nel job" deve restare nel README in modo permanente (anche dopo il merge su `develop`) o è solo una verifica temporanea del bridge da rimuovere poi? — fonti: richiesta nel thread vs `README.md` (descrive il meta-repo, non gli esiti dei job)
