# e2e-b8a2199c — Sezione "Prova comandi" nel README del meta-repo

## Richiesta
Nel thread Teams il team chiede di aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo, senza toccare i submodule. Link al thread Teams: non disponibile nel job di pianificazione. Il testo della riga non è indicato: vedi D1 in `plan.md`.

## Criteri di accettazione
- WHERE il README del meta-repo è presente, il sistema SHALL contenere, in fondo al file, una sezione con titolo `## Prova comandi`.
- WHEN la sezione `## Prova comandi` viene letta, il sistema SHALL mostrare sotto il titolo una sola riga di testo non vuota.
- WHEN la feature è completata, il sistema SHALL lasciare invariate tutte le righe del README già presenti prima della modifica.
- WHEN la feature è completata, il sistema SHALL non modificare i submodule `api` e `web`: nessun commit nuovo e nessun puntatore modificato nel meta-repo per questi due percorsi.
- WHEN il commit nel meta-repo viene creato, il sistema SHALL includere solo `README.md` e i file di `features/e2e-b8a2199c/` che la feature ha modificato, senza usare `git add -A` né `git commit -a`.
- IF la domanda D1 è ancora aperta al momento dell'execute THEN il sistema SHALL usare il testo di default proposto in `plan.md`, e dichiararlo nell'esito come scelta da confermare.
- WHERE la feature è completata, la descrizione della PR in `/work/out/meta.md` SHALL indicare che nessun test e2e è stato eseguito e perché.
