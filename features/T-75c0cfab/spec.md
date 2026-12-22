# T-75c0cfab — Dockerfile minimo "ciao" nel meta-repo

## Richiesta
Dal thread Teams della feature T-75c0cfab: "aggiungi al meta-repo un Dockerfile minimo basato su alpine:3.20 che stampa "ciao", verificalo con docker build e docker run nel job e riporta l'output nella PR".

## Criteri di accettazione
- Il meta-repo SHALL contenere un file `Dockerfile` nella radice, con `FROM alpine:3.20` e nessun'altra istruzione oltre a quella che stampa il testo.
- WHEN si esegue `docker build -t ctb-prova-ciao .` nella radice del meta-repo, Docker SHALL costruire l'immagine senza errori.
- WHEN si esegue `docker run --rm ctb-prova-ciao`, il container SHALL scrivere su stdout esattamente la riga `ciao` e uscire con codice 0.
- WHEN il job execute termina, la descrizione della PR del meta-repo (`/work/out/meta.md`) SHALL riportare i comandi `docker build` e `docker run` eseguiti e il loro output.
- IF Docker non è disponibile nel job execute THEN il job SHALL dichiararlo nella sezione "Test non eseguiti nel container" della PR invece di riportare un output non ottenuto.
- Il cambio SHALL NOT toccare i submodule `api` e `web` né `compose.yaml`.
