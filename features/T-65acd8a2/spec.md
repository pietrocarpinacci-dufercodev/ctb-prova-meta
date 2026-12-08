# T-65acd8a2 — Sezione "Prova branch di partenza" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-65acd8a2: «Aggiungi al README del meta-repo una sezione "Prova branch di partenza" con una riga di testo. Non toccare i submodule.»

Branch di partenza: meta-repo → `e2e-base`, api → `e2e-base`, web → `develop`.

## Criteri di accettazione
- WHEN la feature è completata, il `README.md` del meta-repo SHALL contenere un titolo di sezione `## Prova branch di partenza`.
- WHEN la feature è completata, la sezione "Prova branch di partenza" SHALL contenere esattamente una riga di testo non vuota.
- WHEN la feature è completata, il contenuto preesistente del `README.md` SHALL restare invariato.
- IF un submodule (`api`, `web`) ha un puntatore o un file modificato dalla feature THEN la feature SHALL essere considerata non conforme.
