# T-7d181cd2 — Export CSV delle cose da fare

## Richiesta
Dal thread Teams della feature T-7d181cd2 (link al thread non disponibile nel messaggio del job): "Pianifica un endpoint GET /api/todos/export che esporti i todo in CSV seguendo i requisiti del PDF allegato, il formato del file dati.csv allegato e lo schema nell'immagine."

Allegati (in `/work/inputs`):
- `requisiti.pdf`: "Requisiti: la priorita ha i valori bassa, media e alta."
- `dati.csv`: intestazione `titolo,priorita`, righe d'esempio `Comprare il latte,bassa` e `Preparare la demo,alta`.
- `immagine-1.png`: un quadrato verde chiaro di pochi pixel, senza schema leggibile (vedi D2 in `plan.md`).

Assunzioni da confermare (domande aperte in `plan.md`): oggi il modello `Todo` non ha la priorità, quindi va aggiunta (D1, D3, D4); colonne e formato seguono `dati.csv` (D5).

## Criteri di accettazione
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL rispondere 200 con `Content-Type: text/csv; charset=utf-8`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire come prima riga l'intestazione `titolo,priorita`, identica a quella di `dati.csv`.
- WHEN ci sono cose da fare in memoria, l'API SHALL restituire una riga per ognuna, ordinate per id crescente, con il titolo e la priorità (`bassa`, `media` o `alta`).
- WHILE l'elenco è vuoto, l'API SHALL restituire solo la riga di intestazione.
- IF un titolo contiene virgole, doppi apici o a capo, THEN l'API SHALL racchiuderlo tra doppi apici e raddoppiare i doppi apici interni (RFC 4180).
- WHEN un client crea una cosa da fare con `POST /api/todos` senza priorità, l'API SHALL assegnarle la priorità di default stabilita in D3.
- IF un client crea una cosa da fare con una priorità diversa da `bassa`, `media` o `alta`, THEN l'API SHALL rispondere 400.
- WHEN un client legge le cose da fare (`GET /api/todos`, `GET /api/todos/{id}`), l'API SHALL includere la priorità nel JSON.
- WHERE la priorità è nel contratto JSON, il web SHALL restare compatibile (`web/src/todos.js` e i suoi test aggiornati secondo D4).
