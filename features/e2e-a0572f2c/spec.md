# e2e-a0572f2c — Sezione "Prova comandi" nel README

## Richiesta
Il team ha chiesto nel thread Teams di aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo, senza toccare i submodule. (Link al thread Teams: non disponibile nel contesto di questo job.)

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere una sezione intitolata `## Prova comandi`.
- WHEN la sezione `## Prova comandi` è presente, il sistema SHALL contenere esattamente una riga di testo sotto il titolo, con il testo deciso in D1.
- WHEN la modifica è applicata, il sistema SHALL mantenere invariate tutte le righe esistenti del README.
- WHEN la modifica è applicata, il sistema SHALL NOT modificare i file dei submodule `api` e `web`.
- WHEN la modifica è applicata, il sistema SHALL NOT modificare `.gitmodules`, né i puntatori dei submodule.
