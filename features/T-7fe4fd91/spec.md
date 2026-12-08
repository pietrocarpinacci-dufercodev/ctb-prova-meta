# T-7fe4fd91 — Esportazione CSV delle cose da fare

## Richiesta
Dal thread Teams della feature T-7fe4fd91 (link al thread non disponibile nel job): "Pianifica un endpoint GET /api/todos/export che esporti i todo in CSV seguendo i requisiti del PDF allegato, il formato del file dati.csv allegato e lo schema nell'immagine."

Allegati (`/work/inputs`):
- `dati.csv`: intestazione `titolo,priorita`, separatore virgola, righe di esempio `Comprare il latte,bassa` e `Preparare la demo,alta`.
- `requisiti.pdf`: "la priorita ha i valori bassa, media e alta."
- `immagine-1.png`: un quadrato verde uniforme di pochi pixel, senza nessuno schema leggibile (vedi D1 in `plan.md`).

Oggi `Todo` ha solo `Id`, `Title` e `Done`: la priorità non esiste nel modello dell'API.

## Criteri di accettazione
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL rispondere 200 con `Content-Type: text/csv` e un corpo che inizia con la riga di intestazione `titolo,priorita`.
- WHEN l'API esporta, SHALL scrivere una riga per ogni cosa da fare, ordinate per `Id` come `GET /api/todos`, con il titolo nella prima colonna e la priorità nella seconda.
- WHILE non ci sono cose da fare, l'API SHALL rispondere 200 con la sola riga di intestazione.
- WHEN il client crea una cosa da fare con `POST /api/todos` e un campo `priority` uguale a `bassa`, `media` o `alta`, l'API SHALL salvarla con quella priorità e restituirla nel JSON.
- IF `priority` ha un valore diverso da `bassa`, `media` o `alta` THEN l'API SHALL rispondere 400 con un ValidationProblem sul campo `priority`.
- IF `priority` manca nel `POST /api/todos` THEN l'API SHALL usare la priorità predefinita (valore da confermare, D3).
- IF un titolo contiene virgola, doppi apici o un a capo THEN l'API SHALL racchiuderlo tra doppi apici e raddoppiare i doppi apici interni (RFC 4180).
- IF un titolo inizia con `=`, `+`, `-`, `@`, tabulazione o ritorno a capo THEN l'API SHALL neutralizzarlo contro la CSV injection (modalità da confermare, D6).
- WHEN l'API esporta, SHALL rispondere con `Content-Disposition: attachment; filename="todos.csv"`.
- WHEN un client chiama `GET /api/todos/{id}` con un id numerico, l'API SHALL comportarsi come prima: `export` non deve entrare in conflitto con la rotta `{id:int}`.
