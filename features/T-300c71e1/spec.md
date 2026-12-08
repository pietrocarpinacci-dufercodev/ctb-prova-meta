# T-300c71e1 — Sezione "Prova valutazione piani" nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Repository e branch di partenza: `.` → `develop`, `api` → `develop`, `web` → `develop`. Link al thread Teams: non presente nel messaggio del job; da aggiungere se disponibile.

## Criteri di accettazione
- WHEN la feature viene eseguita, il sistema SHALL aggiungere a `README.md` del meta-repo una sezione intitolata `## Prova valutazione piani` contenente una riga di testo.
- WHEN la sezione viene aggiunta, il sistema SHALL lasciare invariato il resto di `README.md`.
- IF `README.md` contiene già una sezione `## Prova valutazione piani` THEN il sistema SHALL aggiornare quella sezione senza duplicarla.
- WHILE la feature è in esecuzione, il sistema SHALL NOT modificare i file dei submodule `api/` e `web/`, né i loro puntatori nel meta-repo.
- WHILE la feature è in esecuzione, il sistema SHALL NOT modificare `CLAUDE.md`, `compose.yaml`, `e2e/` né altri file del meta-repo oltre a `README.md` e alla cartella `features/T-300c71e1/`.
- WHEN il piano viene approvato, la riga di testo della sezione SHALL corrispondere a quella indicata nella risposta alla domanda D1 in `plan.md`.
