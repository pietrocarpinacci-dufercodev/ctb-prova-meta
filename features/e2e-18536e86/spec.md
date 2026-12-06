# e2e-18536e86 — Sezione "Prova comandi" nel README del meta-repo

## Richiesta
Nel thread Teams (link al thread: non disponibile nel contesto del job) il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo, senza toccare i submodule. Il testo della riga non è specificato: vedi D1 in `plan.md`.

## Criteri di accettazione
- WHEN il job execute applica la richiesta, il `README.md` del meta-repo SHALL contenere una sezione con titolo `## Prova comandi`.
- WHEN la sezione `## Prova comandi` è presente, il `README.md` SHALL contenerla una sola volta, in fondo al file, dopo il blocco di clone esistente.
- WHEN la sezione `## Prova comandi` è presente, la sezione SHALL contenere una sola riga di testo in italiano, il cui contenuto è quello definito da D1.
- WHILE l'execute è in corso, il sistema SHALL NOT modificare il codice né i file dei submodule `api` e `web`.
- WHEN l'execute termina, i puntatori registrati nel meta-repo per `api` e `web` SHALL restare invariati.
- WHEN l'execute termina, il commit nel meta-repo SHALL includere solo `README.md` (e i file in `features/e2e-18536e86/` già aggiornati), senza `git add -A` né `git commit -a`.
- IF D1 non è ancora risolta al momento dell'approvazione, THEN l'execute SHALL NOT inventare il testo della riga e SHALL chiudere con la domanda suggerendo `[piano]`, salvo `[approva comunque]` con indicazione esplicita del testo da usare.
