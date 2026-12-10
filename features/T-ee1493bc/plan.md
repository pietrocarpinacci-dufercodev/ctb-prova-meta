# T-ee1493bc — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo. `api/` e `web/` restano invariati e non vanno toccati.

## Passi
1. Aprire `README.md` del meta-repo e aggiungere in fondo, dopo il blocco `git clone`, una riga vuota e la sezione `## Prova valutazione piani` con un solo paragrafo di testo in italiano. Il testo è in attesa di risposta (D1); finché non arriva, non scegliere una formula propria.
2. Non modificare `api/` né `web/`: nel meta-repo non deve comparire alcun cambio di puntatore di submodule.
3. Verificare: rileggere il README (il resto del contenuto deve essere identico) e controllare che `git diff --stat` mostri solo `README.md`. Nessun comando di build o test copre il README: `dotnet test api` e `npm test --prefix web` non sono pertinenti e non vanno eseguiti come prova.
4. Commit locale nel meta-repo sul branch `claude/T-ee1493bc`, con `git add README.md` e messaggio `[T-ee1493bc] README: sezione Prova valutazione piani`.
5. Scrivere `/work/out/meta.md` con le sezioni richieste dal bot. Non serve `/work/out/api.md` né `/work/out/web.md`, perché nessun submodule viene toccato.
6. Aggiornare `features/T-ee1493bc/decisions.md` con le decisioni prese nell'execute.

## Fonti
- Richiesta nel thread (messaggio del job): sezione con una riga di testo, submodule esclusi.
- `CLAUDE.md` del meta-repo: struttura (submodule `api` e `web`), comandi, convenzioni.
- `README.md` del meta-repo: contenuto attuale; ultima parte è il blocco `git clone`.
- `.gitmodules`: submodule `api` e `web`, esclusi dalla richiesta.
- `features/_template/*` e `features/T-9dfe1d36/*`: formato di piano, spec e decisioni.
- Allegati in `/work/inputs`: nessuno presente, quindi nessuno usato.

## Rischio
Livello: verde
- Costi: una sezione di markdown, nessun costo a runtime.
- Complessità: minima; nessun codice, nessuna dipendenza.
- Sicurezza: nessun segreto né file sensibile coinvolto; nessuna esecuzione di codice.
- Accoppiamento: nessuno con i submodule; il README non è letto da build o test.

## Domande aperte
- [ ] D1: Qual è il testo della riga da inserire sotto `## Prova valutazione piani`? La richiesta non lo indica. — fonti: richiesta nel thread (una riga di testo) vs criterio EARS in `spec.md` (un paragrafo in italiano, testo da definire)
