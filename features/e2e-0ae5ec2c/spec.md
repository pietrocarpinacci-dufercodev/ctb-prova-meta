# e2e-0ae5ec2c — Sezione "Prova comandi" nel README

## Richiesta
Aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo. Non toccare i submodule. Repository e branch di partenza: `.` → `develop`, `api` → `develop`, `web` → `develop`. Link al thread Teams: non presente nel messaggio del job.

## Criteri di accettazione
- WHEN il `README.md` del meta-repo viene letto, il sistema SHALL contenere un titolo di sezione `## Prova comandi`.
- WHEN la sezione `## Prova comandi` viene letta, il sistema SHALL contenere una sola riga di testo sotto il titolo, con il contenuto fissato da D1.
- WHEN la modifica è completata, il sistema SHALL lasciare invariati i file dei submodule `api/` e `web/` e i puntatori dei submodule nel meta-repo.
- WHEN la modifica è completata, il sistema SHALL cambiare nel meta-repo solo `README.md` e i file sotto `features/e2e-0ae5ec2c/`.
- IF il testo della riga non è ancora stato confermato THEN il piano SHALL restare non approvato, salvo `[approva comunque]`.
