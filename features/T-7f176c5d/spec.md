# T-7f176c5d — Prova Docker nel job e sezione nel README

## Richiesta
Dal thread Teams della feature T-7f176c5d: nell'esecuzione lanciare nel terminale
`docker run --rm -e N=qbofwzujlj17 alpine:3.20 sh -c 'echo "$N" | rev'`, riportare nel riepilogo
finale l'output esatto del comando e aggiungere al README del meta-repo una sezione
"Prova Docker nel job" con quell'output. Non toccare i submodule.

## Criteri di accettazione
- WHEN parte il job execute, il bot SHALL eseguire `docker run --rm -e N=qbofwzujlj17 alpine:3.20 sh -c 'echo "$N" | rev'` nel container del job.
- WHEN il comando termina con successo, il bot SHALL riportare nel riepilogo finale l'output esatto del comando (stdout, senza modifiche).
- WHEN il comando termina con successo, il `README.md` del meta-repo SHALL contenere una sezione `## Prova Docker nel job` con il comando eseguito e il suo output esatto in un blocco di codice.
- IF il comando fallisce (Docker non disponibile, immagine non scaricabile) THEN il bot SHALL riportare l'errore nel riepilogo e SHALL NOT scrivere nel README un output inventato o atteso.
- Il bot SHALL NOT modificare né committare i submodule `api` e `web`, né i loro puntatori nel meta-repo.
