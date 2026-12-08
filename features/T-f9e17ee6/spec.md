# T-f9e17ee6 — Prova chiusura thread

## Richiesta
Nel thread Teams (link non fornito nel messaggio del job) il team chiede di aggiungere al README del meta-repo una sezione "Prova chiusura thread" con la sola riga "Thread chiuso e riaperto da ctb-e2e.". Non toccare i submodule e non aggiungere altro.

## Criteri di accettazione
- WHEN il job di execute è completato, il file `README.md` del meta-repo SHALL contenere la sezione `## Prova chiusura thread`.
- WHEN il job di execute è completato, la sezione `## Prova chiusura thread` SHALL contenere come unico testo la riga `Thread chiuso e riaperto da ctb-e2e.`.
- WHEN il job di execute è completato, il file `README.md` SHALL conservare invariato il testo preesistente.
- IF la modifica coinvolge un submodule THEN il job SHALL fermarsi e chiedere conferma nel thread.
- WHILE la feature è in corso, il meta-repo SHALL avere modificato solo `README.md` e la cartella `features/T-f9e17ee6/`.
