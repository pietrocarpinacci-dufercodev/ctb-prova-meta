# e2e-9c9772d1 — Sezione "Prova comandi" nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova comandi" con una riga di testo, senza toccare i submodule. Link al thread: non disponibile nel job (il messaggio del job riporta il testo della richiesta). Il testo della riga non è specificato: vedi D1 in `plan.md`.

## Criteri di accettazione
- WHEN la modifica è applicata, il `README.md` del meta-repo SHALL contenere una sezione di secondo livello intitolata `## Prova comandi`.
- WHEN la modifica è applicata, la sezione `## Prova comandi` SHALL contenere una sola riga di testo non vuota.
- WHEN la modifica è applicata, il resto del `README.md` SHALL restare invariato.
- WHEN la modifica è applicata, nessun file dei submodule `api/` e `web/` SHALL risultare modificato.
- IF la riga di testo non è ancora stata indicata dal thread (D1 aperta) THEN il job SHALL fermarsi prima del commit e chiedere il testo.
- WHERE il job di execute è completato, il commit nel meta-repo SHALL contenere solo `README.md` e `features/e2e-9c9772d1/decisions.md` (più il puntatore di submodule, se modificato: nessuno in questo caso).
