# e2e-05da96a2 — Piano

## Submodule coinvolti
- Nessuno: la modifica tocca solo `README.md` del meta-repo; `api/` e `web/` restano invariati.

## Passi
1. In `README.md` (meta-repo), in fondo al file e dopo il blocco di clone, aggiungere una riga vuota e poi la sezione `## Prova comandi` con una sola riga di testo. Il testo è quello indicato in D1 (default proposto: "Riga di prova per verificare il flusso end-to-end del bot.").
2. Non toccare `api/` e `web/` e non cambiare i puntatori dei submodule: il diff deve contenere solo `README.md`.
3. Verifica senza build né test (il file è markdown): rileggere `README.md` e controllare con `git diff --stat` che cambi solo `README.md` e che il contenuto esistente sia invariato.
4. Nell'execute: aggiornare `features/e2e-05da96a2/decisions.md` con le risposte a D1 e D2; scrivere `/work/out/meta.md` con le sezioni richieste dal bot. Non serve `/work/out/api.md` né `/work/out/web.md`, perché nessun submodule viene toccato.

## Fonti
- Richiesta nel thread Teams (sezione "Prova comandi" con una riga di testo; nessun submodule da toccare).
- `README.md` del meta-repo (contenuto attuale: titolo, descrizione, blocco di clone).
- `CLAUDE.md` del meta-repo: struttura, comandi e convenzioni. Non contiene regole sul README né sul formato della sezione.
- `features/T-9dfe1d36/` (spec, plan, decisions) e `features/_template/`: formato di riferimento per i file della feature.
- `.gitmodules`: conferma che i submodule sono `api` e `web`, entrambi su `develop`.
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: una riga di markdown, nessun costo di build, test o runtime.
- Complessità: minima; il solo punto aperto è il contenuto e la posizione della riga (D1, D2).
- Sicurezza: testo statico; nessun segreto, nessun file di configurazione o codice coinvolto.
- Accoppiamento: nessuno; il README non è letto da altri file del repo né dai submodule.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga sotto `## Prova comandi`? Default proposto: "Riga di prova per verificare il flusso end-to-end del bot." — fonti: richiesta del thread vs `README.md` (il thread non indica il testo)
- [ ] D2: La sezione va in fondo al README, dopo il blocco di clone, oppure in un'altra posizione? Default proposto: in fondo — fonti: richiesta del thread vs `README.md` (il thread non indica la posizione)
