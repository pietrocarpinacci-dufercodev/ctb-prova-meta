# T-f0d3333b — Prova Docker nel job e sezione nel README

## Richiesta
Dal thread Teams della feature T-f0d3333b (link al thread non disponibile nel messaggio del job): nell'esecuzione lanciare nel terminale

```bash
docker run --rm -e N=fjrpkfyxcsd0 alpine:3.20 sh -c 'echo "$N" | rev'
```

riportare nel riepilogo finale l'output esatto del comando, poi aggiungere al `README.md` del meta-repo una sezione "Prova Docker nel job" con quell'output. Non toccare i submodule.

## Criteri di accettazione
- WHEN parte il job execute, il runner SHALL lanciare una sola volta il comando `docker run --rm -e N=fjrpkfyxcsd0 alpine:3.20 sh -c 'echo "$N" | rev'`, senza varianti né comandi alternativi.
- WHEN il comando termina con exit code 0, il riepilogo finale del job SHALL riportare stdout esatto del comando (atteso: `0dscxyfkprjf`).
- WHEN il comando termina con exit code 0, il `README.md` del meta-repo SHALL contenere una sezione `## Prova Docker nel job` con il comando lanciato e il suo output esatto in un blocco di codice.
- IF `docker` non è disponibile nel container, o il pull di `alpine:3.20` fallisce (proxy, rete, permessi), THEN il job SHALL NOT cercare alternative (altri registry, immagini, installazione di Docker, simulazione dell'output) e SHALL riportare nel riepilogo il comando, l'exit code e l'errore esatto.
- IF il comando fallisce, THEN il `README.md` SHALL essere aggiornato solo secondo la risposta alla domanda D3 del piano; senza risposta, non SHALL essere modificato.
- WHERE la feature è eseguita, i submodule `api` e `web` SHALL restare invariati (nessun commit, nessun puntatore spostato).
