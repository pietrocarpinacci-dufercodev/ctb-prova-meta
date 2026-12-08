# T-48aced07 — Sezione "Prova valutazione piani" nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Branch di partenza: `develop` nel meta-repo, `api` e `web`.

## Criteri di accettazione
- WHEN il README del meta-repo (`README.md` nella radice) viene letto, il sistema SHALL contenere una sezione con titolo `## Prova valutazione piani`.
- WHEN la sezione `## Prova valutazione piani` è presente, il sistema SHALL contenere esattamente una riga di testo sotto il titolo, prima della sezione successiva o della fine del file.
- WHEN la modifica è completata, il sistema SHALL avere il diff limitato al file `README.md` del meta-repo.
- IF la modifica coinvolge i submodule `api` o `web` THEN il sistema SHALL interrompere il job e segnalare il problema, senza committare nei submodule.
- WHEN la modifica è completata, il sistema SHALL lasciare invariato il resto del README (titolo, elenco dei submodule e blocco di clone).
