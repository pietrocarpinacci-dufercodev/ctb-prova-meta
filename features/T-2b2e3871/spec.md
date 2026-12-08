# T-2b2e3871 — Sezione "Prova cartella persistente" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-2b2e3871 (link al thread non disponibile nel job): "Aggiungi al README del meta-repo una sezione "Prova cartella persistente" con una riga di testo. Non toccare i submodule."

## Criteri di accettazione
- Il `README.md` del meta-repo SHALL contenere un'intestazione di sezione `## Prova cartella persistente`, aggiunta in fondo al file dopo il blocco `git clone`.
- La sezione `Prova cartella persistente` SHALL contenere esattamente una riga di testo (il testo concordato nella domanda D1 del piano; se il piano è approvato con la domanda aperta: "Sezione di prova per verificare la cartella persistente del bot.").
- Il contenuto del `README.md` già presente SHALL restare invariato.
- WHEN la feature viene eseguita, il bot SHALL non modificare i submodule `api` e `web` né i loro puntatori nel meta-repo.
