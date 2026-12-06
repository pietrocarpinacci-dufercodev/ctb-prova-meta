# T-91cb1cd4 — Sezione "Prova branch di partenza" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-91cb1cd4 (link al thread non disponibile nel job): "Aggiungi al README del meta-repo una sezione "Prova branch di partenza" con una riga di testo. Non toccare i submodule."

Branch di partenza: meta-repo → `e2e-base`, `api` → `e2e-base`, `web` → `develop`.

## Criteri di accettazione
- WHEN la feature è implementata, il `README.md` del meta-repo SHALL contenere un titolo di sezione `## Prova branch di partenza`.
- WHEN la feature è implementata, la sezione `## Prova branch di partenza` SHALL contenere esattamente una riga di testo, in italiano.
- WHEN la feature è implementata, il resto di `README.md` SHALL restare invariato.
- IF un submodule (`api`, `web`) risulta modificato nel working tree THEN il commit della feature SHALL NOT includere il suo puntatore né modifiche al suo codice.
