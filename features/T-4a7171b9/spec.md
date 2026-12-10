# T-4a7171b9 — Prova chiusura thread

## Richiesta
Nel thread Teams del team (link non disponibile al bot): aggiungere al README del meta-repo una sezione "Prova chiusura thread" con la sola riga "Thread chiuso e riaperto da ctb-e2e.". Non toccare i submodule e non aggiungere altro.

## Criteri di accettazione
- WHEN il README del meta-repo viene modificato, il sistema SHALL contenere la sezione `## Prova chiusura thread` una sola volta.
- WHEN la sezione `## Prova chiusura thread` è presente, il sistema SHALL contenere sotto l'intestazione la sola riga `Thread chiuso e riaperto da ctb-e2e.`.
- WHEN la modifica è applicata, il sistema SHALL lasciare invariato il resto del README, incluse le sezioni e i link esistenti.
- WHEN la modifica è applicata, il sistema SHALL modificare solo `README.md` nel meta-repo, senza cambiare i puntatori dei submodule `api` e `web`.
- IF la sezione `## Prova chiusura thread` esiste già THEN il sistema SHALL aggiornarla senza duplicarla.
