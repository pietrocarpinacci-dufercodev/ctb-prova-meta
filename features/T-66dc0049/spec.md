# T-66dc0049 — Sezione "Prova branch di partenza" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-66dc0049 (link non disponibile nel job): "Aggiungi al README del meta-repo una sezione "Prova branch di partenza" con una riga di testo. Non toccare i submodule."

Branch di partenza: meta-repo `e2e-base`, `api` `e2e-base`, `web` `develop`.

## Criteri di accettazione
- WHEN si apre `README.md` del meta-repo, il README SHALL contenere un titolo di sezione `## Prova branch di partenza`.
- WHERE la sezione `## Prova branch di partenza` è presente, il README SHALL avere sotto il titolo esattamente una riga di testo non vuota.
- WHEN la feature è completata, il contenuto esistente di `README.md` SHALL restare invariato (la sezione si aggiunge in fondo).
- WHEN la feature è completata, i submodule `api` e `web` SHALL avere lo stesso commit e nessun file modificato rispetto ai branch di partenza.
