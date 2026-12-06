# T-b7fc6b17 — Sezione di prova nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-b7fc6b17 (link non disponibile nel job): "Aggiungi al README del meta-repo una sezione con il nome deciso in questo thread e una riga di prova."

Il nome della sezione non compare nel messaggio ricevuto dal job né in allegati (`/work/inputs` è vuota): va confermato nel thread (vedi D1 in `plan.md`).

## Criteri di accettazione
- WHEN la feature è implementata, il `README.md` del meta-repo SHALL contenere una nuova sezione di livello `##` con il titolo deciso nel thread (D1), posta in fondo al file dopo il blocco `git clone`.
- WHEN la feature è implementata, la nuova sezione SHALL contenere esattamente una riga di testo di prova (testo da D2).
- WHEN la feature è implementata, il contenuto già presente nel `README.md` SHALL restare invariato.
- WHEN la feature è implementata, i submodule `api` e `web` SHALL restare invariati (nessun puntatore spostato).
