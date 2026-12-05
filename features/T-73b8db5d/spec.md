# T-73b8db5d — Prova valutazione piani

## Richiesta
Il team ha chiesto nel thread Teams di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Link al thread non disponibile nel job: la richiesta è riportata come ricevuta nel job plan.

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere una sezione con titolo `## Prova valutazione piani`.
- WHEN la sezione `## Prova valutazione piani` è presente, il sistema SHALL contenere al suo interno una sola riga di testo, il cui contenuto è da definire (vedi D1 in `plan.md`).
- IF la sezione `## Prova valutazione piani` esiste già THEN il sistema SHALL NOT aggiungerne una seconda.
- La modifica SHALL NOT alterare i contenuti dei submodule `api/` e `web/`, né i loro puntatori nel meta-repo.
- La modifica SHALL riguardare solo `README.md` nel meta-repo.
