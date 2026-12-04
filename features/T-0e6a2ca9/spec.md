# T-0e6a2ca9 — Sezione "Prova valutazione piani" nel README

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Il link al thread Teams non è presente nel messaggio del job: da completare dal team.

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere una sezione di secondo livello intitolata "Prova valutazione piani".
- WHEN la sezione "Prova valutazione piani" viene letta, il sistema SHALL contenere una sola riga di testo in italiano (testo esatto da definire, vedi D1).
- WHEN la sezione viene aggiunta, il sistema SHALL lasciare invariato il resto del README.md.
- IF la feature viene eseguita THEN il sistema SHALL modificare solo `README.md` del meta-repo, senza cambiare file né puntatori dei submodule `api` e `web`.
- WHERE la riga contiene testo prodotto dal bot, il sistema SHALL non includere segreti, credenziali o riferimenti a file con credenziali.
