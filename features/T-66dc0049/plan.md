# T-66dc0049 — Piano

## Submodule coinvolti
Nessuno: la modifica riguarda solo `README.md` del meta-repo.

## Passi
1. Aggiungere in fondo a `README.md` del meta-repo, dopo il blocco `git clone`, una riga vuota, il titolo `## Prova branch di partenza` e una riga di testo (proposta in D1).
2. Verificare con `git status` e `git diff --submodule` che i puntatori di `api` e `web` non cambino e che nel commit del meta-repo ci sia solo `README.md` (più i file della feature).
3. Committare con `[T-66dc0049] Sezione "Prova branch di partenza" nel README`, aggiungendo solo `README.md` e `features/T-66dc0049/` (niente `git add -A`).

## Test e2e
Nessuno: la modifica è solo documentazione nel meta-repo e non tocca API né web; il `CLAUDE.md` del progetto inoltre non ha una sezione "Stack e test e2e".

## Fonti
- Richiesta nel thread Teams della feature T-66dc0049.
- `README.md` del meta-repo.
- `CLAUDE.md` del meta-repo (struttura e comandi).
- Nessun allegato in `/work/inputs` usato.

## Rischio
Livello: verde
- Costi: trascurabili, una riga di documentazione.
- Complessità: minima, nessun codice.
- Sicurezza: nessun impatto, nessun segreto né configurazione.
- Accoppiamento: nessuno, i submodule non vengono toccati.

## Domande aperte
- [ ] D1: Che testo va nella riga della sezione? Proposta se non arriva risposta: "Sezione aggiunta per verificare la creazione della feature da un branch di partenza diverso da `develop` (meta-repo e `api` su `e2e-base`, `web` su `develop`)." — fonti: richiesta nel thread ("una riga di testo", contenuto non specificato) vs criterio di accettazione in spec.md
