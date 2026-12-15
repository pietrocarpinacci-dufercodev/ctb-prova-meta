# T-0043ae86 — Prova chiusura thread nel README

## Richiesta
Nel thread Teams della feature T-0043ae86 (link non disponibile nel messaggio del job): aggiungere al README del meta-repo una sezione "Prova chiusura thread" con la sola riga "Thread chiuso e riaperto da ctb-e2e.". Non toccare i submodule e non aggiungere altro.

## Criteri di accettazione
- WHEN la feature è completata, il meta-repo SHALL avere in `README.md` una sezione `## Prova chiusura thread` che contiene la sola riga "Thread chiuso e riaperto da ctb-e2e."
- WHEN la feature è completata, il `README.md` SHALL mantenere invariato tutto il resto del contenuto esistente.
- IF la modifica coinvolge file diversi da `README.md` e da `features/T-0043ae86/`, THEN il sistema SHALL non includerli nel commit.
- WHILE la feature è in execute, il sistema SHALL non modificare il codice né i branch dei submodule `api` e `web`, e non cambiare i loro puntatori nel meta-repo.
