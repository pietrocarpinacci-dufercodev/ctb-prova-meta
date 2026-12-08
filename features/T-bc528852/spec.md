# T-bc528852 — Sezione di prova nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-bc528852 (link al thread non disponibile nel job): «Aggiungi al README del meta-repo una sezione con il nome deciso in questo thread e una riga di prova.»

Il nome della sezione non compare nel messaggio del job: va confermato nel thread (vedi D1 in `plan.md`).

## Criteri di accettazione
- WHEN l'execute è concluso, il `README.md` del meta-repo SHALL contenere un nuovo titolo di sezione di livello `##` con il nome deciso nel thread (D1).
- WHEN l'execute è concluso, la nuova sezione SHALL contenere esattamente una riga di testo di prova, con il testo deciso in D2.
- WHEN l'execute è concluso, il contenuto preesistente del `README.md` (righe 1-12) SHALL restare invariato.
- WHEN l'execute è concluso, i submodule `api` e `web` SHALL restare senza modifiche e il meta-repo SHALL avere modifiche solo in `README.md` e in `features/T-bc528852/`.
