# T-af4cf6ba — Esportazione CSV delle cose da fare

## Richiesta
Dal thread Teams della feature T-af4cf6ba: "Pianifica un endpoint GET /api/todos/export che esporti i todo in CSV seguendo i requisiti del PDF allegato, il formato del file dati.csv allegato e lo schema nell'immagine." Allegati: `requisiti.pdf`, `dati.csv`, `immagine-1.png`. Il link al thread non è disponibile nel job.

Dagli allegati:
- `requisiti.pdf`: "la priorita ha i valori bassa, media e alta."
- `dati.csv`: intestazione `titolo,priorita`, separatore virgola, fine riga LF, nessun campo tra virgolette (righe di esempio: `Comprare il latte,bassa`, `Preparare la demo,alta`).
- `immagine-1.png`: un quadrato verde di pochi pixel, senza schema leggibile (vedi D1 in `plan.md`).

## Criteri di accettazione
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL rispondere 200 con `Content-Type: text/csv; charset=utf-8`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire come prima riga l'intestazione `titolo,priorita`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire una riga `<titolo>,<priorita>` per ogni cosa da fare, in ordine di id crescente, separate da LF.
- WHILE non ci sono cose da fare, l'API SHALL restituire solo la riga di intestazione.
- WHEN un client chiama `POST /api/todos` con `priority` uguale a `bassa`, `media` o `alta`, l'API SHALL salvare la cosa da fare con quella priorità.
- IF `POST /api/todos` riceve una `priority` diversa da `bassa`, `media` e `alta` THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority`.
- IF `POST /api/todos` non riceve `priority` THEN l'API SHALL usare la priorità `media` (provvisorio, vedi D3).
- IF un titolo contiene virgola, virgolette o a capo THEN l'API SHALL racchiudere il campo tra virgolette e raddoppiare le virgolette interne (RFC 4180).
- WHEN un client chiama `GET /api/todos/{id}` o `GET /api/todos`, l'API SHALL includere il campo `priority` nel JSON di ogni cosa da fare.
