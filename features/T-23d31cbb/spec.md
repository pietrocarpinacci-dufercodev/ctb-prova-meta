# T-23d31cbb — Esportazione CSV delle cose da fare

## Richiesta
Dal thread Teams della feature T-23d31cbb: "Pianifica un endpoint GET /api/todos/export che esporti i todo in CSV seguendo i requisiti del PDF allegato, il formato del file dati.csv allegato e lo schema nell'immagine."

Allegati: `requisiti.pdf` ("la priorita ha i valori bassa, media e alta"), `dati.csv` (intestazione `titolo,priorita`, due righe di esempio), `immagine-1.png` (un quadrato verde senza contenuto leggibile).

Il modello attuale `Todo(Id, Title, Done)` non ha la priorità: i criteri sotto valgono nell'ipotesi di aggiungerla (vedi domande aperte D1–D3 in `plan.md`).

## Criteri di accettazione
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL rispondere 200 con `Content-Type: text/csv; charset=utf-8`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire come prima riga l'intestazione `titolo,priorita`, come in `dati.csv`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire una riga per ogni cosa da fare, nell'ordine di `GET /api/todos` (per id crescente).
- WHILE non ci sono cose da fare, l'API SHALL restituire solo la riga di intestazione.
- WHEN un titolo contiene virgola, doppio apice o a capo, l'API SHALL racchiuderlo tra doppi apici e raddoppiare i doppi apici interni (RFC 4180).
- WHEN viene esportata una cosa da fare, l'API SHALL scrivere nella colonna `priorita` uno dei valori `bassa`, `media`, `alta`.
- IF un client crea una cosa da fare con una priorità diversa da `bassa`, `media`, `alta` THEN l'API SHALL rispondere 400.
- WHEN un client crea una cosa da fare senza priorità, l'API SHALL assegnarle la priorità di default stabilita in D2.
- WHEN un client chiama `GET /api/todos/{id}` con un id numerico, l'API SHALL continuare a rispondere come prima (la rotta `export` non deve interferire).
