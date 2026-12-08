# T-b108226a — Esportazione CSV delle cose da fare (GET /api/todos/export)

## Richiesta
Dal thread Teams della feature T-b108226a: "Pianifica un endpoint GET /api/todos/export che esporti i todo in CSV seguendo i requisiti del PDF allegato, il formato del file dati.csv allegato e lo schema nell'immagine."

Allegati (in `/work/inputs`):
- `requisiti.pdf`: "Requisiti: la priorita ha i valori bassa, media e alta."
- `dati.csv`: intestazione `titolo,priorita`, righe di esempio `Comprare il latte,bassa` e `Preparare la demo,alta`.
- `immagine-1.png`: immagine di pochi pixel a tinta unita verde, senza uno schema leggibile (vedi D1 in `plan.md`).

Oggi `Todo` ha solo `Id`, `Title`, `Done`: la priorità non esiste nel modello (vedi D2 in `plan.md`). I criteri sotto valgono con le risposte proposte alle domande aperte e vanno rivisti quando arrivano le risposte.

## Criteri di accettazione
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL rispondere 200 con `Content-Type: text/csv; charset=utf-8`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire come prima riga l'intestazione `titolo,priorita`, uguale a quella di `dati.csv`.
- WHEN un client chiama `GET /api/todos/export`, l'API SHALL restituire una riga per ogni cosa da fare, nell'ordine di `id` crescente come `GET /api/todos`, con il titolo e la priorità.
- WHILE non ci sono cose da fare, l'API SHALL restituire solo la riga d'intestazione.
- WHEN un client crea una cosa da fare con `POST /api/todos` e un campo `priority` uguale a `bassa`, `media` o `alta`, l'API SHALL salvarla con quella priorità e restituirla nella risposta.
- IF il campo `priority` manca in `POST /api/todos`, THEN l'API SHALL usare la priorità `media`.
- IF il campo `priority` di `POST /api/todos` ha un valore diverso da `bassa`, `media` o `alta`, THEN l'API SHALL rispondere 400 con un errore di validazione sul campo `priority`.
- IF un titolo contiene una virgola, un doppio apice o un a capo, THEN l'API SHALL racchiuderlo tra doppi apici e raddoppiare i doppi apici interni (RFC 4180).
- IF un titolo comincia con `=`, `+`, `-` o `@`, THEN l'API SHALL anteporre un apice singolo al valore nel CSV, per evitare l'esecuzione di formule all'apertura in un foglio di calcolo.
- WHEN un client chiama `GET /api/todos/export`, la route `GET /api/todos/{id:int}` SHALL continuare a rispondere come prima (la route `export` non deve essere interpretata come id).
