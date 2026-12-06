# T-56ecbf16 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo il `README.md` del meta-repo; `api` e `web` restano intatti.

## Passi
1. Lanciare nel terminale, una sola volta e senza varianti, `docker run --rm -e N=bmimiasq6g90 alpine:3.20 sh -c 'echo "$N" | rev'`; salvare stdout, stderr e codice di uscita.
2. Se il comando riesce: aggiungere in fondo a `README.md` la sezione `## Prova Docker nel job` con il comando e lo stdout esatto in due blocchi di codice (comando `bash`, output senza linguaggio).
3. Se il comando fallisce: non cercare alternative (altro registry, altra immagine, `rev` locale); riportare l'errore e applicare al README la risposta a D1.
4. Aggiornare `features/T-56ecbf16/decisions.md` con l'esito della prova.
5. Commit nel meta-repo, solo `README.md` e `features/T-56ecbf16/`: `[T-56ecbf16] Sezione "Prova Docker nel job" nel README`. Nessun puntatore di submodule.
6. Scrivere `/work/out/meta.md` (nessuna descrizione di submodule) e riportare nel riepilogo finale l'output esatto del comando.

Valore atteso come controllo, da non usare al posto dell'output reale: `bmimiasq6g90` al contrario è `09g6qsaimimb`.

## Fonti
- Messaggio del job plan T-56ecbf16 (richiesta del thread).
- `README.md` e `CLAUDE.md` del meta-repo.
- `features/T-9dfe1d36/decisions.md` (D2, D6: delega a `backend-dev` negli execute).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: nulli, un container `alpine` effimero (`--rm`) e una modifica di documentazione.
- Complessità: minima, un comando e una sezione nel README.
- Sicurezza: il comando gira su un'immagine ufficiale con tag fisso, senza volumi né porte; serve però l'accesso a un daemon Docker dal container del job, che di solito equivale a privilegi elevati sull'host. La pull da Docker Hub può essere bloccata dal proxy.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Se `docker run` non è eseguibile nel container del job (CLI assente, daemon non raggiungibile o `alpine:3.20` bloccata dal proxy), la sezione "Prova Docker nel job" va aggiunta comunque al README con l'errore reale, oppure va omessa riportando il fallimento solo nel riepilogo? — fonti: richiesta del thread ("aggiungi … con quell'output") vs regole del bot (dipendenze non scaricabili da segnalare nell'esito, senza alternative)
- [ ] D2: Per una modifica solo al README del meta-repo va comunque delegato il lavoro al subagent `backend-dev`, o si può fare senza agente scrivendolo nell'esito? — fonti: `CLAUDE.md` del meta-repo e `features/T-9dfe1d36/decisions.md` D2/D6 ("ogni lavoro sul codice") vs natura della modifica (documentazione, non codice .NET)
