# e2e-18536e86 — Piano

## Submodule coinvolti
- Nessuno: la modifica riguarda solo `README.md` del meta-repo; `api` e `web` non si toccano.

## Passi
1. Risolvere D1 (testo della riga) nel thread prima dell'approvazione.
2. In `README.md`, in fondo al file dopo il blocco `git clone --recurse-submodules`, aggiungere una riga vuota, il titolo `## Prova comandi` e la riga di testo in italiano.
3. Aggiornare `features/e2e-18536e86/decisions.md` con la collocazione in fondo al file e il testo scelto.
4. Verificare con `git status` e `git diff` che cambino solo `README.md` e i file in `features/e2e-18536e86/`, e che i puntatori di `api` e `web` restino fermi.
5. Test: il meta-repo non ha comandi di test. `dotnet test api` e `npm test --prefix web` non si eseguono perché i submodule non cambiano; indicarlo nella descrizione PR.
6. Scrivere `/work/out/meta.md` con le sezioni richieste dal runner.

## Fonti
- Richiesta nel thread Teams (testo del job plan): sezione "Prova comandi" con una riga di testo, submodule non toccati.
- `CLAUDE.md` del meta-repo: regole di progetto (struttura, submodule `api`/`web`, comandi di test).
- `README.md` del meta-repo: stile esistente e posizione del blocco di clone.
- `.gitmodules`: submodule `api` e `web`, entrambi su `develop`.
- `features/T-9dfe1d36/decisions.md` e `spec.md`: formato delle decisioni e dei criteri EARS. Nessuna decisione di altre feature riguarda il README.
- `features/_template/`: strutture dei file della feature.
- `/work/inputs`: vuota, nessun allegato usato.

## Rischio
Livello: verde
- Costi: una riga di documentazione nel meta-repo, nessun costo di build o test.
- Complessità: nulla; una sezione in fondo al README.
- Sicurezza: nessuna; il testo non contiene segreti né comandi eseguibili.
- Accoppiamento: nessuno con i submodule; i puntatori restano invariati.

## Domande aperte
- [ ] D1: Quale testo deve avere la riga di "Prova comandi"? Il thread non lo specifica. — fonti: richiesta nel thread (una riga di testo, nessun contenuto) vs spec approvata (testo da definire)
