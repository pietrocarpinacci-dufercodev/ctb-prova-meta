# T-69c8a58f — Piano

## Submodule coinvolti
- nessuno: cambiano solo `README.md` e `features/T-69c8a58f/` del meta-repo; `api` e `web` restano intatti.

## Passi
1. Verificare che Docker sia disponibile nel container (`docker version`); l'esito va nel riepilogo.
2. Lanciare una volta sola, senza modifiche, `docker run --rm -e N=ou8kdcryhcb2 alpine:3.20 sh -c 'echo "$N" | rev'` e salvare stdout, stderr e codice di uscita così come escono.
3. Se il comando riesce: aggiungere in fondo a `README.md` la sezione `## Prova Docker nel job` con il comando e l'output esatto in blocchi di codice. Se fallisce: niente alternative (altre immagini, altri registry, output ricostruito a mano); per il README seguire la risposta a D1.
4. Aggiornare `features/T-69c8a58f/decisions.md` con le decisioni prese nell'execute.
5. Commit nel meta-repo sul branch `claude/T-69c8a58f` di `README.md` e `features/T-69c8a58f/` (niente `git add -A`, niente puntatori di submodule), messaggio `[T-69c8a58f] Sezione "Prova Docker nel job" nel README`.
6. Scrivere `/work/out/meta.md` (nessuna descrizione per i submodule, che non cambiano) e riportare nel riepilogo finale l'output esatto del comando e il codice di uscita.

Nota: il CLAUDE.md chiede di delegare a `backend-dev` il lavoro sul codice; qui si tocca solo un README e si lancia un comando, quindi l'execute procede senza agente e lo scrive nell'esito (vedi D2).

## Fonti
- Richiesta nel thread (messaggio del job plan T-69c8a58f).
- `CLAUDE.md` del meta-repo (struttura, regola sull'agente `backend-dev`).
- `README.md` del meta-repo (stato attuale, nessuna sezione Docker).
- `features/T-9dfe1d36/decisions.md` (D2/D6: delega a `backend-dev` negli execute).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: giallo
- Costi: trascurabili; un pull di `alpine:3.20` (pochi MB) e un container da pochi secondi.
- Complessità: minima, una sezione nel README.
- Sicurezza: il job lancia un container da un'immagine pubblica di Docker Hub. Se il container del runner ha accesso al socket Docker dell'host, quel comando gira con privilegi ampi sull'host. Il comando in sé è innocuo (stampa al contrario una stringa fissa), ma va confermato che lanciare Docker dal job sia ammesso. Il valore `ou8kdcryhcb2` finisce nel README pubblico: sembra un marcatore di prova, non un segreto.
- Accoppiamento: nessuno; i submodule e il contratto API/web non cambiano.

## Domande aperte
- [ ] D1: se nel container `docker` non esiste, il daemon non risponde o il proxy blocca il pull di `alpine:3.20`, la sezione "Prova Docker nel job" va aggiunta al README con l'errore esatto, oppure il README resta com'è e l'errore va solo nel riepilogo? — fonti: richiesta del thread ("aggiungi … con quell'output") vs regola del bot sul proxy ("segnalalo nell'esito invece di cercare alternative")
- [ ] D2: si conferma che questo execute (solo README e un comando, nessun codice) procede senza delegare al subagent `backend-dev`? — fonti: `CLAUDE.md` del meta-repo e `features/T-9dfe1d36/decisions.md` D2/D6 ("ogni lavoro sul codice") vs richiesta senza modifiche al codice
- [ ] D3: è ammesso lanciare dal job un container Docker da un'immagine pubblica (può voler dire accesso al socket Docker dell'host dal container del runner)? — fonti: richiesta del thread vs regole del bot sul perimetro del container e della rete
