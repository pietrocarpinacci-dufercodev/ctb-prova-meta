# T-f9e17ee6 — Piano

## Submodule coinvolti
- Nessuno: la modifica tocca solo `README.md` del meta-repo; `api` e `web` restano invariati.

## Passi
1. In `README.md` (radice del meta-repo), in fondo al file dopo il blocco di clone, aggiungere una riga vuota, poi `## Prova chiusura thread` e poi la riga `Thread chiuso e riaperto da ctb-e2e.`.
2. Non modificare nessun altro file del meta-repo oltre a `README.md` e `features/T-f9e17ee6/decisions.md`, e nessun submodule.
3. Rileggere il file dopo la modifica e verificare che il testo preesistente sia invariato e che la sezione contenga solo la riga richiesta.
4. Nessun test automatico copre il README: l'esito dell'execute riporta la verifica per lettura, senza comandi di test.

## Test e2e
Nessuno: la modifica riguarda solo il testo di un README del meta-repo, senza codice, contratti o comportamento runtime; lo stack del `CLAUDE.md` non è coinvolto.

## Fonti
- Richiesta del job di plan (thread Teams, nessun allegato di `/work/inputs` usato).
- `CLAUDE.md` del meta-repo: struttura, comandi e sezione "Stack e test e2e".
- `README.md` del meta-repo: stato attuale, nessuna sezione "Prova chiusura thread" presente.
- `features/T-9dfe1d36/decisions.md` e `features/_template/`: formato dei file di feature.
- Nessuna contraddizione trovata tra richiesta, spec, decisioni delle altre feature e CLAUDE.md.

## Rischio
Livello: verde
- Costi: una riga di testo in un file, nessun costo di build o runtime.
- Complessità: minima, una sezione in fondo a un README.
- Sicurezza: nessuna; il testo è fisso e non contiene dati, segreti o input esterni.
- Accoppiamento: nessuno con submodule o codice; il README non è letto da altri componenti.

## Domande aperte
Nessuna. La posizione della sezione (in fondo al README) e il titolo di livello `##` sono decisioni del piano, registrate in `decisions.md`.
