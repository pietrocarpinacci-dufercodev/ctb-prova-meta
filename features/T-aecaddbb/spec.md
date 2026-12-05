# T-aecaddbb — Prova Docker nel job e sezione nel README

## Richiesta
Dal thread Teams della feature T-aecaddbb: "Nell'esecuzione lancia nel terminale `docker run --rm -e N=s3xs1h7pxrd3 alpine:3.20 sh -c 'echo "$N" | rev'` e riporta nel riepilogo finale l'output esatto del comando; poi aggiungi al README del meta-repo una sezione "Prova Docker nel job" con quell'output. Non toccare i submodule."

## Criteri di accettazione
- WHEN parte il job execute, il runner SHALL eseguire nel terminale esattamente `docker run --rm -e N=s3xs1h7pxrd3 alpine:3.20 sh -c 'echo "$N" | rev'`, senza modificarlo.
- WHEN il comando termina, il riepilogo finale dell'execute SHALL riportare l'output esatto del comando (stdout, e stderr se presente) e il suo codice di uscita.
- WHEN il comando termina con successo, il `README.md` del meta-repo SHALL contenere una sezione `## Prova Docker nel job` con il comando eseguito e il suo output esatto in un blocco di codice.
- IF il comando fallisce (per esempio Docker non disponibile o immagine non scaricabile dal proxy) THEN il runner SHALL riportare nel riepilogo l'errore esatto e SHALL comportarsi sul README come stabilito dalla risposta alla domanda D1 del piano, senza inventare né ricavare a mano l'output atteso.
- WHILE il job execute è in corso, il runner SHALL NOT modificare i submodule `api` e `web` né i loro puntatori nel meta-repo.
- WHERE la sezione README viene aggiunta, il resto del `README.md` SHALL restare invariato.
