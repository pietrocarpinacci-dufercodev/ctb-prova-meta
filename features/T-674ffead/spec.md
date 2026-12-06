# T-674ffead — Sezione "Prova branch di partenza" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-674ffead (link al thread non disponibile nel job): "Aggiungi al README del meta-repo una sezione "Prova branch di partenza" con una riga di testo. Non toccare i submodule."

## Criteri di accettazione
- WHEN la feature è implementata, il `README.md` del meta-repo SHALL contenere una sezione con intestazione `## Prova branch di partenza`.
- WHEN la feature è implementata, la sezione `## Prova branch di partenza` SHALL contenere esattamente una riga di testo non vuota.
- WHEN la feature è implementata, il contenuto già presente nel `README.md` SHALL restare invariato.
- IF il lavoro della feature tocca un submodule (`api`, `web`) THEN la feature SHALL considerarsi non conforme: i puntatori dei submodule nel meta-repo non cambiano.
