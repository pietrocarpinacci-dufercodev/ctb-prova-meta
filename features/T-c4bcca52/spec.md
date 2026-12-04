# T-c4bcca52 — Sezione "Prova valutazione piani" nel README del meta-repo

## Richiesta
Nel thread Teams il team ha chiesto di aggiungere al README del meta-repo una sezione "Prova valutazione piani" con una riga di testo, senza toccare i submodule. Il link al thread Teams non è disponibile in questo job; il testo della riga non è stato specificato (vedi D1 in `plan.md`).

## Criteri di accettazione
- WHEN il job è di tipo execute, il meta-repo SHALL contenere in `README.md` una sezione con titolo `## Prova valutazione piani`.
- WHEN la sezione "Prova valutazione piani" è presente, il `README.md` SHALL contenere sotto il titolo una sola riga di testo in italiano, il cui contenuto è fissato dalla risposta alla domanda D1.
- WHEN la sezione viene aggiunta, la posizione nel `README.md` SHALL seguire la risposta alla domanda D2 (in mancanza di risposta: in fondo al file).
- WHEN il commit viene creato, il commit SHALL modificare solo `README.md` nel meta-repo e SHALL NOT registrare nuovi puntatori dei submodule `api` e `web`.
- IF il job modifica il codice o i file di `api/` o `web/` THEN il job SHALL NOT essere considerato conforme alla richiesta (vincolo "non toccare i submodule").
- WHILE il `README.md` viene modificato, il contenuto esistente (titolo, descrizione dei submodule, blocco `git clone`) SHALL restare invariato.
