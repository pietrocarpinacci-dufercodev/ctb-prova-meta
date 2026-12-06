# e2e-05da96a2 — Sezione "Prova comandi" nel README

## Richiesta
Nel thread Teams (link non disponibile in questo job) il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo, senza toccare i submodule. Repository e branch di partenza: `.` → `develop`, `api` → `develop`, `web` → `develop`.

## Criteri di accettazione
- WHEN il README del meta-repo viene letto, il sistema SHALL contenere una sezione di secondo livello intitolata `## Prova comandi`.
- WHEN la sezione `## Prova comandi` è presente, il sistema SHALL contenere una sola riga di testo sotto il titolo, il cui contenuto è definito in D1 (default proposto: "Riga di prova per verificare il flusso end-to-end del bot.").
- WHERE la sezione è presente, il sistema SHALL collocarla in fondo a `README.md`, dopo il blocco di clone esistente (default proposto in D2).
- WHILE la modifica è in corso, il sistema SHALL NOT modificare `api/` né `web/` e SHALL NOT cambiare i puntatori dei submodule nel meta-repo.
- WHILE la modifica è in corso, il sistema SHALL NOT modificare né rimuovere il contenuto già presente in `README.md`.
- IF il job è di tipo plan THEN il sistema SHALL NOT modificare codice né committare.
