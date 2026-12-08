# T-1396757d — Prova Docker nel job e sezione nel README

## Richiesta
Dal thread Teams della feature T-1396757d: nell'esecuzione lanciare nel terminale

```bash
docker run --rm -e N=e1vijoqr8j79 alpine:3.20 sh -c 'echo "$N" | rev'
```

riportare nel riepilogo finale l'output esatto del comando e aggiungere al `README.md` del meta-repo una sezione "Prova Docker nel job" con quell'output. Non toccare i submodule.

## Criteri di accettazione
- WHEN parte il job execute, il bot SHALL eseguire esattamente `docker run --rm -e N=e1vijoqr8j79 alpine:3.20 sh -c 'echo "$N" | rev'` e catturarne l'output.
- WHEN il comando termina con successo, il bot SHALL riportare nel riepilogo finale l'output esatto, senza modifiche (atteso `97j8rqojiv1e`, la stringa rovesciata).
- WHEN il comando termina con successo, il `README.md` del meta-repo SHALL contenere una sezione `## Prova Docker nel job` con il comando e l'output esatto in un blocco di codice.
- IF il comando fallisce (Docker non disponibile, immagine non scaricabile o exit code diverso da 0) THEN il bot SHALL riportare nel riepilogo l'errore e l'exit code reali e SHALL NOT scrivere nel README un output inventato.
- WHILE il job è in esecuzione, il bot SHALL NOT modificare i submodule `api` e `web` né i loro puntatori nel meta-repo.
