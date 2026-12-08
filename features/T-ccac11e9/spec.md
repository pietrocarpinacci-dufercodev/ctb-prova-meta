# T-ccac11e9 — Prova Docker nel job e sezione nel README

## Richiesta
Dal thread Teams della feature T-ccac11e9 (link non disponibile nel job): nell'esecuzione lanciare nel terminale `docker run --rm -e N=j9qx22jm3546 alpine:3.20 sh -c 'echo "$N" | rev'`, riportare nel riepilogo finale l'output esatto del comando e aggiungere al README del meta-repo una sezione "Prova Docker nel job" con quell'output. Non toccare i submodule.

## Criteri di accettazione
- WHEN parte il job execute, il runner SHALL eseguire esattamente `docker run --rm -e N=j9qx22jm3546 alpine:3.20 sh -c 'echo "$N" | rev'` nel terminale del job.
- WHEN il comando termina, il riepilogo finale dell'execute SHALL riportare l'output esatto del comando, carattere per carattere, senza correzioni né parafrasi.
- WHEN il comando termina con successo, `README.md` del meta-repo SHALL contenere una sezione con titolo `## Prova Docker nel job` che riporta il comando eseguito e il suo output esatto in un blocco di codice.
- IF il comando fallisce (Docker assente, immagine non scaricabile, exit code diverso da 0) THEN l'execute SHALL riportare nel riepilogo l'errore e l'exit code, e SHALL NOT scrivere nel README un output inventato o previsto.
- WHILE si esegue la feature, l'execute SHALL NOT modificare i submodule `api` e `web` né i loro puntatori nel meta-repo.
