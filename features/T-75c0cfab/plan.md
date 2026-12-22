# T-75c0cfab — Piano

## Submodule coinvolti
- Nessuno: il cambio riguarda solo il meta-repo (`Dockerfile` nella radice).

## Passi
1. Creare `Dockerfile` nella radice del meta-repo:
   ```dockerfile
   FROM alpine:3.20
   CMD ["echo", "ciao"]
   ```
   `CMD` e non `RUN`: il testo va stampato da `docker run`, non durante la build.
2. Verificare nel job: `docker build -t ctb-prova-ciao .` e poi `docker run --rm ctb-prova-ciao`; controllare che l'output sia esattamente `ciao` e il codice di uscita 0.
3. Committare `Dockerfile` e i file della feature con messaggio `[T-75c0cfab] Dockerfile minimo alpine che stampa ciao`.
4. Scrivere `/work/out/meta.md` con comandi ed output reali di build e run (sezione "Build e test"); se Docker manca nel job, dirlo in "Test non eseguiti nel container".

## Fonti
- Richiesta nel thread Teams della feature.
- `CLAUDE.md` del meta-repo (sezione "Stack e test e2e": Docker Hub già ammesso nei job Docker, D78; il Dockerfile dell'api sta nel submodule `api`).
- `compose.yaml`: non usa un Dockerfile nella radice, quindi il nuovo file non interferisce con lo stack e2e.
- `features/T-9dfe1d36/decisions.md`: nessun conflitto (riguarda l'agente `backend-dev`).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una sola immagine alpine (~8 MB) scaricata da Docker Hub.
- Complessità: due righe di Dockerfile, nessun codice applicativo.
- Sicurezza: nessun segreto, nessuna porta esposta, immagine ufficiale con tag fisso.
- Accoppiamento: nessuno; non tocca submodule, `compose.yaml` né test esistenti. Unico punto: il contesto di build della radice include le cartelle dei submodule (piccole), senza effetti sul risultato.

## Domande aperte
