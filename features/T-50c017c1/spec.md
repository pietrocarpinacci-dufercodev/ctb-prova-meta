# T-50c017c1 — Sezione di prova nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-50c017c1 (link al thread non disponibile nel job): "Aggiungi al README del meta-repo una sezione con il nome deciso in questo thread e una riga di prova."

Il nome della sezione non è riportato nel messaggio del job né negli allegati (`/work/inputs` è vuota): vedi D1 in `plan.md`.

## Criteri di accettazione
- WHEN la feature è completata, il `README.md` del meta-repo SHALL contenere una nuova sezione di secondo livello (`## <nome>`) con il nome deciso nel thread (D1).
- WHEN la feature è completata, la nuova sezione SHALL contenere esattamente una riga di testo di prova.
- WHEN la feature è completata, il contenuto già presente nel `README.md` SHALL restare invariato.
- IF il nome della sezione non è stato confermato nel thread THEN l'execute SHALL fermarsi e chiedere il nome invece di sceglierne uno.
- WHERE la modifica riguarda solo il `README.md` del meta-repo, i submodule `api` e `web` SHALL restare invariati.
