# T-cb652675 — Sezione "Prova branch di partenza" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-cb652675: "Aggiungi al README del meta-repo una sezione "Prova branch di partenza" con una riga di testo. Non toccare i submodule."

Branch di partenza indicati dal job: meta-repo `e2e-base`, `api` `e2e-base`, `web` `develop`.

## Criteri di accettazione
- WHEN si apre `README.md` del meta-repo, il README SHALL contenere un'intestazione `## Prova branch di partenza`.
- WHEN si legge la sezione `## Prova branch di partenza`, la sezione SHALL contenere esattamente una riga di testo non vuota.
- IF la feature viene completata THEN i puntatori dei submodule `api` e `web` nel meta-repo SHALL restare invariati rispetto al branch di partenza.
- IF la feature viene completata THEN il contenuto esistente di `README.md` SHALL restare invariato, salvo l'aggiunta della nuova sezione in fondo al file.
