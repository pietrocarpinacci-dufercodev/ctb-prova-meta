# T-b522e61f — Esportazione CSV delle cose da fare

## Richiesta
Dal thread Teams della feature T-b522e61f: "Pianifica un endpoint GET /api/todos/export che esporti i todo in CSV seguendo i requisiti del PDF allegato, il formato del file dati.csv allegato e lo schema nell'immagine."

Allegati (in `/work/inputs`):
- `requisiti.pdf`: "la priorita ha i valori bassa, media e alta."
- `dati.csv`: intestazione `titolo,priorita`, separatore virgola, fine riga LF, nessuna virgoletta (`Comprare il latte,bassa`, `Preparare la demo,alta`).
- `immagine-1.png`: un quadrato verde di pochi pixel, nessuno schema leggibile (vedi D1 in `plan.md`).

Oggi il modello `Todo` ha solo `Id`, `Title`, `Done`: la priorità non esiste ancora.

## Criteri di accettazione
I criteri marcati con (Dn) dipendono dalle domande aperte di `plan.md`.

- WHEN un client chiama `GET /api/todos/export`, l'API SHALL rispondere 200 con `Content-Type: text/csv; charset=utf-8`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire come prima riga l'intestazione `titolo,priorita`, come in `dati.csv` (D3).
- WHEN ci sono cose da fare in memoria, l'API SHALL scrivere una riga per ogni cosa da fare, in ordine di `Id` crescente, con titolo e priorità separati da virgola e righe terminate da LF.
- WHILE non c'è nessuna cosa da fare, l'API SHALL restituire la sola riga di intestazione.
- IF un titolo contiene virgola, virgolette doppie, CR o LF THEN l'API SHALL racchiuderlo tra virgolette doppie raddoppiando le virgolette interne (RFC 4180) (D5).
- WHEN un client crea una cosa da fare con `POST /api/todos` e una `priority` tra `bassa`, `media`, `alta`, l'API SHALL salvarla e restituirla nella risposta JSON (D2).
- WHEN un client crea una cosa da fare senza `priority`, l'API SHALL assegnare la priorità predefinita `media` (D2).
- IF la `priority` inviata non è `bassa`, `media` o `alta` THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority` (D6).
- WHEN il contratto JSON cambia, il web SHALL gestire il campo `priority` in `web/src/todos.js` e nei suoi test (D4).
