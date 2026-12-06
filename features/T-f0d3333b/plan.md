# T-f0d3333b — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo (e i file di `features/T-f0d3333b/`).

## Passi
1. Verificare la disponibilità di Docker con `docker version` (solo lettura); se manca, saltare al passo 4.
2. Lanciare una sola volta `docker run --rm -e N=fjrpkfyxcsd0 alpine:3.20 sh -c 'echo "$N" | rev'` e salvare stdout, stderr ed exit code. Output atteso: `0dscxyfkprjf`.
3. Se l'exit code è 0, aggiungere in fondo a `README.md` la sezione:
   ````markdown
   ## Prova Docker nel job

   Comando lanciato nel job execute di T-f0d3333b:

   ```bash
   docker run --rm -e N=fjrpkfyxcsd0 alpine:3.20 sh -c 'echo "$N" | rev'
   ```

   Output:

   ```text
   <stdout esatto>
   ```
   ````
4. Se il comando fallisce: nessuna alternativa (niente altri registry o immagini, niente installazione di Docker, niente output scritto a mano); README secondo la risposta a D3; riportare nel riepilogo comando, exit code ed errore.
5. Commit nel meta-repo, solo `README.md` e `features/T-f0d3333b/decisions.md`: `[T-f0d3333b] Sezione "Prova Docker nel job" nel README`. Nessun puntatore di submodule.
6. Scrivere `/work/out/meta.md` (titolo, Cosa cambia, File toccati, Build e test, Test non eseguiti nel container, Decisioni nuove, link a spec e plan). Nessuna descrizione per `api` e `web`, che non vengono toccati.
7. Riepilogo finale con l'output esatto del comando (o l'errore esatto).

Build e test dei submodule (`dotnet test api`, `npm test --prefix web`) non servono: il codice non cambia.

## Fonti
- Richiesta del thread nel messaggio del job plan.
- `README.md` e `CLAUDE.md` del meta-repo.
- `features/T-9dfe1d36/decisions.md` (D2, D6: delega a `backend-dev` per il lavoro sul codice).
- Regole del runner (D45): uscita di rete solo verso i domini ammessi dal proxy, niente alternative se una dipendenza non si scarica.
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: giallo
- Costi: trascurabili (un'immagine alpine di pochi MB, un comando).
- Complessità: minima, una sezione nel README.
- Sicurezza: lanciare `docker run` dal job richiede accesso a un demone Docker; se il container del runner monta il socket del demone dell'host, un comando nel job equivale a privilegi di root sull'host. Il comando richiesto è innocuo, ma il precedente (comandi arbitrari chiesti dal thread ed eseguiti nell'execute) va approvato consapevolmente. Il pull da Docker Hub esce in rete verso domini forse non ammessi dal proxy.
- Accoppiamento: nessuno con i submodule; il README dipende dall'ambiente del runner (l'esito può cambiare tra runner diversi).

## Domande aperte
- [ ] D1: Il container del runner ha accesso a un demone Docker (CLI e socket)? Va confermato che dare al job l'accesso al socket, se presente, sia accettato come rischio (root sull'host) — fonti: richiesta del thread vs regole di sicurezza del runner (D45) e regola organizzativa 6 ("in caso di dubbio, fermati e chiedi").
- [ ] D2: Il proxy ammette Docker Hub (`registry-1.docker.io`, `auth.docker.io`, `production.cloudflare.docker.com`) per il pull di `alpine:3.20`? Se no, il comando fallirà e per regola non si cercano alternative (mirror, immagine precaricata) — fonti: richiesta del thread vs regola D45 "il container esce in rete solo verso i domini ammessi dal proxy".
- [ ] D3: Se il comando fallisce, cosa va nel README: nessuna modifica (default del piano) oppure la sezione "Prova Docker nel job" con l'errore esatto al posto dell'output? — fonti: richiesta del thread (sezione "con quell'output") vs criterio di fallimento della spec.
- [ ] D4: Il `CLAUDE.md` chiede di delegare a `backend-dev` ogni lavoro sul codice; qui non c'è codice (solo README e un comando). Si procede senza agente, scrivendolo nell'esito? — fonti: `CLAUDE.md` del meta-repo e `features/T-9dfe1d36/decisions.md` (D2, D6) vs richiesta del thread.
