# T-c1546d07 — Sezione "Prova valutazione piani" nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Link al thread: non disponibile nel messaggio del job.

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere una sezione intitolata "Prova valutazione piani" con una sola riga di testo (testo da confermare: D1).
- WHEN la sezione viene aggiunta, il sistema SHALL collocarla nella posizione confermata (D2) senza modificare il testo delle sezioni già presenti nel README.
- WHILE la feature è in fase execute, il sistema SHALL modificare solo `README.md` nel meta-repo e non alterare i file dei submodule `api` e `web`.
- WHERE la sezione è presente, il sistema SHALL NOT contenere segreti, URL aggiuntivi o riferimenti a file con credenziali.
- IF il testo o la posizione non sono ancora confermati THEN il job execute SHALL NOT scegliere da solo il contenuto e SHALL chiedere la conferma (D1, D2).
