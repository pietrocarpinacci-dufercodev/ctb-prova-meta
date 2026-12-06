# T-4eb5cc46 — Sezione "Prova cartella persistente" nel README del meta-repo

## Richiesta
Dal thread Teams: «Aggiungi al README del meta-repo una sezione "Prova cartella persistente" con una riga di testo. Non toccare i submodule.» (link al thread non disponibile nel job.)

## Criteri di accettazione
- WHEN la feature è completata, il `README.md` del meta-repo SHALL contenere un titolo di sezione `## Prova cartella persistente` in fondo al file.
- WHEN la feature è completata, la sezione `## Prova cartella persistente` SHALL contenere la riga `Sezione di prova per verificare la cartella persistente del runner claude-teams-bridge.` seguita dalle righe `followup 1`, `followup 2` e `dopo pulisci` (followup del thread), ognuna come paragrafo separato.
- WHEN la feature è completata, il contenuto esistente di `README.md` SHALL restare invariato.
- IF la modifica tocca file o puntatori dei submodule `api` o `web` THEN la feature SHALL considerarsi non conforme.
