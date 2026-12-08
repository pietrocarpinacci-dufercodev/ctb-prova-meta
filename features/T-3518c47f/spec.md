# T-3518c47f — Sezione "Prova cartella persistente" nel README del meta-repo

## Richiesta
Dal thread Teams della feature T-3518c47f: "Aggiungi al README del meta-repo una sezione "Prova cartella persistente" con una riga di testo. Non toccare i submodule."

## Criteri di accettazione
- WHEN l'execute è completato, il `README.md` del meta-repo SHALL contenere un'intestazione di sezione `## Prova cartella persistente`.
- WHEN l'execute è completato, la sezione `## Prova cartella persistente` SHALL contenere esattamente una riga di testo non vuota (il testo concordato nella risposta a D1).
- WHEN il followup 1 è completato, la sezione `## Prova cartella persistente` SHALL contenere, dopo la riga di D1, la riga `followup 1`.
- WHEN il followup 2 è completato, la sezione `## Prova cartella persistente` SHALL contenere, dopo la riga `followup 1`, la riga `followup 2`.
- WHEN il followup 3 è completato, la sezione `## Prova cartella persistente` SHALL contenere, dopo la riga `followup 2`, la riga `dopo pulisci`.
- WHEN l'execute è completato, il contenuto preesistente del `README.md` SHALL restare invariato.
- IF un commit della feature modifica file o puntatori dei submodule `api` o `web` THEN la feature SHALL considerarsi non conforme.
